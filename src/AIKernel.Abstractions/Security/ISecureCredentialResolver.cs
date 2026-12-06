namespace AIKernel.Abstractions.Security;

/// <summary>Resolves configured secrets before using an application's provider options.</summary>
public interface ISecureCredentialResolver<TOptions> where TOptions : class, ISecureOptions
{
    /// <summary>Returns provider options with configured secret references resolved for use by the application.</summary>
    ValueTask<TOptions> ResolveAsync(CancellationToken cancellationToken = default);
}
