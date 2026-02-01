using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
namespace SampleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int choice = 0;
            
            do{
            
            Console.WriteLine("=== Number Conversion App ===");
            System.Console.WriteLine("1. Convert Decimal to Binary");
            System.Console.WriteLine("2. Convert Binary to Decimal");
            System.Console.WriteLine("3. Exit");

            System.Console.Write("Select an option (1-3): ");

            
            if(!int.TryParse(Console.ReadLine(), out choice)){
                System.Console.WriteLine("Invalid input. Please enter a number between 1 and 3");
              
               continue;

            }
            
            
            switch(choice)
                {
                    case 1:
                        DecimalToBinary();
                        break;

                    case 2:
                        BinaryToDecimal();
                    
                        break;

                    case 3:
                        System.Console.WriteLine("Exiting the application. Goodbye!");
                        return;
                    default:
                        System.Console.WriteLine("Invalid choice. Please select a valid option (1-3).");
                        break;

                }

            }while(choice != 3);


        }


        static void DecimalToBinary()
            {
                System.Console.WriteLine("Enter a decimal number: ");
                int decimalNumber;
                if(!int.TryParse(Console.ReadLine(), out decimalNumber))
                {
                    System.Console.WriteLine("Invalid input. Please enter a valid decimal number.");
                    return;
                }
                else if(decimalNumber == 0)
                {
                    System.Console.WriteLine("Binary: 0");
                    return;
                }
                else
                {
                    string binary = "";
                    while(decimalNumber > 0)
                    {
                        int remainder = decimalNumber % 2;
                        binary = remainder.ToString() + binary;
                        decimalNumber /= 2;
                    }
                    System.Console.WriteLine("Binary: " + binary);
                }
            }
            static void BinaryToDecimal()
        {
            System.Console.WriteLine("Enter a binary number: ");
            string binaryString = Console.ReadLine();
            int decimalNumber = 0;

            foreach(char bit in binaryString)
            {
                decimalNumber = decimalNumber * 2 + (bit - '0');
            }
            System.Console.WriteLine("Decimal: " + decimalNumber);
        }
    }




    }
