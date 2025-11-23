using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Task1()
        {
            Console.Write("enter number: ");
            int Num = int.Parse(Console.ReadLine());
            string type;


            if (Num > 0)
            {
                if (Num % 2 == 0)
                    type = "even";
                else
                    type = "odd";
            }
            else if (Num < 0)
                type = "negative";
            else
                type = "0";

            Console.WriteLine("the number is:" + type);
        }

        static void Task2()
        {
            double price;
            bool isBuisness;
            Console.Write("is it a buisness? ");
            isBuisness = bool.Parse(Console.ReadLine());
            Console.Write("enter usage: ");
            int usage = int.Parse(Console.ReadLine());
            if (usage <= 300)
                price = usage * 0.5;
            else if (usage >= 301 && usage <= 600)
                price = usage * 0.7;
            else
                price = usage;

            if (isBuisness == true)
                price = price * 1.15;
            else price = price * 1.05;
            Console.WriteLine("total price is: " + price);
        }

        static void Task3()
        {
            Console.Write("is he riding in the city: ");
            bool isCity = bool.Parse(Console.ReadLine());
            Console.Write("what are you?(student/pensioner/ordinary) :");
            string status = Console.ReadLine();
            double price;

            if (isCity == true)
                price = 6;
            else price = 12;
            if (status == "student")
                price -= price * 0.2;
            else if (status == "pensioner")
                price = price * 0.3;
            Console.WriteLine("total price is: " + price);
        }

        static void Task4()
        {
            Console.WriteLine("what is your age");
            int age = int.Parse(Console.ReadLine());
            double basePrice;
            double total;
            Console.Write("whats your status: (student/VIP/IDF retirees/ordinary):  ");
            string status = Console.ReadLine();
            if (age <= 18)
            {
                basePrice = 120;
                if (status == "student")
                    total = basePrice * 0.2;
                else total = basePrice;
            }

            else if (age >= 19 && age <= 60)
            {
                basePrice = 180;
                if (status == "VIP")
                    total = basePrice + basePrice * 0.3;
                else total = basePrice * 1;

            }

            else
            {
                basePrice = 150;
                if (status == "IDF retirees")
                    total = basePrice - basePrice * 0.15;
                else total = basePrice * 1;

            }
            Console.WriteLine("total price is: " + total);
        }

        static void Task5()
        {
            Console.Write("is it a suite?: ");
            bool suite = bool.Parse(Console.ReadLine());
            Console.Write("is it at the weekend?: ");
            bool weekend = bool.Parse(Console.ReadLine());
            Console.Write("do you have a membership");
            bool membership = bool.Parse(Console.ReadLine());
            double basePrice;
            double total;
            if (suite == true)
                basePrice = 700;
            else basePrice = 400;
            if (weekend == true)
                total = basePrice + basePrice * 0.1;
            else if (weekend == false)
                total = basePrice;
            else if (membership == true)
                total = basePrice - basePrice * 0.15;
            else total = basePrice;
            Console.WriteLine("total price is:" + total);
        }

        static void Task6()
        {
            Console.Write("enter age: ");
            int age = int.Parse(Console.ReadLine());
            double basePrice, total;

            if (age <= 12)
            {
                basePrice = 50;
                Console.Write("is it a saturday?: ");
                bool saturday = bool.Parse(Console.ReadLine());
                if (saturday == true)
                    total = basePrice + 10;
                else total = basePrice;
            }

            else if (age >= 13 && age <= 17)
            {
                basePrice = 70;
                Console.Write("are you a member?: ");
                bool isMember = bool.Parse(Console.ReadLine());
                if (isMember == true)
                    total = basePrice - basePrice * 0.2;
                else total = basePrice;
            }

            else
            {
                basePrice = 70;
                Console.Write("is it a saturday?: ");
                bool isVIP = bool.Parse(Console.ReadLine());
                if (isVIP == true)
                    total = basePrice + basePrice * 0.3;
                else total = basePrice;
            }
            Console.WriteLine("total price is: " + total);


        }

        static void Task7()
        {
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());
            double basePrice, total;
            if (age <= 24)
            {
                basePrice = 600;
                Console.Write("is it a sport car?: ");
                bool isSport = bool.Parse(Console.ReadLine());
                if (isSport == true)
                    total = basePrice + basePrice * 0.25;
                else total = basePrice;
            }

            else if (age >= 25 && age <= 50)
            {
                basePrice = 450;
                Console.Write("did you have a accident last year?: ");
                bool accidentLastYear = bool.Parse(Console.ReadLine());
                if (accidentLastYear == true)
                    total = basePrice + basePrice * 0.2;
                else total = basePrice;
            }
            else
            {
                basePrice = 400;
                Console.Write("is it a normal car?: ");
                bool isNormalCar = bool.Parse(Console.ReadLine());
                if (isNormalCar == true)
                    total = basePrice - basePrice * 0.1;
                else total = basePrice;
            }
            Console.WriteLine("total price is: " + total);
        }

        static void Task8()
        {
            Console.Write("Enter number: ");
            int num = int.Parse(Console.ReadLine());
            if (num % 2 == 0)
            {
                if (num % 4 == 0)
                    Console.WriteLine("number is even and divides by 4");
                else Console.WriteLine("number is even but does not divide by 4");
            }
            else Console.WriteLine("number is odd");
        }

        static void Task9()
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine();
            if (username == "admin")
            {
                Console.Write("Enter password: ");
                string password = Console.ReadLine();
                if (password == "1234")
                    Console.WriteLine("acces granted");
                else Console.WriteLine("incorrect password");
            }
            else Console.WriteLine("user does not exist");
        }
        static void Task10()
        {
            Console.Write("Enter water tempeture: ");
            double temp = double.Parse(Console.ReadLine());
            if (temp > 0)
            {
                if (temp > 100)
                    Console.WriteLine("water is boiling");
                else Console.WriteLine("liquid");
            }
            else Console.WriteLine("ice");
        }
        static void Task11()
        {
            Console.Write("Enter letter: ");
            char letter = char.Parse(Console.ReadLine());
            if (letter == 'a' || letter == 'e' || letter == 'o' || letter == 'u' || letter == 'i' || letter == 'A' || letter == 'E' || letter == 'O' || letter == 'U' || letter == 'I')
            {
                if (letter >= 'A' && letter <= 'Z')
                    Console.WriteLine("Capital vowel");
                else Console.WriteLine("reguler vowel");
            }
            else Console.WriteLine("reguler letter");
        }

        static void Task13()
        {
            Console.Write("Enter hour(0-23) : ");
            int hour = int.Parse(Console.ReadLine());
            if (hour < 12)
            {
                if (hour < 6)
                    Console.WriteLine("night");
                else Console.WriteLine("morning");

            }
            else
            {
                if (hour < 18)
                    Console.WriteLine("afternoon");
                else Console.WriteLine("noon");
            }


        }
        static void Main(string[] args)
        {

        }
    }
}