using System.Collections.Specialized;

namespace GraphicalAssetPackager.Auxiliary.UserNotificationSystem
{
    public interface IObservableEnumerableUserNotifications :
        INotifyCollectionChanged, IEnumerable<UserNotification>;
}
