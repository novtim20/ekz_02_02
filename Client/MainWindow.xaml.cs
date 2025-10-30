using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Windows;
using ClassLibrary;
using Newtonsoft.Json;

namespace Client
{
    public partial class MainWindow : Window
    {
        public static IPAddress IpAdress = IPAddress.Parse("127.0.0.3");
        public static int Port = 5001;
        public MainWindow()
        {
            InitializeComponent();
            int end = 1;
            while (end == 1)
            {
                end = ConnectServer();
            }
        }
        public int ConnectServer()
        {
            try
            {
                IPEndPoint endPoint = new IPEndPoint(IpAdress, Port);
                Socket socket = new Socket(
                    AddressFamily.InterNetwork,
                    SocketType.Stream,
                    ProtocolType.Tcp);
                socket.Connect(endPoint);
                if (socket.Connected)
                {
                    byte[] sendData = Encoding.UTF8.GetBytes("GetData");
                    socket.Send(sendData);
                    byte[] receiveData = new byte[10400000];
                    socket.Receive(receiveData);
                    
                    string sData = Encoding.UTF8.GetString(receiveData, 0, receiveData.Count());
                    ViewModelMessage viewModelMessage = JsonConvert.DeserializeObject<ViewModelMessage>(sData);
                    foreach(string message in viewModelMessage.Message)
                    {
                        stackPanel.Children.Add(new Item(message));
                    }
                    return 0;
                }
                return 1;
            }
            catch { return 1; }
        }
    }
}
