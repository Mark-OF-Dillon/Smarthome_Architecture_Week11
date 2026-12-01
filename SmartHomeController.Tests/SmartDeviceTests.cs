namespace SmartHomeController.Tests
{
    public class SmartDeviceTests
    {
        [Fact]
        public void Constructor_SetsIDAndStatus()
        {
            // Arrange and Act 
            SmartDevice device = new SmartDevice(7, "Hall Lamp", true);

            // Assert 
            Assert.Equal(7, device.DeviceID);
            Assert.Equal("Hall Lamp", device.DeviceName);
            Assert.True(device.Status);
        }

        [Fact]
        public void TurnOn_TurnOff_SetStatusToTrue()
        {
            // Arrange 
            SmartDevice device = new SmartDevice(1, "Lamp", false);

            // Act
            device.TurnOn();

            // Assert
            Assert.True(device.Status);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void TurnOn_FromEitherState_EndsOn(bool startsOn)
        {
            // Arrange
            SmartDevice device = new SmartDevice(1, "Lamp", startsOn);

            // Act
            device.TurnOn();

            // Assert
            Assert.True(device.Status);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(int.MinValue)]
        public void Constructor_IDBelowMinValue_Throw(int id)
        {
            // Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new SmartDevice(id, "Lamp", true));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(int.MaxValue)]
        public void Constructor_IDAboveMaxValue_Throw(int id)
        {
            // Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new SmartDevice(id, "Lamp", true));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(31)]
        public void Constructor_NameLengthOutOfRange_Throws(int length)
        {
            // Arrange and Act
            string name = new string('a', length);

            // Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new SmartDevice(1, name, true));
        }


    }
}
