To publish your application to the Autodesk Store, you need a [bundle](https://www.autodesk.com/autodesk-university/class/AppBundle-Cross-Distribution-Autodesk-Products-App-Store-and-Forge-2020) in the format that the Store defines.
The build creates the bundle and packs it into a ZIP archive.
Upload the archive to the Store.

## Build system setup

- Select the **Bundle support** option when you create the solution.
- Open the **build/appsettings.json** file.
- In the **Bundle** section, set **VendorName**, **VendorEmail**, and **VendorUrl**.

    ![image](https://github.com/user-attachments/assets/b04df3a4-6fbd-4db9-85ea-1b494b7ea327)

> [!NOTE]
> The build creates the bundle with the third-party [Autodesk.PackageBuilder](https://www.nuget.org/packages/Autodesk.PackageBuilder#readme-body-tab) package.
> The readme of the package contains its detailed documentation.

## Output files

The build writes the following archive:

```text
📂output
 ┗📜RevitAddIn.zip
   ┗📂RevitAddIn.bundle
     ┣📜PackageContents.xml
     ┗📂Contents
       ┣📂2020
       ┃ ┣📜RevitAddIn.addin
       ┃ ┗📂RevitAddIn
       ┃   ┗📜RevitAddIn.dll    
       ┗📂2021
         ┣📜RevitAddIn.addin
         ┗📂RevitAddIn
           ┗📜RevitAddIn.dll
```
