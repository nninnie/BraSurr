using BraSurr.Utils;

namespace BraSurr;

[TestClass]
public sealed class PagingTests
{
    [TestMethod]
    [DataRow(0, 15, 1)]
    [DataRow(15, 15, 1)]
    [DataRow(16, 15, 2)]
    [DataRow(31, 15, 3)]
    public void TotalPages_RoundsUp(int count, int pageSize, int expected)
    {
        Assert.AreEqual(expected, Paging.TotalPages(count, pageSize));
    }

    [TestMethod]
    [DataRow(0, 3, 1)]
    [DataRow(2, 3, 2)]
    [DataRow(99, 3, 3)]
    public void Clamp_KeepsPageInsideRange(int page, int totalPages, int expected)
    {
        Assert.AreEqual(expected, Paging.Clamp(page, totalPages));
    }
}
