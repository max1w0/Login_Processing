using ValidatorsLib;
namespace Validators.Tests
{
    [TestFixture]
    public class PasswordValidatorTests
    {
        [Test]
        [TestCase("ASDqwe123$", true)]
        [TestCase("Aq1$", false)]
        [TestCase("ASqw12$$", true)]
        [TestCase("ASDqwe123$ASDqwe123$ASDqwe123$", false)]
        [TestCase("ASDqwe1$", true)]
        [TestCase("ASDqweASD$", false)]
        [TestCase("Aqwe123$", true)]
        [TestCase("ASDqwe123", false)]
        [TestCase("Aqwe123$", true)]
        [TestCase("asdqwe123$", false)]
        [TestCase("ASDq123$", true)]
        [TestCase("ASDQWE123$", false)]
        public void ValidatePassword_ReturnsCorrectResult(string password, bool expected)
        {
            var result = PasswordValidator.Validate(password);
            Assert.AreEqual(expected, result.IsValid);
        }

        [Test]
        public void ValidatePassword_WithCustomLength_WorksCorrectly()
        {
            var result = PasswordValidator.Validate("A1$bcdef");
            Assert.IsTrue(result.IsValid,
                "Should pass: password 'A1$bcdef' (8 characters)");

            var resultSecond = PasswordValidator.Validate("A1$bcd");
            Assert.IsFalse(resultSecond.IsValid,
                "Should fail: password 'A1$bcd' (7 characters) - below minimum length");

            var resultThird = PasswordValidator.Validate("A1$bcdefghijk12345678");
            Assert.IsTrue(resultThird.IsValid,
                "Should pass: password 'A1$bcdefghijk12345678' (20 characters)");

            var resultFourth = PasswordValidator.Validate("A1$bcdefghijk123456789");
            Assert.IsFalse(resultFourth.IsValid,
                "Should fail: password 'A1$bcdefghijk123456789' (21 characters) - exceeds maximum length");

            var resultFifth = PasswordValidator.Validate("A1$bc", 5, 15);
            Assert.IsTrue(resultFifth.IsValid,
                "Should pass: password 'A1$bc' (5 characters) with minLength=5");

            var resultSixth = PasswordValidator.Validate("A1$bcdefghijk123", 5, 15);
            Assert.IsTrue(resultSixth.IsValid,
                "Should pass: password 'A1$bcdefghijk123' (15 characters) with maxLength=15");

            var resultSeventh = PasswordValidator.Validate("A1$bcdefghijk1234", 5, 15);
            Assert.IsFalse(resultSeventh.IsValid,
                "Should fail: password 'A1$bcdefghijk1234' (16 characters) with maxLength=15");
        }

        [Test]
        public void ValidatePassword_WithCustomSpecialChars_WorksCorrectly()
        {
            var result = PasswordValidator.Validate("A1a0", 3, 10, "0");
            Assert.IsTrue(result.IsValid,
                "Should pass with custom special character '0'");

            var resultSecond = PasswordValidator.Validate("A1a0", 3, 20);
            Assert.IsFalse(resultSecond.IsValid,
                "Should fail without custom special character specified");

            var resultThird = PasswordValidator.Validate("A1a@", 3, 20, "@!");
            Assert.IsTrue(resultThird.IsValid,
                "Should pass with custom special characters '@!'");
        }

        [Test]
        public void ValidatePassword_ReturnsCorrectErrorMessages()
        {
            string password = "abc";
            var result = PasswordValidator.Validate(password);
            Assert.IsFalse(result.IsValid);

            Assert.Contains("Minimum 8 characters required", result.Errors);
            Assert.Contains("At least one digit is required", result.Errors);
            Assert.Contains("Special character required: #$%^&_", result.Errors);
            Assert.Contains("Uppercase letter required", result.Errors);
            Assert.That(result.Errors, Has.No.Member("Lowercase letter required"));
        }
    }
}