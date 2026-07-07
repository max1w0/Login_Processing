using ValidatorsLib;
namespace Validators.Tests
{
    [TestFixture]
    public class AgeValidatorTests
    {
        [Test]
        [TestCase("25", true)]
        [TestCase("18", true)]
        [TestCase("16", false, "Age must be 18 or older")]
        [TestCase("21.5", true)]
        [TestCase("21,5", true)]
        [TestCase("17", false, "Age must be 18 or older")]
        [TestCase("17.999999999999999999", false, "Age must be 18 or older")]
        [TestCase("18.00000000000000001", true)]
        [TestCase("0", false, "Age must be 18 or older")]
        [TestCase("", false, "Age field is required")]
        [TestCase("1", false, "Age must be 18 or older")]
        [TestCase("999999999999999999999", false, "Invalid age value")]
        [TestCase("-999999999999999999999", false, "Invalid age value")]
        [TestCase("Five", false, "Please enter a valid number")]
        [TestCase("Test", false, "Please enter a valid number")]
        [TestCase("025", true)]
        [TestCase(" 25 ", true)]
        [TestCase("2 5", false, "Age must be 18 or older")]
        [TestCase("25 6", true)]
        [TestCase("25 test", true)]
        [TestCase("test 25", true)]
        [TestCase("1.2e+2", false, "Please enter a valid number")]
        [TestCase("0xba", false, "Please enter a valid number")]
        [TestCase("TRUE", false, "Please enter a valid number")]
        [TestCase("Infinity", false, "Please enter a valid number")]
        [TestCase("NaN", false, "Please enter a valid number")]

        public void ValidateAge_ReturnsCorrectResult(string ageInput, bool expectedValid, string expectedError = null)
        {
            var result = AgeValidator.Validate(ageInput);

            Assert.AreEqual(expectedValid, result.IsValid);

            if (!expectedValid && expectedError != null)
            {
                Assert.Contains(expectedError, result.Errors);
            }
        }

        [Test]
        public void ValidateAge_NotRequired_EmptyInput_ReturnsValid()
        {
            var result = AgeValidator.Validate("", false);
            Assert.IsTrue(result.IsValid);
        }
    }
}
