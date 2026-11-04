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

    public int TotalCount
    {
        get { return entries.Count; }
    }

    public string GetMostFrequentKey()
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();
        string mostKey = "-";
        int mostCount = 0;

        foreach (KeyLogEntry entry in entries)
        {
            if (counts.ContainsKey(entry.KeyName))
            {
                counts[entry.KeyName]++;
            }
            else
            {
                counts[entry.KeyName] = 1;
            }

            if (counts[entry.KeyName] > mostCount)
            {
                mostCount = counts[entry.KeyName];
                mostKey = entry.KeyName;
            }
        }

        return mostKey;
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
