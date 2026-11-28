using System.Reflection;
using BraSurr.Controllers;
using BraSurr.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BraSurr;

// Kollar att metoderna har rätt skydd: rätt roll och bara POST för det som ändrar något.
[TestClass]
public sealed class SecurityTests
{
    private static MethodInfo Method(Type controller, string name) => controller.GetMethod(name)!;

    [TestMethod]
    [DataRow(typeof(SubjectController), "Delete")]
    [DataRow(typeof(SubjectController), "TogglePin")]
    [DataRow(typeof(SubjectController), "ToggleLock")]
    [DataRow(typeof(ReplyController), "Delete")]
    [DataRow(typeof(ModerationController), "Handle")]
    public void Moderation_RequiresStaffAndPost(Type controller, string action)
    {
        var method = Method(controller, action);

        Assert.AreEqual(Roles.Staff, method.GetCustomAttribute<AuthorizeAttribute>()?.Roles);
        Assert.IsNotNull(method.GetCustomAttribute<HttpPostAttribute>());
    }

    [TestMethod]
    [DataRow(typeof(CategoryController), "Create")]
    [DataRow(typeof(CategoryController), "Delete")]
    [DataRow(typeof(MemberController), "ToggleModerator")]
    public void AdminActions_RequireAdminAndPost(Type controller, string action)
    {
        var method = Method(controller, action);

        Assert.AreEqual(Roles.Admin, method.GetCustomAttribute<AuthorizeAttribute>()?.Roles);
        Assert.IsNotNull(method.GetCustomAttribute<HttpPostAttribute>());
    }

    [TestMethod]
    [DataRow(typeof(SubjectController), "Create")]
    [DataRow(typeof(ReplyController), "Create")]
    [DataRow(typeof(ModerationController), "Report")]
    public void Writing_RequiresLogin(Type controller, string action)
    {
        Assert.IsNotNull(Method(controller, action).GetCustomAttribute<AuthorizeAttribute>());
    }

    [TestMethod]
    public void ModerationList_RequiresStaff()
    {
        Assert.AreEqual(Roles.Staff, Method(typeof(ModerationController), "Index").GetCustomAttribute<AuthorizeAttribute>()?.Roles);
    }
}
