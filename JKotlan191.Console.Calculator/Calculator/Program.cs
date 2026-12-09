using CalculatorLibrary;
using System.Text.RegularExpressions;

namespace CalculatorProgram;

class Program
{
    static int usedNumber = 0;
    static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        var historyList = new List<CalcHistory>();
        bool endApp = false;

        while (!endApp)
        {
            string? optionInput = "";
            Console.Clear();
            Console.WriteLine("MAIN MENU:");
            Console.WriteLine("\t1 - calculation");
            Console.WriteLine("\t2 - view history");
            Console.WriteLine("\t3 - clear history");
            Console.WriteLine("\t4 - exit");
            Console.WriteLine("\t---------------------");
            Console.WriteLine($"\nThe calculator was used {usedNumber}x");
            Console.Write("\nYour option: ");
            optionInput = Console.ReadLine();
            
            if(optionInput != null && optionInput != "")
            {
                optionInput = optionInput.Trim();

                switch(optionInput)
                {
                    case "1":
                        Calculation(calculator, historyList);
                        break;
                    case "2":
                        ViewHistory(historyList, calculator);
                        break;
                    case "3":
                        Console.Clear();
                        historyList.Clear();
                        continueMessage("Calculation history cleared");
                        break;
                    case "4":
                        endApp = true;
                        break;
                    default:
                        continueMessage("Invalid option");
                        break;
                }
            }
            else { continueMessage("Invalid input"); }
        }
        calculator.Finish();
        return;
    }
    static void continueMessage(string message)
    {
        Console.WriteLine(message);
        Console.WriteLine("Press any key to continue");
        Console.ReadKey();
        Console.Clear();
    }

    static void ViewHistory(List<CalcHistory> historyList, Calculator calculator)
    {
        Console.Clear();
        bool validInput = false;
        string? userInput = "";
        int historySelect = 0;

        for (int i = 0; i < historyList.Count; i++)
        {
            switch (historyList[i].oper)
            {
                case "√":
                    Console.WriteLine($"{i + 1}) {historyList[i].time}: {historyList[i].oper}{historyList[i].num1} = {historyList[i].result}");
                    break;
                case "^":
                    Console.WriteLine($"{i + 1}) {historyList[i].time}: {historyList[i].num1}{historyList[i].oper}{historyList[i].num2} = {historyList[i].result}");
                    break;
                case "10 *":
                    Console.WriteLine($"{i + 1}) {historyList[i].time}: {historyList[i].oper} {historyList[i].num1} = {historyList[i].result}");
                    break;
                case "sin":
                    Console.WriteLine($"{i + 1}) {historyList[i].time}: {historyList[i].oper}({historyList[i].num1}°) = {historyList[i].result}");
                    break;
                case "cos":
                    Console.WriteLine($"{i + 1}) {historyList[i].time}: {historyList[i].oper}({historyList[i].num1}°) = {historyList[i].result}");
                    break;
                case "tan":
                    Console.WriteLine($"{i + 1}) {historyList[i].time}: {historyList[i].oper}({historyList[i].num1}°) = {historyList[i].result}");
                    break;
                default:
                    Console.WriteLine($"{i + 1}) {historyList[i].time}: {historyList[i].num1} {historyList[i].oper} {historyList[i].num2} = {historyList[i].result}");
                    break;
            }
        }
        Console.WriteLine("-------------------------------------\n");

        while(!validInput)
        {
            Console.WriteLine("Type 'n' to exit history or type a record number to use the result in another calculation");
            userInput = Console.ReadLine();
            if(userInput != null && userInput != "")
            {
                if(userInput == "n") { return; }
                else
                {
                    if (int.TryParse(userInput, out historySelect))
                    {
                        if (historySelect <= historyList.Count && historySelect > 0) { validInput = true; }
                        else { Console.WriteLine("Please select a valid record number"); }
                    }
                    else { Console.WriteLine("Your input cannot be translated into a number"); }
                }
            } else { Console.WriteLine("Your input is empty"); }
        }
        Calculation(calculator, historyList, true, historyList[historySelect - 1].result);
    }

    static void Calculation(Calculator calculator, List<CalcHistory> historyList, bool fromHistory = false, double previousResult = 0)
    {
        double result = 0;
        string? numInput1 = "";
        string? numInput2 = "";
        double cleanNum1 = 0;
        Console.Clear();

        if (fromHistory) { cleanNum1 = previousResult; }
        else
        {
            Console.WriteLine($"___ _ ___ = ??? \n");
            Console.Write("Type a number, and then press Enter: ");
            numInput1 = Console.ReadLine();

            while (!double.TryParse(numInput1, out cleanNum1))
            {
                Console.Write("Enter a valid number: ");
                numInput1 = Console.ReadLine();
            }
        }

        bool validOperator = false;
        string? op = "";
        string translatedOperator = "";
        bool skipSecondNumber = false;
        while (!validOperator)
        {
            Console.Clear();
            Console.WriteLine($"{cleanNum1} _ ___ = ??? \n");
            Console.WriteLine("Choose an operator from the following list:");
            Console.WriteLine("\ta - Add");
            Console.WriteLine("\ts - Subtract");
            Console.WriteLine("\tm - Multiply");
            Console.WriteLine("\td - Divide");
            Console.WriteLine("\tr - Square root");
            Console.WriteLine("\tp - Power");
            Console.WriteLine("\tx - 10x");
            Console.WriteLine("\tn - sine");
            Console.WriteLine("\tc - cosine");
            Console.WriteLine("\tt - tangent");
            Console.Write("Your option: ");
            op = Console.ReadLine();
            translatedOperator = calculator.operatorTranslation(op);
            

            if(translatedOperator == "√" || translatedOperator == "sin" || translatedOperator == "cos" || translatedOperator == "tan" || translatedOperator == "10 *")
            {
                result = calculator.DoOperation(cleanNum1, 0, translatedOperator);
                if (double.IsNaN(result))
                {
                    continueMessage("This operation will result in a mathematical error");
                }
                else
                {
                    validOperator = true;
                    skipSecondNumber = true;
                }
            }
            else
            {
                validOperator = true;
            }
        }

        double cleanNum2 = 0;
        bool validNum2 = false;
        while(!validNum2)
        {
            Console.Clear();
            if (skipSecondNumber) { break; }
            else
            {
                Console.WriteLine($"{cleanNum1} {translatedOperator} ___ = ???");
                Console.Write("Type another number, and then press Enter: ");
                numInput2 = Console.ReadLine();
                while (!double.TryParse(numInput2, out cleanNum2))
                {
                    Console.Write("Enter a valid number: ");
                    numInput2 = Console.ReadLine();
                }
                try
                {
                    result = calculator.DoOperation(cleanNum1, cleanNum2, translatedOperator);
                    if (double.IsNaN(result)) 
                    { 
                        continueMessage("This operation will result in a mathematical error"); 
                    }
                    else
                    {
                        validNum2 = true;
                    }
                }
                catch (Exception e) { continueMessage($"An exception occured: {e.Message}"); }
            }
        }

        Console.Clear();
        switch(translatedOperator)
        {
            case "√":
                continueMessage($"{translatedOperator}{cleanNum1} = {result}");
                break;
            case "^":
                continueMessage($"{cleanNum1}{translatedOperator}{cleanNum2} = {result}");
                break;
            case "10 *":
                continueMessage($"{translatedOperator} {cleanNum1} = {result}");
                break;
            case "sin":
                continueMessage($"{translatedOperator}({cleanNum1}°) = {result}");
                break;
            case "cos":
                continueMessage($"{translatedOperator}({cleanNum1}°) = {result}");
                break;
            case "tan":
                continueMessage($"{translatedOperator}({cleanNum1}°) = {result}");
                break;
            default:
                continueMessage($"{cleanNum1} {translatedOperator} {cleanNum2} = {result}");
                break;
        }

        usedNumber++;
        historyList.Add(new CalcHistory
        {
            time = DateTime.Now,
            num1 = cleanNum1,
            oper = translatedOperator,
            num2 = cleanNum2,
            result = result
        });
    }
}
public class CalcHistory
{
    public DateTime time { get; set; }
    public double num1 { get; set; }
    public string oper { get; set; }
    public double num2 { get; set; }
    public double result { get; set; }
}