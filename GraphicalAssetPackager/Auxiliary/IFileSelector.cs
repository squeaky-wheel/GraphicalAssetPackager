namespace GraphicalAssetPackager.Auxiliary
{
    public interface IFileSelector
    {
        /// <summary>
        /// Selects glTF files.
        /// </summary>
        /// <returns>Paths of the selected files if at least one file got selected.
        /// Otherwise - an empty array.</returns>
        string[] SelectGLTFFiles();
    }
}