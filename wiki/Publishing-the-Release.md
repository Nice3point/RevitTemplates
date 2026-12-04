The whole release process runs in the cloud, in different configurations.
You don't need to deliver the product to your users by hand.
The templates contain customized workflows for some popular pipelines.

## Table of contents

<!-- TOC -->
* [Publishing releases](#publishing-releases)
  * [Updating the changelog](#updating-the-changelog)
  * [Creating a new release from JetBrains Rider](#creating-a-new-release-from-jetbrains-rider)
  * [Creating a new release from the terminal](#creating-a-new-release-from-the-terminal)
  * [Creating a new release on GitHub](#creating-a-new-release-on-github)
  * [Creating a new release on Azure DevOps](#creating-a-new-release-on-azure-devops)
* [Dependency conflicts](#dependency-conflicts)
  * [Dependency isolation](#dependency-isolation)
  * [Dependency repacking](#dependency-repacking)
<!-- TOC -->

## Publishing releases

To publish a release, create a [Git tag](https://git-scm.com/book/en/v2/Git-Basics-Tagging).
A tag captures a snapshot of the project at a particular point in time.
You can roll back to a tagged version later.

The build system determines the release version from the Git history and tags with [GitVersion.Tool](https://gitversion.net/docs/).
If the current commit has a tag, the version matches the tag.
Without a tag, the tool generates the version from the branch name and the commit history.

To use a fixed version, set the `Version` property in the `build/appsettings.json` file.
The fixed version overrides the version from GitVersion.Tool.

Tags can follow the format `version` or `version-stage.n.date` for pre-releases, where:

- **version** specifies the version of the release:
    - `1.0.0`
    - `2.3.0`
- **stage** specifies the release stage:
    - `alpha` - represents early iterations that may be unstable or incomplete.
    - `beta` - represents a feature-complete version that may still contain some bugs.
- **n** specifies the prerelease increment (optional):
    - `1` - first alpha prerelease
    - `2` - second alpha prerelease
- **date** specifies the date of the pre-release (optional):
    - `250101`
    - `20250101`

For example:

| Stage   | Version                |
|---------|------------------------|
| Alpha   | 1.0.0-alpha            |
| Alpha   | 1.0.0-alpha.1.20250101 |
| Beta    | 1.0.0-beta.2.20250101  |
| Release | 1.0.0                  |

### Updating the changelog

Updating the changelog is optional.
If you provide a changelog, the build system uses it for the release notes.
If the changelog has no entry for the current version, GitHub generates the release notes from your pull requests and commits.

To update the changelog manually:

1. Navigate to the solution root.
2. Open the file **CHANGELOG.md**.
3. Add a section for your version.
   The version separator is the `#` symbol.
4. Specify the release number, for example, `# 1.0.0` or `# 25.01.01 v1.0.0`.
   Any format works if the heading contains the version.
5. In the lines below, write the changes of your version in any style.
   For example, follow the entry for version 1.0.0 in the changelog.
6. Make a commit.

### Creating a new release from JetBrains Rider

To create a tag in JetBrains Rider:

1. Open JetBrains Rider.
2. Navigate to the **Git** tab.
3. Click **New Tag...** and create a new tag.

   ![image](https://github.com/user-attachments/assets/19c11322-9f95-45e5-8fe6-defa36af59c4)

4. Navigate to the **Git** panel.
5. Expand the **Tags** section.
6. Right-click the tag and select **Push to origin**.

   ![image](https://github.com/user-attachments/assets/b2349264-dd76-4c21-b596-93110f1f16cb)

   The push starts the Release workflow.
   The workflow creates a release on GitHub.

### Creating a new release from the terminal

You can also create and push a tag from the terminal:

1. Navigate to the repository root and open the terminal.
2. Use the following command to create a new tag:
   ```shell
   git tag 'version'
   ```

   Replace `version` with the desired version, for example, `1.0.0`.
3. Push the tag to the remote repository with the following command:
   ```shell
   git push origin 'version'
   ```

> [!NOTE]  
> The tag references your current commit.
> Before you create it, verify that you're on the correct branch and have fetched the latest changes from the remote.

### Creating a new release on GitHub

To create releases directly on GitHub:

1. Navigate to the **Actions** section on the repository page.
2. Select the **Publish Release** workflow.
3. Click the **Run workflow** button.
4. (Optional) Specify the release version.
   If you don't specify it, the build system determines the version from your Git history.
5. Click **Run**.

   ![image](https://github.com/user-attachments/assets/088388c1-6055-4d21-8d22-70f047d8f104)

> [!IMPORTANT]  
> Publishing a release requires write permissions.
> Set them in the repository settings.
> 
> ![image](https://github.com/user-attachments/assets/2f1a37dc-d870-4d0d-949e-b5c8e2c34e57)  

### Creating a new release on Azure DevOps

To create releases directly on Azure DevOps:

1. Navigate to the **Pipelines** section on the project page.
2. Click the **New pipeline** button and select the source repository.
3. Save your pipeline.
4. Click the **Run pipeline** button.
5. (Optional) Specify the release version.
   If you don't specify it, the build system determines the version from your Git history.
6. Click **Run**.

   ![image](https://github.com/user-attachments/assets/39d2b173-3092-48a5-a9eb-7c0981708b07)

> [!IMPORTANT]  
> Publishing a release requires write permissions.
> Set them in the repository settings.
> 
> ![image](https://github.com/user-attachments/assets/378d357a-d99d-4094-a8ca-834babab5554)

## Dependency conflicts

Add-ins often use third-party dependencies.
If another add-in loads a different version of the same dependency, Revit crashes on the conflict.
You can't control the dependencies of other add-ins, but you can protect your own in one of two ways.

### Dependency isolation

Starting with version 2026, Revit can isolate the dependencies of an add-in in a separate [context](https://learn.microsoft.com/en-us/dotnet/core/dependency-loading/understanding-assemblyloadcontext).
An add-in with a separate context can use any version of a dependency in the same domain.

To enable the isolation, add `ManifestSettings` to the `.addin` manifest:

```xml
<RevitAddIns>
    <AddIn Type="Application">
        <Name>RevitAddin</Name>
        <Assembly>RevitAddin\RevitAddin.dll</Assembly>
    </AddIn>
    <ManifestSettings>
        <UseRevitContext>False</UseRevitContext>
        <ContextName>RevitAddin</ContextName>
    </ManifestSettings>
</RevitAddIns>
```

> [!NOTE]  
> `ManifestSettings` in the manifest crashes Revit versions earlier than 2026.
> The Revit MSBuild SDK removes the node for these versions when it publishes the add-in.

### Dependency repacking

For Revit versions before 2026, use ILRepack to repack multiple DLLs into one.
ILRepack doesn't support C++ dependencies and can be unstable in complex scenarios.
Use it only for the versions where isolation isn't available.

To enable it, set the `IsRepackable` property to `true`.
Add C++ dependencies and dependencies that cause issues to the `RepackBinariesExcludes` property:

```xml
<PropertyGroup>
    <IsRepackable Condition="'$(RevitVersion)' &lt; '2026'">true</IsRepackable>
    <RepackBinariesExcludes>$(AssemblyName).UI.dll;System*.dll</RepackBinariesExcludes>
</PropertyGroup>
```

> [!NOTE]  
> For more information, see [Assembly repacking](MsBuild-Sdk#assembly-repacking) and the [ILRepack](https://www.nuget.org/packages/ILRepack) package.
