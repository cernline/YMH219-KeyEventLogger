namespace KeyEventLogger;

public partial class Form1 : Form
{
    private readonly KeyLogger logger = new KeyLogger();

    public Form1()
    {
        InitializeComponent();
        UpdateStatus();
        UpdateStats();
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
        UpdateStats();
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
        UpdateStats();
        lstLog.Focus();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (logger.Entries.Count == 0)
        {
            MessageBox.Show("Kaydedilecek tuş kaydı yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            lstLog.Focus();
            return;
        }

        using (SaveFileDialog dialog = new SaveFileDialog())
        {
            dialog.Filter = "Metin dosyası|*.txt";
            dialog.FileName = "tus_kayitlari.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    logger.SaveToFile(dialog.FileName);
                    MessageBox.Show("Kayıtlar dosyaya kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        lstLog.Focus();
    }

    private void UpdateStats()
    {
        lblStats.Text = "Toplam: " + logger.TotalCount + "\nEn sık: " + logger.GetMostFrequentKey();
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
