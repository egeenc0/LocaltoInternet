namespace LocalToInternetAPI.Models;

public class Entry
{
    public int Id { get; set; }
    public string? Text { get; set; }
    public string? PhotoBase64 { get; set; }
    public DateTime SavedAt { get; set; }
    public DateTime SyncedAt { get; set; }
}
