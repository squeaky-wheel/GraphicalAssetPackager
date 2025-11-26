namespace GraphicalAssetPackager.Auxiliary.UserNotificationSystem
{
    public interface IUserNotifier
    {
        void NotifyError(string message);
        void NotifyInformation(string message);
    }
}