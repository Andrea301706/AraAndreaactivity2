Console.Write("Enter your age :  ");
 int age =int.Parse(Console.ReadLine());


Console.Write("Are you a student : ");
string isstudent = Console.ReadLine(); ;Console.WriteLine("Movie Ticket Price Calculator");


int regprice = 200;
double discounted = regprice * 0.20;
double price = regprice - discounted;


if (age <= 17 || isstudent == "yes")


{
    Console.WriteLine("You get a 20% discount. Your ticket is " + price);
}
else
    
    Console.WriteLine("Your ticket is " + regprice);

