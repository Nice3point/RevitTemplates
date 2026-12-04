By default, publishing copies the `.dll` and `.addin` files.
To publish other files, such as configuration or family files, add them to the `Content` item.

## Tagging third-party files

Tag every extra file that the Revit Add-ins folder and the installer must contain.
To tag a file, change its `build action` from `None` to `Content` and set `CopyToPublishDirectory` to `PreserveNewest` or `Always`:

```xml
<ItemGroup>
    <Content Include="Resources\Families\Window.rfa" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="Resources\Music\Click.wav" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="Resources\Images\Image.png" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="README.md" CopyToPublishDirectory="PreserveNewest"/>
</ItemGroup>
```

Publishing skips a `Content` file without `CopyToPublishDirectory`.

The `PublishDirectory` metadata specifies the subfolder of the add-in that receives the file.
Without `PublishDirectory`, publishing copies the file to the root add-in folder:

```xml
<ItemGroup>
    <Content Include="Resources\Families\Window.rfa" PublishDirectory="Families" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="Resources\Music\Click.wav" PublishDirectory="Music\Effects" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="Resources\Images\Image.png" PublishDirectory="Images" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="README.md" CopyToPublishDirectory="PreserveNewest"/>
</ItemGroup>
```

To add files with similar names, use [wildcards](https://docs.microsoft.com/en-us/visualstudio/msbuild/how-to-select-the-files-to-build):

```xml
<ItemGroup>
    <Content Include="Resources\Families\*" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="Resources\Music\*.wav" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="Resources\**\*" CopyToPublishDirectory="PreserveNewest"/>
    <Content Include="Resources\**\*.png" CopyToPublishDirectory="PreserveNewest"/>
</ItemGroup>
```

- `Resources\Families\*` - all files in the `Families` folder inside the `Resources` folder.
- `Resources\Music\*.wav` - all files with the `.wav` extension in the `Music` folder inside the `Resources` folder.
- `Resources\**\*` - all files in the `Resources` folder and all its subfolders.
- `Resources\**\*.png` - all files with the `.png` extension in the `Resources` folder and all its subfolders.

## Publishing files

Publishing collects the files that the installers pack.
Local debugging uses the same files.

> [!NOTE]  
> For more information, see [Publishing](MsBuild-Sdk#publishing) in the Revit MSBuild SDK.

By default, publishing is disabled.
To enable it, set `<PublishAddin>true</PublishAddin>` or `<DeployAddin>true</DeployAddin>`.

> [!IMPORTANT]  
> Enable publishing only in the main project that contains the `.addin` file.

## Result

With the files above, the Revit add-ins folder looks like this:

```text
📂%AppData%\Autodesk\Revit\Addins\2025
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
