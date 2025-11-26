using glTFLoader;
using glTFLoader.Schema;
using GraphicalAssetPackager.Models;

namespace GraphicalAssetPackager.Tests.Auxiliary
{
    /// <summary>
    /// Access to test data.
    /// </summary>
    public static class GetTestData
    {
        public static GLTFWithResolvedUriData ToGLTFWithResolvedUriData(this GLTFTestData testData)
        {
            var resolvedData = new Dictionary<string, byte[]>();

            foreach (var externalBufferInformation in testData.ExternalBufferInformationCollection)
            {
                resolvedData.Add(externalBufferInformation.Name, externalBufferInformation.Data);
            }

            return new GLTFWithResolvedUriData(testData.GlTF, resolvedData);
        }

        public static async Task<GLTFWithResolvedUriData> ToGLTFWithResolvedUriDataAsync(
            this Task<GLTFTestData> testDataTask
            )
        {
            return ToGLTFWithResolvedUriData(await testDataTask);
        }

        public static GLTFDataForPackaging ToGLTFDataForPackaging(this GLTFTestData testData)
        {
            var resolvedData = new Dictionary<string, byte[]>();

            foreach (var externalBufferInformation in testData.ExternalBufferInformationCollection)
            {
                resolvedData.Add(externalBufferInformation.Name, externalBufferInformation.Data);
            }

            var glTFWithResolvedUriData = new GLTFWithResolvedUriData(testData.GlTF, resolvedData);

            return new GLTFDataForPackaging(testData.GlTFFileName, glTFWithResolvedUriData);
        }

        private static async Task<string> AsStringAsync(params string[] pathElementsToFile)
        {
            var path = Path.Combine(pathElementsToFile);
            return await File.ReadAllTextAsync(path);
        }

        private static async Task<byte[]> AsBytesAsync(params string[] pathElementsToFile)
        {
            var path = Path.Combine(pathElementsToFile);
            return await File.ReadAllBytesAsync(path);
        }

        private static async Task<Gltf> AsGLTFAsync(params string[] pathElementsToFile)
        {
            var fileText = await AsStringAsync(pathElementsToFile);
            return Interface.DeserializeModel(fileText);
        }

        public static class GLTF
        {
            private static readonly string GLTFDirectory =
                Path.Combine("TestData", "glTF");


            public static class Cube
            {
                private static readonly string CubeDirectory =
                    Path.Combine(GLTFDirectory, "cube");

                public static async Task<string> AnyGLTFAsStringAsync()
                {
                    return await AsStringAsync(
                        Path.Combine(CubeDirectory, "001"),
                        "cube.gltf"
                        );
                }

                public static class With
                {
                    public static async Task<GLTFTestData> OneExternalBufferAsync()
                    {
                        string scenarioDirectory = Path.Combine(CubeDirectory, "001");

                        const string BufferFileName = "cube.bin";

                        var bufferFilePath = Path.Combine(scenarioDirectory, BufferFileName);
                        var bufferFileData = await AsBytesAsync(bufferFilePath);

                        const string GLTFFileName = "cube.gltf";

                        var glTF = await AsGLTFAsync(scenarioDirectory, GLTFFileName);

                        return
                            new GLTFTestData(
                                GLTFFileName,
                                glTF,
                                new GLTFExternalBufferInformation(
                                    BufferFileName,
                                    bufferFilePath,
                                    bufferFileData
                                    )
                                );
                    }

                    public static async Task<GLTFTestData> OneDataUriBufferAsync()
                    {
                        string scenarioDirectory = Path.Combine(CubeDirectory, "002");

                        const string GLTFFileName = "cube.gltf";

                        var glTF = await AsGLTFAsync(scenarioDirectory, GLTFFileName);

                        return
                            new GLTFTestData(
                                GLTFFileName,
                                glTF
                                );
                    }

                    public static async Task<GLTFTestData> OneExternalOneDataUriBuffersAsync()
                    {
                        string scenarioDirectory = Path.Combine(CubeDirectory, "003");

                        const string ExternalBufferFileName = "cube_000.bin";

                        var externalBufferFilePath = Path.Combine(scenarioDirectory, ExternalBufferFileName);
                        var externalBufferFileData = await AsBytesAsync(externalBufferFilePath);

                        const string GLTFFileName = "cube.gltf";

                        var glTF = await AsGLTFAsync(scenarioDirectory, GLTFFileName);

                        return
                            new GLTFTestData(
                                GLTFFileName,
                                glTF,
                                new GLTFExternalBufferInformation(
                                    ExternalBufferFileName,
                                    externalBufferFilePath,
                                    externalBufferFileData
                                    )
                                );
                    }

                    public static async Task<GLTFTestData> DuplicateExternalBufferAsync()
                    {
                        string scenarioDirectory = Path.Combine(CubeDirectory, "004");

                        const string BufferFileName000 = "cube_000.bin";

                        var bufferFilePath000 = Path.Combine(scenarioDirectory, BufferFileName000);
                        var bufferFileData000 = await AsBytesAsync(bufferFilePath000);

                        const string BufferFileName001 = "cube_001.bin";

                        var bufferFilePath001 = Path.Combine(scenarioDirectory, BufferFileName001);
                        var bufferFileData001 = await AsBytesAsync(bufferFilePath001);

                        const string GLTFFileName = "cube.gltf";

                        var glTF = await AsGLTFAsync(scenarioDirectory, GLTFFileName);

                        return
                            new GLTFTestData(
                                GLTFFileName,
                                glTF,
                                new GLTFExternalBufferInformation(
                                    BufferFileName000,
                                    bufferFilePath000,
                                    bufferFileData000
                                    ),
                                new GLTFExternalBufferInformation(
                                    BufferFileName001,
                                    bufferFilePath001,
                                    bufferFileData001
                                    )
                                );
                    }

                    public static async Task<GLTFTestData> OneExternalBufferExceedingDeclaredLengthAsync()
                    {
                        string scenarioDirectory = Path.Combine(CubeDirectory, "005");

                        const string BufferFileName = "cube.bin";

                        var bufferFilePath = Path.Combine(scenarioDirectory, BufferFileName);
                        var bufferFileData = await AsBytesAsync(bufferFilePath);

                        const string GLTFFileName = "cube.gltf";

                        var glTF = await AsGLTFAsync(scenarioDirectory, GLTFFileName);

                        return
                            new GLTFTestData(
                                GLTFFileName,
                                glTF,
                                new GLTFExternalBufferInformation(
                                    BufferFileName,
                                    bufferFilePath,
                                    bufferFileData
                                    )
                                );
                    }

                    public static async Task<GLTFTestData> OneExternalBufferSubceedingDeclaredLengthAsync()
                    {
                        string scenarioDirectory = Path.Combine(CubeDirectory, "006");

                        const string BufferFileName = "cube.bin";

                        var bufferFilePath = Path.Combine(scenarioDirectory, BufferFileName);
                        var bufferFileData = await AsBytesAsync(bufferFilePath);

                        const string GLTFFileName = "cube.gltf";

                        var glTF = await AsGLTFAsync(scenarioDirectory, GLTFFileName);

                        return
                            new GLTFTestData(
                                GLTFFileName,
                                glTF,
                                new GLTFExternalBufferInformation(
                                    BufferFileName,
                                    bufferFilePath,
                                    bufferFileData
                                    )
                                );
                    }
                }
            }

            public static class Triangle
            {
                private static readonly string CubeDirectory =
                    Path.Combine(GLTFDirectory, "triangle");

                public static class With
                {
                    public static async Task<GLTFTestData> OneExternalBufferAsync()
                    {
                        string scenarioDirectory = Path.Combine(CubeDirectory, "001");

                        const string BufferFileName = "triangle.bin";

                        var bufferFilePath = Path.Combine(scenarioDirectory, BufferFileName);
                        var bufferFileData = await AsBytesAsync(bufferFilePath);

                        const string GLTFFileName = "triangle.gltf";

                        var glTF = await AsGLTFAsync(scenarioDirectory, GLTFFileName);

                        return
                            new GLTFTestData(
                                GLTFFileName,
                                glTF,
                                new GLTFExternalBufferInformation(
                                    BufferFileName,
                                    bufferFilePath,
                                    bufferFileData
                                    )
                                );
                    }
                }
            }

        }
    }
}
