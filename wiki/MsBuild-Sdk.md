# Revit MSBuild SDK

The Revit MSBuild SDK is an MSBuild SDK for developing and publishing add-ins for multiple Revit versions.

## Table of contents

<!-- TOC -->
* [Features](#features)
* [Installation](#installation)
* [Preprocessor symbols](#preprocessor-symbols)
* [Publishing](#publishing)
  * [Local deployment](#local-deployment)
  * [Publishing for distribution](#publishing-for-distribution)
  * [Publish extra content](#publish-extra-content)
* [Assembly repacking](#assembly-repacking)
* [Manifest patching](#manifest-patching)
* [Implicit global usings](#implicit-global-usings)
* [Launch configuration](#launch-configuration)
* [Configuration](#configuration)
<!-- TOC -->

## Features

- Add-in development for multiple Revit API versions from a single codebase.
- Automatic framework configuration: the SDK sets the .NET version for each Revit API version.
- Local deployment copies your add-in to the Revit folders for quick testing.
- Manifest patching adapts `.addin` files to breaking changes between Revit versions.
- Clean project files: the `.csproj` file contains no boilerplate.
- Cross-platform builds compile, publish, and repack the add-in on Windows, Linux, and macOS.

## Installation

To use the SDK, specify it in the `Sdk` attribute of the `<Project>` element in your `.csproj` file:

```xml
<Project Sdk="Nice3point.Revit.Sdk/<version>">
    <!-- Project content -->
</Project>
```

## Preprocessor symbols

Conditional compilation uses preprocessor symbols (`#define` constants) to include or exclude code for the target Revit version.

The `OR_GREATER` symbols are cumulative.
Each symbol indicates compatibility with the specified version and all newer versions.

The generated constants depend on the current configuration and on the other configurations of the project:

| Current configuration | Project configurations                 | Generated define constants                                                  |
|-----------------------|:---------------------------------------|-----------------------------------------------------------------------------|
| Debug.R20             | Debug.R20, Debug.R21, Debug.R22        | REVIT2020, REVIT2020_OR_GREATER                                             |
| Release.R21           | Release.R20, Release.R21, Release.R22  | REVIT2021, REVIT2020_OR_GREATER, REVIT2021_OR_GREATER                       |
| Release.2022          | Debug.2020, Release.2021, Release.2022 | REVIT2022, REVIT2020_OR_GREATER, REVIT2021_OR_GREATER, REVIT2022_OR_GREATER |

For example, Revit 2021 changed the API for unit conversion:

```C#
#if REVIT2021_OR_GREATER
    UnitUtils.ConvertFromInternalUnits(69, UnitTypeId.Millimeters);
#else
    UnitUtils.ConvertFromInternalUnits(69, DisplayUnitType.DUT_MILLIMETERS);
#endif
```

To support removed APIs in newer versions of Revit, you can invert the constant:

```C#
#if !REVIT2023_OR_GREATER
    var builtinCategory = (BuiltInCategory) category.Id.IntegerValue;
#endif
```

The SDK reads the Revit version from the configuration name.
`Release.R25`, `Release.2025`, and `2025 Release` all target Revit 2025.
If your project configurations don't contain the version, specify it explicitly:

```xml
<PropertyGroup>
    <RevitVersion>2025</RevitVersion>
</PropertyGroup>
```

By default, the SDK generates the preprocessor symbols.
To disable the implicit defines, set the `DisableImplicitRevitDefines` property:

```xml
<PropertyGroup>
    <DisableImplicitRevitDefines>true</DisableImplicitRevitDefines>
</PropertyGroup>
```

## Publishing

Depending on your workflow, you can either deploy the files locally for immediate testing and debugging or publish them into a folder for further distribution.

### Local deployment

To copy the add-in files to the `%AppData%\Autodesk\Revit\Addins` folder after the build, enable the `DeployAddin` property.

Revit loads the copied add-in at startup.
You can attach the debugger to it and test the add-in locally.

```xml
<PropertyGroup>
    <DeployAddin>true</DeployAddin>
</PropertyGroup>
```

`DeployAddin` enables `PublishAddin` implicitly.

To change the target folders, set `AddinPublishDir` and `AddinDeployDir`:

```xml
<PropertyGroup>
    <!-- Default: $(PublishDir) -->
    <AddinPublishDir>$(OutputPath)\publish</AddinPublishDir>

    <!-- Default: %AppData%\Autodesk\Revit\Addins\$(RevitVersion) -->
    <AddinDeployDir>$(ProgramData)\Autodesk\Revit\Addins\$(RevitVersion)</AddinDeployDir>
</PropertyGroup>
```

_Default: Disabled_

Enable `DeployAddin` only in the project that contains the Revit manifest file (`.addin`).

The `Clean solution` and `Clean project` commands delete the deployed files.

### Publishing for distribution

To create an installer or a bundle, enable the `PublishAddin` property.
The SDK then publishes the compiled files to the `bin\publish` folder.

```xml
<PropertyGroup>
    <PublishAddin>true</PublishAddin>
</PropertyGroup>
```

_Default: Disabled_

### Publish extra content

By default, publishing copies every project file and dependency that the add-in needs to run, including the `.addin` manifest.
To publish other files, such as configuration or family files, add them to the `Content` item:

```xml
<ItemGroup>
    <Content Include="Resources\Families\Window.rfa" CopyToPublishDirectory="Always"/>
    <Content Include="Resources\Music\Click.wav" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="Resources\Images\**" CopyToPublishDirectory="PreserveNewest"/>
</ItemGroup>
```

To copy a `Content` file, set `CopyToPublishDirectory="Always"` or `CopyToPublishDirectory="PreserveNewest"`.

The `PublishDirectory` metadata specifies the subfolder of the add-in that receives the file.
Without `PublishDirectory`, publishing copies the file to the root folder:

```xml
<ItemGroup>
    <Content Include="Resources\Families\Window.rfa" PublishDirectory="Families" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="Resources\Music\Click.wav" PublishDirectory="Music\Effects" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="Resources\Images\**" PublishDirectory="Images" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="README.md" CopyToPublishDirectory="PreserveNewest"/>
</ItemGroup>
```

After the build, the publish folder and the Revit add-ins folder contain the same files:

```text
📂bin\publish; %AppData%\Autodesk\Revit\Addins\2025
 ┣📜RevitAddIn.addin
 ┗📂RevitAddIn
   ┣📂Families
   ┃ ┗📜Family.rfa
   ┣📂Images
   ┃ ┣📜Image.png
   ┃ ┣📜Image2.png
   ┃ ┗📜Image3.jpg
   ┣📂Music
   ┃ ┗📂Effects
   ┃   ┗📜Click.wav
   ┣📜CommunityToolkit.Mvvm.dll
   ┣📜RevitAddIn.dll
   ┗📜README.md
```

## Assembly repacking

Assembly repacking merges multiple assemblies into a single DLL.
Its main purpose is to avoid dependency conflicts between add-ins.

To repack the assemblies into a single DLL, enable the `IsRepackable` property.
Your project must reference the [ILRepack](https://www.nuget.org/packages/ILRepack/) package 2.0.24 or later.

```xml
<PropertyGroup>
    <IsRepackable>true</IsRepackable>
</PropertyGroup>
```

_Default: false_

If an assembly causes unexpected behavior after repacking, exclude it with the `RepackBinariesExcludes` property:

```xml
<PropertyGroup>
    <RepackBinariesExcludes>$(AssemblyName).UI.dll;System*.dll</RepackBinariesExcludes>
</PropertyGroup>
```

`RepackBinariesExcludes` accepts wildcards.

Repacking applies to the **publish** directory and requires `PublishAddin` or `DeployAddin`.
Projects that reference the add-in, such as tests, use the original assemblies from the **bin** directory.

For .NET Core applications, disable repacking and use **dependency isolation**.
Revit supports dependency isolation starting with version 2026.

## Manifest patching

By default, the SDK patches the Revit `.addin` manifest for backward compatibility between Revit versions.

If the manifest contains a node or property that only the newest Revit versions support, the SDK removes it for older versions.
The SDK removes the `ManifestSettings` node for Revit versions older than 2026.

**Original `.addin` manifest:**

```xml
<RevitAddIns>
    <AddIn Type="Application">
        <Name>RevitAddin</Name>
        <Assembly>RevitAddin\RevitAddin.dll</Assembly>
    </AddIn>
    <ManifestSettings>
        <UseRevitContext>False</UseRevitContext>
    </ManifestSettings>
</RevitAddIns>
```

**Patched `.addin` manifest for Revit 2025 and older:**

```xml
<RevitAddIns>
    <AddIn Type="Application">
        <Name>RevitAddin</Name>
        <Assembly>RevitAddin\RevitAddin.dll</Assembly>
    </AddIn>
</RevitAddIns>
```

The SDK patches the manifest when the `PublishAddin` target runs.

## Implicit global usings

By default, the SDK generates implicit global usings from the project references.
The global usings reduce the number of `using` directives in a project.

Each global using appears only when the project references its library:

| Global using                                | Enabled by reference            |
|---------------------------------------------|---------------------------------|
| using Autodesk.Revit.DB;                    | RevitAPI.dll                    |
| using JetBrains.Annotations;                | JetBrains.Annotations.dll       |
| using Nice3point.Revit.Extensions;          | Nice3point.Revit.Extensions.dll |
| using Nice3point.Revit.Toolkit;             | Nice3point.Revit.Toolkit.dll    |
| using CommunityToolkit.Mvvm.Input;          | CommunityToolkit.Mvvm.dll       |
| using CommunityToolkit.Mvvm.ComponentModel; | CommunityToolkit.Mvvm.dll       |

To disable implicit usings, set the `ImplicitRevitUsings` property:

```xml
<PropertyGroup>
    <ImplicitRevitUsings>false</ImplicitRevitUsings>
    <!--OR-->
    <ImplicitUsings>false</ImplicitUsings>
</PropertyGroup>
```

Alternatively, you can disable individual usings:

```xml
<ItemGroup>
    <Using Remove="Autodesk.Revit.DB"/>
</ItemGroup>
```

## Launch configuration

To configure a default debug profile that launches the target Revit version, enable the `LaunchRevit` property:

```xml
<PropertyGroup>
    <LaunchRevit>true</LaunchRevit>
</PropertyGroup>
```

To run Revit in a different language or from a different installation directory, also set `StartProgram` and `StartArguments`:

```xml
<PropertyGroup>
    <StartProgram>C:\Program Files\Autodesk\Revit $(RevitVersion)\Revit.exe</StartProgram>
    <StartArguments>/language ENG</StartArguments>
</PropertyGroup>
```

## Configuration

The SDK overrides the following properties of the Microsoft SDK:

| Property                          | Default value | Description                                                                              |
|-----------------------------------|---------------|------------------------------------------------------------------------------------------|
| TargetFramework                   | _dynamic_     | Automatically sets the TargetFramework based on the `RevitVersion` property.             |
| LangVersion                       | latest        | Sets the C# language version to the latest installed version.                            |
| Nullable                          | enable        | Enables C# nullable reference types.                                                     |
| ImplicitUsings                    | true          | Enables implicit usings for the project.                                                 |
| ImplicitRevitUsings               | true          | Enables generation of Revit-related implicit global usings (see section above).          |
| AppendTargetFrameworkToOutputPath | false**       | Prevents the TFM from being appended to the output path. Required for add-in publishing. |
| Optimize                          | _dynamic_     | Enabled for Release configurations.                                                      |
| DebugSymbols                      | _dynamic_     | Enabled for Debug configurations.                                                        |
| DebugType                         | _dynamic_     | `portable` for Debug, `none` for Release configurations.                                 |

To override a property, set it in the `.csproj` file:

```xml
<PropertyGroup>
    <StartArguments>/language CHS</StartArguments>
    <TargetFramework Condition="$(RevitVersion) == '2027'">net10.0-windows7.0</TargetFramework>
</PropertyGroup>
```

\** If the project specifies `PackageType` or `PackageId` to pack or publish a NuGet package, the SDK sets `AppendTargetFrameworkToOutputPath=true`.
Each TFM then gets a separate output folder.

The default `TargetFramework` follows the Revit version:

| RevitVersion | TargetFramework    |
|--------------|--------------------|
| 2014         | net40              |
| 2015         | net45              |
| 2016-2017    | net452             |
| 2018         | net46              |
| 2019-2020    | net47              |
| 2021-2024    | net48              |
| 2025-2026    | net8.0-windows7.0  |
| 2027+        | net10.0-windows7.0 |
