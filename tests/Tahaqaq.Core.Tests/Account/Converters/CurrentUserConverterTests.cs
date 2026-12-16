using System.Security.Claims;
using Tahaqaq.Core.Account.Converters;

namespace Tahaqaq.Core.Tests.Account.Converters;

/// <summary>Proves the caller is read correctly from a Keycloak ticket, keeping only Tahaqaq roles.</summary>
[TestClass]
public sealed class CurrentUserConverterTests
{
    /// <summary>A real-shaped admin ticket: Keycloak's built-in roles are dropped, ours are kept and sorted.</summary>
    [TestMethod]
    public void ToCurrentUserModel_AdminTicket_KeepsOnlyTahaqaqRoles()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim("sub", "5f1c2a"),
            new Claim("name", "Dev Admin"),
            new Claim("email", "admin@tahaqaq.local"),
            new Claim("roles", "offline_access"),
            new Claim("roles", "user"),
            new Claim("roles", "admin"),
            new Claim("roles", "uma_authorization"),
        ], "test"));

        var model = CurrentUserConverter.ToCurrentUserModel(user);

        Assert.AreEqual("5f1c2a", model.Id);
        Assert.AreEqual("Dev Admin", model.Name);
        Assert.AreEqual("admin@tahaqaq.local", model.Email);
        CollectionAssert.AreEqual(new[] { "admin", "user" }, model.Roles.ToArray());
    }

    /// <summary>No display name in the ticket: the user name is shown instead.</summary>
    [TestMethod]
    public void ToCurrentUserModel_NoName_UsesUserName()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim("sub", "77"),
            new Claim("preferred_username", "reader"),
        ], "test"));

        var model = CurrentUserConverter.ToCurrentUserModel(user);

        Assert.AreEqual("reader", model.Name);
        Assert.AreEqual(string.Empty, model.Email);
        Assert.AreEqual(0, model.Roles.Count);
    }
}
