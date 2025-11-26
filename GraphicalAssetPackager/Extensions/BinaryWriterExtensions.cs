using System.IO;
using GraphicalAssetPackager.Constants;
using static glTFLoader.Schema.Accessor;

namespace GraphicalAssetPackager.Extensions
{
    public static class BinaryWriterExtensions
    {
        /// <summary>
        /// Casts the <paramref name="value"/> to the type <paramref name="componentType"/>,
        /// writes it to the current stream and advances the stream position by the
        /// size of <paramref name="componentType"/>. The <paramref name="value"/> must be
        /// within the range representable by the <paramref name="componentType"/> and,
        /// when applicable, within the range of precise noncolliding integer representation
        /// by <see cref="float"/>. The <paramref name="value"/> must also be a number and not
        /// represent an infinity when <paramref name="componentType"/>
        /// is <see cref="ComponentTypeEnum.FLOAT"/>.
        /// </summary>
        /// <param name="writer">The binary stream writer.</param>
        /// <param name="componentType">The glTF component type the value is to be written as.</param>
        /// <param name="value">The value to write to the stream. Must be within the range
        /// representable by the <paramref name="componentType"/> and, when applicable,
        /// within the range of precise noncolliding integer representation by <see cref="float"/>.
        /// Must also be a number and not represent an infinity when <paramref name="componentType"/>
        /// is <see cref="ComponentTypeEnum.FLOAT"/>.</param>
        /// <exception cref="ArgumentNullException">When the <paramref name="writer"/>
        /// is absent.</exception>
        /// <exception cref="ArgumentOutOfRangeException">When the <paramref name="value"/>
        /// is outside the range representable by the <paramref name="componentType"/>
        /// or, when applicable, outside the range of precise noncolliding integer representation
        /// by <see cref="float"/>.</exception>
        /// <exception cref="ArgumentException">When <paramref name="componentType"/> is unexpected,
        /// <paramref name="value"/> is not a number, or when <paramref name="value"/>
        /// represents an infinity, while <paramref name="componentType"/> is
        /// <see cref="ComponentTypeEnum.FLOAT"/>.</exception>
        public static void Write(
            this BinaryWriter writer,
            ComponentTypeEnum componentType,
            float value
            )
        {
            if (writer == null)
            {
                throw new ArgumentNullException(nameof(writer));
            }

            switch (componentType)
            {
                case ComponentTypeEnum.BYTE:
                    if (float.IsNaN(value))
                    {
                        throw new ArgumentException(
                            $"The value is not a number." +
                            $" Not a number can not be represented by a signed 8-bit integer.",
                            nameof(value)
                            );
                    }
                    if (value < sbyte.MinValue ||  value > sbyte.MaxValue)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(value),
                            value,
                            $"The value ({value}) is outside the range" +
                            $" representable by a signed 8-bit integer."
                            );
                    }

                    writer.Write((sbyte)value);
                    break;

                case ComponentTypeEnum.UNSIGNED_BYTE:
                    if (float.IsNaN(value))
                    {
                        throw new ArgumentException(
                            $"The value is not a number." +
                            $" Not a number can not be represented by an unsigned 8-bit integer.",
                            nameof(value)
                            );
                    }
                    if (value < byte.MinValue || value > byte.MaxValue)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(value),
                            value,
                            $"The value ({value}) is outside the range" +
                            $" representable by an unsigned 8-bit integer."
                            );
                    }

                    writer.Write((byte)value);
                    break;

                case ComponentTypeEnum.SHORT:
                    if (float.IsNaN(value))
                    {
                        throw new ArgumentException(
                            $"The value is not a number." +
                            $" Not a number can not be represented by a signed 16-bit integer.",
                            nameof(value)
                            );
                    }
                    if (value < short.MinValue || value > short.MaxValue)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(value),
                            value,
                            $"The value ({value}) is outside the range" +
                            $" representable by a signed 16-bit integer."                            
                            );
                    }

                    writer.Write((short)value);
                    break;

                case ComponentTypeEnum.UNSIGNED_SHORT:
                    if (float.IsNaN(value))
                    {
                        throw new ArgumentException(
                            $"The value is not a number." +
                            $" Not a number can not be represented by an usigned 16-bit integer.",
                            nameof(value)
                            );
                    }
                    if (value < ushort.MinValue || value > ushort.MaxValue)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(value),
                            value,
                            $"The value ({value}) is outside the range" +
                            $" representable by an unsigned 16-bit integer."
                            );
                    }

                    writer.Write((ushort)value);
                    break;

                case ComponentTypeEnum.UNSIGNED_INT:
                    if (float.IsNaN(value))
                    {
                        throw new ArgumentException(
                            $"The value is not a number." +
                            $" Not a number can not be represented by an unsigned 32-bit integer.",
                            nameof(value)
                            );
                    }
                    if (value > FloatConstants.GreatestPreciseNoncollidingIntegerInContiguousRangeFromZero)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(value),
                            value,
                            $"The value ({value}) is outside the range" +
                            $" of precise, noncolliding integer representation."
                            );
                    }

                    if (value < uint.MinValue)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(value),
                            value,
                            $"The value ({value}) is outside the range" +
                            $" representable by an unsigned 32-bit integer."
                            );
                    }

                    writer.Write((uint)value);
                    break;

                case ComponentTypeEnum.FLOAT:
                    if (float.IsNaN(value))
                    {
                        throw new ArgumentException(
                            $"The value is not a number." +
                            $" Not a number is explicitly prohibited by the glTF specification.",
                            nameof(value)
                            );
                    }
                    if (float.IsNegativeInfinity(value))
                    {
                        throw new ArgumentException(
                            $"The value is a negative infinity." +
                            $" Negative infinity is explicitly prohibited by the glTF specification.",
                            nameof(value)
                            );
                    }
                    if (float.IsPositiveInfinity(value))
                    {
                        throw new ArgumentException(
                            $"The value is a positive infinity." +
                            $" Positive infinity is explicitly prohibited by the glTF specification.",
                            nameof(value)
                            );
                    }

                    writer.Write(value);
                    break;

                default:
                    throw new ArgumentException(
                        "Unexpected component type.",
                        nameof(componentType)
                        );
            }
        }
    }
}
