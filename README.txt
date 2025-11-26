The tool used to package .glTF files with external buffers into custom binary format my game engine was designed to operate on.
I have included the description of the package format in the file 'PackageStructure.txt' located in the directory of 'GraphicalAssetPackager' project.

The instructions on how to use the tool are provided within the 'Notifications' section of the UI.
You can find .glTF files to operate the tool within the following directory 'GraphicalAssetPackager.Tests\TestData\glTF'. Please note that those are files used by the automated tests and consist not only of the 'Happy Path' but also various boundary conditions.

The Visual Studio solution contains a fair amount of automated tests covering all but the validation of the structure of the packaged output.
The validation of the packaged output is part of the automated test suite of the game engine itself. Extraction of the said code, to make it conveniently sharable, would require a few hours as it is written in C and relies on the custom test-driving framework. Please do let me know if this is of interest.

Please also note that tool is programmed against NET 8.
As the result - it requires the framework, of the appropriate version, to compile, and the runtime to execute.