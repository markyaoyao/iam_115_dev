namespace Med3Core.IAMNC.Business.Queries
{
    /// <summary>
    /// ,CSV匯入使用者查詢物件
    /// UserId: 可為null或空字串,主要是要用IForm讓Swagger 能夠正確顯示上傳檔案的欄位,實際上不會使用到UserId這個欄位
    /// </summary>
    public class CsvImportUserQuery
    {
        public string? UserId { get; set; }
        public IFormFile CsvFile { get; set; }
         
    }
}
