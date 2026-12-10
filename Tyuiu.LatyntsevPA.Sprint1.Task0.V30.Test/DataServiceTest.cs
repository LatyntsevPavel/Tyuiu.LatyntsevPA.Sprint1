using Tyuiu.LatyntsevPA.Sprint1.Task0.V30.Lib;
namespace Tyuiu.LatyntsevPA.Sprint1.Task0.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculate()
        {
            var ds = new DataService();
            var res = ds.Calculate();
            Assert.AreEqual(96, res);
        }
    }
}
