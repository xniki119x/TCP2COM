using System.IO.Ports;
using System.Net.Sockets;
using System.Windows.Forms;

namespace TCP2COM
{
    public partial class TCP2COMForm : Form
    {
        Thread thread_tcp;
        Thread thread_com;
        Thread thread_update_coms;
        bool tcp_isReady = false;
        bool com_isReady = false;

        TcpClient client;
        NetworkStream stream;
        SerialPort serialPort;
        //Stream serialStream;

        public TCP2COMForm()
        {
            InitializeComponent();
            init();
        }
        public String getCOMPort()
        {
            return cb_com_port.Text;
        }
        public String getTCPAddressFromForm()
        {
            return tb_tcp_address.Text;
        }
        public int getTCPPortFromForm()
        {
            int tcpPort = int.Parse(tb_tcp_port.Text);
            return tcpPort;
        }
        public void setCOMConnectionRefresh()
        {
            com_isReady = false;
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
            }
            pb_com_status.Image = Properties.Resources.image_refresh;
        }
        public void setTCPConnectionRefresh()
        {
            tcp_isReady = false;
            if(client != null && client.Connected)
            {
                client.Close();
            }
            pb_tcp_status.Image = Properties.Resources.image_refresh;
        }
        public void setTCPConnectionSuccess()
        {
            tcp_isReady = true;
            pb_tcp_status.Image = Properties.Resources.image_success;
        }
        public void setCOMConnectionSuccess()
        {
            com_isReady = true;
            pb_com_status.Image = Properties.Resources.image_success;
        }
        public bool transferIsReady()
        {
            return tcp_isReady && com_isReady;
        }
        public void setCOMS(String[] ports)
        {
            cb_com_port.Items.Clear();
            cb_com_port.Items.AddRange(ports);
            //if (cb_com_port.Text.Length == 0 && ports.Length > 0)
            //{
            //    cb_com_port.SelectedItem = ports[0];
            //}
        }
        private void init()
        {

            thread_tcp = new Thread(() =>
            {
                while (true)
                {
                    if (IsHandleCreated)
                    {
                        try
                        {
                            string address = "127.0.0.1";
                            int port = 877;
                            Invoke(new Action(() => address = getTCPAddressFromForm()));
                            Invoke(new Action(() => port = getTCPPortFromForm()));
                            client = new TcpClient();

                            if (client.ConnectAsync(address, port).Wait(2000))
                            {
                                stream = client.GetStream();
                                setTCPConnectionSuccess();
                                while (client.Connected)
                                {
                                    if (transferIsReady() && client.Available > 0)
                                    {
                                        byte[] buf = new byte[2048];
                                        int size = client.GetStream().Read(buf, 0, client.Available);
                                        serialPort.Write(buf, 0, size);

                                    }
                                }
                                setTCPConnectionRefresh();
                            }
                            else
                            {
                                setTCPConnectionRefresh();
                            }
                        }
                        catch (Exception e)
                        {
                            //MessageBox.Show(e.ToString());
                        }
                    }
                    Thread.Sleep(1000);
                }
            });
            thread_com = new Thread(() =>
            {
                while (true)
                {
                    if (IsHandleCreated)
                    {
                        try
                        {
                            String COMPort = "COM10";
                            Invoke(new Action(() => COMPort = getCOMPort()));
                            serialPort = new SerialPort(COMPort,
                                19200,
                                Parity.None,
                                8,
                                StopBits.One);
                            serialPort.Handshake = Handshake.None;
                            if (serialPort.IsOpen) serialPort.Close();
                            //serialPort.BaudRate = baudrate;
                            serialPort.Open();
                            //serialStream = serialPort.BaseStream;
                            setCOMConnectionSuccess();
                            while (serialPort.IsOpen)
                            {
                                if (transferIsReady() && serialPort.BytesToRead > 0)
                                {
                                    int _byte = serialPort.ReadByte();
                                    stream.WriteByte((byte)_byte);
                                    stream.Flush();
                                }
                            }
                            serialPort.Close();
                            setCOMConnectionRefresh();
                        }
                        catch (Exception e)
                        {
                            //MessageBox.Show(e.ToString());
                        }
                    }
                    Thread.Sleep(1000);
                }
            });
            thread_update_coms = new Thread(() =>
            {
                while (true)
                {
                    if (IsHandleCreated)
                    {
                        try
                        {
                            String[] ports = SerialPort.GetPortNames();
                            Invoke(new Action(() => setCOMS(ports)));
                        }
                        catch (Exception e)
                        {
                            //MessageBox.Show(e.Message);
                        }
                    }
                    Thread.Sleep(2000);
                }
            });
            thread_tcp.IsBackground = true;
            thread_com.IsBackground = true;
            thread_update_coms.IsBackground = true;
            thread_tcp.Start();
            thread_com.Start();
            thread_update_coms.Start();
        }

        private void cb_com_port_TextChanged(object sender, EventArgs e)
        {
            setCOMConnectionRefresh();
        }

        private void tb_tcp_address_TextChanged(object sender, EventArgs e)
        {
            setTCPConnectionRefresh();
        }
    }
}
