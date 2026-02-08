using System;
namespace Lab5_OAIP_1task
{
    public class Money
    {
        public int first;
        public int second;

        public void Read()
        {
            Console.Write("Введите номинал купюры: ");
            first = int.Parse(Console.ReadLine());

            Console.Write("Введите количество купюр: ");
            second = int.Parse(Console.ReadLine());
        }

        public void Display()
        {
            Console.WriteLine($"Номинал: {first}, Количество: {second}");
        }

        public int Summa()
        {
            return first * second;
        }
    }

    class Program
    {
        static void Main()
        {

            Money myMoney = new Money();

            myMoney.Read();

            myMoney.Display();

            int total = myMoney.Summa();
            Console.WriteLine($"Общая сумма: {total} рублей");
        }
    }
}