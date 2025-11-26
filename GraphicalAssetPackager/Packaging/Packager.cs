using static GraphicalAssetPackager.Auxiliary.GLTFAccessorComponentByteSizeResolver;
using glTFLoader.Schema;
using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Constants;
using GraphicalAssetPackager.Models;
using GraphicalAssetPackager.Resources;
using System.IO;
using Buffer = glTFLoader.Schema.Buffer;
using GraphicalAssetPackager.Extensions;
using System.Text;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;

namespace GraphicalAssetPackager.Packaging
{
    public class Packager : IPackager
    {
        private readonly IEndiannessInspector endiannessInspector;
        private readonly IUserNotifier userNotifier;

        private const uint FileFormatVersionNumber = 1U;

        public Packager(
            IEndiannessInspector endiannessInspector,
            IUserNotifier userNotifier
            )
        {
            this.endiannessInspector = endiannessInspector
                ?? throw new ArgumentNullException(nameof(endiannessInspector));
            this.userNotifier = userNotifier
                ?? throw new ArgumentNullException(nameof(userNotifier));
        }

        public byte[] PackageGraphicalAsset(GLTFWithResolvedUriData glTFWithUriData)
        {
            if (glTFWithUriData == null)
            {
                throw new ArgumentNullException(nameof(glTFWithUriData));
            }

            // glTF explicitly defines the endianness of binary data as little endian.
            // Ensuring the entire package is little endian to match the out-of-the-box aligned buffer data.
            if (!endiannessInspector.IsLittleEndian())
            {
                userNotifier.NotifyError(
                    UserVisibleMessages.PackagingOnNonLittleEndianPlatformUnsupported
                    );

                throw new PlatformNotSupportedException(
                    "The platform is not little-endian. Only little-endian platforms are supported."
                    );
            }

            /* Calculate the size of the package in bytes. */
            var packageHeaderSize =
                CalculatePackageHeaderSize(glTFWithUriData.GlTF);

            var packageBuffersSize =
                CalculatePackageBuffersSize(glTFWithUriData.GlTF);

            var tocSizeInformation =
                CalculatePackageTableOfContentsSizeInformation(glTFWithUriData.GlTF);
            var packageTableOfContentsSize = tocSizeInformation.TocSize;

            ulong expectedTotalPackageSize =
                packageHeaderSize +
                packageBuffersSize +
                packageTableOfContentsSize;

            if (expectedTotalPackageSize > uint.MaxValue)
            {
                userNotifier.NotifyError(
                    UserVisibleMessages.WillNotPackageBecauseOfSizeLimit +
                    $" ({expectedTotalPackageSize}/{uint.MaxValue})"
                    );

                throw new ArgumentException(
                    $"Total package byte count ({expectedTotalPackageSize}) exceeds the limit -" +
                    $" upper boundary of an unsigned 32 bit integer ({uint.MaxValue}).",
                    nameof(glTFWithUriData)
                    );
            }

            var package = new byte[expectedTotalPackageSize];

            using var memoryStream = new MemoryStream(package);
            using var binaryWriter = new BinaryWriter(memoryStream, Encoding.ASCII, true);

            WritePackageHeader(
                binaryWriter,
                (uint)(packageHeaderSize + packageBuffersSize)
            );

            var offsetsFromStartOfFileToBuffers =
                WritePackageBuffers(
                    binaryWriter,
                    glTFWithUriData
                    );

            WritePackageTableOfContents(
                binaryWriter,
                glTFWithUriData.GlTF,
                tocSizeInformation.IndexedToCEntrySizesPerContentType,
                offsetsFromStartOfFileToBuffers
                );

            var streamPositionAfterWriting = memoryStream.Position;

            memoryStream.Seek(0L, SeekOrigin.End);

            var streamPositionAtTheEndOfTheStream = memoryStream.Position;

            if (streamPositionAfterWriting != streamPositionAtTheEndOfTheStream)
            {
                throw new InvalidOperationException(
                    $"Expected and actual sizes of the package differ." +
                    $" Expected ({expectedTotalPackageSize}). Actual ({streamPositionAfterWriting})."
                    );
            }

            return package;
        }

        private void WritePackageHeader(
            BinaryWriter writer,
            uint offsetToTableOfContents
            )
        {
            // Header:
            //  Magic number (u32)
            writer.Write(PackageMagicNumbers.Header);
            //  File format version number (u32)
            writer.Write(FileFormatVersionNumber);
            //  Reserved (u32)
            writer.Write(new byte[4]);
            //  Reserved (u32)
            writer.Write(new byte[4]);
            //  Offset to the table of contents of the buffers from the start of the file (u32)
            writer.Write(offsetToTableOfContents);
        }

        private uint[] WritePackageBuffers(
            BinaryWriter writer,
            GLTFWithResolvedUriData glTFWithUriData
            )
        {
            // Buffers:
            //  Magic number (u32)
            writer.Write(PackageMagicNumbers.Buffers);

            var buffers = glTFWithUriData.GlTF?.Buffers ?? [];
            var offsetsFromStartOfFileToBuffers = new uint[buffers.Length];
            Buffer buffer;
            for (uint i = 0; i < buffers.Length; i++)
            {
                buffer = buffers[i];

                if (buffer == null)
                {
                    throw new ArgumentNullException(
                        nameof(buffer),
                        "The buffer is absent."
                        );
                }

                if (!glTFWithUriData.ResolvedBufferData.TryGetValue(buffer.Uri, out var bufferData))
                {
                    throw new ArgumentException(
                        $"Could not lookup the buffer data ({buffer.Uri}).",
                        nameof(glTFWithUriData)
                        );
                }

                offsetsFromStartOfFileToBuffers[i] =
                    (uint)writer.BaseStream.Position;

                //  Buffer data
                writer.Write(bufferData);
            }

            return offsetsFromStartOfFileToBuffers;
        }

        private void WritePackageTableOfContents(
            BinaryWriter writer,
            Gltf glTF,
            IReadOnlyDictionary<PackageContentTypeEnum, ulong[]> indexedToCEntrySizesPerContentType,
            uint[] offsetsFromStartOfFileToBuffers
            )
        {
            uint tocEntryCount = 0U;

            foreach (var indexedEntrySizesOfType in indexedToCEntrySizesPerContentType)
            {
                tocEntryCount += (uint)indexedEntrySizesOfType.Value.Length;
            }

            // Table of contents of the buffers:
            //  Magic number (u32) 
            writer.Write(PackageMagicNumbers.TableOfContentsOfTheBuffers);
            //  Number of entries in the table of contents (u32)
            writer.Write(tocEntryCount);

            var buffers = glTF.Buffers ?? [];
            for (uint i = 0; i < buffers.Length; i++)
            {
                WriteBufferEntryInPackageTableOfContents(
                    writer,
                    buffers[i],
                    (uint)indexedToCEntrySizesPerContentType[PackageContentTypeEnum.Buffer][i],
                    i,
                    offsetsFromStartOfFileToBuffers
                    );
            }
            var bufferViews = glTF.BufferViews ?? [];
            for (uint i = 0; i < bufferViews.Length; i++)
            {
                WriteBufferViewEntryInPackageTableOfContents(
                    writer,
                    bufferViews[i],
                    (uint)indexedToCEntrySizesPerContentType[PackageContentTypeEnum.BufferView][i],
                    i
                    );
            }

            var accessors = glTF.Accessors ?? [];
            for (uint i = 0; i < accessors.Length; i++)
            {
                WriteAccessorEntryInPackageTableOfContents(
                    writer,
                    accessors[i],
                    (uint)indexedToCEntrySizesPerContentType[PackageContentTypeEnum.Accessor][i],
                    i
                    );
            }

            var meshes = glTF.Meshes ?? [];
            for (uint i = 0; i < meshes.Length; i++)
            {
                WriteMeshEntryInPackageTableOfContents(
                    writer,
                    meshes[i],
                    (uint)indexedToCEntrySizesPerContentType[PackageContentTypeEnum.Mesh][i],
                    i
                    );
            }

            var materials = glTF.Materials ?? [];
            for (uint i = 0; i < materials.Length; i++)
            {
                WriteMaterialEntryInPackageTableOfContents(
                    writer,
                    materials[i],
                    (uint)indexedToCEntrySizesPerContentType[PackageContentTypeEnum.Material][i],
                    i
                    );
            }
        }

        private void WriteBufferEntryInPackageTableOfContents(
            BinaryWriter writer,
            Buffer buffer,
            uint expectedEntrySize,
            uint bufferIndex,
            uint[] offsetsFromStartOfFileToBuffers
            )
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(
                    nameof(buffer),
                    $"The buffer at the index ({bufferIndex}) is absent."
                    );
            }

            var positionBeforeWrite = writer.BaseStream.Position;

            // The size, in bytes, of the data of the entry (u32)
            writer.Write(expectedEntrySize);
            // Buffer (graphical asset package content type) (u8)
            writer.Write((byte)PackageContentTypeEnum.Buffer);
            //  The index of the buffer. (u32)
            writer.Write(bufferIndex);
            //  The offset from the start of the file to the buffer. (u32)
            writer.Write(offsetsFromStartOfFileToBuffers[bufferIndex]);
            //  The size of the buffer in bytes. (u32)	
            writer.Write((uint)buffer.ByteLength);

            var positionAfterWrite = writer.BaseStream.Position;

            var actualToCEntrySize = positionAfterWrite - positionBeforeWrite;

            if (expectedEntrySize != actualToCEntrySize)
            {
                throw new InvalidOperationException(
                    $"Expected and actual sizes of the buffer entry," +
                    $" within the packages' table of contents - differ." +
                    $" Expected ({expectedEntrySize}). Actual ({actualToCEntrySize})." +
                    $" The index of the buffer ({bufferIndex})."
                    );
            }

        }

        private void WriteBufferViewEntryInPackageTableOfContents(
            BinaryWriter writer,
            BufferView bufferView,
            uint expectedEntrySize,
            uint bufferViewIndex
            )
        {
            if (bufferView == null)
            {
                throw new ArgumentNullException(
                    nameof(bufferView),
                    $"The buffer view at the index ({bufferViewIndex}) is absent."
                    );
            }

            var positionBeforeWrite = writer.BaseStream.Position;

            // The size, in bytes, of the data of the entry (u32)
            writer.Write(expectedEntrySize);
            // BufferView (graphical asset package content type) (u8)
            writer.Write((byte)PackageContentTypeEnum.BufferView);
            //  The index of the buffer. (u32)
            writer.Write((uint)bufferView.Buffer);
            //  The offset into the buffer in bytes. (u32)
            writer.Write((uint)bufferView.ByteOffset);
            //  The size of the buffer view in bytes. (u32)
            writer.Write((uint)bufferView.ByteLength);

            //  The stride defined? (u8) /* 0 - no, 1 - yes */
            var strideDefined = bufferView.ByteStride.HasValue;
            writer.Write((byte)(strideDefined ? 1 : 0));
            if (strideDefined)
            {
                //  The stride, in bytes. (u32)
                writer.Write((uint)bufferView.ByteStride.Value);
            }

            //  The target defined? (u8) /* 0 - no, 1 - yes */
            var targetDefined = bufferView.Target.HasValue;
            writer.Write((byte)(targetDefined ? 1 : 0));
            if (targetDefined)
            {
                //  The target that the GPU buffer should be bound to. (s32)
                writer.Write((int)bufferView.Target.Value);
            }

            var positionAfterWrite = writer.BaseStream.Position;

            var actualToCEntrySize = positionAfterWrite - positionBeforeWrite;

            if (expectedEntrySize != actualToCEntrySize)
            {
                throw new InvalidOperationException(
                    $"Expected and actual sizes of the buffer view entry," +
                    $" within the packages' table of contents - differ." +
                    $" Expected ({expectedEntrySize}). Actual ({actualToCEntrySize})." +
                    $" The index of the buffer view ({bufferViewIndex})."
                    );
            }
        }

        private void WriteAccessorEntryInPackageTableOfContents(
            BinaryWriter writer,
            Accessor accessor,
            uint expectedEntrySize,
            uint accessorIndex
            )
        {
            if (accessor == null)
            {
                throw new ArgumentNullException(
                    nameof(accessor),
                    $"The accessor at the index ({accessorIndex}) is absent."
                    );
            }

            var positionBeforeWrite = writer.BaseStream.Position;

            // The size, in bytes, of the data of the entry (u32)
            writer.Write(expectedEntrySize);
            // Accessor (graphical asset package content type) (u8)
            writer.Write((byte)PackageContentTypeEnum.Accessor);
            //   The index of the buffer view defined? (u8) /* 0 - no, 1 - yes */
            var bufferViewIndexDefined = accessor.BufferView.HasValue;
            writer.Write((byte)(bufferViewIndexDefined ? 1 : 0));
            if (bufferViewIndexDefined)
            {
                //   The index of the buffer view (u32)
                writer.Write((uint)accessor.BufferView.Value);
            }

            //   The offset relative to the start of the buffer view in bytes (u32)
            writer.Write((uint)accessor.ByteOffset);
            //   The datatype of the components of the accessor. (s32)
            writer.Write((int)accessor.ComponentType);
            //   Should normalise? (u8) /* 0 - no, 1 - yes */
            writer.Write((byte)(accessor.Normalized ? 1 : 0));
            //   The count of elements referenced by this accessor. (u32)
            writer.Write((uint)accessor.Count);
            //   The type of the accessors' elements (scalars, vectors, or matrices). (s32)
            writer.Write((int)accessor.Type);

            var maxArrayLength = (accessor.Max ?? []).Length;
            if (maxArrayLength > 16)
            {
                throw new ArgumentException(
                    $"The max value array is of size" +
                    $" ({maxArrayLength})" +
                    $" non-compliant with the glTF specification." +
                    $" The index of the accessor ({accessorIndex}).",
                    nameof(accessor)
                    );
            }

            //   The count of max values (u8)
            writer.Write((byte)maxArrayLength); // Can be at most 16 - so u8 is enough.

            foreach (var max in accessor.Max ?? [])
            {
                //   Max values[] (component type)
                writer.Write(accessor.ComponentType, max);
            }

            var minArrayLength = (accessor.Min ?? []).Length;
            if (minArrayLength > 16)
            {
                throw new ArgumentException(
                    $"The min value array is of size" +
                    $" ({minArrayLength})" +
                    $" non-compliant with the glTF specification." +
                    $" The index of the accessor ({accessorIndex}).",
                    nameof(accessor)
                    );
            }

            //   The count of min values (u8)
            writer.Write((byte)(accessor.Min ?? []).Length); // Can be at most 16 - so u8 is enough.

            foreach (var min in accessor.Min ?? [])
            {
                //   Min values[] (component type)
                writer.Write(accessor.ComponentType, min);
            }

            var sparseDataPresent = accessor.Sparse != null;
            //   Sparse data present? (u8) /* 0 - no, 1 - yes */
            writer.Write((byte)(sparseDataPresent ? 1 : 0));

            if (sparseDataPresent)
            {
                //   Sparse data:
                //    The count of elements that will be affected by the substitution (u32)
                writer.Write((uint)accessor.Sparse.Count);

                if (accessor.Sparse.Indices == null)
                {
                    throw new ArgumentNullException(
                        nameof(accessor),
                        $"Indices are absent from the sparse object of the accessor." +
                        $" The index of the accessor ({accessorIndex})."
                        );
                }

                //    Indices:
                //     The index of the buffer view (u32)
                writer.Write((uint)accessor.Sparse.Indices.BufferView);
                //     The offset relative to the start of the buffer view in bytes (u32)
                writer.Write((uint)accessor.Sparse.Indices.ByteOffset);
                //     Component type (s32)
                writer.Write((int)accessor.Sparse.Indices.ComponentType);

                if (accessor.Sparse.Values == null)
                {
                    throw new ArgumentNullException(
                        nameof(accessor),
                        $"Values are absent from the sparse object of the accessor." +
                        $" The index of the accessor ({accessorIndex})."
                        );
                }

                //    Values:
                //     The index of the buffer view (u32)
                writer.Write((uint)accessor.Sparse.Values.BufferView);
                //     The offset relative to the start of the buffer view in bytes (u32)
                writer.Write((uint)accessor.Sparse.Values.ByteOffset);
            }

            var positionAfterWrite = writer.BaseStream.Position;

            var actualToCEntrySize = positionAfterWrite - positionBeforeWrite;

            if (expectedEntrySize != actualToCEntrySize)
            {
                throw new InvalidOperationException(
                    $"Expected and actual sizes of the accessor entry," +
                    $" within the packages' table of contents - differ." +
                    $" Expected ({expectedEntrySize}). Actual ({actualToCEntrySize})." +
                    $" The index of the accessor ({accessorIndex})."
                    );
            }
        }

        private void WriteMeshEntryInPackageTableOfContents(
            BinaryWriter writer,
            Mesh mesh,
            uint expectedEntrySize,
            uint meshIndex
            )
        {
            if (mesh == null)
            {
                throw new ArgumentNullException(
                    nameof(mesh),
                    $"The mesh at the index ({meshIndex}) is absent."
                    );
            }

            var positionBeforeWrite = writer.BaseStream.Position;

            // The size, in bytes, of the data of the entry (u32)
            writer.Write(expectedEntrySize);
            // Mesh (graphical asset package content type) (u8)
            writer.Write((byte)PackageContentTypeEnum.Mesh);

            //  Mesh name size in bytes (u32)
            writer.Write((uint)(mesh.Name ?? string.Empty).Length);

            foreach (var character in mesh.Name ?? string.Empty)
            {
                if (!char.IsAscii(character))
                {
                    throw new ArgumentException(
                        $"The name ({mesh.Name}) of the mesh," +
                        $" at the index ({meshIndex}), contains a non-ASCII character.",
                        nameof(mesh)
                        );
                }

                //  Mesh name (not zero terminated) ASCII (u8[])
                writer.Write(character);
            }

            //  The count of primitives (u32)
            writer.Write((uint)(mesh.Primitives ?? []).Length);

            var primitives = mesh.Primitives ?? [];
            for (int primitiveIndex = 0; primitiveIndex < primitives.Length; primitiveIndex++)
            {
                if (primitives[primitiveIndex] == null)
                {
                    throw new ArgumentNullException(
                        nameof(mesh),
                        $"The primitive, at the index ({primitiveIndex}), is absent" +
                        $" from the primitive array of the mesh." +
                        $" The index of the mesh ({meshIndex})."
                        );
                }

                if (primitives[primitiveIndex].Attributes == null)
                {
                    throw new ArgumentNullException(
                        nameof(mesh),
                        $"The attributes of the primitive, at the index ({primitiveIndex})," +
                        $" are absent." +
                        $" The index of the mesh, the primitive is a part of, ({meshIndex})."
                        );
                }

                //  Primitives[]:
                //   Attribute count (u32)
                writer.Write((uint)primitives[primitiveIndex].Attributes.Count);

                foreach (var attribute in primitives[primitiveIndex].Attributes ?? [])
                {

                    //   Attributes[]:
                    //    Attribute name size in bytes (u32)
                    writer.Write((uint)(attribute.Key ?? string.Empty).Length);

                    foreach (var character in attribute.Key ?? string.Empty)
                    {
                        if (!char.IsAscii(character))
                        {
                            throw new ArgumentException(
                                $"The attribute name ({attribute.Key})" +
                                $" contains a non-ASCII character." +
                                $" The index of the primitive, the attribute is" +
                                $" a part of, ({primitiveIndex})" +
                                $" The index of the mesh, the primitive is a part of, ({meshIndex}).",
                                nameof(mesh)
                                );
                        }

                        //    Attribute name (not zero terminated) ASCII (u8[])
                        writer.Write(character);
                    }
                    //    Attribute value (u32) /* The index of the accessor containing attributes' data. */
                    writer.Write((uint)attribute.Value);
                }

                var indicesDefined = primitives[primitiveIndex].Indices.HasValue;
                //   The index of the accessor with vertex indices defined? (u8) /* 0 - no, 1 - yes */
                writer.Write((byte)(indicesDefined ? 1 : 0));
                if (indicesDefined)
                {
                    //   The index of the accessor containing the vertex indices (u32)
                    writer.Write((uint)primitives[primitiveIndex].Indices);
                }

                var materialDefined = primitives[primitiveIndex].Material.HasValue;
                //   The index of the material to apply to this primitive defined? (u8) /* 0 - no, 1 - yes */
                writer.Write((byte)(materialDefined ? 1 : 0));
                if (materialDefined)
                {
                    //   The index of the material to apply to this primitive when rendering (u32)
                    writer.Write((uint)primitives[primitiveIndex].Material);
                }

                //   The mode (type of primitives) (s32)
                writer.Write((int)primitives[primitiveIndex].Mode);
                //   The count of morph target collections (u32)
                writer.Write((uint)(primitives[primitiveIndex].Targets ?? []).Length);

                //   Morph target collections[]:
                var targetCollections = primitives[primitiveIndex].Targets ?? [];
                for (int targetCollectionIndex = 0; targetCollectionIndex < targetCollections.Length; targetCollectionIndex++)
                {
                    if (targetCollections[targetCollectionIndex] == null)
                    {
                        throw new ArgumentNullException(
                            nameof(mesh),
                            $"The morph target collection, at the index" +
                            $" ({targetCollectionIndex}), is absent." +
                            $" The index of the primitive, the morph target collection is" +
                            $" a part of, ({primitiveIndex})" +
                            $" The index of the mesh, the primitive is a part of, ({meshIndex})."
                            );
                    }

                    //    The count of morph targets in the collection (u32)
                    writer.Write((uint)targetCollections[targetCollectionIndex].Count);

                    //    Morph targets[]:
                    foreach (var target in targetCollections[targetCollectionIndex])
                    {
                        //     Morph target name size in bytes (u32)
                        writer.Write((uint)(target.Key ?? string.Empty).Length);

                        foreach (var character in target.Key ?? string.Empty)
                        {
                            if (!char.IsAscii(character))
                            {
                                throw new ArgumentException(
                                    $"The morph target name ({target.Key}) contains a non-ASCII character." +
                                    $" The index of the morph target collection," +
                                    $" the morph target is a part of, ({targetCollectionIndex})," +
                                    $" The index of the primitive, the morph target collection is" +
                                    $" a part of, ({primitiveIndex})" +
                                    $" The index of the mesh, the primitive is a part of, ({meshIndex}).",
                                    nameof(mesh)
                                    );
                            }

                            //     Morph target name (not zero terminated) ASCII (u8[])
                            writer.Write(character);
                        }
                        //     Morph target value (u32)
                        writer.Write((uint)target.Value);
                    }
                }
            }

            //  The count of weights (u32)
            writer.Write((uint)(mesh.Weights ?? []).Length);

            foreach (var weight in mesh.Weights ?? [])
            {
                //  Weights[]:
                //   Weight (f32)
                writer.Write(weight);
            }

            var positionAfterWrite = writer.BaseStream.Position;

            var actualToCEntrySize = positionAfterWrite - positionBeforeWrite;

            if (expectedEntrySize != actualToCEntrySize)
            {
                throw new InvalidOperationException(
                    $"Expected and actual sizes of the mesh entry," +
                    $" within the packages' table of contents - differ." +
                    $" Expected ({expectedEntrySize}). Actual ({actualToCEntrySize})." +
                    $" The index of the mesh ({meshIndex}). "
                    );
            }
        }

        private void WriteMaterialEntryInPackageTableOfContents(
            BinaryWriter writer,
            Material material,
            uint expectedEntrySize,
            uint materialIndex
            )
        {
            if (material == null)
            {
                throw new ArgumentNullException(
                    nameof(material),
                    $"The material at the index ({materialIndex}) is absent."
                    );
            }

            var positionBeforeWrite = writer.BaseStream.Position;

            // The size, in bytes, of the data of the entry (u32)
            writer.Write(expectedEntrySize);
            // Material (graphical asset package content type) (u8)
            writer.Write((byte)PackageContentTypeEnum.Material);
            //  Material name size in bytes (u32)
            writer.Write((uint)(material.Name ?? string.Empty).Length);

            foreach (var character in material.Name ?? string.Empty)
            {
                if (!char.IsAscii(character))
                {
                    throw new ArgumentException(
                        $"The name ({material.Name}) of the material," +
                        $" at the index ({materialIndex}), contains a non-ASCII character.",
                        nameof(material)
                        );
                }

                //  Material name (not zero terminated) ASCII (u8[])
                writer.Write(character);
            }

            //  Physically-based rendering metallic-roughness parameters defined? (u8)
            // /* 0 - no, 1 - yes */
            writer.Write((byte)(material.PbrMetallicRoughness != null ? 1 : 0));

            // 	Physically-based rendering metallic-roughness parameters:
            if (material.PbrMetallicRoughness != null)
            {
                if (material.PbrMetallicRoughness.BaseColorFactor == null)
                {
                    throw new ArgumentException(
                        $"The base color factor is absent from the" +
                        $" physically-based rendering metallic-roughness parameters" +
                        $" of the material." +
                        $" The index of the material ({materialIndex}).",
                        nameof(material)
                        );
                }

                if (material.PbrMetallicRoughness.BaseColorFactor.Length != 4)
                {
                    throw new ArgumentException(
                        $"The base color factor is of size" +
                        $" ({material.PbrMetallicRoughness.BaseColorFactor.Length})" +
                        $" non-compliant with the glTF specification." +
                        $" The base color factor is an aspect of the" +
                        $" physically-based rendering metallic-roughness parameters" +
                        $" of the material." +
                        $" The index of the material ({materialIndex}).",
                        nameof(material)
                        );
                }

                foreach (var value in material.PbrMetallicRoughness.BaseColorFactor)
                {
                    //   Materials' base color factor (f32[4])
                    writer.Write(value);
                }

                //   Base color texture defined? (u8)
                writer.Write((byte)(material.PbrMetallicRoughness.BaseColorTexture != null ? 1 : 0));

                if (material.PbrMetallicRoughness.BaseColorTexture != null)
                {
                    //   Base color texture:
                    //    The index of the texture (u32)
                    writer.Write((uint)material.PbrMetallicRoughness.BaseColorTexture.Index);
                    //    The index of textures' TEXCOORD attribute (u32)
                    writer.Write((uint)material.PbrMetallicRoughness.BaseColorTexture.TexCoord);
                }

                //   The factor for the metalness of the material (f32)
                writer.Write(material.PbrMetallicRoughness.MetallicFactor);
                //   The factor for the roughness of the material (f32)
                writer.Write(material.PbrMetallicRoughness.RoughnessFactor);

                var metallicRoughnessTextureDefined =
                    material.PbrMetallicRoughness.MetallicRoughnessTexture != null;
                //   Metallic-roughness texture defined? (u8) /* 0 - no, 1 - yes */
                writer.Write((byte)(metallicRoughnessTextureDefined ? 1 : 0));

                if (metallicRoughnessTextureDefined)
                {
                    //   The metallic-roughness texture:
                    //    The index of the texture (u32)
                    writer.Write((uint)material.PbrMetallicRoughness.MetallicRoughnessTexture.Index);
                    //    The index of textures' TEXCOORD attribute (u32)
                    writer.Write((uint)material.PbrMetallicRoughness.MetallicRoughnessTexture.TexCoord);
                }
            }

            //  The normal map texture defined? (u8) /* 0 - no, 1 - yes */
            writer.Write((byte)(material.NormalTexture != null ? 1 : 0));

            //  The normal map texture:
            if (material.NormalTexture != null)
            {
                //    The index of the texture (u32)
                writer.Write((uint)material.NormalTexture.Index);
                //    The index of textures' TEXCOORD attribute (u32)
                writer.Write((uint)material.NormalTexture.TexCoord);
                //   The scalar parameter applied to each normal vector of the texture (f32)
                writer.Write(material.NormalTexture.Scale);
            }

            //  The occlusion map texture defined? (u8) /* 0 - no, 1 - yes */
            writer.Write((byte)(material.OcclusionTexture != null ? 1 : 0));

            //  The occlusion map texture:
            if (material.OcclusionTexture != null)
            {
                //    The index of the texture (u32)
                writer.Write((uint)material.OcclusionTexture.Index);
                //    The index of textures' TEXCOORD attribute (u32)
                writer.Write((uint)material.OcclusionTexture.TexCoord);
                //   The scalar multiplier controlling the amount of occlusion applied (f32)
                writer.Write(material.OcclusionTexture.Strength);
            }

            //  The emissive map texture defined? (u8) /* 0 - no, 1 - yes */
            writer.Write((byte)(material.EmissiveTexture != null ? 1 : 0));

            //  The emissive map texture:
            if (material.EmissiveTexture != null)
            {
                //    The index of the texture (u32)
                writer.Write((uint)material.EmissiveTexture.Index);
                //    The index of textures' TEXCOORD attribute (u32)
                writer.Write((uint)material.EmissiveTexture.TexCoord);
            }

            //  The emissive color of the material defined? (u8) /* 0 - no, 1 - yes */
            writer.Write((byte)(material.EmissiveFactor != null ? 1 : 0));

            if (material.EmissiveFactor != null)
            {
                if (material.EmissiveFactor.Length != 3)
                {
                    throw new ArgumentException(
                        $"The emissive color of the material is of size" +
                        $" ({material.EmissiveFactor.Length})" +
                        $" non-compliant with the glTF specification." +
                        $" The index of the material ({materialIndex}).",
                        nameof(material)
                        );
                }

                foreach (var value in material.EmissiveFactor)
                {
                    //  The emissive color of the material (f32[3])
                    writer.Write(value);
                }
            }

            //  The alpha rendering mode of the material (s32)
            writer.Write((int)material.AlphaMode);
            //  The alpha cutoff value of the material (f32)
            writer.Write(material.AlphaCutoff);
            //  Is the material double sided? (u8) /* 0 - no, 1 - yes */
            writer.Write((byte)(material.DoubleSided ? 1 : 0));

            var positionAfterWrite = writer.BaseStream.Position;

            var actualToCEntrySize = positionAfterWrite - positionBeforeWrite;

            if (expectedEntrySize != actualToCEntrySize)
            {
                throw new InvalidOperationException(
                    $"Expected and actual sizes of the material entry," +
                    $" within the packages' table of contents - differ." +
                    $" Expected ({expectedEntrySize}). Actual ({actualToCEntrySize})." +
                    $" The index of the material ({materialIndex}). "
                    );
            }
        }

        private ulong CalculatePackageHeaderSize(Gltf glTF)
        {
            ulong headerSize =
                sizeof(uint) +  // Magic number (u32)
                sizeof(uint) +  // File format version number (u32)
                sizeof(uint) +  // Reserved (u32)
                sizeof(uint) +  // Reserved (u32)
                sizeof(uint);   // Offset to the table of contents from the start of the file (u32)

            return headerSize;
        }

        private ulong CalculatePackageBuffersSize(Gltf glTF)
        {
            ulong buffersSize =
                sizeof(uint); // Magic number (u32)

            foreach (var buffer in glTF.Buffers ?? [])
            {
                if (buffer == null)
                {
                    throw new ArgumentNullException(
                        nameof(buffer),
                        "The buffer is absent."
                        );
                }

                if (buffer.ByteLength < 0)
                {
                    userNotifier.NotifyError(UserVisibleMessages.NegativeGLTFBufferSize);

                    throw new ArgumentOutOfRangeException(
                        nameof(buffer.ByteLength),
                        $"The size of the buffer, referred to by the following uri ({buffer.Uri})," +
                        $" is negative ({buffer.ByteLength})."
                        );
                }

                buffersSize += (ulong)buffer.ByteLength; // Buffer data
            }

            return buffersSize;
        }

        private ToCSizeInformation CalculatePackageTableOfContentsSizeInformation(Gltf glTF)
        {
            ulong tableOfContentsSize =
                sizeof(uint) +  // Magic number (u32)
                sizeof(uint);   // Number of entries in the table of contents (u32)

            var indexedEntrySizes =
                new Dictionary<PackageContentTypeEnum, ulong[]>();

            var buffers = glTF.Buffers ?? [];
            indexedEntrySizes.Add(
                PackageContentTypeEnum.Buffer, new ulong[buffers.Length]
                );
            ulong bufferSize;
            for (uint i = 0; i < buffers.Length; i++)
            {
                bufferSize = CalculateBufferEntrySizeInPackageTableOfContents(buffers[i]);

                indexedEntrySizes[PackageContentTypeEnum.Buffer][i] = bufferSize;
                tableOfContentsSize += bufferSize;
            }

            var bufferViews = glTF.BufferViews ?? [];
            indexedEntrySizes.Add(
                PackageContentTypeEnum.BufferView, new ulong[bufferViews.Length]
                );
            ulong bufferViewSize;
            for (uint i = 0; i < bufferViews.Length; i++)
            {
                bufferViewSize = CalculateBufferViewEntrySizeInPackageTableOfContents(bufferViews[i]);

                indexedEntrySizes[PackageContentTypeEnum.BufferView][i] = bufferViewSize;
                tableOfContentsSize += bufferViewSize;
            }

            var accessors = glTF.Accessors ?? [];
            indexedEntrySizes.Add(
                PackageContentTypeEnum.Accessor, new ulong[accessors.Length]
                );
            ulong accessorSize;
            for (uint i = 0; i < accessors.Length; i++)
            {
                accessorSize = CalculateAccessorEntrySizeInPackageTableOfContents(accessors[i]);

                indexedEntrySizes[PackageContentTypeEnum.Accessor][i] = accessorSize;
                tableOfContentsSize += accessorSize;
            }

            var meshes = glTF.Meshes ?? [];
            indexedEntrySizes.Add(
                PackageContentTypeEnum.Mesh, new ulong[meshes.Length]
                );
            ulong meshSize;
            for (uint i = 0; i < meshes.Length; i++)
            {
                meshSize = CalculateMeshEntrySizeInPackageTableOfContents(meshes[i]);

                indexedEntrySizes[PackageContentTypeEnum.Mesh][i] = meshSize;
                tableOfContentsSize += meshSize;
            }

            var materials = glTF.Materials ?? [];
            indexedEntrySizes.Add(
                PackageContentTypeEnum.Material, new ulong[materials.Length]
                );
            ulong materialSize;
            for (uint i = 0; i < materials.Length; i++)
            {
                materialSize = CalculateMaterialEntrySizeInPackageTableOfContents(materials[i]);

                indexedEntrySizes[PackageContentTypeEnum.Material][i] = materialSize;
                tableOfContentsSize += materialSize;
            }

            return new ToCSizeInformation(tableOfContentsSize, indexedEntrySizes);
        }

        private ulong CalculateBufferEntrySizeInPackageTableOfContents(Buffer buffer)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(
                    nameof(buffer),
                    "The buffer is absent."
                    );
            }

            return
                // The size, in bytes, of the data of the entry (u32)
                sizeof(uint) +
                sizeof(byte) +  // Buffer (graphical asset package content type) (u8)
                sizeof(uint) +  //  The index of the buffer. (u32)		
                sizeof(uint) +  //  The offset from the start of the file to the buffer. (u32)
                sizeof(uint);   //  The size of the buffer in bytes. (u32)	
        }

        private ulong CalculateBufferViewEntrySizeInPackageTableOfContents(BufferView bufferView)
        {
            if (bufferView == null)
            {
                throw new ArgumentNullException(
                    nameof(bufferView),
                    "The buffer view is absent."
                    );
            }

            return
                // The size, in bytes, of the data of the entry (u32)
                sizeof(uint) +
                sizeof(byte) +  // BufferView (graphical asset package content type) (u8)
                sizeof(uint) +  //  The index of the buffer. (u32)
                sizeof(uint) +  //  The offset into the buffer in bytes. (u32)
                sizeof(uint) +  //  The size of the buffer view in bytes. (u32)
                sizeof(byte) +  //  The stride defined? (u8)
                                //  The stride, in bytes. (u32)
                (ulong)(bufferView.ByteStride.HasValue ? sizeof(uint) : 0) +
                sizeof(byte) +  //  The target defined? (u8)
                                //  The target that the GPU buffer should be bound to. (s32)
                (ulong)(bufferView.Target.HasValue ? sizeof(int) : 0);
        }

        private ulong CalculateAccessorEntrySizeInPackageTableOfContents(Accessor accessor)
        {
            if (accessor == null)
            {
                throw new ArgumentNullException(
                    nameof(accessor),
                    "The accessor is absent."
                    );
            }

            ulong accessorEntrySize =
                // The size, in bytes, of the data of the entry (u32)
                sizeof(uint) +
                sizeof(byte) +  // Accessor (graphical asset package content type) (u8)
                sizeof(byte) +  //   The index of the buffer view defined? (u8)
                                //   The index of the buffer view (u32)
                (ulong)(accessor.BufferView.HasValue ? sizeof(uint) : 0) +
                sizeof(uint) +  //   The offset relative to the start of the buffer view in bytes (u32)
                sizeof(int) +   //   The datatype of the components of the accessor. (s32)
                sizeof(byte) +  //   Should normalise? (u8)
                sizeof(uint) +  //   The count of elements referenced by this accessor. (u32)
                sizeof(int) +   //   The type of the accessors' elements (scalars, vectors, or matrices). (s32)
                sizeof(byte) +  //   The count of max values (u8)
                                //   Max values[] (component type)
                (ulong)((accessor.Max ?? []).Length * SizeOfComponentType(accessor.ComponentType)) +
                sizeof(byte) +  //   The count of min values (u8)
                                //   Min values[] (component type)
                (ulong)((accessor.Min ?? []).Length * SizeOfComponentType(accessor.ComponentType)) +
                sizeof(byte);   //   Sparse data present? (u8)

            if (accessor.Sparse != null)
            {
                accessorEntrySize +=
                    //   Sparse data:
                    //    The count of elements that will be affected by the substitution (u32)
                    sizeof(uint);

                if (accessor.Sparse.Indices != null)
                {
                    accessorEntrySize +=
                        //    Indices:
                        sizeof(uint) +  //     The index of the buffer view (u32)
                        sizeof(uint) +  //     The offset relative to the start of the buffer view in bytes (u32)
                        sizeof(int);    //     Component type (s32)
                }


                if (accessor.Sparse.Values != null)
                {
                    accessorEntrySize +=
                        //    Values:						
                        sizeof(uint) +  //     The index of the buffer view (u32)
                        sizeof(uint);   //     The offset relative to the start of the buffer view in bytes (u32)
                }
            }

            return accessorEntrySize;
        }

        private ulong CalculateMeshEntrySizeInPackageTableOfContents(Mesh mesh)
        {
            if (mesh == null)
            {
                throw new ArgumentNullException(
                    nameof(mesh),
                    "The mesh is absent."
                    );
            }

            ulong meshEntrySize =
                // The size, in bytes, of the data of the entry (u32)
                sizeof(uint) +
                sizeof(byte) +  // Mesh (graphical asset package content type) (u8)
                sizeof(uint) +  //  Mesh name size in bytes (u32)
                                //  Mesh name (not zero terminated) ASCII (u8[])
                (ulong)((mesh.Name ?? string.Empty).Length * sizeof(byte)) +
                sizeof(uint);   //  The count of primitives (u32)

            foreach (var primitive in mesh.Primitives ?? [])
            {
                if (primitive == null)
                {
                    throw new ArgumentNullException(
                        nameof(primitive),
                        "The primitive is absent from the primitive array of a mesh."
                        );
                }

                meshEntrySize +=
                    //  Primitives[]:
                    //   Attribute count (u32)
                    sizeof(uint);

                foreach (var attribute in primitive.Attributes ?? [])
                {
                    meshEntrySize +=
                        //   Attributes[]:
                        sizeof(uint) +  //    Attribute name size in bytes (u32)
                                        //    Attribute name (not zero terminated) ASCII (u8[])
                        (ulong)((attribute.Key ?? string.Empty).Length * sizeof(byte)) +
                        sizeof(uint);   //    Attribute value (u32)
                }

                meshEntrySize +=
                    sizeof(byte) +  //   The index of the accessor with vertex indices defined? (u8)
                                    //   The index of the accessor containing the vertex indices (u32)
                    (ulong)(primitive.Indices.HasValue ? sizeof(uint) : 0) +
                    sizeof(byte) +  //   The index of the material to apply to this primitive defined? (u8)
                                    //   The index of the material to apply to this primitive when rendering (u32)
                    (ulong)(primitive.Material.HasValue ? sizeof(uint) : 0) +
                    sizeof(int) +   //   The mode (type of primitives) (s32)
                    sizeof(uint);   //   The count of morph target collections (u32)

                //   Morph target collections[]:
                foreach (var targetCollection in primitive.Targets ?? [])
                {
                    meshEntrySize +=
                        sizeof(uint); //    The count of morph targets in the collection (u32)

                    //    Morph targets[]:
                    foreach (var target in targetCollection ?? [])
                    {
                        meshEntrySize +=
                            sizeof(uint) +  //     Morph target name size in bytes (u32)
                                            //     Morph target name (not zero terminated) ASCII (u8[])
                            (ulong)((target.Key ?? string.Empty).Length * sizeof(byte)) +
                            sizeof(uint);   //     Morph target value (u32)
                    }
                }
            }

            meshEntrySize +=
                sizeof(uint);   //  The count of weights (u32)

            foreach (var weight in mesh.Weights ?? [])
            {
                meshEntrySize +=
                    //  Weights[]:
                    //   Weight (f32)
                    sizeof(float);
            }

            return meshEntrySize;
        }

        private ulong CalculateMaterialEntrySizeInPackageTableOfContents(Material material)
        {
            if (material == null)
            {
                throw new ArgumentNullException(
                    nameof(material),
                    "The material is absent."
                    );
            }

            ulong materialEntrySize =
                // The size, in bytes, of the data of the entry (u32)
                sizeof(uint) +
                sizeof(byte) +  // Material (graphical asset package content type) (u8)
                sizeof(uint) +  //  Material name size in bytes (u32)
                                //  Material name (not zero terminated) ASCII (u8[])
                (ulong)((material.Name ?? string.Empty).Length * sizeof(byte)) +
                //  Physically-based rendering metallic-roughness parameters defined? (u8)
                sizeof(byte);

            // 	Physically-based rendering metallic-roughness parameters:
            if (material.PbrMetallicRoughness != null)
            {
                materialEntrySize +=
                    //   Materials' base color factor (f32[4])
                    (ulong)(sizeof(float) * material.PbrMetallicRoughness.BaseColorFactor.Length) +
                    //   Base color texture defined? (u8)
                    sizeof(byte);

                if (material.PbrMetallicRoughness.BaseColorTexture != null)
                {
                    materialEntrySize +=
                        //   Base color texture:
                        //    The index of the texture (u32)
                        sizeof(uint) +
                        //    The index of textures' TEXCOORD attribute (u32)
                        sizeof(uint);
                }

                materialEntrySize +=

                    sizeof(float) + //   The factor for the metalness of the material (f32)
                    sizeof(float) + //   The factor for the roughness of the material (f32)
                    sizeof(byte);   //   Metallic-roughness texture defined? (u8)

                if (material.PbrMetallicRoughness.MetallicRoughnessTexture != null)
                {
                    materialEntrySize +=
                        //   The metallic-roughness texture:
                        //    The index of the texture (u32)
                        sizeof(uint) +
                        //    The index of textures' TEXCOORD attribute (u32)
                        sizeof(uint);
                }
            }

            materialEntrySize +=
                sizeof(byte);   //  The normal map texture defined? (u8)

            //  The normal map texture:
            if (material.NormalTexture != null)
            {
                materialEntrySize +=
                    //   The index of the texture (u32)
                    sizeof(uint) +
                    //   The index of textures' TEXCOORD attribute (u32)
                    sizeof(uint) +
                    //   The scalar parameter applied to each normal vector of the texture (f32)
                    sizeof(float);
            }

            materialEntrySize +=
                sizeof(byte);   //  The occlusion map texture defined? (u8)

            //  The occlusion map texture:
            if (material.OcclusionTexture != null)
            {
                materialEntrySize +=
                    //   The index of the texture (u32)
                    sizeof(uint) +
                    //   The index of textures' TEXCOORD attribute (u32)
                    sizeof(uint) +
                    //   The scalar multiplier controlling the amount of occlusion applied (f32)
                    sizeof(float);
            }

            materialEntrySize +=
                sizeof(byte);   //  The emissive map texture defined? (u8)

            //  The emissive map texture:
            if (material.EmissiveTexture != null)
            {
                materialEntrySize +=
                    //   The index of the texture (u32)
                    sizeof(uint) +
                    //   The index of textures' TEXCOORD attribute (u32)
                    sizeof(uint);
            }

            materialEntrySize +=
                sizeof(byte);   //  The emissive color of the material defined? (u8)

            if (material.EmissiveFactor != null)
            {
                materialEntrySize +=
                    //  The emissive color of the material (f32[3])
                    (ulong)(sizeof(float) * material.EmissiveFactor.Length);
            }

            materialEntrySize +=
                sizeof(int) +   //  The alpha rendering mode of the material (s32)
                sizeof(float) + //  The alpha cutoff value of the material (f32)
                sizeof(byte);   //  Is the material is double sided? (u8)

            return materialEntrySize;
        }

        /// <summary>
        /// Encapsulates the package table of contents size-related information.
        /// Includes total ToC size and the indexed sizes of the content per type.
        /// </summary>
        private class ToCSizeInformation
        {
            public ToCSizeInformation(
                ulong tocSize,
                IReadOnlyDictionary<PackageContentTypeEnum, ulong[]> indexedToCEntrySizesPerContentType
                )
            {
                TocSize = tocSize;
                IndexedToCEntrySizesPerContentType = indexedToCEntrySizesPerContentType
                    ?? throw new ArgumentNullException(nameof(indexedToCEntrySizesPerContentType));
            }

            public ulong TocSize { get; }
            public IReadOnlyDictionary<PackageContentTypeEnum, ulong[]> IndexedToCEntrySizesPerContentType { get; }
        }
    }
}
