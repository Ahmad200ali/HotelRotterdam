namespace UnitTests;

[TestClass]
public sealed class RegisterTests
{
    private const string TestPhoneNumber = "0612345678";
    private const string TestDateOfBirth = "01-01-2000";

    [DataTestMethod]
    [DataRow("Emma Wilson", "emma.wilson.registertest@test.com", "EmmaPass1")]
    [DataRow("Liam Brown", "liam.brown.registertest@test.com", "Liam123Pass")]
    [DataRow("Olivia Taylor", "olivia.taylor.registertest@example.com", "OliviaPass9")]
    [DataRow("Noah Anderson", "noah.anderson.registertest@test.com", "NoahPass7")]
    public void Register_NewUser_ShouldCreateUser(string fullName, string email, string password)
    {
        var userLogic = new UserLogic();
        var userAccess = new UserAccess();
        DeleteExistingTestUser(userAccess, email);

        try
        {
            bool result = userLogic.Register(email, password, fullName, TestPhoneNumber, TestDateOfBirth);

            Assert.IsTrue(result);
            var user = userLogic.CheckLogin(email, password);
            Assert.IsNotNull(user);
            Assert.AreEqual(fullName, user.FullName);
        }
        finally
        {
            DeleteExistingTestUser(userAccess, email);
        }
    }

    [DataTestMethod]
    [DataRow("jan.registertest@test.com", "Password1")]
    [DataRow("emma.wilson.registertest@test.com", "EmmaPass1")]
    public void Register_ExistingUser_ShouldFail(string email, string password)
    {
        var userLogic = new UserLogic();
        var userAccess = new UserAccess();
        DeleteExistingTestUser(userAccess, email);

        try
        {
            Assert.IsTrue(userLogic.Register(email, password, "Existing User", TestPhoneNumber, TestDateOfBirth));

            bool result = userLogic.Register(email, password, "Another User", TestPhoneNumber, TestDateOfBirth);

            Assert.IsFalse(result);
        }
        finally
        {
            DeleteExistingTestUser(userAccess, email);
        }
    }

    [DataTestMethod]
    [DataRow("Sophia Martinez", "sophia.martinez.registertest@test.com", "Sophia123Pass")]
    [DataRow("Jackson Lee", "jackson.lee.registertest@test.com", "JacksonPass9")]
    [DataRow("Isabella Harris", "isabella.harris.registertest@example.com", "IsabellaPass7")]
    public void Register_ValidPassword_ShouldSucceed(string fullName, string email, string password)
    {
        var userLogic = new UserLogic();
        var userAccess = new UserAccess();
        DeleteExistingTestUser(userAccess, email);

        try
        {
            bool result = userLogic.Register(email, password, fullName, TestPhoneNumber, TestDateOfBirth);

            Assert.IsTrue(result);
        }
        finally
        {
            DeleteExistingTestUser(userAccess, email);
        }
    }

    private static void DeleteExistingTestUser(UserAccess userAccess, string email)
    {
        var user = userAccess.GetByEmail(email);
        if (user != null)
        {
            userAccess.Delete(user);
        }
    }
}
