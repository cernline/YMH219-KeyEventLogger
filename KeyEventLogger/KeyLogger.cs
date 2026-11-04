namespace KeyEventLogger;

public class KeyLogger
{
    private readonly List<KeyLogEntry> entries = new List<KeyLogEntry>();
    private bool isRecording;

    public bool IsRecording
    {
        get { return isRecording; }
    }

    public IReadOnlyList<KeyLogEntry> Entries
    {
        get { return entries; }
    }

    public KeyLogEntry Add(string keyName)
    {
        KeyLogEntry entry = new KeyLogEntry(keyName, DateTime.Now);
        entries.Add(entry);
        return entry;
    }

    public void Clear()
    {
        entries.Clear();
    }

    public void SaveToFile(string path)
    {
        using (StreamWriter writer = new StreamWriter(path))
        {
            foreach (KeyLogEntry entry in entries)
            {
                writer.WriteLine(entry.ToString());
            }
        }
    }

    public void Start()
    {
        isRecording = true;
    }

    public void Stop()
    {
        isRecording = false;
    }
}
