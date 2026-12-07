using System.Text.Json;
using API.Serialization;

namespace API.Controllers.Tests
{
    [TestClass]
    public class MinutePrecisionDateTimeConverterTests
    {
        [TestMethod]
        public void WritesDateTimeWithoutSeconds()
        {
            var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            options.Converters.Add(new MinutePrecisionDateTimeConverter());
            var value = new DateTime(2043, 2, 22, 9, 0, 0);

            var json = JsonSerializer.Serialize(value, options);

            Assert.AreEqual("\"2043-02-22T09:00\"", json);
        }

        [TestMethod]
        public void ReadsDateTimeWithMinutePrecision()
        {
            var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            options.Converters.Add(new MinutePrecisionDateTimeConverter());

            var value = JsonSerializer.Deserialize<DateTime>("\"2043-02-22T09:00\"", options);

            Assert.AreEqual(new DateTime(2043, 2, 22, 9, 0, 0), value);
        }
    }
}
