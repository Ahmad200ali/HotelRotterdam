namespace UnitTests;

[TestClass]
public sealed class LoginTests
{
    [DataTestMethod]
    [DataRow("kevin@kevin.nl", "kevin")]
    public void Login_WithValidCredentials_ReturnsMatchingAccount(string email, string password)
    {
        // Arrange
        var userLogic = new UserLogic();

        // Act
        var user = userLogic.CheckLogin(email, password);

        // Assert
        Assert.IsNotNull(user);
        Assert.AreEqual(email, user.EmailAddress);
        Assert.AreEqual(password, user.Password);
    }

    [DataTestMethod]
    [DataRow("kevin@kevin.nl", "wrong")] // Existing email, wrong password
    [DataRow("wrong1", "kevin")] // Unknown email
    [DataRow("wrong2", "wrong")] // Unknown email and wrong password
    [DataRow("", "")] // Empty credentials
    [DataRow(null, null)] // Null credentials
    public void Login_WithInvalidCredentials_ReturnsNoAccount(string? email, string? password)
    {
        // Arrange
        var userLogic = new UserLogic();

        // Act
        var user = userLogic.CheckLogin(email!, password!);

        // Assert
        Assert.IsNull(user);
    }
}
