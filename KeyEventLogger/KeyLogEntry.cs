namespace KeyEventLogger;

public class KeyLogEntry
{
    private readonly string keyName;
    private readonly DateTime time;

    public KeyLogEntry(string keyName, DateTime time)
    {
        this.keyName = keyName;
        this.time = time;
    }

    public string KeyName
    {
        get { return keyName; }
    }

    public DateTime Time
    {
        get { return time; }
    }

    public override string ToString()
    {
        return time.ToString("dd.MM.yyyy HH:mm:ss") + "  " + keyName;
    }
}
