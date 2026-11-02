namespace KeyEventLogger;

public partial class Form1 : Form
{
    private readonly KeyLogger logger = new KeyLogger();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        KeyLogEntry entry = logger.Add(e.KeyCode.ToString());
        lstLog.Items.Add(entry.ToString());
        lstLog.TopIndex = lstLog.Items.Count - 1;
    }
}
