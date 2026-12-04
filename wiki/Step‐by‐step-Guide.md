Follow this guide through each step of working with the templates, from the installation to the deployment.

You create a project, debug the add-in, and build an installer.
The steps use the JetBrains Rider IDE.
In Visual Studio, the steps are nearly identical.

## Table of contents

<!-- TOC -->
  * [Installation](#installation)
  * [Create a new project](#create-a-new-project)
    * [Project wizard options](#project-wizard-options)
    * [Configuring the solution](#configuring-the-solution)
    * [Debugging](#debugging)
  * [Creating additional modules](#creating-additional-modules)
    * [Create a new project](#create-a-new-project-1)
    * [Adding a new module](#adding-a-new-module)
    * [Linking the module](#linking-the-module)
  * [Creating a solution](#creating-a-solution)
    * [Create a new solution](#create-a-new-solution)
    * [Solution setup](#solution-setup)
    * [Customizing the build system](#customizing-the-build-system)
    * [Running the build](#running-the-build)
    * [Building the installer](#building-the-installer)
  * [Publishing a release](#publishing-a-release)
<!-- TOC -->

## Installation

To install the templates, run the following command in your terminal:
`dotnet new install Nice3point.Revit.Templates`

![image](https://github.com/user-attachments/assets/a42cff3c-e8f0-4e27-9e96-23f35a751fa4)

After the command finishes, the templates are ready to use.

## Create a new project

To create a project, click **New Solution** in Rider or **Create a new project** in Visual Studio:

![image](https://github.com/user-attachments/assets/02c10b90-5819-4635-8a51-2c8f50a90340)

### Project wizard options

1. Select a [template](Templates), such as **Revit AddIn** for a single-project add-in.
2. Name your project and choose the directory.
3. Choose additional settings, such as whether to include WPF.
   If you're unsure, keep the default settings.

![image](https://github.com/user-attachments/assets/fea47af1-64e3-4ca4-93bc-81aa342553cd)

Your project is now ready to launch.

### Configuring the solution

1. Choose the solution configuration of the Revit version you compile for.
2. **Debug.R25** compiles the solution for Revit 2025.
   The last two digits indicate the Revit [version](Managing-API-compatibility).
3. **Run configurations** determine which application starts when debugging.
   Select your main application.
4. Click the debug button.
   Revit starts automatically.

![image](https://github.com/user-attachments/assets/9fe821f9-baf1-4bf0-ae13-27df1d812ba1)

### Debugging

Debugging requires no additional setup.
To debug the add-in:

1. Set a breakpoint where you need to inspect the code.
2. Click the add-in button in the Revit ribbon.
3. The add-in stops at the breakpoint.
   Inspect the local variables.

![image](https://github.com/user-attachments/assets/a6f3e0f4-61df-4abe-b1e9-9d8bcf9605ae)

## Creating additional modules

For larger projects, a single-project solution may not be enough.
If your add-in runs unrelated processes, split it into multiple modules.

To add projects to your solution, use the **Revit AddIn Module** and **Revit AddIn Application** [templates](Templates).

### Create a new project

1. Select the **Revit AddIn Application** [template](Templates).
   It has fewer settings and files than `Revit AddIn`.
2. Name the project and choose its directory.
3. Choose additional settings, such as dependency injection support.
   If you're unsure, use the defaults.

![image](https://github.com/user-attachments/assets/010fbbac-e45d-47c9-b08d-6e791b0ba989)

### Adding a new module

The created application has no modules.
To add one, right-click your solution and select **Add → New Project**:

![image](https://github.com/user-attachments/assets/c19045bc-4afa-43ef-aad5-beb27ab4d2cb)

Configure the new module:
1. Choose the **Revit AddIn Module** [template](Templates).
2. Name the module and select its directory.
3. Configure additional settings, such as whether to include WPF.

![image](https://github.com/user-attachments/assets/5a61d6bc-607e-404f-9ad6-4b206ae56ff4)

### Linking the module

Add a reference to this module in your main project:

![image](https://github.com/user-attachments/assets/6a610f5c-fc7f-4993-9953-c6613bd20e5b)

You can now add an **ExternalCommand** that runs code from this module.
A button on the Revit ribbon starts the command:

![image](https://github.com/user-attachments/assets/e9c97157-5773-4b22-ac43-953edeebd524)

## Creating a solution

For enterprise-level development, you might need a more structured solution, including a build system and an installer.

### Create a new solution
1. Select the **Revit AddIn Solution** [template](Templates).
2. Name the solution and choose the directory.
3. Configure additional settings, such as whether to include an installer.
   If you're unsure, keep the defaults.

![image](https://github.com/user-attachments/assets/5b044f6e-32b1-4164-8da7-84f48fb66ba7)

### Solution setup

The solution includes a pre-built folder structure, the **ModularPipelines** build system, and a **Readme** file with user instructions.

To add projects to this solution, follow the steps of the previous sections:

![image](https://github.com/user-attachments/assets/e1c4042d-b242-45f1-8bd0-f99bb71b7ca7)

### Customizing the build system

To customize the build system:
1. In the **build** project, open **appsettings.json**.
   The file contains the settings that you change most often.
2. Update the **Bundle** section if you plan to publish your application to the Autodesk Store.
3. If the solution includes the installer, set `UpgradeCode` in the **Installer** section to a new GUID.
   Keep the same GUID for every release.
4. If the name of your add-in differs from the solution name, replace the properties that point to the project.
   [Sourcy](https://github.com/thomhurst/Sourcy) generates these properties.

![image](https://github.com/user-attachments/assets/6be66845-3bae-4782-8d9b-805fc4ddd168)

### Running the build

Before you run the build system, initialize a Git repository and make the first commit.
**GitVersion.Tool** requires the commit to determine the version and search for files.

1. Open a terminal and navigate to the solution root.
2. Initialize Git and make the first commit:
   ```shell
   git init
   git add .
   git commit -m "Initial commit"
   ```
3. Open the **README.md** file in your solution.
   It contains the instructions to build the installer and publish it to GitHub.
4. Run the following command to compile the solution for every Revit version:
   ```shell
   cd build; dotnet run -- compile
   ```
   You can also start the build from the **Run configurations** in Rider.

### Building the installer

The build system is a console application.
It requires only the .NET SDK on your computer.

To build the installer, run the `pack` command:

```shell
cd build; dotnet run -- pack
```

![image](https://github.com/user-attachments/assets/77a3a965-68cf-437b-9cad-9e8e03a6b14c)

After a successful build, navigate to the solution folder:

![image](https://github.com/user-attachments/assets/244a9ee8-4e45-4d4f-8b9b-1835b1d089c6)

The `output` directory contains the installer:

![image](https://github.com/user-attachments/assets/4591d649-d3c2-4825-a460-249ede394837)

## Publishing a release

The easiest way to create a release is GitHub Actions:

1. Navigate to the **Actions** section on the repository page.
2. Select the **Publish Release** workflow.
3. Click the **Run workflow** button.
4. (Optional) Specify the release version and click **Run**.
   ![image](https://github.com/user-attachments/assets/088388c1-6055-4d21-8d22-70f047d8f104)

For more control over releases, go to the [publishing](Publishing-the-Release) page.
The build system determines the release version from Git tags.
If no tag is specified, GitVersion.Tool generates the version.

To write the release notes, update the changelog file.
Updating the changelog is optional.
If you provide a changelog, the build system uses it for the release notes.
Otherwise, GitHub generates them.

To update the changelog manually:

1. Navigate to the solution root.
2. Open the file **CHANGELOG.md**.
3. Add a section for your version.
   The version separator is the `#` symbol.
4. Specify the release number, for example, `# 1.0.0` or `# Release v1.0.0`.
   Any format works if the heading contains the version.
5. In the lines below the version, write the changes of this version in any style.

You can customize the build system to your project.
The templates are a starting point for your add-ins.
