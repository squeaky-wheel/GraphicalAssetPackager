namespace GraphicalAssetPackager.Constants
{
    public static class FloatConstants
    {
        /// <summary>
        /// The greatest integral number within the range [0, n]
        /// in which the numbers can be represented precisely and without collision
        /// when declared as <see cref="float"/>
        /// </summary>
        public const float GreatestPreciseNoncollidingIntegerInContiguousRangeFromZero =
            16777215.0F; /* (2^24) - 1 */
    }
}
