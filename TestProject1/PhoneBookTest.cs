using Phonebook;

namespace PhonebookTest
{
  public class PhoneBookTest
  {
    [Test]
    public void Add_NewSubscriber_SubscriberSuccessfullyAdded()
    {
      //Arrange
      var phonebook = new Phonebook.Phonebook();
      var phoneNumber = new PhoneNumber("12345", PhoneNumberType.Personal);
      List<PhoneNumber> subscriberNumbers = new List<PhoneNumber> { phoneNumber };
      Subscriber newSubscriber = new Subscriber("∆мых", subscriberNumbers);


      //Act
      phonebook.AddSubscriber(newSubscriber);
      var actualSubscriber = phonebook.GetSubscriber(newSubscriber.Id);

      //Asssert
      Assert.That(actualSubscriber, Is.EqualTo(newSubscriber));
    }
    
    [Test]
    public void Get_AllSubscribers_SuccessfulyGot()
    {
      //Arrange
      var phonebook = new Phonebook.Phonebook();
      var phoneNumber = new PhoneNumber("12345", PhoneNumberType.Personal);
      List<PhoneNumber> firstSubscriberNumbers = new List<PhoneNumber> { phoneNumber };
      Subscriber firstSubscriber = new Subscriber("∆мых", firstSubscriberNumbers);

      phoneNumber = new PhoneNumber("55555", PhoneNumberType.Work);
      List<PhoneNumber> secondSubscriberNumbers = new List<PhoneNumber> { phoneNumber };
      Subscriber secondSubscriber = new Subscriber("„мых", secondSubscriberNumbers);
      phonebook.AddSubscriber(firstSubscriber);
      phonebook.AddSubscriber(secondSubscriber);
      List<Subscriber> expectedSubscribers = new List<Subscriber> { firstSubscriber, secondSubscriber };

      //Act
      var actualSubscribers = phonebook.GetAll();

      //Assert
      Assert.That(actualSubscribers, Is.EqualTo(expectedSubscribers));
    }

    [Test]
    public void Get_SubscriberById_SubscriberSuccessfullyGot()
    {
      //Arrange
      var phonebook = new Phonebook.Phonebook();
      var phoneNumber = new PhoneNumber("12345", PhoneNumberType.Personal);
      List<PhoneNumber> firstSubscriberNumbers = new List<PhoneNumber> { phoneNumber };
      Subscriber firstSubscriber = new Subscriber("∆мых", firstSubscriberNumbers);

      phoneNumber = new PhoneNumber("55555", PhoneNumberType.Work);
      List<PhoneNumber> secondSubscriberNumbers = new List<PhoneNumber> { phoneNumber };
      Subscriber secondSubscriber = new Subscriber("„мых", secondSubscriberNumbers);

      phonebook.AddSubscriber(firstSubscriber);
      phonebook.AddSubscriber(secondSubscriber);

      //Act
      var expectedSubscriber = firstSubscriber;
      var actualSubscriber = phonebook.GetSubscriber(firstSubscriber.Id);

      //Assert
      Assert.That(actualSubscriber, Is.EqualTo(expectedSubscriber));
    }

    [Test]
    public void Rename_Subscriber_SubscriberSuccessfullyRenamed()
    {
      //Arrange
      var phonebook = new Phonebook.Phonebook();
      var phoneNumber = new PhoneNumber("12345", PhoneNumberType.Personal);
      List<PhoneNumber> numberSubscriber = new List<PhoneNumber> { phoneNumber };
      Subscriber subscriberForRename = new Subscriber("∆мых", numberSubscriber);
      string newNameForSubscriber = "∆мых2";
      phonebook.AddSubscriber(subscriberForRename);

      //Act
      Subscriber expectedSubscriber = new Subscriber(newNameForSubscriber, numberSubscriber);
      phonebook.RenameSubscriber(subscriberForRename, newNameForSubscriber);
      var actualSubscriber = phonebook.GetSubscriber(subscriberForRename.Id);


      //Assert
      Assert.That(actualSubscriber.Name, Is.EqualTo(expectedSubscriber.Name));
    }
  
    [Test]
    public void Update_Subscriber_SubscriberSuccessfullyUpdated()
    {
      //Arrange
      var phonebook = new Phonebook.Phonebook();
      var phoneNumber = new PhoneNumber("12345", PhoneNumberType.Personal);
      List<PhoneNumber> firstSubscriberNumbers = new List<PhoneNumber> { phoneNumber };
      Subscriber firstSubscriber = new Subscriber("∆мых", firstSubscriberNumbers);

      phoneNumber = new PhoneNumber("55555", PhoneNumberType.Work);
      List<PhoneNumber> secondSubscriberNumbers = new List<PhoneNumber> { phoneNumber };
      Subscriber secondSubscriber = new Subscriber("„мых", secondSubscriberNumbers);

      phoneNumber = new PhoneNumber("55555", PhoneNumberType.Work);
      List<PhoneNumber> newSubscriberNumbers = new List<PhoneNumber> { phoneNumber };
      Subscriber newSubscriber = new Subscriber("’ых", newSubscriberNumbers);
      Guid newSubscriberId = newSubscriber.Id;

      phonebook.AddSubscriber(firstSubscriber);
      phonebook.AddSubscriber(secondSubscriber);

      //Act
      phonebook.UpdateSubscriber(firstSubscriber, newSubscriber);
      var actualSubscriber = phonebook.GetSubscriber(newSubscriberId);

      //Assert
      Assert.Multiple(() =>
       {
         Assert.That(actualSubscriber.Id, Is.EqualTo(newSubscriber.Id));
         Assert.That(actualSubscriber.Name, Is.EqualTo(newSubscriber.Name));
         Assert.That(actualSubscriber.PhoneNumbers, Is.EqualTo(newSubscriber.PhoneNumbers));
       });
    }

    [Test]
    public void Delete_Subscriber_SubscriberSuccessfullyDeleted()
    {
      //Arrange
      var phonebook = new Phonebook.Phonebook();
      var phoneNumber = new PhoneNumber("12345", PhoneNumberType.Personal);
      List<PhoneNumber> subscruberForDeleteNumbers = new List<PhoneNumber> { phoneNumber };
      Subscriber subscriberForDelete = new Subscriber("∆мых", subscruberForDeleteNumbers);
      phonebook.AddSubscriber(subscriberForDelete);
      Guid subscriberForDeleteId = subscriberForDelete.Id;

      //Act
      phonebook.DeleteSubscriber(subscriberForDelete);
      var subscribers = phonebook.GetAll();

      //Assert
      Assert.That(subscribers, Is.Empty);
    }

    [Test]
    public void AddNumber_Subscriber_NumberSuccessfullyAdded()
    {
      //Arrange
      var phonebook = new Phonebook.Phonebook();
      var phoneNumber = new PhoneNumber("12345", PhoneNumberType.Personal);
      List<PhoneNumber> subscruberNumbers = new List<PhoneNumber> { phoneNumber };
      Subscriber subscriberForAddNumber = new Subscriber("∆мых", subscruberNumbers);
      phonebook.AddSubscriber(subscriberForAddNumber);
      var newPhoneNumber = new PhoneNumber("55555", PhoneNumberType.Work); 

      //Act
      phonebook.AddNumberToSubscriber(subscriberForAddNumber, newPhoneNumber);
      var actualSubscriber = phonebook.GetSubscriber(subscriberForAddNumber.Id);

      //Assert
      Assert.That(actualSubscriber.PhoneNumbers, Does.Contain(newPhoneNumber));
    }
  }
}