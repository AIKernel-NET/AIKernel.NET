using AIKernel.Providers.DocumentSearch;

internal static class RetrievalCheck
{
    internal static async Task RunAsync(string path, VectorBuildRecipe recipe, VectorModel model,
        LocalVectorCollection original, Func<string, CancellationToken, Task<string>> read,
        Func<string, CancellationToken, Task<float[]>> embed, Func<string, Task<float[]>> query)
    {
        var rebuiltPath = path + ".rebuilt";
        await LocalVectorCollection.BuildAsync(rebuiltPath, recipe, model, read, embed);
        var rebuilt = LocalVectorCollection.Open(rebuiltPath, recipe, model);
        var reference = new Dictionary<string, float[]>();
        foreach (var source in recipe.Sources) reference[source.Id] = await embed(await read(source.Id, default), default);
        (string Text, string Relevant)[] cases = [
            ("What is the capital of France?", "france"), ("日本の首都はどこですか？", "japan"),
            ("Which metal conducts electricity?", "copper"), ("When does the train station close?", "rail"),
            ("How do I recover a damaged search index?", "cache"), ("What is the largest ocean?", "ocean")
        ];
        int overlap = 0, relevant = 0, referenceRelevant = 0;
        foreach (var item in cases)
        {
            float[] q = await query(item.Text);
            double Cosine(float[] v) => v.Zip(q, (a,b) => (double)a*b).Sum() /
                Math.Sqrt(v.Sum(x => (double)x*x) * q.Sum(x => (double)x*x));
            var top = reference.OrderByDescending(x => Cosine(x.Value)).ThenBy(x => x.Key, StringComparer.Ordinal)
                .Take(3).Select(x => x.Key).ToArray();
            var hits = await original.SearchAsync(model, q, 3, read);
            var again = await rebuilt.SearchAsync(model, q, 3, read);
            if (!hits.SequenceEqual(again)) throw new InvalidDataException("Rebuild changed IDs, scores or source text.");
            overlap += hits.Count(h => top.Contains(h.Source.Id));
            relevant += hits[0].Source.Id == item.Relevant ? 1 : 0;
            referenceRelevant += top[0] == item.Relevant ? 1 : 0;
        }
        Console.WriteLine($"queries={cases.Length} overlap@3={overlap}/{3*cases.Length} FP32 hit@1={referenceRelevant}/{cases.Length} int8 hit@1={relevant}/{cases.Length} rebuild=identical");
    }
}
