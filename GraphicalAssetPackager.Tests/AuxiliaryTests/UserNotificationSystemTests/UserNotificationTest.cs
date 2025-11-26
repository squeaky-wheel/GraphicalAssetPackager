using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;

namespace GraphicalAssetPackager.Tests.AuxiliaryTests.UserNotificationSystemTests
{
    public class UserNotificationTest
    {
        [Fact]
        public void ConstructorMustThrowArgNullWhenMessageIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new UserNotification(null, true)
                );
        }

        [Theory]
        [InlineData("Message")]
        [InlineData("message")]
        [InlineData(nameof(MessageMustReturnMessageAsPassedToConstructor))]
        [InlineData("")]
        [InlineData("  ")]
        public void MessageMustReturnMessageAsPassedToConstructor(string expected)
        {
            var sut = new UserNotification(expected, false);

            var actual = sut.Message;

            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void IsErrorMustReturnIsErrorAsPassedToConstructor(bool expected)
        {
            var sut = new UserNotification("Message", expected);

            var actual = sut.IsError;

            Assert.Equal(expected, actual);
        }
    }
}
