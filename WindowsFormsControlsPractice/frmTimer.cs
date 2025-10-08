using Microsoft.SqlServer.Server;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class frmTimer : Form
    {
        public frmTimer()
        {
            InitializeComponent();
        }

        private void frmTimer_Load(object sender, EventArgs e)
        {
            Clock.Start();

            // timer
            cbHours.Items.AddRange(Range(24));
            cbMinutes.Items.AddRange(Range(60));
            cbSeconds.Items.AddRange(Range(60));

            cbHours.SelectedIndex = 0;
            cbMinutes.SelectedIndex = 0;
            cbSeconds.SelectedIndex = 0;

        }

        ////////// Clock
        private void Clock_Tick(object sender, EventArgs e)
        {
            lbClock.Text = DateTime.Now.ToString("HH:mm:ss");

            if (DateTime.Now.Hour < 12)
                label2.Text = "AM";
            else
                label2.Text = "PM";
        }


        ////////// Timer
        int tm_hours = 0, tm_minutes = 0, tm_seconds = 0;
        
        object[] Range(int length)
        {
            object[] arr = new object[length];

            for (int i = 0; i < length; i++) 
            {
                arr[i] = i; 
            }
            
            return arr;
        }

        string TimeAsString(string sec, string min, string hr)
        {
            return hr.PadLeft(2, '0') + ":" + min.PadLeft(2, '0') + ":" + sec.PadLeft(2, '0');
        }

        private void cbTimer_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbTimer.Text = TimeAsString(cbSeconds.Text, cbMinutes.Text, cbHours.Text);

            tm_hours = cbHours.SelectedIndex;
            tm_minutes = cbMinutes.SelectedIndex;
            tm_seconds = cbSeconds.SelectedIndex;
        }

        private void EvaluateTimer()
        {
            if (tm_hours == 0 && tm_minutes == 0 && tm_seconds == 0)
            {
                timer.Stop();
                return;
            }

            if (tm_seconds != 0)
            {
                tm_seconds--;
            }
            else
            {
                if (tm_minutes != 0)
                {
                    tm_seconds = 59;
                    tm_minutes--;
                }
                else if (tm_hours != 0)
                {
                    tm_hours--;
                    tm_minutes = 59;
                    tm_seconds = 59;
                }

            }
        }
        private async void timer_Tick(object sender, EventArgs e)
        {

            await Task.Run(() => EvaluateTimer());
            
            lbTimer.Text = TimeAsString(tm_seconds.ToString(), tm_minutes.ToString(), tm_hours.ToString());
        }

        private void Timer_StartButton_Click(object sender, EventArgs e)
        {
            if (cbHours.SelectedIndex > 0 || cbMinutes.SelectedIndex > 0 || cbSeconds.SelectedIndex > 0)
                timer.Start();
        }

        private void Timer_PauseButton_Click(object sender, EventArgs e)
        {
            timer.Stop();
        }

        private void Timer_StopButton_Click(object sender, EventArgs e)
        {
            if (timer.Enabled)
            {
                timer.Stop();

            }
            else
            {
                cbHours.SelectedIndex = 0;
                cbMinutes.SelectedIndex = 0;
                cbSeconds.SelectedIndex = 0;
            }

            //tm_hours =   cbHours.SelectedIndex;
            //tm_minutes = cbMinutes.SelectedIndex;
            //tm_seconds = cbSeconds.SelectedIndex;

            lbTimer.Text = TimeAsString(cbSeconds.Text, cbMinutes.Text, cbHours.Text);
            
        }


        ////////// Stop Watch

        int sw_seconds = 0, sw_minutes = 0, sw_hours = 0;

        private void StopWatch_StartButton_Click(object sender, EventArgs e)
        {
            StopWatch.Start();
        }

        private void StopWatch_StopButton_Click(object sender, EventArgs e)
        {
            StopWatch.Stop();
            sw_seconds = 0;
            lbStopWatch.Text = "00:00:00";

        }

        private void StopWatch_PauseButton_Click(object sender, EventArgs e)
        {
            StopWatch.Stop();
        }

        private void StopWatch_Tick(object sender, EventArgs e)
        {
            if (sw_seconds != 59)
            {
                sw_seconds++;
            }
            else
            {
                sw_seconds = 0;

                if (sw_minutes != 59)
                {
                    sw_minutes++;
                }
                else
                {
                    sw_minutes = 0;
                    sw_hours++;
                }
            }

            lbStopWatch.Text = TimeAsString($"{sw_seconds}", $"{sw_minutes}", $"{sw_hours}");
        }
    }
}
