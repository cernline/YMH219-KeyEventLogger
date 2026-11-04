namespace KeyEventLogger;

public partial class Form1 : Form
{
    private readonly KeyLogger logger = new KeyLogger();

    public Form1()
    {
        InitializeComponent();
        UpdateStatus();
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!logger.IsRecording)
        {
            return;
        }

        e.SuppressKeyPress = true;
        KeyLogEntry entry = logger.Add(e.KeyCode.ToString());
        lstLog.Items.Add(entry.ToString());
        lstLog.TopIndex = lstLog.Items.Count - 1;
    }

    private void btnStart_Click(object? sender, EventArgs e)
    {
        logger.Start();
        UpdateStatus();
        lstLog.Focus();
    }

    private void btnStop_Click(object? sender, EventArgs e)
    {
        logger.Stop();
        UpdateStatus();
        lstLog.Focus();
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        logger.Clear();
        lstLog.Items.Clear();
        lstLog.Focus();
    }

    private void UpdateStatus()
    {
        if (logger.IsRecording)
        {
            lblStatus.Text = "Kayıt Açık";
            lblStatus.BackColor = Color.LimeGreen;
        }
        else
        {
            lblStatus.Text = "Durduruldu";
            lblStatus.BackColor = Color.IndianRed;
        }

        btnStart.Enabled = !logger.IsRecording;
        btnStop.Enabled = logger.IsRecording;
    }
}
