using System.Collections;

namespace GraphicalAssetPackager.Tests.Auxiliary
{
    public static class NongenericEnumerableAssert
    {
        public static void Equal(IEnumerable expected,  IEnumerable actual)
        {
            var mismatchPositions = new List<ulong>();

            var actualEnumerator = actual.GetEnumerator();
            var expectedEnumerator = expected.GetEnumerator();

            ulong position = 0;
            while (true)
            {
                if (position == ulong.MaxValue)
                {
                    throw new NotSupportedException(
                        $"Reached the comparison position limit (64-bit unsigned integers' upper boundary)."
                        );
                }

                var moreExpectedElements = expectedEnumerator.MoveNext();
                var moreActualElements = actualEnumerator.MoveNext();

                if (!moreExpectedElements && !moreActualElements)
                {
                    break;
                }

                if (moreExpectedElements ^ moreActualElements)
                {
                    mismatchPositions.Add(position);
                    break;
                }

                if (!expectedEnumerator.Current.Equals(actualEnumerator.Current))
                {
                    mismatchPositions.Add(position);
                }

                position++;
            }

            if (mismatchPositions.Any())
            {
                var flattenedListOfMismatchingPositions =
                    string.Join(
                        ", ",
                        mismatchPositions.Select(p => $"[{p}]")
                        );

                throw new Exception(
                    $"The enumerables differ at the following positions:" +
                    $" ({flattenedListOfMismatchingPositions})"
                    );
            }
        }
    }
}
