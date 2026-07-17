using System.IO.Compression;

namespace MSSQLBackupTool.Services;

public class CompressionResult
{
    public bool Success { get; set; }
    public string OutputPath { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// Compresses backup files using System.IO.Compression (built into .NET) — no external
/// tools or dependencies required.
/// </summary>
public class CompressionService
{
    /// <summary>
    /// Compresses an entire directory (all files inside it) into a single .zip archive.
    /// </summary>
    public async Task<CompressionResult> CompressDirectoryToZipAsync(string sourceDirectory, string zipPath, IProgress<string>? progress = null, CancellationToken ct = default)
    {
        if (!Directory.Exists(sourceDirectory))
        {
            return new CompressionResult { Success = false, Message = $"Source directory not found: {sourceDirectory}" };
        }

        progress?.Report($"Compressing folder '{Path.GetFileName(sourceDirectory)}' -> '{Path.GetFileName(zipPath)}'...");

        try
        {
            await Task.Run(() =>
            {
                if (File.Exists(zipPath)) File.Delete(zipPath);
                ZipFile.CreateFromDirectory(sourceDirectory, zipPath, CompressionLevel.Optimal, includeBaseDirectory: false);
            }, ct);

            if (!File.Exists(zipPath))
            {
                return new CompressionResult { Success = false, Message = "Zip file was not created for an unknown reason." };
            }

            progress?.Report($"Compression succeeded: {zipPath}");
            return new CompressionResult { Success = true, OutputPath = zipPath, Message = "OK" };
        }
        catch (Exception ex)
        {
            progress?.Report($"Compression FAILED: {ex.Message}");
            try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch { /* best effort */ }
            return new CompressionResult { Success = false, Message = ex.Message };
        }
    }

    /// <summary>
    /// Compresses a single file into a .zip archive sitting next to it.
    /// Returns the path to the created .zip file.
    /// </summary>
    public async Task<CompressionResult> CompressFileToZipAsync(string sourceFilePath, IProgress<string>? progress = null, CancellationToken ct = default)
    {
        if (!File.Exists(sourceFilePath))
        {
            return new CompressionResult { Success = false, Message = $"Source file not found: {sourceFilePath}" };
        }

        string zipPath = Path.ChangeExtension(sourceFilePath, ".zip");
        string fileName = Path.GetFileName(sourceFilePath);

        progress?.Report($"Compressing '{fileName}' -> '{Path.GetFileName(zipPath)}'...");

        try
        {
            await Task.Run(() =>
            {
                // Overwrite any stale zip from a previous failed run
                if (File.Exists(zipPath)) File.Delete(zipPath);

                using var zipStream = new FileStream(zipPath, FileMode.Create, FileAccess.Write);
                using var archive = new ZipArchive(zipStream, ZipArchiveMode.Create);

                var entry = archive.CreateEntry(fileName, CompressionLevel.Optimal);
                using var entryStream = entry.Open();
                using var sourceStream = new FileStream(sourceFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                sourceStream.CopyTo(entryStream);
            }, ct);

            if (!File.Exists(zipPath))
            {
                return new CompressionResult { Success = false, Message = "Zip file was not created for an unknown reason." };
            }

            progress?.Report($"Compression succeeded: {zipPath}");
            return new CompressionResult { Success = true, OutputPath = zipPath, Message = "OK" };
        }
        catch (Exception ex)
        {
            progress?.Report($"Compression FAILED: {ex.Message}");

            // Clean up a partially-written zip so it doesn't look like a valid backup
            try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch { /* best effort */ }

            return new CompressionResult { Success = false, Message = ex.Message };
        }
    }
}
