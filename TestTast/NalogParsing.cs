using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;


namespace TestTast;

public class NalogParsing
{
    public static async Task<List<string>> GetInfo(Dictionary<int, string> orgnList)
    {
        var resultList = new List<string>();
        try
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless"); 
            using var driver = new ChromeDriver(options);
            await driver.Navigate().GoToUrlAsync("https://egrul.nalog.ru");
            var queryInput = driver.FindElement(By.Id("query"));
            
            foreach (var ogrn in orgnList.Values)
            {
                Thread.Sleep(4000);
                queryInput.Clear();
                queryInput.SendKeys(ogrn);
                queryInput.SendKeys(Keys.Enter);
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                Thread.Sleep(1000);
                var emptyElement = driver.FindElements(By.CssSelector(".pane-content"))
                    .FirstOrDefault(e => e.Displayed);
                
                if (emptyElement != null)
                {
                    Console.WriteLine($"orgn {ogrn} not found");
                    continue;
                }

                wait.Until(d => d.FindElement(By.CssSelector(".res-text")));
                var result = driver.FindElement(By.CssSelector(".res-text")).Text;
                resultList.Add(result);
                Console.WriteLine($"orgn {ogrn} processed");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        return resultList;
    }
}