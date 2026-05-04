using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp1
{
    public partial class Alarms : Form
    {
        Alarm[] alarmList = new Alarm[10];
        int currentAlarmCount = 0;

        public Alarms()
        {
            InitializeComponent();
            timer2.Interval = 1000;
            timer2.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAlarmsFromFile();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (currentAlarmCount < 5)
            {
                Alarm newAlarm = new Alarm(dtpTime1.Value, txtMessage1.Text);
                alarmList[currentAlarmCount] = newAlarm;
                currentAlarmCount++;

                UpdateAlarmListUI();
                MessageBox.Show("تم إضافة المنبه بنجاح!", "نجاح");
            }
            else
            {
                MessageBox.Show("القائمة ممتلئة! الحد الأقصى 5 منبهات.", "تنبيه");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int selectedIndex = lstAlarms.SelectedIndex;
            if (selectedIndex != -1 && selectedIndex < currentAlarmCount)
            {
                alarmList[selectedIndex].AlarmTime = dtpTime1.Value;
                alarmList[selectedIndex].Message = txtMessage1.Text;
                alarmList[selectedIndex].Status = AlarmStatus.Active;

                UpdateAlarmListUI();
                MessageBox.Show("تم تعديل المنبه بنجاح!", "تحديث");
            }
            else
            {
                MessageBox.Show("الرجاء تحديد منبه من القائمة أولاً لتعديله.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int selectedIndex = lstAlarms.SelectedIndex;
            if (selectedIndex != -1 && selectedIndex < currentAlarmCount && selectedIndex < currentAlarmCount)  
            {
                for (int i = selectedIndex; i < currentAlarmCount - 1; i++)
                {
                    alarmList[i] = alarmList[i + 1];
                }

                alarmList[currentAlarmCount - 1] = null;
                currentAlarmCount--;

                UpdateAlarmListUI();
                MessageBox.Show("تم حذف المنبه بنجاح!", "حذف");
            }
            else
            {
                MessageBox.Show("الرجاء تحديد منبه من القائمة أولاً لحذفه.");
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            lblCurrentTime.Text = DateTime.Now.ToString("hh:mm:ss tt");

            for (int i = 0; i < currentAlarmCount; i++)
            {
                if (alarmList[i] != null && alarmList[i].Status == AlarmStatus.Active)
                {
                    if (DateTime.Now.Hour == alarmList[i].AlarmTime.Hour &&
                        DateTime.Now.Minute == alarmList[i].AlarmTime.Minute)
                    {
                        alarmList[i].Status = AlarmStatus.Fired;
                        UpdateAlarmListUI();
                        MessageBox.Show(alarmList[i].Message, "تنبيه المنبه!");
                    }
                }
            }
        }

        private void lstAlarms_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedIndex = lstAlarms.SelectedIndex;
            if (selectedIndex != -1 && selectedIndex < currentAlarmCount && alarmList[selectedIndex] != null)
            {
                dtpTime1.Value = alarmList[selectedIndex].AlarmTime;
                txtMessage1.Text = alarmList[selectedIndex].Message;
            }
        }

        private void UpdateAlarmListUI()
        {
            lstAlarms.Items.Clear();
            for (int i = 0; i < currentAlarmCount; i++)
            {
                if (alarmList[i] != null)
                {
                    string statusText = alarmList[i].Status == AlarmStatus.Active ? "نشط" : "انتهى";
                    string alarmInfo = $"{i + 1}. {alarmList[i].Message} - [{alarmList[i].AlarmTime.ToShortTimeString()}] - ({statusText})";
                    lstAlarms.Items.Add(alarmInfo);
                }
            }
            SaveAlarmsToFile();
        }

        private void SaveAlarmsToFile()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter("alarms.txt"))
                {
                    for (int i = 0; i < currentAlarmCount; i++)
                    {
                        if (alarmList[i] != null)
                            sw.WriteLine($"{alarmList[i].AlarmTime}|{alarmList[i].Message}|{alarmList[i].Status}");
                    }
                }
            }
            catch
            {
            }
        }

        private void LoadAlarmsFromFile()
        {
            if (File.Exists("alarms.txt"))
            {
                try
                {
                    string[] lines = File.ReadAllLines("alarms.txt");
                    currentAlarmCount = 0;

                    foreach (string line in lines)
                    {
                        if (currentAlarmCount >= 5) break;

                        string[] parts = line.Split('|');
                        if (parts.Length == 3)
                        {
                            DateTime t = DateTime.Parse(parts[0]);
                            Alarm a = new Alarm(t, parts[1]);
                            a.Status = (AlarmStatus)Enum.Parse(typeof(AlarmStatus), parts[2]);

                            alarmList[currentAlarmCount] = a;
                            currentAlarmCount++;
                        }
                    }
                    UpdateAlarmListUI();
                }
                catch { /* التعامل مع حالة ملف تالف */ }
            }
        }
    }

    public enum AlarmStatus { Active, Fired }

    public class NotificationItem
    {
        public DateTime AlarmTime { get; set; }
        public string Message { get; set; }
        public NotificationItem(DateTime time, string msg) { AlarmTime = time; Message = msg; }
    }

    public class Alarm : NotificationItem
    {
        public AlarmStatus Status { get; set; }
        public Alarm(DateTime time, string msg) : base(time, msg) { Status = AlarmStatus.Active; }
    }
}