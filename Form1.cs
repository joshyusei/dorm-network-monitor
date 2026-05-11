using System;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;


namespace 宿舍流量管理
{

    public partial class Form1 : Form
    {
        string ip3 = "", ip4 = "", volume = "";
        decimal warnning = 5;
        bool drink = false;

        public Form1()
        {
            InitializeComponent();

            ip3 = Properties.Settings.Default.ip3;
            ip4 = Properties.Settings.Default.ip4;
            warnning = Properties.Settings.Default.warnning;
            drink = Properties.Settings.Default.drink;

            NetWorkUsage.init();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.WindowState != FormWindowState.Minimized)
            {
                e.Cancel = true;
                this.WindowState = FormWindowState.Minimized;
                notifyIcon1.Tag = string.Empty;
                notifyIcon1.ShowBalloonTip(3000, "在背景待命",
                     "程式並未結束，要結束請在圖示上按右鍵，選取結束功能!",
                     ToolTipIcon.None);
            }
        }
        private void Form1_Leave(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void Form1_Deactivate(object sender, EventArgs e)
        {
            //this.WindowState = FormWindowState.Minimized;
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            //Properties.Settings.Default.Save();
        }

        private void notifyIcon1_DoubleClick(object sender, EventArgs e)
        {
            ShowForm();
        }
        private void ShowForm()
        {
            label1.Text = "資料時間: " + DateTime.Now.ToString("HH:mm") + "\n";
            Get();
            if (volume != "discon")
            {
                label1.Text += "流量總計: " + volume + " (GB)";
            }
            else if (volume == "discon")
            {
                label1.Text += "不在宿舍網域";
            }

            NetWorkUsage.getNetUsage(this);

            if (this.WindowState == FormWindowState.Minimized)
            {
                //如果目前是縮小狀態，才要回覆成一般大小的視窗
                this.Show();
                this.WindowState = FormWindowState.Normal;
            }
            // Activate the form.
            this.Activate();
            this.Focus();
        }

        private void ToolStripMenuItemset_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.ShowDialog(this);
            if (f.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                ip3 = Properties.Settings.Default.ip3;
                ip4 = Properties.Settings.Default.ip4;
                warnning = Properties.Settings.Default.warnning;
                drink = Properties.Settings.Default.drink;
            }
        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            Close();
        }

        private void notifyIcon1_BalloonTipClicked(object sender, EventArgs e)
        {
            //ShowForm();
        }
        private void Get()
        {
            string date = DateTime.Now.ToString("yyyyMMdd");
            string l = "http://140.130.81.95/cgi-bin/ipquery.cgi?&date=" + date + "&ip3=" + ip3 + "&ip4=" + ip4;
            System.Net.HttpWebRequest request;
            request = (System.Net.HttpWebRequest)WebRequest.Create(l);
            System.Net.HttpWebResponse response;
            request.Timeout = 1000;
            try
            {
                response = (System.Net.HttpWebResponse)request.GetResponse();
                System.IO.StreamReader myreader = new System.IO.StreamReader(response.GetResponseStream(), Encoding.UTF8);
                string responseText = myreader.ReadToEnd();
                myreader.Close();
                try
                {
                    volume = (responseText.Substring(responseText.LastIndexOf("right>") + 6, (responseText.LastIndexOf("</td") - responseText.LastIndexOf("right>") - 6)));
                    volume = (Math.Round(((decimal)Int64.Parse(volume.Replace(",", "")) / 1000000000), 3)).ToString();
                }
                catch (Exception e)
                {
                    volume = "無資料";
                }
            }
            catch (Exception e)
            {
                volume = "discon";
            }
        }

        private async void Getvolume()
        {
            string date = DateTime.Now.ToString("yyyyMMdd");
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync("http://140.130.81.95/cgi-bin/ipquery.cgi?&date=" + date + "&ip3=13&ip4=17");
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            if (Int16.Parse(DateTime.Now.ToString("mm")) > 28)
            {
                MessageBox.Show("h");
            }
            try
            {
                volume = (responseBody.Substring(responseBody.LastIndexOf("right>") + 6, (responseBody.LastIndexOf("</td") - responseBody.LastIndexOf("right>") - 6)));
            }
            catch (Exception e)
            {
                volume = "Nah";
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;

            if (Int16.Parse(DateTime.Now.ToString("mm")) > 15 && Int16.Parse(DateTime.Now.ToString("mm")) < 18)
            {
                for (int i = 0; i < 3; i++)
                {
                    Get();
                    if (volume != "discon" && volume != "無資料")
                    {
                        if (Int16.Parse(volume.Substring(0, volume.IndexOf("."))) >= warnning)
                        {
                            ShowForm();
                            label1.Text = "                   *** 要   爆   了 ***\n" + label1.Text;
                        }
                        else if (drink)
                        {
                            label1.Text = "現在時間: " + DateTime.Now.ToString("HH:mm") + "\n" + "         起來喝水！！！";
                            if (this.WindowState == FormWindowState.Minimized)
                            {
                                this.Show();
                                this.WindowState = FormWindowState.Normal;
                            }
                        }
                        notifyIcon1.ShowBalloonTip(60000, DateTime.Now.ToString("HH") + "時",
                           volume + " byte",
                           ToolTipIcon.None);
                        break;
                    }
                    else if (drink)
                    {
                        label1.Text = "現在時間: " + DateTime.Now.ToString("HH:mm") + "\n" + "         起來喝水！！！";
                        if (this.WindowState == FormWindowState.Minimized)
                        {
                            this.Show();
                            this.WindowState = FormWindowState.Normal;
                        }
                    }
                }
                timer1.Interval = 3000000;
            }
            timer1.Interval = 100000;
            timer1.Enabled = true;
        }

        private void timer_networkCounter_Tick(object sender, EventArgs e)
        {
            NetWorkUsage.getNetUsage(this);
        }
        public void NetUsage_label()
        {
            label_sent.Text = "Sent: " + NetWorkUsage.sent ;
            label_rec.Text = "Rec: " + NetWorkUsage.received;
            label_total.Text = "Total: " + NetWorkUsage.total;
        }
    }
}
