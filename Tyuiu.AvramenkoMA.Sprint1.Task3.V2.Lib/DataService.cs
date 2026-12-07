using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.AvramenkoMA.Sprint1.Task3.V2.Lib
{
    public class DataService : ISprint1Task3V2
    {

        public double PurchaseAmount(double priceNotebook, int amountNotebook, double pricePencil, int amountPencil)
        {
            double res = 0;
            res += priceNotebook * amountNotebook;
            res += pricePencil * amountPencil;
            return Math.Round(res, 3);
        }
    }
}

