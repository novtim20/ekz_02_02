using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using ClassLibrary;
using HtmlAgilityPack;
using Newtonsoft.Json;

namespace Server
{
    internal class Program
    {
        public static IPAddress IpAdress = IPAddress.Parse("127.0.0.3");
        public static int Port = 5001;
        static void Main(string[] args)
        {
            CreateServer();
        }
        public static string GetHtml()
        {
            string uri = "https://phtt.ru/news/2024/";
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            string data = new StreamReader(response.GetResponseStream()).ReadToEnd();
            return data;
        }
        public static List<string> GetEvents()
        {
            HtmlDocument document = new HtmlDocument();
            document.LoadHtml(GetHtml());
            var Node = document.DocumentNode;
            var events = Node.Descendants(0).Where(n => n.HasClass("news"));
            List<string> result = new List<string>();
            foreach ( var e in events )
            {
                string header = e.Descendants(0).First(n => n.HasClass("header")).InnerText;
                string text = e.Descendants(0).First(n => n.HasClass("text")).InnerText;
                result.Add(header + "^" + text);
            }
            return result;
        }
        public static void CreateServer()
        {
            try
            {
                IPEndPoint endPoint = new IPEndPoint(IpAdress, Port);
                Socket socket = new Socket(
                    AddressFamily.InterNetwork,
                    SocketType.Stream,
                    ProtocolType.Tcp);
                socket.Bind(endPoint);
                socket.Listen(10);
                while (true)
                {
                    Socket handler = socket.Accept();
                    string data;
                    byte[] bytes = new byte[10400000];
                    handler.Receive(bytes);
                    data = Encoding.UTF8.GetString(bytes, 0, 7);
                    if (data == "GetData")
                    {
                        ViewModelMessage message = new ViewModelMessage(GetEvents());
                        var jObject = JsonConvert.SerializeObject(message);
                        byte[] byteRec = Encoding.UTF8.GetBytes(jObject);
                        handler.Send(byteRec);
                    }
                }
            }
            catch { }
        }
    }
}
