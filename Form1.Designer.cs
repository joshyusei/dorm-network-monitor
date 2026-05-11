
namespace 宿舍流量管理
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolStripMenuItemset = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.timer_networkCounter = new System.Windows.Forms.Timer(this.components);
            this.label_UsageInfo = new System.Windows.Forms.Label();
            this.label_sent = new System.Windows.Forms.Label();
            this.label_rec = new System.Windows.Forms.Label();
            this.label_total = new System.Windows.Forms.Label();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.ContextMenuStrip = this.contextMenuStrip1;
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "宿舍流量管理";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.BalloonTipClicked += new System.EventHandler(this.notifyIcon1_BalloonTipClicked);
            this.notifyIcon1.DoubleClick += new System.EventHandler(this.notifyIcon1_DoubleClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItemset,
            this.toolStripMenuItem1});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(129, 68);
            // 
            // ToolStripMenuItemset
            // 
            this.ToolStripMenuItemset.Name = "ToolStripMenuItemset";
            this.ToolStripMenuItemset.Size = new System.Drawing.Size(128, 32);
            this.ToolStripMenuItemset.Text = "設定";
            this.ToolStripMenuItemset.Click += new System.EventHandler(this.ToolStripMenuItemset_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(128, 32);
            this.toolStripMenuItem1.Text = "結束";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("UD Digi Kyokasho NP-B", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(229, 34);
            this.label1.TabIndex = 1;
            this.label1.Text = "宿網流量(GB): ";
            // 
            // timer_networkCounter
            // 
            this.timer_networkCounter.Enabled = true;
            this.timer_networkCounter.Interval = 3000;
            this.timer_networkCounter.Tick += new System.EventHandler(this.timer_networkCounter_Tick);
            // 
            // label_UsageInfo
            // 
            this.label_UsageInfo.AutoSize = true;
            this.label_UsageInfo.Font = new System.Drawing.Font("微軟正黑體", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_UsageInfo.Location = new System.Drawing.Point(12, 78);
            this.label_UsageInfo.Name = "label_UsageInfo";
            this.label_UsageInfo.Size = new System.Drawing.Size(159, 31);
            this.label_UsageInfo.TabIndex = 2;
            this.label_UsageInfo.Text = "累積流量(GB)";
            // 
            // label_sent
            // 
            this.label_sent.AutoSize = true;
            this.label_sent.Font = new System.Drawing.Font("微軟正黑體", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_sent.Location = new System.Drawing.Point(183, 78);
            this.label_sent.Name = "label_sent";
            this.label_sent.Size = new System.Drawing.Size(0, 31);
            this.label_sent.TabIndex = 2;
            // 
            // label_rec
            // 
            this.label_rec.AutoSize = true;
            this.label_rec.Font = new System.Drawing.Font("微軟正黑體", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_rec.Location = new System.Drawing.Point(402, 78);
            this.label_rec.Name = "label_rec";
            this.label_rec.Size = new System.Drawing.Size(0, 31);
            this.label_rec.TabIndex = 2;
            // 
            // label_total
            // 
            this.label_total.AutoSize = true;
            this.label_total.Font = new System.Drawing.Font("微軟正黑體", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_total.Location = new System.Drawing.Point(183, 113);
            this.label_total.Name = "label_total";
            this.label_total.Size = new System.Drawing.Size(0, 31);
            this.label_total.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.NavajoWhite;
            this.ClientSize = new System.Drawing.Size(601, 153);
            this.Controls.Add(this.label_rec);
            this.Controls.Add(this.label_total);
            this.Controls.Add(this.label_sent);
            this.Controls.Add(this.label_UsageInfo);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.ShowInTaskbar = false;
            this.Text = "宿舍流量管理";
            this.TopMost = true;
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Deactivate += new System.EventHandler(this.Form1_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Leave += new System.EventHandler(this.Form1_Leave);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemset;
        private System.Windows.Forms.Timer timer_networkCounter;
        private System.Windows.Forms.Label label_UsageInfo;
        private System.Windows.Forms.Label label_sent;
        private System.Windows.Forms.Label label_rec;
        private System.Windows.Forms.Label label_total;
    }
}

