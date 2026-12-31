namespace CustomModpackInstaller.Services;

using CustomModpackInstaller.Models;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public class ManifestService : IManifestService
{
    private readonly HttpClient _httpClient;

    // Inject the HttpClient using the constructor
    public ManifestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    /// <summary>
    /// Fetches and parses a ModpackManifest from the given URL.
    /// Returns a failure result if the URL is unreachable or the JSON is malformed.
    /// </summary>
    public async Task<InstallResult<ModpackManifest>> FetchManifestAsync(
        string url, IProgress<ValueTuple<float, bool>> progress, CancellationToken cancellationToken = default)
    {
        // Attempting to stream the manifest data in
        try
        {
            // Get initial headers
            using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            // Check to make sure the response wasn't bad news bears
            if (!response.IsSuccessStatusCode)
            {
                return InstallResult<ModpackManifest>.Failure(
                    $"Server returned {(int)response.StatusCode} ({response.ReasonPhrase})");
            }
            // Get the content length, might be null
            long? contentLength = response.Content.Headers.ContentLength;
            // Report whether it's determinate in length
            var hasKnownLength = contentLength is > 0;
            progress.Report((0f, !hasKnownLength));

            // Initialize the stream of the manifest
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            // Setup for tracking the stream progress
            var downloadedContent = new MemoryStream();
            byte[] buffer = new byte[8192];
            long totalBytesRead = 0;
            int bytesRead;

            while ((bytesRead = await stream.ReadAsync(buffer, cancellationToken)) > 0){
                totalBytesRead += bytesRead;
                await downloadedContent.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);

                // Report the progress if there's a known total amount
                if (hasKnownLength)
                {
                    float percentage = Math.Clamp((float)totalBytesRead / contentLength!.Value, 0f, 1f);
                    progress.Report((percentage, false));
                }
            }
            // Take the downloaded content and create a JSON document to verify
            downloadedContent.Position = 0;
            using var manifestDocument = await JsonDocument.ParseAsync(
                downloadedContent, cancellationToken: cancellationToken);

            // Set of all required properties
            var requiredProperties = new HashSet<string>(StringComparer.Ordinal)
            {
                "name",
                "mc_version",
                "modloader",
                "modloader_version",
                "download_url",
                "sha256",
                "recommended_ram_mb",
                "version"
            };

            // Set of all allowed properties
            var allowedProperties = new HashSet<string>(requiredProperties, StringComparer.Ordinal)
            {
                "changelog_url"
            };

            // If the manifest is empty or null
            if (manifestDocument is null)
            {
                return InstallResult<ModpackManifest>.Failure("Manifest was either empty or null");
            }

            // Get the string names of each entry at the root of the document
            var presentProperties = manifestDocument.RootElement
                .EnumerateObject()
                .Select(property => property.Name)
                .ToHashSet(StringComparer.Ordinal);

            // Get the missing and extra keys
            var missing = requiredProperties.Except(presentProperties).ToArray();
            var unexpected = presentProperties.Except(allowedProperties).ToArray();

            // Accumulate the errors if any are found
            if (missing.Length > 0 || unexpected.Length > 0)
            {
                // List for accumulating errors
                var issues = new List<string>();

                // Add the missing entries
                if (missing.Length > 0)
                {
                    issues.Add($"Missing entries: {string.Join(", ", missing)}");
                }
                // Add the unexpected entries
                if (unexpected.Length > 0)
                {
                    issues.Add($"Unexpected entries: {string.Join(", ", unexpected)}");
                }

                return InstallResult<ModpackManifest>.Failure($"Invalid manifest: {string.Join('\n', issues)}");
            }
            // Create the actual manifest
            var manifest = manifestDocument.Deserialize<ModpackManifest>();

            // If the manifest is empty or null
            if (manifest is null)
            {
                return InstallResult<ModpackManifest>.Failure("Manifest was either empty or null");
            }

            // Return the final manifest if nothing else fails
            return InstallResult<ModpackManifest>.Success(manifest);
        }
        // Network error
        catch (HttpRequestException ex)
        {
            return InstallResult<ModpackManifest>.Failure(
                $"Manifest HTTP request error. Error: {ex.HttpRequestError}, Message: {ex.InnerException?.Message}");
        }
        // Request cancelled by user or timed out
        catch (TaskCanceledException)
        {
            return InstallResult<ModpackManifest>.Failure("Manifest download was canceled or timed out");
        }
        // Any other JSON exceptions
        catch (JsonException ex)
        {
            return InstallResult<ModpackManifest>.Failure($"Invalid manifest format: {ex.Message}");
        }
    }
}