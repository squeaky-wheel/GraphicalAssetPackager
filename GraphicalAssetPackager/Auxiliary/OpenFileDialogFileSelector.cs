using static GraphicalAssetPackager.Resources.UserInterfaceElementText;
using static GraphicalAssetPackager.Constants.SupportedGLTFFileExtensionConstants;
using Microsoft.Win32;

namespace GraphicalAssetPackager.Auxiliary
{
    public class OpenFileDialogFileSelector : IFileSelector
    {
        private string dialogFilter =
            $"{GLTFFileSelectionDialogFilterDescriptionGLTFandBufferFiles}" +
            $"|*{GLTFFileExtension};*{GLTFExternalBufferFileExtension}" +
            $"|{GLTFFileSelectionDialogFilterDescriptionGLTFFiles}" +
            $"|*{GLTFFileExtension}" +
            $"|{GLTFFileSelectionDialogFilterDescriptionBufferFiles}" +
            $"|*{GLTFExternalBufferFileExtension}";

        /// <inheritdoc/>
        public string[] SelectGLTFFiles()
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = dialogFilter;
            dialog.Multiselect = true;
            dialog.CheckFileExists = true;
            dialog.CheckPathExists = true;
            dialog.Title = SelectGLTFFilesDialogTitle;

            var dialogResult = dialog.ShowDialog();

            if (dialogResult.HasValue && dialogResult.Value)
            {
                return dialog.FileNames;
            }

            return [];
        }
    }
}
