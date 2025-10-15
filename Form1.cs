using System.Reflection;
using System.Resources;
using System.Text;

namespace ShipAndRobot;
using System.Net.Http;
using System.IO;
using System.IO.Compression;
using Newtonsoft.Json;
using Microsoft.Web.WebView2.WinForms;
public partial class Form1 : Form
{
    
    public Form1()
    {
        InitializeComponent();
        InitializeAsync();
        // int left = (this.ClientSize.Width - button1.Width) / 2;
        // button1.Left= left;
        // 创建三个Label控件
        

        
        this.Controls.Add(webView21);
        
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        GetWeather();
    }

    private  void button1_Click(object sender, EventArgs e)
    {
        GetWeather();
    }

    private void button2_Click(object sender, EventArgs e)
    {
        Form form2 = new Form2();
        form2.Show();
    }

    private async void GetWeather()
    {
        using (HttpClient client = new HttpClient())
        {
            string url = "https://devapi.qweather.com/v7/weather/now?" + "&location=101050101" + "&key=4e8ca4cb9ab84589931c85c92cf3dce8";
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            byte[] responseBodyBytes = await response.Content.ReadAsByteArrayAsync();
            using (MemoryStream compressedStream = new MemoryStream(responseBodyBytes))
            using (GZipStream gzipStream = new GZipStream(compressedStream, CompressionMode.Decompress))
            using (StreamReader reader = new StreamReader(gzipStream, Encoding.UTF8))
            {
                string decompressedBody = await reader.ReadToEndAsync();
                dynamic data = JsonConvert.DeserializeObject(decompressedBody);
                string temp = data.now.temp;
                string feelsLike = data.now.feelsLike;
                string text = data.now.text;
                string windNows = data.now.windDir;
                tempLabel.Text = $"温度：{temp}";
                feelsLikeLabel.Text = $"体感温度：{feelsLike}";
                textLabel.Text = $"天气状况：{text}";
                windNow.Text = $"风向：{windNows}";
            }
        }
    }

    private async void InitializeAsync()
    {
        string htmlContent;
        await webView21.EnsureCoreWebView2Async(null);
        string htmlFilePath = Path.Combine(AppContext.BaseDirectory,"DT.html");
        ResourceManager rm = new ResourceManager("ShipAndRobot.Resources1", typeof(Program).Assembly);
        if (!File.Exists(htmlFilePath))
        {
            using (StreamWriter writer = new StreamWriter(htmlFilePath))
            {
                writer.Write(rm.GetString("WelcomeHtml"));
            }
        }
        webView21.Source= new Uri(htmlFilePath);
        
    }


    private void Form1_Load(object sender, EventArgs e)
    {
        
    }

    private void button3_Click(object sender, EventArgs e)
    {
        RobotForm r = new RobotForm();
        r.Show();
    }
}