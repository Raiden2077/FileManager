namespace FileManager.Models
{
    public record ClipboardItem
    {
        public string SourcePath { get; set; } = string.Empty;
        public bool IsCut { get; set; }
        public ClipboardItem(string sourcePath, bool isCut = false)
        {
            SourcePath = sourcePath;
            IsCut = isCut;
        }
    }
}
