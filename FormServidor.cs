using backend.Clase;
using MySql.Data.MySqlClient;
using System.Data;
using System.Net;
using System.Net.Sockets;

namespace backend
{
    public partial class FormServidor : Form
    {
        // El servidor gestiona la lista de todos los usuarios
        private TcpClient cliente;
        private StreamReader reader;
        private StreamWriter writer;
        private readonly List<StreamWriter> clientesConectados = new List<StreamWriter>();
        private readonly object lockClientes = new object();

        // El servidor es el ÚNICO que toca la base de datos
        Datos dt = new Datos();
        DataSet ds = new DataSet();

        public FormServidor() => InitializeComponent();

        private async void btnIniciarServidor_Click(object sender, EventArgs e)
        {
        }

        private string getIP()
        {
            string hostName = Dns.GetHostName();
            string myIP = "";
            IPHostEntry host = Dns.GetHostEntry(hostName);

            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork) // Filtra IPv4
                {
                    myIP = ip.ToString();
                    break;
                }
            }
            return myIP;
        }
        private void ConfigurarStreams()
        {
            NetworkStream stream = cliente.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream) { AutoFlush = true };
        }

        private async Task ManejarCliente(TcpClient tcpCliente)
        {
            NetworkStream stream = tcpCliente.GetStream();
            StreamReader clientReader = new StreamReader(stream);
            StreamWriter clientWriter = new StreamWriter(stream) { AutoFlush = true };

            // agregamos al cliente a la lista para que reciba mensajes de otros
            lock (lockClientes) { clientesConectados.Add(clientWriter); }

            try
            {
                while (tcpCliente.Connected)
                {
                    string mensajeRecibido = await clientReader.ReadLineAsync();
                    if (mensajeRecibido == null) break;

                    // guardamoss
                    _ = Task.Run(() => {
                        try
                        {
                            int sep = mensajeRecibido.IndexOf(':');
                            string usuario = (sep > 0) ? mensajeRecibido.Substring(0, sep).Trim() : "Anon";
                            string contenido = (sep > 0) ? mensajeRecibido.Substring(sep + 1).Trim() : mensajeRecibido;
                            dt.ejecutarComando("INSERT INTO mensajes (usuario, contenido) VALUES (@usuario, @contenido)",
                                new MySqlParameter("@usuario", usuario),
                                new MySqlParameter("@contenido", contenido));
                        }
                        catch {  }
                    });

                   
                    rtbHistorial.Invoke((MethodInvoker)(() => rtbHistorial.AppendText(mensajeRecibido + "\r\n")));

                  
                    await DifundirMensajeAsync(mensajeRecibido, clientWriter);
                }
            }
            catch (Exception) { }
            finally
            {
                lock (lockClientes) { clientesConectados.Remove(clientWriter); }
                tcpCliente.Close();
                rtbHistorial.Invoke((MethodInvoker)(() => rtbHistorial.AppendText("[SISTEMA]: Un cliente se ha ido.\r\n")));
            }
        }

        private async Task DifundirMensajeAsync(string mensaje, StreamWriter emisor)
        {
            List<StreamWriter> copia;
            lock (lockClientes) { copia = new List<StreamWriter>(clientesConectados); }

            foreach (StreamWriter sw in copia)
            {
                // No se lo mandamos a quien lo escribió (el cliente ya lo puso en su rtb local con "[Yo]")
                if (sw == emisor) continue;
                try 
                {
                   await sw.WriteLineAsync(mensaje); 
                }
                catch 
                {

                }
            }
        }

        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                int puerto = int.Parse(txtPuerto.Text);
                string ipServidor = getIP();
                TcpListener listener = new TcpListener(IPAddress.Any, puerto);
                listener.Start();

                // Usamos tu método getIP() si lo tienes, o simplemente informamos
                rtbHistorial.AppendText($"Servidor escuchando en {ipServidor}:{puerto}...\r\n");

                while (true)
                {
                    TcpClient nuevoCliente = await listener.AcceptTcpClientAsync();
                    rtbHistorial.AppendText("¡Alguien se ha conectado!\r\n");

                    // Disparamos la tarea para este cliente específico
                    _ = ManejarCliente(nuevoCliente);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar: " + ex.Message);
            }
        }

    }
}
