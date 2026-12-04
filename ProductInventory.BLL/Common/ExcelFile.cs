namespace ProductInventory.BLL.Common;

/// <summary>A generated .xlsx file, ready to be sent to the browser.</summary>
public record ExcelFile(byte[] Content, string FileName)
{
    public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
}
