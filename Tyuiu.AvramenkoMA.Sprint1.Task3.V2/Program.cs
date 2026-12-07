using Tyuiu.AvramenkoMA.Sprint1.Task3.V2.Lib;

namespace Tyuiu.AvramenkoMA.Sprint1.Task3.V2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #1 | Выполнил: Авраменко Марина Алексеевна | ПИНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Операторы составного присваивания                                 *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #2                                                              *");
            Console.WriteLine("* Выполнил: Авраменко М. А. | ПИНб-26-1                                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая запрашивает у пользователя исходные данные, *");
            Console.WriteLine("* выполняет указанные расчёты и печатает результат на экране.             *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите цену тетради:");
            double priceNotebook = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите количество тетрадей:");
            int amountNotebook = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите цену карандаша:");
            double pricePencil = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите количество карандашей:");
            int amountPencil = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine($"Стоимость покупки = {ds.PurchaseAmount(priceNotebook, amountNotebook, pricePencil, amountPencil)}");

            Console.ReadKey();
        }
    }
}
