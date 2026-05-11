using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IWshRuntimeLibrary;
using System.Diagnostics;
using System.IO;

namespace 宿舍流量管理
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            List<string> shortcutPaths = GetQuickFromFolder(systemStartPath, appAllPath);
            if (shortcutPaths.Count > 0)
            {
                checkBox1.Checked = true;
            }
            button1.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Save();            
        }

        /// <summary>
        /// 快捷方式名稱-任意自定義
        /// </summary>
        private const string QuickName = "宿舍流量管理";

        /// <summary>
        /// 自動獲取系統自動啟動目錄
        /// </summary>
        private string systemStartPath { get { return Environment.GetFolderPath(Environment.SpecialFolder.Startup); } }

        /// <summary>
        /// 自動獲取程式完整路徑
        /// </summary>
        private string appAllPath { get { return Process.GetCurrentProcess().MainModule.FileName; } }

        /// <summary>
        /// 自動獲取桌面目錄
        /// </summary>
        private string desktopPath { get { return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory); } }

        /// <summary>
        /// 設定開機自動啟動-只需要呼叫改方法就可以了引數裡面的bool變數是控制開機啟動的開關的，預設為開啟自啟啟動
        /// </summary>
        /// <param name="onOff">自啟開關</param>
        public void SetMeAutoStart(bool onOff = true)
        {
            if (onOff)//開機啟動
            {
                //獲取啟動路徑應用程式快捷方式的路徑集合
                List<string> shortcutPaths = GetQuickFromFolder(systemStartPath, appAllPath);
                //存在2個以快捷方式則保留一個快捷方式-避免重複多於
                if (shortcutPaths.Count >= 2)
                {
                    for (int i = 1; i < shortcutPaths.Count; i++)
                    {
                        DeleteFile(shortcutPaths[i]);
                    }
                }
                else if (shortcutPaths.Count < 1)//不存在則建立快捷方式
                {
                    CreateShortcut(systemStartPath, QuickName, appAllPath, "宿舍流量管理");
                }
            }
            else//開機不啟動
            {
                //獲取啟動路徑應用程式快捷方式的路徑集合
                List<string> shortcutPaths = GetQuickFromFolder(systemStartPath, appAllPath);
                //存在快捷方式則遍歷全部刪除
                if (shortcutPaths.Count > 0)
                {
                    for (int i = 0; i < shortcutPaths.Count; i++)
                    {
                        DeleteFile(shortcutPaths[i]);
                    }
                }
            }
            //建立桌面快捷方式-如果需要可以取消註釋
            //CreateDesktopQuick(desktopPath, QuickName, appAllPath);
        }

        /// <summary>
        ///  向目標路徑建立指定檔案的快捷方式
        /// </summary>
        /// <param name="directory">目標目錄</param>
        /// <param name="shortcutName">快捷方式名字</param>
        /// <param name="targetPath">檔案完全路徑</param>
        /// <param name="description">描述</param>
        /// <param name="iconLocation">圖示地址</param>
        /// <returns>成功或失敗</returns>
        private bool CreateShortcut(string directory, string shortcutName, string targetPath, string description = null, string iconLocation = null)
        {
            try
            {
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);                         //目錄不存在則建立
                //新增引用 Com 中搜尋 Windows Script Host Object Model
                string shortcutPath = Path.Combine(directory, string.Format("{0}.lnk", shortcutName));          //合成路徑
                WshShell shell = new IWshRuntimeLibrary.WshShell();
                IWshShortcut shortcut = (IWshRuntimeLibrary.IWshShortcut)shell.CreateShortcut(shortcutPath);    //建立快捷方式物件
                shortcut.TargetPath = targetPath;                                                               //指定目標路徑
                shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);                                  //設定起始位置
                shortcut.WindowStyle = 1;                                                                       //設定執行方式，預設為常規視窗
                shortcut.Description = description;                                                             //設定備註
                shortcut.IconLocation = string.IsNullOrWhiteSpace(iconLocation) ? targetPath : iconLocation;    //設定圖示路徑
                shortcut.Save();                                                                                //儲存快捷方式
                return true;
            }
            catch (Exception ex)
            {
                string temp = ex.Message;
                temp = "";
            }
            return false;
        }

        /// <summary>
        /// 獲取指定資料夾下指定應用程式的快捷方式路徑集合
        /// </summary>
        /// <param name="directory">資料夾</param>
        /// <param name="targetPath">目標應用程式路徑</param>
        /// <returns>目標應用程式的快捷方式</returns>
        private List<string> GetQuickFromFolder(string directory, string targetPath)
        {
            List<string> tempStrs = new List<string>();
            tempStrs.Clear();
            string tempStr = null;
            string[] files = Directory.GetFiles(directory, "*.lnk");
            if (files == null || files.Length < 1)
            {
                return tempStrs;
            }
            for (int i = 0; i < files.Length; i++)
            {
                //files[i] = string.Format("{0}\{1}", directory, files[i]);
                tempStr = GetAppPathFromQuick(files[i]);
                if (tempStr == targetPath)
                {
                    tempStrs.Add(files[i]);
                }
            }
            return tempStrs;
        }

        /// <summary>
        /// 獲取快捷方式的目標檔案路徑-用於判斷是否已經開啟了自動啟動
        /// </summary>
        /// <param name="shortcutPath"></param>
        /// <returns></returns>
        private string GetAppPathFromQuick(string shortcutPath)
        {
            //快捷方式檔案的路徑 = @"d:Test.lnk";
            if (System.IO.File.Exists(shortcutPath))
            {
                WshShell shell = new WshShell();
                IWshShortcut shortct = (IWshShortcut)shell.CreateShortcut(shortcutPath);
                //快捷方式檔案指向的路徑.Text = 當前快捷方式檔案IWshShortcut類.TargetPath;
                //快捷方式檔案指向的目標目錄.Text = 當前快捷方式檔案IWshShortcut類.WorkingDirectory;
                return shortct.TargetPath;
            }
            else
            {
                return "";
            }
        }

        /// <summary>
        /// 根據路徑刪除檔案-用於取消自啟時從計算機自啟目錄刪除程式的快捷方式
        /// </summary>
        /// <param name="path">路徑</param>
        private void DeleteFile(string path)
        {
            FileAttributes attr = System.IO.File.GetAttributes(path);
            if (attr == FileAttributes.Directory)
            {
                Directory.Delete(path, true);
            }
            else
            {
                System.IO.File.Delete(path);
            }
        }

        /// <summary>
        /// 在桌面上建立快捷方式-如果需要可以呼叫
        /// </summary>
        /// <param name="desktopPath">桌面地址</param>
        /// <param name="appPath">應用路徑</param>
        public void CreateDesktopQuick(string desktopPath = "", string quickName = "", string appPath = "")
        {
            List<string> shortcutPaths = GetQuickFromFolder(desktopPath, appPath);
            //如果沒有則建立
            if (shortcutPaths.Count < 1)
            {
                CreateShortcut(desktopPath, quickName, appPath, "軟體描述");
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {            
            SetMeAutoStart(checkBox1.Checked);
        }
    }
}
