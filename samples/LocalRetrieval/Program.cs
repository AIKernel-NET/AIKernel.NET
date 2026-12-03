using System.Text.Json;
using AIKernel.Dtos.Providers.Embedding;
using AIKernel.Dtos.Providers.Reranking;
using AIKernel.Hosting;
using AIKernel.Kernel.Inference;
using AIKernel.Providers.DocumentSearch;
using AIKernel.Providers.Embedding;
using AIKernel.Providers.Reranker;

if (args.Length is not (4 or 7))
    throw new ArgumentException("Usage: LocalRetrieval E5_DIR RERANKER_DIR INDEX_DIR QUERY [PROFILE MODEL_ID REVISION]");
Console.OutputEncoding = System.Text.Encoding.UTF8;
var corpus = Load<Dictionary<string, string>>("corpus.json");
var recipe = Load<VectorBuildRecipe>("recipe.json");
string index = Path.Combine(Path.GetFullPath(args[2]), "index.json");
string question = args[3];
const string id = "intfloat/multilingual-e5-small";
var encoder = new VectorModel(id, "614241f622f53c4eeff9890bdc4f31cfecc418b3", 384);

IReadOnlyList<VectorMatch> hits;
string context;
await using (var e5 = new LocalEmbeddingProvider(new LocalEmbeddingSettings { ModelDirectory = args[0], CpuThreads = 2 }))
await using (var ranker = new LocalRerankerProvider(new LocalRerankerSettings { ModelDirectory = args[1], CpuThreads = 2 }))
{
    await e5.InitializeAsync();
    await ranker.InitializeAsync();
    async Task<float[]> Embed(string text, EmbeddingPurpose purpose, CancellationToken ct)
    {
        var result = await e5.GenerateEmbeddingsAsync(new EmbeddingRequest {
            ModelId = encoder.Id, Normalize = true, Inputs = [new EmbeddingInput.Text(text)], Purpose = purpose
        }, ct);
        return result.Items.Single().Dense!;
    }
    Task<string> Read(string source, CancellationToken ct) => Task.FromResult(corpus.TryGetValue(source, out var text) ? text :
        throw new InvalidDataException($"Source '{source}' is missing from corpus.json. Restore the original passage."));
    Task<float[]> Passage(string text, CancellationToken ct) => Embed(text, EmbeddingPurpose.Document, ct);
    if (!File.Exists(index) || Environment.GetEnvironmentVariable("AIKERNEL_REBUILD_INDEX") == "1")
        await LocalVectorCollection.BuildAsync(index, recipe, encoder, Read, Passage);
    var collection = LocalVectorCollection.Open(index, recipe, encoder);
    var query = await Embed(question, EmbeddingPurpose.Query, default);
    hits = await collection.SearchAsync(encoder, query, 4, Read);
    if (hits.Count == 0) throw new InvalidDataException("No source passages matched. Check the collection and query before reranking.");
    bool verify = Environment.GetEnvironmentVariable("AIKERNEL_VERIFY_REBUILD") == "1";
    var ranked = await ranker.RerankAsync(new RerankRequest {
        Query = question, Candidates = hits.Select(hit => new RerankCandidate(hit.Text)).ToArray(), TopK = verify ? null : 2
    });
    context = string.Join("\n", ranked.Scores.Items.Take(2).Select(score => {
        var hit = hits[score.Index];
        Console.WriteLine($"{hit.Source.Id}\tcosine={hit.Score:F5}\tranker={score.Score.Value:F5}\t{hit.Text}");
        return $"[{hit.Source.Id}] {hit.Text}";
    }));
    if (verify)
    {
        var scores = ranked.Scores.Items.Select(s => s.Score.Value).ToArray();
        double mean = scores.Average();
        double sigma = Math.Sqrt(scores.Average(x => (x - mean) * (x - mean)));
        Console.WriteLine($"candidates={scores.Length} mean={mean:F5} population_sd={sigma:F5} count_above_mean_plus_2sd={scores.Count(x => x > mean + 2 * sigma)}");
        await RetrievalCheck.RunAsync(index, recipe, encoder, collection, Read, Passage, q => Embed(q, EmbeddingPurpose.Query, default));
    }
}

if (args.Length == 7)
{
    string profile = Path.GetFullPath(args[4]);
    long resident = BudgetBytes("AIKERNEL_RAM_BYTES", 7_000_000_000);
    long weightCache = BudgetBytes("AIKERNEL_WEIGHT_CACHE_BYTES", 2_000_000_000);
    using var catalog = DenseModelCatalog.Open(new DenseModelConfiguration {
        ModelRoot = Path.GetDirectoryName(profile)!, SwapDirectory = Path.Combine(Path.GetFullPath(args[2]), "pages"),
        Budget = new ModelTierBudget { SsdBytes = 32L << 30, RamBytes = resident, VramBytes = 0, NpuBytes = 0 },
        Models = [new DenseModelSource {
            ModelId = args[5], SnapshotRevision = args[6], RegistrationFile = profile, DownloadDirectory = ".",
            ModelFile = "weights.gguf", WeightCacheBytes = weightCache, RuntimeReserveBytes = 1_000_000_000,
            VramBytes = 0, CpuThreads = 4, ContextTokens = 256, MaxOutputTokens = 48
        }]
    });
    var session = catalog.GetModelSession(args[5]);
    var answer = await session.GenerateAsync("Answer briefly using only the supplied excerpts. If unsupported, say so.",
        $"Excerpts:\n{context}\nQuestion: {question}", 48);
    if (string.IsNullOrWhiteSpace(answer.Text)) throw new InvalidDataException("Generation returned no answer text.");
    Console.WriteLine($"{session.ExecutionBackend}\t{answer.Text}");
}

static T Load<T>(string file) => JsonSerializer.Deserialize<T>(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, file)))
    ?? throw new InvalidDataException($"Expected data in {file}. Restore the sample corpus and recipe.");

static long BudgetBytes(string variable, long defaultValue)
{
    string? setting = Environment.GetEnvironmentVariable(variable);
    if (string.IsNullOrEmpty(setting)) return defaultValue;
    if (long.TryParse(setting, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture,
        out long bytes) && bytes > 0) return bytes;
    throw new ArgumentException($"{variable} must be a positive integer number of bytes.");
}
