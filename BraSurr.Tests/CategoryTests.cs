using BraSurr.Controllers;
using BraSurr.Data;
using Microsoft.EntityFrameworkCore;

namespace BraSurr;

[TestClass]
public sealed class CategoryTests
{
    private AppDbContext _context = null!;
    private CategoryController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _controller = new CategoryController(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
    }

    [TestMethod]
    public async Task Create_SavesCategoryWithSection()
    {
        await _controller.Create("Trädgård", "Hem och fritid", "Allt som växer");

        var category = await _context.Categories.SingleAsync();
        Assert.AreEqual("Trädgård", category.Title);
        Assert.AreEqual("Hem och fritid", category.Section);
    }
}
