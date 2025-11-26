using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Tests.Auxiliary;
using System.Collections.Specialized;

namespace GraphicalAssetPackager.Tests.AuxiliaryTests.UserNotificationSystemTests
{
    public class UserNotificationQueueTests
    {
        /* Some tests in this file will assert both generic and nongeneric enumerators at the same time.    */
        /* This is done to ensure consistency of enumeration implementations.                               */
        /*                                                                                                  */
        /* Generic GetEnumerator() assertion example:                                                       */
        /* Assert.Equal(expected, actual);                                                                  */
        /*                                                                                                  */
        /* Nongeneric GetEnumerator() assertion example:                                                    */
        /* NongenericEnumerableAssert.Equal(expected, actual);                                              */

        private int collectionChangedRaisedTimes;
        private NotifyCollectionChangedEventArgs latestCollectionChangedEventArgs;

        public UserNotificationQueueTests()
        {
            collectionChangedRaisedTimes = 0;
            latestCollectionChangedEventArgs = null;
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-1007)]
        [InlineData(int.MinValue)]
        [InlineData(0)]
        public void ConstructorMustThrowOutOfRangeWhenCapacityIsLessThanOne(int capacity)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new UserNotificationQueue(capacity)
                );
        }

        [Theory]
        [InlineData("A")]
        [InlineData("message")]
        [InlineData("")]
        [InlineData("    trim test  ")]
        [InlineData("   ")]
        public void NotifyInformationMustEnqueueANotificationWithTheMessageThatIsNotAnError(string message)
        {
            var sut = new UserNotificationQueue(1);
            sut.NotifyInformation(message);

            var expected = new UserNotification(message, false);
            var actual = sut.First();

            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("3489")]
        [InlineData("An error")]
        [InlineData("")]
        [InlineData("    trim test  ")]
        [InlineData("   ")]
        public void NotifyErrorMustEnqueueANotificationWithTheMessageThatIsAnError(string message)
        {
            var sut = new UserNotificationQueue(1);
            sut.NotifyInformation(message);

            var expected = new UserNotification(message, false);
            var actual = sut.First();

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void EnumeratorMustEnumerateOnlyTheLastFiveNotificationsWhenCapacityIsFiveAndSixAreEnqueued()
        {
            var messages = new string[] { "1", "2", "3", "4", "5", "6" };

            var sut = new UserNotificationQueue(5);

            foreach(var message in messages)
            {
                sut.NotifyInformation(message);
            }

            var expected = messages.Select(m => new UserNotification(m, false)).TakeLast(5);
            var actual = sut;

            Assert.Equal(expected, actual);
            NongenericEnumerableAssert.Equal(expected, actual);
        }

        [Fact]
        public void EnumeratorMustEnumerateOnlyTwoNotificationsWhenCapacityIsFiveAndTwoAreEnqueued()
        {
            var messages = new string[] { "1", "2" };

            var sut = new UserNotificationQueue(5);

            foreach (var message in messages)
            {
                sut.NotifyInformation(message);
            }

            var expected = messages.Select(m => new UserNotification(m, false));
            var actual = sut;

            Assert.Equal(expected, actual);
            NongenericEnumerableAssert.Equal(expected, actual);
        }

        [Fact]
        public void EnumeratorMustEnumerateInterleavedErrorAndInformationNotificationsInOrderOfSubmission()
        {
            var userNotifications = new UserNotification[]
            {
                new UserNotification("1", false),
                new UserNotification("2", true),
                new UserNotification("3", true),
                new UserNotification("4", false),
                new UserNotification("5", true),
                new UserNotification("6", false),
            };

            var sut = new UserNotificationQueue(userNotifications.Length);

            foreach (var userNotification in userNotifications)
                if (userNotification.IsError)
                    sut.NotifyError(userNotification.Message);
                else
                    sut.NotifyInformation(userNotification.Message);

            var expected = userNotifications;
            var actual = sut;

            Assert.Equal(expected, actual);
            NongenericEnumerableAssert.Equal(expected, actual);
        }

        [Fact]
        public void NotifyInformationMustRaiseOneCollectionChangedAddWhenEnqueingUnderQueueCapacityLimit()
        {
            var userNotification = new UserNotification("Enqueue this.", false);

            var sut = new UserNotificationQueue(1);

            sut.CollectionChanged += OnCollectionChanged;

            try
            {
                sut.NotifyInformation(userNotification.Message);

                Assert.Equal(1, collectionChangedRaisedTimes);

                var expected = NotifyCollectionChangedAction.Add;
                var actual = latestCollectionChangedEventArgs.Action;

                Assert.Equal(expected, actual);
            }
            finally
            {
                sut.CollectionChanged -= OnCollectionChanged;
            }
        }

        [Fact]
        public void NotifyErrorMustRaiseOneCollectionChangedAddWhenEnqueingUnderQueueCapacityLimit()
        {
            var userNotification = new UserNotification("Enqueue this.", true);

            var sut = new UserNotificationQueue(1);

            sut.CollectionChanged += OnCollectionChanged;

            try
            {
                sut.NotifyError(userNotification.Message);

                Assert.Equal(1, collectionChangedRaisedTimes);

                var expected = NotifyCollectionChangedAction.Add;
                var actual = latestCollectionChangedEventArgs.Action;

                Assert.Equal(expected, actual);
            }
            finally
            {
                sut.CollectionChanged -= OnCollectionChanged;
            }
        }

        [Fact]
        public void NotifyInformationMustPassEnqueuedNotificationInRaiseCollectionChangedAdd()
        {
            var userNotification = new UserNotification("Enqueue this.", false);

            var sut = new UserNotificationQueue(1);

            sut.CollectionChanged += OnCollectionChanged;

            try
            {
                sut.NotifyInformation(userNotification.Message);

                Assert.Single(latestCollectionChangedEventArgs.NewItems);

                var expected = userNotification;
                var actual = latestCollectionChangedEventArgs.NewItems[0];

                Assert.Equal(expected, actual);
            }
            finally
            {
                sut.CollectionChanged -= OnCollectionChanged;
            }
        }

        [Fact]
        public void NotifyErrorMustPassEnqueuedNotificationInRaiseCollectionChangedAdd()
        {
            var userNotification = new UserNotification("Enqueue this.", true);

            var sut = new UserNotificationQueue(1);

            sut.CollectionChanged += OnCollectionChanged;

            try
            {
                sut.NotifyError(userNotification.Message);

                Assert.Single(latestCollectionChangedEventArgs.NewItems);

                var expected = userNotification;
                var actual = latestCollectionChangedEventArgs.NewItems[0];

                Assert.Equal(expected, actual);
            }
            finally
            {
                sut.CollectionChanged -= OnCollectionChanged;
            }
        }

        [Fact]
        public void NotifyInformationMustRaiseOneCollectionChangedReplaceWhenEnqueinAtQueueCapacityLimit()
        {
            var userNotification = new UserNotification("Enqueue this.", false);

            var sut = new UserNotificationQueue(1);

            sut.NotifyInformation("Getting the queue to its' capacity limit.");

            sut.CollectionChanged += OnCollectionChanged;

            try
            {
                sut.NotifyInformation(userNotification.Message);

                Assert.Equal(1, collectionChangedRaisedTimes);

                var expected = NotifyCollectionChangedAction.Replace;
                var actual = latestCollectionChangedEventArgs.Action;

                Assert.Equal(expected, actual);
            }
            finally
            {
                sut.CollectionChanged -= OnCollectionChanged;
            }
        }

        [Fact]
        public void NotifyErrorMustRaiseOneCollectionChangedReplaceWhenEnqueinAtQueueCapacityLimit()
        {
            var userNotification = new UserNotification("Enqueue this.", true);

            var sut = new UserNotificationQueue(1);

            sut.NotifyError("Getting the queue to its' capacity limit.");

            sut.CollectionChanged += OnCollectionChanged;

            try
            {
                sut.NotifyError(userNotification.Message);

                Assert.Equal(1, collectionChangedRaisedTimes);

                var expected = NotifyCollectionChangedAction.Replace;
                var actual = latestCollectionChangedEventArgs.Action;

                Assert.Equal(expected, actual);
            }
            finally
            {
                sut.CollectionChanged -= OnCollectionChanged;
            }
        }

        [Fact]
        public void NotifyInformationMustPassEnqueuedAndDequeuedNotificationsInRaiseCollectionChangedReplace()
        {
            var oldNotification = new UserNotification("Old message.", false);
            var newNotification = new UserNotification("New message.", false);

            var sut = new UserNotificationQueue(1);

            sut.NotifyInformation(oldNotification.Message); /* The queue is now at its' capacity limit. */

            sut.CollectionChanged += OnCollectionChanged;

            try
            {
                sut.NotifyInformation(newNotification.Message);

                /* Old notification. */
                Assert.Single(latestCollectionChangedEventArgs.OldItems);
                Assert.Equal(oldNotification, latestCollectionChangedEventArgs.OldItems[0]);

                /* New notification. */
                Assert.Single(latestCollectionChangedEventArgs.NewItems);
                Assert.Equal(newNotification, latestCollectionChangedEventArgs.NewItems[0]);
            }
            finally
            {
                sut.CollectionChanged -= OnCollectionChanged;
            }
        }

        [Fact]
        public void NotifyErrorMustPassEnqueuedAndDequeuedNotificationsInRaiseCollectionChangedReplace()
        {
            var oldNotification = new UserNotification("Old message.", true);
            var newNotification = new UserNotification("New message.", true);

            var sut = new UserNotificationQueue(1);

            sut.NotifyError(oldNotification.Message); /* The queue is now at its' capacity limit. */

            sut.CollectionChanged += OnCollectionChanged;

            try
            {
                sut.NotifyError(newNotification.Message);

                /* Old notification. */
                Assert.Single(latestCollectionChangedEventArgs.OldItems);
                Assert.Equal(oldNotification, latestCollectionChangedEventArgs.OldItems[0]);

                /* New notification. */
                Assert.Single(latestCollectionChangedEventArgs.NewItems);
                Assert.Equal(newNotification, latestCollectionChangedEventArgs.NewItems[0]);
            }
            finally
            {
                sut.CollectionChanged -= OnCollectionChanged;
            }
        }

        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            collectionChangedRaisedTimes++;
            latestCollectionChangedEventArgs = e;
        }
    }
}
