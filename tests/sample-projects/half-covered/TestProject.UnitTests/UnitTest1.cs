namespace TestProject.UnitTests;

public class UnitTest1
{
    [Test]
    public async Task Test1()
    {
        var result = Class1.Covered("test");
        await Assert.That(result).IsEqualTo("test");
    }
}
