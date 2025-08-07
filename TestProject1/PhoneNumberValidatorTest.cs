using Phonebook;

namespace PhoneBookTest;

public class PhoneNumberValidatorTest
{
    [Test]
    public void Test1()
    {
      //Arrange
      //var validator = new Phonebook.PhoneNumberValidator();
      var phoneNumber = new PhoneNumber("5555", PhoneNumberType.Personal);
      List<PhoneNumber> subscriberNumbers = new List<PhoneNumber> { phoneNumber };

      //Act
      Phonebook.PhoneNumberValidator.ValidateList(subscriberNumbers);

    //Assert
    Assert.Pass("Метод выполнил работу");
    }
}
