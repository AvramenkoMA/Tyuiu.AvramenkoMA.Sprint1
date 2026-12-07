using Tyuiu.AvramenkoMA.Sprint1.Task3.V2.Lib;

namespace Tyuiu.AvramenkoMA.Sprint1.Task3.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double priceNotebook = 10.5;
            int amountNotebook = 2;
            double pricePencil = 5.2;
            int amountPencil = 3;
            var res = ds.PurchaseAmount(priceNotebook, amountNotebook, pricePencil, amountPencil);
            Assert.AreEqual(36.6, res);
        }
    }
}
