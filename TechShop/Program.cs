using System;
using System.Net.Http.Headers;


namespace TechShop
{
    public class Program
    {
        static void Main(string[] args)
        {

            //Declaration
            int i = 0;
            int max = 5;

            //welcom message
            WelcomMessage();

            //(1-5) Capture method
            while (i > max || i < 1)
            {
                Console.WriteLine("Please enter number of products you'll be purchasing (1-5)");
                i = Convert.ToInt32(Console.ReadLine());

                if (i < 1 || i > max)
                {
                    Console.WriteLine("Please try again. Valid numbers between (1-5)");

                }
            }

            //product variable
            string product1 = "", product2 = "", product3 = "", product4 = "", product5 = "";
            double price1 = 0, price2 = 0, price3 = 0, price4 = 0, price5 = 0;


            for (int j = 1; j <= max; j++)
            {
                Console.WriteLine("Enter product name:");
                string name = Console.ReadLine();

                double price = 0;

                while (price <= 0)
                {
                    Console.WriteLine("Enter product price:");
                    price = Convert.ToDouble(Console.ReadLine());
                }

                if (j == 1)
                {
                    product1 = name;
                    price1 = price;
                }
                else if (j == 2)
                {
                    product2 = name;
                    price2 = price;
                }
                else if (j == 3)
                {
                    product3 = name;
                    price3 = price;
                }
                else if (j == 4)
                {
                    product4 = name;
                    price4 = price;
                }
                else if (j == 5)
                {
                    product5 = name;
                    price5 = price;
                }
            }

            //total calculation
            double total = CalculateTotal(max, price1, price2, price3, price4, price5);

            //discount
            double discount = 0;

            if (total >= 500)
            {
                discount = total * 0.05;
            }

            double afterDiscount = total - discount;

            //tax
            double tax = CalculateTax(afterDiscount);
            double totalAmount = afterDiscount + tax;

            DisplaySummary(product1, price1,
                           product2, price2,
                           product3, price3,
                           product4, price4,
                           product5, price5, total, discount, tax, totalAmount);

            Console.ReadLine();
        }

        static void WelcomMessage()
        {
            Console.WriteLine("Welcom to TechShop");
        }

        static double CalculateTotal(int count, double price1, double price2, double price3, double price4, double price5)
        {
            double total = 0;

            if (count >= 1) total += price1;
            if (count >= 2) total += price2;
            if (count >= 3) total += price3;
            if (count >= 4) total += price4;
            if (count == 5) total += price5;

            return total;
        }

        //tax method
        static double CalculateTax(double amount)
        {
            double tax = amount * 0.10;
            return tax;
        }

        //summary method
        static void DisplaySummary(
            string product1, double price1,
            string product2, double price2,
            string product3, double price3,
            string product4, double price4,
            string product5, double price5, double total, double discount, double tax, double totalAmount)
        {
            Console.WriteLine();
            Console.WriteLine("Order Summary");

            if (price1 > 0)
                Console.WriteLine(product1 + " - R" + price1);
            if (price2 > 0)
                Console.WriteLine(product2 + " - R" + price2);
            if (price3 > 0)
                Console.WriteLine(product3 + " - R" + price3);
            if (price4 > 0)
                Console.WriteLine(product4 + " - R" + price4);
            if (price5 > 0)
                Console.WriteLine(product5 + " - R" + price5);

            Console.WriteLine("-------------------");
            Console.WriteLine("Total: R" + total);
            Console.WriteLine("Discount: R" + discount);
            Console.WriteLine("Tax: R" + tax);
            Console.WriteLine("Final amount: R" + totalAmount);
        }
    }
}


