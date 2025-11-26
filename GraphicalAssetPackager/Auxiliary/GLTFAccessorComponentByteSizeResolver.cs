using static glTFLoader.Schema.Accessor;

namespace GraphicalAssetPackager.Auxiliary
{
    public static class GLTFAccessorComponentByteSizeResolver
    {
        private static Dictionary<ComponentTypeEnum, int> componentTypeAndSizeMap =
            new Dictionary<ComponentTypeEnum, int>() {
                { ComponentTypeEnum.BYTE,           1 },
                { ComponentTypeEnum.UNSIGNED_BYTE,  1 },
                { ComponentTypeEnum.SHORT,          2 },
                { ComponentTypeEnum.UNSIGNED_SHORT, 2 },
                { ComponentTypeEnum.UNSIGNED_INT,   4 },
                { ComponentTypeEnum.FLOAT,          4 },
            };

        /// <summary>
        /// Returns the size (in bytes) of the component of the specified type.
        /// </summary>
        /// <param name="componentType">The component type to look up the size of.</param>
        /// <returns>Size of <paramref name="componentType"/> in bytes.</returns>
        /// <exception cref="ArgumentException">When the size of <paramref name="componentType"/>
        /// is undefined.</exception>
        public static int SizeOfComponentType(ComponentTypeEnum componentType)
        {
            if (!componentTypeAndSizeMap.TryGetValue(componentType, out var size))
            {
                throw new ArgumentException(
                    $"The component types' ({componentType}) size is undefined.",
                    nameof(componentType)
                    );
            }

            return size;
        }
    }
}
