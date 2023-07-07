using NUnit.Framework;
using StudentCRUD_Project_1.Controllers; // Replace with the appropriate namespace containing the DivisionValid method
using StudentCRUD_Project_1;
namespace UnitTesting.Tests
{
    [TestFixture]
    public class DivisionValidTests
    {
        [Test]
        public void DivisionValid_ValidDivision_ReturnsTrue()
        {
            // Arrange
            var userInput = "B";
            var sut = new Student_DetailController(); // Replace with the appropriate class name containing the DivisionValid method

            // Act
            var result = sut.DivisionValid(userInput);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void DivisionValid_InvalidDivision_ReturnsFalse()
        {
            // Arrange
            var userInput = "F";
            var sut = new Student_DetailController(); // Replace with the appropriate class name containing the DivisionValid method

            // Act
            var result = sut.DivisionValid(userInput);

            // Assert
            Assert.IsFalse(result);
        }
    }

    public class GradeValidTests
    {
        [Test]
        public void GradeValid_ValidGrade_ReturnsTrue()
        {
            // Arrange
            var userInput = "5";
            var sut = new Student_DetailController(); // Replace with the appropriate class name containing the GradeValid method

            // Act
            var result = sut.GradeValid(userInput);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void GradeValid_InvalidGrade_ReturnsFalse()
        {
            // Arrange
            var userInput = "13";
            var sut = new Student_DetailController(); // Replace with the appropriate class name containing the GradeValid method

            // Act
            var result = sut.GradeValid(userInput);

            // Assert
            Assert.IsFalse(result);
        }
    }

    public class EmailValidTests
    {
        [Test]
        public void EmailValid_ValidEmail_ReturnsTrue()
        {
            // Arrange
            var userInput = "test@example.com";
            var sut = new Student_DetailController(); // Replace with the appropriate class name containing the EmailValid method

            // Act
            var result = sut.EmailValid(userInput);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void EmailValid_InvalidEmail_ReturnsFalse()
        {
            // Arrange
            var userInput = "invalid.email";
            var sut = new Student_DetailController(); // Replace with the appropriate class name containing the EmailValid method

            // Act
            var result = sut.EmailValid(userInput);

            // Assert
            Assert.IsFalse(result);
        }
    }

    public class NameValidTests
    {
        [Test]
        public void NameValid_ValidName_ReturnsTrue()
        {
            // Arrange
            var userInput = "John";
            var sut = new Student_DetailController(); // Replace with the appropriate class name containing the NameValid method

            // Act
            var result = sut.NameValid(userInput);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void NameValid_InvalidName_ReturnsFalse()
        {
            // Arrange
            var userInput = "123";
            var sut = new Student_DetailController(); // Replace with the appropriate class name containing the NameValid method

            // Act
            var result = sut.NameValid(userInput);

            // Assert
            Assert.IsFalse(result);
        }
    }

    public class ScoreValidTests
    {
        [Test]
        public void ScoreValid_ValidScore_ReturnsTrue()
        {
            // Arrange
            int? score = 80;
            var sut = new Score_SheetController(); // Replace with the appropriate class name containing the ScoreValid method

            // Act
            var result = sut.ScoreValid(score);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void ScoreValid_ScoreOutOfRange_ReturnsFalse()
        {
            // Arrange
            int? score = 120;
            var sut = new Score_SheetController(); // Replace with the appropriate class name containing the ScoreValid method

            // Act
            var result = sut.ScoreValid(score);

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void ScoreValid_NullScore_ReturnsTrue()
        {
            // Arrange
            int? score = null;
            var sut = new Score_SheetController(); // Replace with the appropriate class name containing the ScoreValid method

            // Act
            var result = sut.ScoreValid(score);

            // Assert
            Assert.IsTrue(result);
        }
    }

    public class PasswordValidTests
    {
        [Test]
        public void PasswordValid_ValidPassword_ReturnsTrue()
        {
            // Arrange
            var userInput = "Password123!";
            var sut = new UsersController(); // Replace with the appropriate class name containing the PasswordValid method

            // Act
            var result = sut.PasswordValid(userInput);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void PasswordValid_InvalidPassword_ReturnsFalse()
        {
            // Arrange
            var userInput = "password";
            var sut = new UsersController(); // Replace with the appropriate class name containing the PasswordValid method

            // Act
            var result = sut.PasswordValid(userInput);

            // Assert
            Assert.IsFalse(result);
        }
    }
}