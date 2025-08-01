using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Net;

namespace weatherApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string APIKey = "79ba851e41524aa9bd361955250108";
        void getWeather()
        {
            using (WebClient client = new WebClient())
            {
                string url = $"https://api.weatherapi.com/v1/current.json?key={APIKey}&q={TBCity.Text}&aqi=yes";
                var json = client.DownloadString(url);
                WeatherInfo.root Info = JsonConvert.DeserializeObject<WeatherInfo.root>(json);

                string iconUrl = Info.current.condition.icon;
                if (iconUrl.StartsWith("//"))
                {
                    iconUrl = "https:" + iconUrl;
                }
                piIcon.ImageLocation = iconUrl;
                lbCondition.Text = Info.current.condition.text;
                lbRegion.Text = Info.location.region;
                lbTemp.Text = Info.current.temp_c.ToString();
                lbHumidity.Text = Info.current.humidity.ToString();
                lbSpeed.Text = Info.current.wind_kph.ToString();
                lbPressure.Text = Info.current.pressure_mb.ToString();

                SetBackgroundByCondition(Info.current.is_day);
            }
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            getWeather();
        }

        private void SetBackgroundByCondition(int dayOrnight)
        {
            string imagePath = "";
            if (dayOrnight > 0)
            {
                imagePath = @"C:\Users\shrey\Downloads\Untitled design (1).png";
            }
            else
            {
                imagePath = @"C:\Users\shrey\Downloads\Untitled design.png";
            }

            if (System.IO.File.Exists(imagePath))
            {
                if (this.BackgroundImage != null)
                {
                    this.BackgroundImage.Dispose();
                }
                this.BackgroundImage = Image.FromFile(imagePath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
                this.Refresh();
            }
        }
            
    }
}
