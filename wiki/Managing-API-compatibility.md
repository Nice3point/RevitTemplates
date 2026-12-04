## Table of contents

<!-- TOC -->
* [Conditional compilation for a specific Revit version](#conditional-compilation-for-a-specific-revit-version)
  * [Examples](#examples)
* [Managing supported Revit versions](#managing-supported-revit-versions)
  * [Solution configurations](#solution-configurations)
  * [Project configurations](#project-configurations)
* [API references](#api-references)
<!-- TOC -->

## Conditional compilation for a specific Revit version

To write code compatible with different Revit versions, use the **#if**, **#elif**, **#else**, and **#endif** directives.

```c#
#if REVIT2027
    //Your code here
#endif
```

To target a specific Revit version, select the solution configuration of that version in your IDE.
For example, select the `Debug.R27` configuration for the Revit 2027 API.

The project defines constants such as `REVIT2027` and `REVIT2027_OR_GREATER`.
Combine them in conditions to get the result you need.

> [!NOTE]
> The [Revit MSBuild SDK](MsBuild-Sdk#preprocessor-symbols) generates these constants.

### Examples

To support the latest APIs in legacy Revit versions:

```c#
#if REVIT2021_OR_GREATER
    UnitUtils.ConvertFromInternalUnits(69, UnitTypeId.Millimeters);
#else
    UnitUtils.ConvertFromInternalUnits(69, DisplayUnitType.DUT_MILLIMETERS);
#endif
```

`#if REVIT2021_OR_GREATER` compiles a block of code for Revit versions 21, 22, 23, and greater.

To support removed APIs in newer versions of Revit, you can invert the constant:

```c#
#if !REVIT2023_OR_GREATER
    var builtinCategory = (BuiltInCategory) category.Id.IntegerValue;
#endif
```

`#if !REVIT2023_OR_GREATER` compiles a block of code for Revit versions 22, 21, 20, and lower.

## Managing supported Revit versions

To add or remove supported Revit API versions, update the solution and project configurations.

### Solution configurations

Solution configurations determine which projects are built and how they are configured.

To support multiple Revit versions:
- Open the `.sln` file.
- Add or remove configurations for each Revit version.

For example, a solution for Revit 2025-2027 has six configurations:

```text
GlobalSection(SolutionConfigurationPlatforms) = preSolution
    Debug.R25|Any CPU = Debug.R25|Any CPU
    Debug.R26|Any CPU = Debug.R26|Any CPU
    Debug.R27|Any CPU = Debug.R27|Any CPU
    Release.R25|Any CPU = Release.R25|Any CPU
    Release.R26|Any CPU = Release.R26|Any CPU
    Release.R27|Any CPU = Release.R27|Any CPU
EndGlobalSection
```

Each name combines the build type and the Revit version: `Debug.R27` is the Debug configuration for Revit 2027.

> [!TIP]  
> To end the maintenance of a version, remove its solution configurations.
> The project configurations can stay unchanged.

### Project configurations

Project configurations define build conditions for specific versions.

To add or remove support:
- Open the `.csproj` file.
- Add or remove configurations for Debug and Release builds.

The project lists the same configurations:

```xml
<PropertyGroup>
    <Configurations>Debug.R25;Debug.R26;Debug.R27</Configurations>
    <Configurations>$(Configurations);Release.R25;Release.R26;Release.R27</Configurations>
</PropertyGroup>
```

> [!IMPORTANT]  
> Edit the configurations in the `.csproj` file only by hand.
> IDEs often break them.

The Revit [MSBuild SDK](https://www.nuget.org/packages/Nice3point.Revit.Sdk) sets the `TargetFramework` from the `RevitVersion`.
The SDK takes the `RevitVersion` from the name of the solution configuration.

To support a Revit version that the SDK doesn't know yet, such as an unreleased version, set the `TargetFramework` in a conditional block:

```xml
<PropertyGroup>
    <TargetFramework Condition="$(RevitVersion) == '2027'">net10.0-windows7.0</TargetFramework>
</PropertyGroup>
```

## API references

To build the project for Revit versions that aren't installed on your computer, such as in a CI/CD pipeline, use NuGet packages.

> [!NOTE]   
> The [Revit.API](https://github.com/Nice3point/RevitApi) repository publishes the Revit API packages.

The package version must contain the `Version="$(RevitVersion).*"` wildcard.
The wildcard selects the package version of the Revit version that the solution configuration targets.

```xml
<ItemGroup>
    <PackageReference Include="Nice3point.Revit.Api.RevitAPI" Version="$(RevitVersion).*"/>
    <PackageReference Include="Nice3point.Revit.Api.RevitAPIUI" Version="$(RevitVersion).*"/>
</ItemGroup>
```
