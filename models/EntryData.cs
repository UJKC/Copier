namespace copier.Models
{
    public class EntryData
    {
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";

        // New property for "Pin to Top"
        public bool IsPinned { get; set; } = false;
        public bool IsSelected { get; set; } = false;
        public int UniqueKey { get; init; }
    }
}
