using ScottPlot.Panels;
using System.Diagnostics;
using System.Runtime.InteropServices;
namespace WinFormsApp100
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow(); // получить доступ к онку

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        private Dictionary<string, double> appsTimersDict = new Dictionary<string, double>();
        TimeSpan duration;
        DateTime startTimeApp = DateTime.Now;
        string titleOfWindow = null;
        string titleActiveWindow;
        uint pid;
        public Form1()
        {
            InitializeComponent();
            listView.Columns.Add("Название", 400);
            listView.Columns.Add("Время", 400);
            listView.HeaderStyle = ColumnHeaderStyle.None;
            listView.Columns.Add("", listView.Width);

            // график
            double[] graphicValues = { 10, 20, 30 };
            var pie = formsPlot1.Plot.Add.Pie(graphicValues);
            formsPlot1.Update();

            timer1.Start();
        }

        private string GetTitleWindowById(IntPtr hWnd)
        {
            try
            {
                GetWindowThreadProcessId(hWnd, out pid);
                Process process = Process.GetProcessById((int)pid);
                return process.MainModule.FileVersionInfo.FileDescription;
            }
            catch (System.ComponentModel.Win32Exception) { return "0"; }
            catch (InvalidOperationException) { return "0"; }
            catch (NotSupportedException) { return "0"; }
        }

        public static int countEntrance(string word, char symbol)
        {
            int resultOccurence = 0;
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == symbol)
                    resultOccurence += 1;
            }
            return resultOccurence;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            IntPtr hWnd = GetForegroundWindow();
            titleActiveWindow = GetTitleWindowById(hWnd);

            if (titleActiveWindow == "0" || hWnd == IntPtr.Zero || titleActiveWindow == "WinFormsApp100")
                return;
            if (titleOfWindow == null) 
            {
                titleOfWindow = titleActiveWindow;
            }
            if (titleActiveWindow != titleOfWindow)
            { 
                WhenWindowClosedOrSwitchDict(titleActiveWindow, titleOfWindow);
                titleOfWindow = titleActiveWindow;
            }
        }

        private void formsPlot1_Load(object sender, EventArgs e){}

        private void AddOrUpdateAppInList()
        {
            ListViewItem existingItem = null;
            foreach (ListViewItem item in listView.Items)
            {
                if (item.Text == titleOfWindow)
                {
                    existingItem = item;
                    break;
                }
            }
            if (existingItem != null)
            { 
                existingItem.SubItems[1].Text = appsTimersDict[titleOfWindow] + " секунд";
            }
            else
            {
                ListViewItem newItem = new ListViewItem(titleOfWindow);
                newItem.SubItems.Add(appsTimersDict[titleOfWindow] + " секунд");
                listView.Items.Add(newItem);
            }
        }
        
        private void AddOrUpdateAppInDict()
        {
            duration = DateTime.Now - startTimeApp;
            double durationInSeconds = Math.Round(duration.TotalSeconds);
            if (appsTimersDict.ContainsKey(titleOfWindow)) 
            { 
                appsTimersDict[titleOfWindow] += durationInSeconds;
            }
            else
            {
                appsTimersDict.Add(titleOfWindow, durationInSeconds);
            }
        }

        private void WhenWindowClosedOrSwitchDict(string titleActiveWindow, string titleOfWindow)
        {
            if (titleOfWindow != null && titleOfWindow != "0")
            {
                AddOrUpdateAppInDict();
                AddOrUpdateAppInList();
            }
            startTimeApp = DateTime.Now;
        }
    }
}