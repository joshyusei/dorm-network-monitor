using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace 宿舍流量管理
{
    static class NetWorkUsage
    {
        public static double sent_info, received_info, sent_temp = 0, received_temp = 0, sent_pre = 0, received_pre = 0;
        static byte net_index = 200;
        public static double sent, received, total;
        static public NetworkInterface[] interfaces;

        static public void init()
        {
            if (NetworkInterface.GetIsNetworkAvailable())
            {
                interfaces = NetworkInterface.GetAllNetworkInterfaces();
                for(byte i = 0; i < interfaces.Length; i++)
                {
                    if (interfaces[i].Name.Equals("Wi-Fi"))
                        net_index = i;
                }
                sent_temp = (double)interfaces[net_index].GetIPv4Statistics().BytesSent / 1073741824;
                received_temp = (double)interfaces[net_index].GetIPv4Statistics().BytesReceived / 1073741824;
            }
            sent_info = sent_temp;
            received_info = received_temp;
        }

        static public void getNetUsage(Form1 form)
        {
            sent_temp = (double)interfaces[net_index].GetIPv4Statistics().BytesSent / 1073741824;
            received_temp = (double)interfaces[net_index].GetIPv4Statistics().BytesReceived / 1073741824;
            if (received_temp < received_info)
            {
                sent_pre = sent;
                received_pre = received;
                sent_info = sent_temp;
                received_info = received_temp;
            }
            else
            {
                sent = double.Parse((sent_temp - sent_info + sent_pre).ToString("0.000"));
                received = double.Parse((received_temp - received_info + received_pre).ToString("0.000"));
                total = sent + received;
                form.NetUsage_label();
            }
        }
    }
}
