using Tyuiu.AvramenkoMA.Sprint1.Task4.V14.Lib;

namespace Tyuiu.AvramenkoMA.Sprint1.Task4.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double x = 1;
            double y = 1;
            double wait = 0.882;
            var res = ds.Calculate(x, y);
            Assert.AreEqual(wait, res);
        }
    }
}
