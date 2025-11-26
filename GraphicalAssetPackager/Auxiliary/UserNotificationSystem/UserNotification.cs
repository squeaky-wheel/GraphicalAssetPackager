namespace GraphicalAssetPackager.Auxiliary.UserNotificationSystem
{
    public class UserNotification : IEquatable<UserNotification>
    {
        public UserNotification(string message, bool isError)
        {
            Message = message
                ?? throw new ArgumentNullException(nameof(message));
            IsError = isError;
        }

        public string Message { get; }
        public bool IsError { get; }

        public override bool Equals(object obj)
        {
            return Equals(obj as UserNotification);
        }

        public bool Equals(UserNotification other)
        {
            return other is not null &&
                   Message == other.Message &&
                   IsError == other.IsError;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Message, IsError);
        }
    }
}
