
namespace bank_app
{
    internal class program

    {
        static void main(string[] args)
        {
            Console.WriteLine("\n1)viewaccount:\n2)accountholder:\n3account number:\n4)deposite\n5)withdraw\n6)exit");
            Console.WriteLine("enter opening balance");
            bool running = true;
            while (running)
            {
                int num = int.Parse(Console.ReadLine());
                decimal balance = 1000000m;
                switch (num)
                {
                    case 1:
                        Console.WriteLine("enter  deposite amount");
                        decimal amount = decimal.Parse(Console.ReadLine());
                        if (amount > 0) Console.WriteLine("right amount");
                        else Console.WriteLine("please enter the right amount");
                        Console.WriteLine($"deposite is${amount}");
                        balance += amount;
                        Console.WriteLine($"current balance is{balance}");

                        break;
                    case 2:
                        Console.WriteLine("withdrawl amount");
                        decimal wamount = decimal.Parse(Console.ReadLine());
                        if (wamount > 0) Console.WriteLine($"withdrawl is:{wamount}");
                        else
                            Console.WriteLine("not a rightamount");
                        if (wamount > balance) Console.WriteLine("insufficent amount");
                        Console.WriteLine($"amount is{balance}");

                        break;
                    case 3:
                        Console.WriteLine("depositeprocess");
                        break;
                    case 4:
                        Console.WriteLine("withdrawlprocess");
                        break;
                    case 5:
                        Console.WriteLine("thank you for your bank maessage");
                        running = false;



                        break;



                }

            }
        }
    }
}
    }