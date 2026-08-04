// Write a program in C# Sharp to calculate and print the Electricity bill of a given customer.
// The customer id., name and unit consumed by the user should be taken from the keyboard
// and display the total amount to pay to the customer


class Program
{
    static void Main(string[] args)
    {
        //Get customer details from the user
        Console.Write("Input Customer ID : ");
        int customerId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Input the name of the customer : ");
        string customerName = Console.ReadLine();

        Console.Write("Input the unit consumed by the customer : ");
        double unitsConsumed = Convert.ToDouble(Console.ReadLine());

        //Determine charge per unit based on usage brackets
        double chargePerUnit = 0;

        if (unitsConsumed < 200)
        {
            chargePerUnit = 1.20;
        }
        else if (unitsConsumed >= 200 && unitsConsumed < 400)
        {
            chargePerUnit = 1.50;
        }
        else if (unitsConsumed >= 400 && unitsConsumed < 600)
        {
            chargePerUnit = 1.80;
        }
        else
        {
            chargePerUnit = 2.00;
        }

        //Calculate basic amount and 15% surcharge 
        double baseAmount = unitsConsumed * chargePerUnit;
        double surchargeAmount = 0;

        if (baseAmount > 400)
        {
            surchargeAmount = baseAmount * 0.15;
        }

        double netAMountPaid = baseAmount + surchargeAmount;

        //Display the bill details
        Console.WriteLine("\nElectricity Bill");
        Console.WriteLine($"Cusomter ID: {customerId}");
        Console.WriteLine($"Customer Name: {customerName}");
        Console.WriteLine($"Unit Consumed: {unitsConsumed}");
        Console.WriteLine($"Amount Charges @$ {chargePerUnit:F2} per unit: {baseAmount:F2}");
        Console.WriteLine($"Surcharge Amount: {surchargeAmount:F2}");
        Console.WriteLine($"Net Amount Paid By the Customer: {netAMountPaid:F2}");

        //Keeps console open for reading until a key is pressed
        Console.ReadKey();
    }
}