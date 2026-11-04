namespace KeyEventLogger;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lstLog = new ListBox();
        btnStart = new Button();
        btnStop = new Button();
        btnClear = new Button();
        btnSave = new Button();
        lblStatus = new Label();
        lblStats = new Label();
        SuspendLayout();
        //
        // lstLog
        //
        lstLog.Font = new Font("Consolas", 10F);
        lstLog.FormattingEnabled = true;
        lstLog.ItemHeight = 15;
        lstLog.Location = new Point(12, 12);
        lstLog.Name = "lstLog";
        lstLog.Size = new Size(380, 424);
        lstLog.TabIndex = 0;
        lstLog.TabStop = false;
        //
        // btnStart
        //
        btnStart.Location = new Point(404, 12);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(104, 32);
        btnStart.TabIndex = 1;
        btnStart.TabStop = false;
        btnStart.Text = "Başlat";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += btnStart_Click;
        //
        // btnStop
        //
        btnStop.Location = new Point(404, 50);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(104, 32);
        btnStop.TabIndex = 2;
        btnStop.TabStop = false;
        btnStop.Text = "Durdur";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += btnStop_Click;
        //
        // btnClear
        //
        btnClear.Location = new Point(404, 88);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(104, 32);
        btnClear.TabIndex = 3;
        btnClear.TabStop = false;
        btnClear.Text = "Temizle";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        //
        // btnSave
        //
        btnSave.Location = new Point(404, 126);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(104, 32);
        btnSave.TabIndex = 4;
        btnSave.TabStop = false;
        btnSave.Text = "Kaydet";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        //
        // lblStatus
        //
        lblStatus.BorderStyle = BorderStyle.FixedSingle;
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.Location = new Point(404, 176);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(104, 32);
        lblStatus.TabIndex = 5;
        lblStatus.Text = "Durduruldu";
        lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblStats
        //
        lblStats.Location = new Point(404, 224);
        lblStats.Name = "lblStats";
        lblStats.Size = new Size(104, 60);
        lblStats.TabIndex = 6;
        lblStats.Text = "Toplam: 0\nEn sık: -";
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(520, 450);
        Controls.Add(lblStats);
        Controls.Add(lblStatus);
        Controls.Add(btnSave);
        Controls.Add(btnClear);
        Controls.Add(btnStop);
        Controls.Add(btnStart);
        Controls.Add(lstLog);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Key Event Logger";
        KeyDown += Form1_KeyDown;
        ResumeLayout(false);
    }

    #endregion

    private ListBox lstLog;
    private Button btnStart;
    private Button btnStop;
    private Button btnClear;
    private Button btnSave;
    private Label lblStatus;
    private Label lblStats;
}
