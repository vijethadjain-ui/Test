using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;

namespace TestSpace
{
	[TestFixture]
	public class DataProcessorAsyncTests{
	  
	
	 private DataProcessor _processor;
	    [SetUp]
    public void SetUp()
    {
        _processor = getInstance();
    }
    [Test]
    public async Task ProcessAsync_ShouldReturnWithinTwoSeconds()
    {
        var data = new DataObject(1);
        var sw = Stopwatch.StartNew();

        var result = await _processor.ProcessData(data);

        sw.Stop();

        Assert.AreEqual(data.Id, result.Id);
        Assert.LessOrEqual(sw.ElapsedMilliseconds, 2000);
    }
    [Test]
    public async Task ProcessAsync_ShouldHandleMultipleWorkers()
    {
        var tasks = new List<Task<Result>>();

        for (int i = 0; i < 8; i++)
        {
            int id = i;
            tasks.Add(Task.Run(() => _processor.ProcessData(new DataObject(id))));
        }

        var results = await Task.WhenAll(tasks);

        Assert.AreEqual(8, results.Length);
        CollectionAssert.AreEquivalent(Enumerable.Range(0, 8), results.Select(r => r.DataId));
    }

    [Test]
    public async Task ProcessAsync_ShouldTimeoutCorrectly()
    {
        var data = new DataObject(999);

       
        var ex = Assert.ThrowsAsync<TimeoutException>(async () =>
        {
            await _processor.ProcessData(data, timeoutMs: 1);
        });

        Assert.That(ex.Message, Is.EqualTo("Processing exceeded timeout"));
    }
}

}
