Console.WriteLine("Welcome(: ");
Console.Write("Enter your bill amount: ");
double invoiceAmount = Convert.ToDouble(Console.ReadLine());
Guid billId = Guid.NewGuid();

if (invoiceAmount <= 0)
{
    Console.WriteLine("Invalid Input");
}

else if (invoiceAmount >= 500)
{
    Console.WriteLine($"Original Price: {invoiceAmount}JD");
    Console.WriteLine($"Price After Discount: {invoiceAmount * 0.80}JD");
    Console.WriteLine($"Your Bill ID: {billId}");
    Console.WriteLine("Thank you for visiting us. Have a nice day!");


}

else if (invoiceAmount < 500 && invoiceAmount >= 300)
{
    Console.WriteLine($"Original Price: {invoiceAmount}JD");
    Console.WriteLine($"Price After Discount: {invoiceAmount * 0.90}JD");
    Console.WriteLine($"Your Bill ID: {billId}");
    Console.WriteLine("Thank you for visiting us. Have a nice day!");

}

else
{
    Console.WriteLine("There is no discount on this invoice.");
    Console.WriteLine("Thank you for visiting us. Have a nice day!");
}