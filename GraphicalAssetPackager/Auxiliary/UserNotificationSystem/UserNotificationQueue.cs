using System.Collections;
using System.Collections.Specialized;

namespace GraphicalAssetPackager.Auxiliary.UserNotificationSystem
{
    public class UserNotificationQueue :
        IUserNotifier, IObservableEnumerableUserNotifications
    {
        private readonly UserNotification[] queue;
        private int size = 0;
        private int backIndex = 0;

        public UserNotificationQueue(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(
                    $"The capacity ({capacity}) is negative." +
                    $" Specification of negative capacity is not allowed.",
                    nameof(capacity)
                    );
            }

            if (capacity == 0)
            {
                throw new ArgumentOutOfRangeException(
                    $"The capacity is zero." +
                    $" Setting the capacity to 0 would cause the data structure to" +
                    $" not have the capacity to contain even a single element." +
                    $" There can be no queue without space for potential elements.",
                    nameof(capacity)
                    );
            }

            queue = new UserNotification[capacity];
        }

        public event NotifyCollectionChangedEventHandler CollectionChanged;

        public IEnumerator<UserNotification> GetEnumerator()
        {
            int enumerationBackIndex = backIndex;

            for (int i = 0; i < size; i++)
            {
                if (enumerationBackIndex == size)
                {
                    enumerationBackIndex = 0;
                }

                yield return queue[enumerationBackIndex++];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void NotifyError(string message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            Enqueue(new UserNotification(message, true));
        }

        public void NotifyInformation(string message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            Enqueue(new UserNotification(message, false));
        }

        private void Enqueue(UserNotification userNotification)
        {
            if (queue.Length > size)
            {
                queue[backIndex++] = userNotification;
                size++;

                this.CollectionChanged?.Invoke(
                    this,
                    new NotifyCollectionChangedEventArgs(
                        NotifyCollectionChangedAction.Add,
                        userNotification
                        )
                    );

                return;
            }

            /*      Assume capacity of 3    */
            /*  ...[ ] => [ ][ ][ ] => [... */
            /*    Indices: 2  1  0          */
            /* Back index:       x          */
            /* Back index:    x             */
            /* Back index: x                */
            /* Back index:       x          */
            /* Back index:    x             */
            /* Back index: x                */

            if (backIndex == size)
            {
                backIndex = 0;
            }
            var displacedNotification = queue[backIndex];
            queue[backIndex++] = userNotification;

            this.CollectionChanged?.Invoke(
                this,
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Replace,
                    userNotification,
                    displacedNotification
                    )
            );
        }
    }
}
