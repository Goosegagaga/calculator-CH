using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Коды.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    public double? Num1 { get; set; }

    [BindProperty]
    public double? Num2 { get; set; }

    [BindProperty]
    public string Operation { get; set; } = "+";

    public double? Result { get; set; }
    public string? Error { get; set; }

    public void OnPost()
    {
        if (Num1 == null || Num2 == null)
        {
            Error = "Введите корректные числа";
            return;
        }

        switch (Operation)
        {
            case "+":
                Result = Num1 + Num2;
                break;
            case "-":
                Result = Num1 - Num2;
                break;
            case "*":
                Result = Num1 * Num2;
                break;
            case "/":
                if (Num2 == 0)
                    Error = "На ноль делить нельзя";
                else
                    Result = Num1 / Num2;
                break;
            case "^":
                Result = Math.Pow(Num1.Value, Num2.Value);
                break;
            default:
                Error = "Неизвестная операция";
                break;
        }
    }
}