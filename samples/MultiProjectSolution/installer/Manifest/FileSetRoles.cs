using JetBrains.Annotations;

namespace Installer.Manifest;

/// <summary>
///     Defines the roles of the file sets that the build pipeline writes to the installer manifest.
/// </summary>
/// <remarks>The role determines the order in which Windows Installer installs the files.</remarks>
[PublicAPI]
public static class FileSetRoles
{
    /// <summary>
    ///     The assemblies and the resources of the add-in for one Revit version.
    /// </summary>
    public const string Payload = "payload";

    /// <summary>
    ///     The add-in manifest that Revit loads.
    /// </summary>
    /// <remarks>Windows Installer installs the add-in manifest after the payload it refers to.</remarks>
    public const string AddinManifest = "addin";
}
