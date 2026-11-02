namespace KeyEventLogger;

public class KeyLogger
{
    private readonly List<KeyLogEntry> entries = new List<KeyLogEntry>();

    public List<KeyLogEntry> Entries
    {
        get { return entries; }
    }

    public KeyLogEntry Add(string keyName)
    {
        KeyLogEntry entry = new KeyLogEntry(keyName, DateTime.Now);
        entries.Add(entry);
        return entry;
    }
}
