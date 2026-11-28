using BraSurr.Controllers;
using BraSurr.Data;
using BraSurr.Models;
using Microsoft.EntityFrameworkCore;

namespace BraSurr;

[TestClass]
public sealed class CategoryTests
{

    private AppDbContext context;
    private CategoryController _controller;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        
        context = new AppDbContext(options);
        _controller = new CategoryController(context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        context.Dispose();
    }
    
    [TestMethod]
    public async Task CategoryCreateAndSave()
    {
        //Arrange
        var category = new Category { Title = "Gardening"};
        
        //Act
        await _controller.Create(category);
        var listCategories = await context.Categories.ToListAsync();
        
        //Assert
        Assert.AreEqual("Gardening", listCategories[0].Title);
        Assert.AreEqual(1, listCategories.Count);
    }
    
   
}