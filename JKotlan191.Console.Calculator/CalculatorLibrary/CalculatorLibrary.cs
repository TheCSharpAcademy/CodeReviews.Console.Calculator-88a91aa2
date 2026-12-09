using Newtonsoft.Json;

namespace CalculatorLibrary;

public class Calculator
{
    JsonWriter writer;

    public Calculator()
    {
        StreamWriter logFile = File.CreateText("calculatorlog.json");
        logFile.AutoFlush = true;
        writer = new JsonTextWriter(logFile);
        writer.Formatting = Formatting.Indented;
        writer.WriteStartObject();
        writer.WritePropertyName("Operations");
        writer.WriteStartArray();
    }

    public string operatorTranslation(string op)
    {
        switch (op)
        {
            case "a": return "+";
            case "s": return "-";
            case "m": return "*";
            case "d": return "/";
            case "r": return "√";
            case "p": return "^";
            case "x": return "10 *";
            case "n": return "sin";
            case "c": return "cos";
            case "t": return "tan";
            default: return "???";
        }
    }

    public double DoOperation(double num1, double num2, string op)
    {
        double result = double.NaN;
        writer.WriteStartObject();
        writer.WritePropertyName("Operand1");
        writer.WriteValue(num1);
        writer.WritePropertyName("Operand2");
        writer.WriteValue(num2);
        writer.WritePropertyName("Operation");

        switch (op)
        {
            case "+":
                result = num1 + num2;
                writer.WriteValue("Add");
                break;
            case "-":
                result = num1 - num2;
                writer.WriteValue("Subtract");
                break;
            case "*":
                result = num1 * num2;
                writer.WriteValue("Multiply");
                break;
            case "/":
                if (num2 != 0) { result = num1 / num2; }
                writer.WriteValue("Divide");
                break;
            case "√":
                result = Math.Sqrt(num1);
                writer.WriteValue("Square Root");
                break;
            case "^":
                result = Math.Pow(num1, num2);
                writer.WriteValue("Power");
                break;
            case "10 *":
                result = 10 * num1;
                writer.WriteValue("10x");
                break;
            case "sin":
                result = Math.Sin(num1 * (Math.PI / 180));
                writer.WriteValue("Sine");
                break;
            case "cos":
                result = Math.Cos(num1 * (Math.PI / 180));
                writer.WriteValue("Cosine");
                break;
            case "tan":
                result = Math.Tan(num1 * (Math.PI / 180));
                writer.WriteValue("Tangent");
                break;
            default:
                break;
        }
        writer.WritePropertyName("Result");
        writer.WriteValue(result);
        writer.WriteEndObject();
        return result;
    }

    public void Finish()
    {
        writer.WriteEndArray();
        writer.WriteEndObject();
        writer.Close();
    }
}