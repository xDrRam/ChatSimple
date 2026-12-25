using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace backend
{
    public partial class FormCliente : Form
    {
        private TcpClient cliente;
        private StreamReader reader;
        private StreamWriter writer;

        public FormCliente() => InitializeComponent();

        private async Task RecibirMensajes()
        {
            try
            {
                while (cliente != null && cliente.Connected)
                {
                    string mensaje = await reader.ReadLineAsync();
                    // null significa que el servidor cerró la conexión
                    if (mensaje == null) break;
                    rtbHistorial.Invoke((MethodInvoker)(() => rtbHistorial.AppendText(mensaje + "\r\n")));
                }
            }
            catch (IOException)
            {
                // Se perdió la conexión
            }
            writer = null;
            if (!IsDisposed) rtbHistorial.AppendText("Desconectado.\r\n");
        }

        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                cliente = new TcpClient();
                await cliente.ConnectAsync(txtIp.Text, int.Parse(txtPuerto.Text));

                NetworkStream stream = cliente.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                _ = RecibirMensajes();
                rtbHistorial.AppendText("¡Conectado al servidor!\r\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar: " + ex.Message);
            }
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMensaje.Text)) return;

            if (writer == null)
            {
                MessageBox.Show("Primero conéctate al servidor.");
                return;
            }

            string mensajeFormateado = $"{txtNombre.Text}: {txtMensaje.Text}";

            // Enviamos al servidor
            try
            {
                await writer.WriteLineAsync(mensajeFormateado);
            }
            catch (IOException)
            {
                MessageBox.Show("No se pudo enviar el mensaje. Se perdió la conexión.");
                return;
            }

            // Lo ponemos en nuestro propio historial
            rtbHistorial.AppendText($"[Yo] {mensajeFormateado}\r\n");
            txtMensaje.Clear();
        }
    }
}
