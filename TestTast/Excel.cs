using ClosedXML.Excel;


public class Excel
{
    public static Dictionary<int, string> ReadExcel(string path)
    {
        using var wb = new XLWorkbook(path);
        var ws = wb.Worksheet(1);
        var headRow = ws.Row(1);
        var orgnList = new Dictionary<int, string>();
        var lic = 0;
        var creg = 0;
        var orgn = 0;

        foreach (var cell in headRow.CellsUsed())
        {
            switch (cell.Value.ToString().ToLower())
            {
                case "lic":
                    lic = cell.Address.ColumnNumber;
                    break;
                case "cdreg":
                    creg = cell.Address.ColumnNumber;
                    break;
                case "ogrn":
                    orgn = cell.Address.ColumnNumber;
                    break;
            }
        }

        foreach (var row in ws.RowsUsed().Skip(1))
        {
            var rowNumber = row.RowNumber();
            var licValue = row.Cell(lic).GetString();
            var cregDate = row.Cell(creg).GetDateTime();

            if (licValue == "ОТЗ"
                && cregDate > new DateTime(2000, 12, 31)
                && cregDate < new DateTime(2022, 01, 01))
            {
                orgnList[rowNumber] = row.Cell(orgn).GetString();
            }
        }

        return orgnList;
    }

    public static void ParseOrganizationStrings(List<string> input, Dictionary<int, string> orgnList, string path)
    {
        var allData = new List<Dictionary<string, string>>();

        foreach (var str in input)
        {
            var dict = new Dictionary<string, string>();
            var parts = str.Split(',');

            foreach (var part in parts)
            {
                var kv = part.Split(new[]
                {
                    ':'
                }, 2);
                if (kv.Length == 2)
                {
                    var key = kv[0].Trim();
                    var value = kv[1].Trim();
                    dict[key] = value;
                }
                else
                {
                    dict["Адрес"] = kv[0].Trim();
                }
            }

            allData.Add(dict);
        }

        WriteExcel(orgnList, allData, path);
    }
    public static void WriteExcel(Dictionary<int, string> orgnList, List<Dictionary<string, string>> allData, string path)
    {
        using var wb = new XLWorkbook(path);
        var ws = wb.Worksheet(1);
        var headRow = ws.Row(1);
        var lastUsedColumn = headRow.CellsUsed().LastOrDefault()?.Address.ColumnNumber ?? 0;
        var newColumns = new Dictionary<string, string>()
        {
            ["inn"] = "ИНН",
            ["kpp"] = "КПП",
            ["date orgn"] = "Дата присвоения ОГРН",
            ["address"] = "Адрес"
        };
        
        var emptyColumn = lastUsedColumn + 1;
        var columnIndexes = new Dictionary<string, int>();

        foreach (var newColumn in newColumns)
        {
            ws.Cell(1, emptyColumn).Value = newColumn.Key; 
            columnIndexes[newColumn.Key] = emptyColumn;    
            emptyColumn++;
        }
    
        foreach (var company in allData)
        {
            if (!company.TryGetValue("ОГРН", out string ogrn))
            {
                continue;
            }
      
            var rowEntry = orgnList.FirstOrDefault(x => x.Value == ogrn);
            if (rowEntry.Equals(default(KeyValuePair<int, string>)))
            {
                continue;
            }
            
            var rowNumber = rowEntry.Key;
            
            foreach (var col in newColumns)
            {
                var excelColName = col.Key;   
                var companyKey = col.Value;  

                if (company.TryGetValue(companyKey, out string value))
                {
                    ws.Cell(rowNumber, columnIndexes[excelColName]).Value = value;
                }
            }
        }
        wb.Save();
    }
}