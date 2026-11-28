using System.Reflection;
using BraSurr.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BraSurr;

// Kollar att alla metoder som raderar kräver inloggning och bara går att anropa med POST.
[TestClass]
public sealed class SecurityTests
{
    [TestMethod]
    [DataRow(typeof(CategoryController))]
    [DataRow(typeof(SubjectController))]
    [DataRow(typeof(ReplyController))]
    public void Delete_RequiresLoginAndPost(Type controller)
    {
        var method = controller.GetMethod("Delete")!;

        Assert.IsNotNull(method.GetCustomAttribute<AuthorizeAttribute>(), "Delete måste kräva inloggning.");
        Assert.IsNotNull(method.GetCustomAttribute<HttpPostAttribute>(), "Delete måste vara POST.");
    }
}
