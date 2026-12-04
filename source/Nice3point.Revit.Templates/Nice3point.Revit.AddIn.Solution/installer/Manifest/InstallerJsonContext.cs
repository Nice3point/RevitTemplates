using System.Text.Json.Serialization;

namespace Installer.Manifest;

/// <summary>
///     Provides the source-generated JSON metadata of the installer manifest.
/// </summary>
/// <remarks>The installer project reads the manifest that the build pipeline writes.</remarks>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = true, GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(InstallerManifest))]
public sealed partial class InstallerJsonContext : JsonSerializerContext;
