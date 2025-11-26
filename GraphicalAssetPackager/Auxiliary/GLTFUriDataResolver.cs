using glTFLoader.Schema;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Constants;
using GraphicalAssetPackager.Models;
using GraphicalAssetPackager.Resources;
using System.IO;
using System.IO.Abstractions;

namespace GraphicalAssetPackager.Auxiliary
{
    public class GLTFUriDataResolver : IGLTFUriDataResolver
    {
        private readonly IUserNotifier userNotifier;
        private readonly IFileSystem fileSystem;

        public GLTFUriDataResolver(
            IUserNotifier userNotifier,
            IFileSystem fileSystem
            )
        {
            this.userNotifier = userNotifier ?? throw new ArgumentNullException(nameof(userNotifier));
            this.fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
        }

        public async Task<GLTFWithResolvedUriData> ResolveAsync(
            Gltf glTF,
            IReadOnlyList<string> glTFRelatedFilePaths,
            CancellationToken cancellationToken = default
            )
        {
            if (glTF == null)
            {
                throw new ArgumentNullException(nameof(glTF));
            }

            if (glTFRelatedFilePaths == null)
            {
                throw new ArgumentNullException(nameof(glTFRelatedFilePaths));
            }

            Dictionary<string, byte[]> resolvedBufferData = new();

            foreach (var buffer in glTF.Buffers)
            {
                // This URI may either point to an external file,
                // or be a data URL that encodes the binary data 
                if (buffer.Uri.StartsWith(GLTFUriConstants.DataUrlPrefix))
                {
                    // Data URLs are composed of four parts: a prefix (data:),
                    // a MIME type indicating the type of data,
                    // an optional base64 token if non-textual,
                    // and the data itself:

                    // data:[<mediatype>][;base64],<data>

                    // The mediatype is a MIME type string,
                    // such as 'image/jpeg' for a JPEG image file.
                    // If omitted, defaults to text/plain;charset=US-ASCII

                    // If the data contains characters defined in RFC 3986 as reserved characters,
                    // or contains space characters, newline characters,
                    // or other non-printing characters,
                    // those characters must be percent-encoded.

                    this.userNotifier.NotifyError(
                        UserVisibleMessages.DataUrlUnsupportedMessage
                        );

                    throw new NotImplementedException(
                        "Encountered a glTF buffer with a Data URL." +
                        " Buffers with Data URLs are not yet supported."
                        );
                }
                else
                {
                    var bufferDataFilePath =
                        glTFRelatedFilePaths
                        .FirstOrDefault(
                            filePath => Path.GetFileName(filePath) == buffer.Uri
                            );

                    if (bufferDataFilePath == null)
                    {
                        this.userNotifier.NotifyError(
                            UserVisibleMessages.BufferDataFilePathNotFoundMessage +
                            $" ({buffer.Uri})"
                            );

                        throw new ArgumentException(
                            $"Unable to find the path to the file ({buffer.Uri}) containing buffer data.",
                            nameof(glTFRelatedFilePaths)
                            );
                    }

                    if (!this.fileSystem.File.Exists(bufferDataFilePath))
                    {
                        this.userNotifier.NotifyError(
                            UserVisibleMessages.BufferDataFileDoesNotExist +
                            $" ({bufferDataFilePath})"
                            );

                        throw new ArgumentException(
                            $"The file ({bufferDataFilePath}), containing buffer data, does not exist.",
                            nameof(glTFRelatedFilePaths)
                            );
                    }

                    var readBufferData =
                        await this.fileSystem.File.ReadAllBytesAsync(bufferDataFilePath, cancellationToken);

                    if (readBufferData.Length != buffer.ByteLength)
                    {
                        this.userNotifier.NotifyError(
                            UserVisibleMessages.DeclaredAndReadBufferDataLengthMismatch +
                            $" ({readBufferData.Length}/{buffer.ByteLength}) ({bufferDataFilePath})"
                            );

                        throw new ArgumentException(
                            $"The length ({readBufferData.Length}) of the buffer data ({bufferDataFilePath})," +
                            $" mismatches the declared length ({buffer.ByteLength}).",
                            nameof(glTF)
                            );
                    }

                    resolvedBufferData.Add(buffer.Uri, readBufferData);
                }
            }

            return new GLTFWithResolvedUriData(glTF, resolvedBufferData);
        }
    }
}
