namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1030
{
    public class ExportFileDto
    {
        public string FileName { get; set; } = string.Empty;
        public byte[] FileBytes { get; set; } = [];
    }
}
