namespace TestTast;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("Enter excel file path: ");
        var excelFile =  Console.ReadLine();
        Console.Write("Enter email: ");
        var email = Console.ReadLine();
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(excelFile))
        {
            throw new ArgumentException("Email or Excel file path cannot be empty.");
        }
        var ogrnsList = Excel.ReadExcel(excelFile);
        var dataFromNalog = await NalogParsing.GetInfo(ogrnsList);
        Excel.ParseOrganizationStrings(dataFromNalog, ogrnsList, excelFile);
        Mail.SendMail(excelFile, email);
    }
}