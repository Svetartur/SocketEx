using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SocketEx
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            IPAddress ip = IPAddress.Loopback;
            IPEndPoint ep = new IPEndPoint(ip, 8080);

            try
            {
                // Addres Family - тип адресации (InterNetwork - IPv4)
                // Scoket Teype Stream - використовуэться ТСР протоколом
                // Protocol Type - протокол транспоортноого ривня
                using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                socket.Connect(ep);

                if (socket.Connected)
                {
                    string request = "GET / HTTP/1.1\r\nHost: localhost\r\nConnection: close\r\n\r\n";
                    socket.Send(Encoding.UTF8.GetBytes(request));

                    byte[] buuffer = new byte[1024];
                    int bytesRead;

                    txtResult.Clear();
                    do
                    {
                        bytesRead = socket.Receive(buuffer); ;
                        string answer = Encoding.UTF8.GetString(buuffer, 0, bytesRead);
                        txtResult.AppendText(answer);
                    } while (bytesRead > 0);
                }

                //socket.Close();
            }
            catch (SocketException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSendRemote_Click(object sender, EventArgs e)
        {
            Uri uri = new Uri($"{txtRead.Text}");

            string request = $"GET {uri.AbsoluteUri} HTTP/1.1\r\nHost: {uri.Host}\r\nConnection: close\r\n\r\n";

            try
            {
                using Socket socket = new Socket(SocketType.Stream, ProtocolType.Tcp);

                socket.Connect(uri.Host, 80);

                if (socket.Connected)
                {
                    socket.Send(Encoding.ASCII.GetBytes(request));

                    byte[] buffer = new byte[1024];
                    int recuived;

                    txtResult.Clear();
                    do
                    {
                        recuived = socket.Receive(buffer);

                        txtResult.AppendText(Encoding.UTF8.GetString(buffer, 0, recuived));
                    } while (recuived > 0);
                }
            }
            catch (SocketException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
