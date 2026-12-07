using Tyuiu.AvramenkoMA.Sprint1.Task6.V8.Lib;
namespace Tyuiu.AvramenkoMA.Sprint1.Task6.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidString()
        {
            string strTest = "привет мир";
            DataService ds = new DataService();
            string res = ds.MoveLetterToEnd(strTest);
            string wait = "риветп ирм";
            Assert.AreEqual(wait, res);
        }
    }
}
