using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_OAIP_2task
{
        public class Account
        {
            public string lastName;
            public string accountNumber;
            public double percent;
            public double amount;

            public Account(string name, string accNum, double p, double amt)
            {
                lastName = name;
                accountNumber = accNum;
                percent = p;
                amount = amt;
            }

            public void ChangeOwner(string newName)
            {
                lastName = newName;
                Console.WriteLine($"Владелец изменен на: {lastName}");
            }

            public void Withdraw(double sum)
            {
                if (sum <= amount)
                {
                    amount -= sum;
                    Console.WriteLine($"Снято: {sum} руб.");
                }
                else
                {
                    Console.WriteLine("Недостаточно средств!");
                }
            }

            public void Deposit(double sum)
            {
                amount += sum;
                Console.WriteLine($"Пополнено: {sum} руб.");
            }

            public void AddPercent()
            {
                double interest = amount * (percent / 100);
                amount += interest;
                Console.WriteLine($"Начислено процентов: {interest:F2} руб.");
            }

            public double ToDollars()
            {
                double rate = 70.0;
                return amount / rate;
            }

            public double ToEuros()
            {
                double rate = 75.0;
                return amount / rate;
            }

            public string AmountInWords()
            {
                long rubles = (long)Math.Floor(amount);
                long kopecks = (long)Math.Round((amount - rubles) * 100);

                string rublesText = NumberToWordsRus(rubles);
                string kopecksText = NumberToWordsRus(kopecks);

                string rubleWord = GetRubleWord(rubles);
                string kopeckWord = GetKopeckWord(kopecks);

                return $"{rublesText} {rubleWord} {kopecksText} {kopeckWord}";
            }

            private string NumberToWordsRus(long number)
            {
                if (number == 0)
                    return "ноль";

                string[] units = { "", "один", "два", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять" };
                string[] unitsFeminine = { "", "одна", "две", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять" };
                string[] teens = { "десять", "одиннадцать", "двенадцать", "тринадцать", "четырнадцать", "пятнадцать",
                               "шестнадцать", "семнадцать", "восемнадцать", "девятнадцать" };
                string[] tens = { "", "", "двадцать", "тридцать", "сорок", "пятьдесят",
                              "шестьдесят", "семьдесят", "восемьдесят", "девяносто" };
                string[] hundreds = { "", "сто", "двести", "триста", "четыреста", "пятьсот",
                                  "шестьсот", "семьсот", "восемьсот", "девятьсот" };

                List<string> result = new List<string>();

                long thousands = number / 1000;
                if (thousands > 0)
                {
                    if (thousands >= 100)
                    {
                        result.Add(hundreds[thousands / 100]);
                        thousands %= 100;
                    }

                    if (thousands >= 20)
                    {
                        result.Add(tens[thousands / 10]);
                        thousands %= 10;
                    }
                    else if (thousands >= 10)
                    {
                        result.Add(teens[thousands - 10]);
                        thousands = 0;
                    }

                    if (thousands > 0)
                    {
                        result.Add(unitsFeminine[thousands]); 
                    }

                    result.Add(GetThousandWord((int)(number / 1000)));
                }

                long hundredsPart = (number % 1000) / 100;
                if (hundredsPart > 0)
                {
                    result.Add(hundreds[hundredsPart]);
                }

                long tensPart = number % 100;
                if (tensPart >= 20)
                {
                    result.Add(tens[tensPart / 10]);
                    tensPart %= 10;
                    if (tensPart > 0)
                    {
                        result.Add(units[tensPart]);
                    }
                }
                else if (tensPart >= 10)
                {
                    result.Add(teens[tensPart - 10]);
                }
                else if (tensPart > 0)
                {
                    result.Add(units[tensPart]);
                }

                return string.Join(" ", result);
            }

            private string GetRubleWord(long number)
            {
                long lastTwo = number % 100;
                long lastOne = number % 10;

                if (lastTwo >= 11 && lastTwo <= 19)
                    return "рублей";

                if (lastOne == 1)
                    return "рубль";
                if (lastOne >= 2 && lastOne <= 4)
                    return "рубля";

                return "рублей";
            }

            private string GetKopeckWord(long number)
            {
                long lastTwo = number % 100;
                long lastOne = number % 10;

                if (lastTwo >= 11 && lastTwo <= 19)
                    return "копеек";

                if (lastOne == 1)
                    return "копейка";
                if (lastOne >= 2 && lastOne <= 4)
                    return "копейки";

                return "копеек";
            }
            private string GetThousandWord(int number)
            {
                long lastTwo = number % 100;
                long lastOne = number % 10;

                if (lastTwo >= 11 && lastTwo <= 19)
                    return "тысяч";

                if (lastOne == 1)
                    return "тысяча";
                if (lastOne >= 2 && lastOne <= 4)
                    return "тысячи";

                return "тысяч";
            }

            public void ShowInfo()
            {
                Console.WriteLine($"Владелец: {lastName}");
                Console.WriteLine($"Счет: {accountNumber}");
                Console.WriteLine($"Процент: {percent}%");
                Console.WriteLine($"Сумма: {amount:F2} руб.");
            }
        }

        class Program
        {
            static void Main()
            {
                Console.WriteLine("БАНКОВСКИЙ СЧЕТ");
                Account myAccount = new Account("Каримова", "1234567890", 5.0, 13482.65);

                Console.WriteLine("\nНачальное состояние:");
                myAccount.ShowInfo();

                Console.WriteLine("\nОперации");
                myAccount.ChangeOwner("Гилманова");
                myAccount.Withdraw(2000);
                myAccount.Deposit(5000);
                myAccount.AddPercent();

                Console.WriteLine("\nСостояние после операций:");
                myAccount.ShowInfo();

                double dollars = myAccount.ToDollars();
                Console.WriteLine($"\nВ долларах: ${dollars:F2}");

                double euros = myAccount.ToEuros();
                Console.WriteLine($"В евро: €{euros:F2}");

                string words = myAccount.AmountInWords();
                Console.WriteLine($"\nСумма прописью: {words}");

            }
        }
    }
