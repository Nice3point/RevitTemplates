The templates are standard .NET templates.
You can use them in any IDE, such as **Visual Studio** or **JetBrains Rider**, or from the command line.

By default, the templates support Revit 2023-2027.
You can extend them without limitations.

The [.NET templating wiki](https://github.com/dotnet/templating/wiki) describes the template engine.

<!-- TOC -->
# Templates

* [Revit AddIn](#revit-addin) - template for creating a single-project add-in.
* [Revit AddIn Application](#revit-addin-application) - template for creating an empty application for a multi-project add-in.
* [Revit AddIn Module](#revit-addin-module) - template for creating an empty module for a multi-project add-in.
* [Revit Service Defaults](#revit-service-defaults) - template for creating a common configuration project for a multi-project add-in.
* [Revit AddIn Solution](#revit-addin-solution) - template for creating a solution structure for Revit add-ins.
* [Revit Benchmark](#revit-benchmark) - template for creating performance benchmarks for Revit API.
* [Revit Test](#revit-test) - template for creating unit tests for Revit API.
<!-- TOC -->

If you aren't sure which options to choose, keep the defaults.
The defaults are the settings used most often.
You can also explore the [samples](https://github.com/Nice3point/RevitTemplates/tree/develop/samples) before you start.

# Revit AddIn

Use this template for a small add-in that fits in a single project.

The created project is ready to run in Revit.

- The template contains startup configurations for debugging the add-in in any Revit version without setup.
- By default, the project supports multiple Revit versions and their .NET versions.
- You can create the add-in with or without a user interface and enable dependency injection and logging.
- Every feature is optional.

![image](https://github.com/user-attachments/assets/7d2ea9c6-33e0-4b3f-b4eb-a195bb79ae21)

# Revit AddIn Application

Use this template to build a modular add-in as a distributed, scalable application.

The template creates an empty main application that contains only the entry point file and the `.addin` manifest.

If you enable dependency injection, the application becomes the dependency provider of the other modules.
To add logging, diagnostics, and the rest of the shared configuration, add a [Revit Service Defaults](#revit-service-defaults) project.

> [!NOTE]
> In a modular application, the project of this template combines the modules and connects them to the Revit ribbon.
> Put the business logic in the modules, not in this project.

![image](https://github.com/user-attachments/assets/8780b0e0-22ce-40b7-b970-fa3acd3f723e)

# Revit AddIn Module

Use this template for a module of a modular add-in.

The template creates an empty module with or without a user interface.
The module contains the files and dependencies that the business logic requires.

After you create the module, add a `reference` to it from the [Revit AddIn Application](#revit-addin-application) project.

> [!TIP]
> Without a user interface, the template creates an empty project.
> Use it for a utility library of your add-in.

![image](https://github.com/user-attachments/assets/abedaa19-5e66-41f2-bedb-f43c5dac1d06)

# Revit Service Defaults

Use this template for a modular add-in that shares one service configuration between the application and all its modules.

The template follows the idea of the [.NET Aspire service defaults](https://learn.microsoft.com/dotnet/aspire/fundamentals/service-defaults): one project registers every service that the application and its modules share.
Out of the box, it registers logging and diagnostics.
Add serialization, HTTP clients, options, and any other shared registration next to them.

After you create the project, add a `reference` to it from the [Revit AddIn Application](#revit-addin-application) project and call `AddServiceDefaults` in the host:

```c#
builder.AddServiceDefaults();
```

The method needs no extra `using` directive: it's declared in the namespace of the host builder.
If a module uses a shared type, such as a serializer context, reference the project from the module too.

> [!IMPORTANT]
> Choose the same `Dependency Injection` option that the application uses.
> The option selects the implementation that the defaults extend.

# Revit AddIn Solution

Use this solution template for enterprise development, when you need a ready-made project structure with the core files, a build system, and an installer.

The template contains:

- `ModularPipelines` build system
- An installer project that generates an **.msi** package
- Auxiliary files that most solutions contain, such as `.gitignore` and `CHANGELOG.md`
- `README.md` with the documentation and the instructions to build the project
- Code style in `.editorconfig` and the LF line-ending policy in `.gitattributes`
- CI/CD setup
- JetBrains Rider `Run configurations`

> [!IMPORTANT]
> When you create the solution, select the **Put solution and project in the same directory** check box.

> [!TIP]
> If you need the solution template, create the solution before the projects.
> Create every add-in in the `source` folder of that solution.

### ModularPipelines

The build project uses ModularPipelines to build the add-in for every configured Revit version.
The build also automates other tasks, such as creating the installer and generating the changelog.

The [ModularPipelines repository](https://github.com/thomhurst/ModularPipelines) contains the documentation of the library.

> [!NOTE]
> The add-ins build without the build system.
> You need it only to publish a release.

The build project requires the .NET 11 SDK.

The build project is split into two folders:

| Folder     | Contents                                                                                                |
|------------|---------------------------------------------------------------------------------------------------------|
| `Pipeline` | The pipeline steps, grouped into `Versioning`, `Compilation`, `Testing`, `Packaging`, and `Publishing`. |
| `Wix`      | The commands of the WiX Toolset. The folder exists in a solution with the installer.                    |

`build/appsettings.json` contains the settings of the build.
The build checks the required settings before the first step runs.
If a value is missing, the build stops with an error that names the setting:

```text
OptionsValidationException: UpgradeCode: The UpgradeCode field is required.
```

To change what an argument of the build runs, edit the list of its steps in `build/Program.cs`.
For example, `dotnet run -- pack` creates the bundle and the installer:

```c#
if (args.Contains("pack"))
{
    builder.AddModule<CleanProjectModule>();
    builder.AddModule<CreateBundleModule>();
    builder.AddModule<CreateInstallerModule>();
}
```

Remove a line to skip its step, or add a line to run your own step.

### Installer

The installer project is a WixSharp console application.
The build runs it to create the installer.

The build writes a manifest that lists the published add-in for every Revit version.
The `installer` project builds a per-user and a per-machine **.msi** package from the manifest.

The installer project consists of three folders:

| Folder      | Contents                                                                                      |
|-------------|-----------------------------------------------------------------------------------------------|
| `Manifest`  | The manifest classes and their JSON metadata. The build project compiles the same files.      |
| `Layouts`   | The package of an installation scope, its features for every Revit version, and its cabinets. |
| `Resources` | The icon and the images of the installer.                                                     |

To add a value to the installer, such as a publisher name, add a property to `InstallerManifest`, set it in the installer step of the build, and read it in `PackageLayout`.

Set the upgrade code of the product in the `Installer` section of `build/appsettings.json`.
Keep the same code for every release.
A release with the same code upgrades the installed product.
Windows installs a release with a new code side by side with the installed product.

The [WixSharp repository](https://github.com/oleg-shilo/wixsharp) contains the documentation of the library.

![image](https://github.com/user-attachments/assets/10835ebb-a08d-434a-ba9e-a7abbd3b61f8)

# Revit Benchmark

Use this template to test the performance and measure the execution time of your code inside Revit.

The template uses the [BenchmarkDotNet](https://github.com/dotnet/BenchmarkDotNet) library and runs the benchmarks on the Revit thread, the same way an add-in calls the API.
Because the project supports multiple Revit versions, one benchmark can compare the performance of the Revit API across versions.

The project starts the benchmarks through `BenchmarkSwitcher`: the standard BenchmarkDotNet arguments select what to run.
To run every benchmark against Revit 2027:

```shell
dotnet run -c Release.R27 -- --filter '*'
```

# Revit Test

Use this template to write unit tests and other automated tests for your Revit add-ins.

The template uses the [TUnit](https://github.com/thomhurst/TUnit) testing framework.

The tests run inside the Revit process and have full access to the Revit API.
By default, the template supports multiple Revit and .NET versions.
It starts with a minimal TUnit configuration: add your own tests and settings to it.
