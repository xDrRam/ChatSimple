using MySql.Data.MySqlClient;
using System.Data;

namespace backend.Clase
{
    internal class Datos
    {

        // La contraseña no va en el código. Se lee de una variable de entorno (ver README.md).
        private readonly string cadenaConexion =
            Environment.GetEnvironmentVariable("CHAT_DB")
            ?? throw new InvalidOperationException("Falta la variable de entorno CHAT_DB. Revisa README.md.");
        MySqlConnection conexion;

        private void Conectar()
        {
            try
            {
                conexion = new MySqlConnection(cadenaConexion);
                conexion.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar a la base de datos: " + ex.Message);
            }
        }

        private void Desconectar()
        {   
            try
            {
                if (conexion != null)
                {
                    conexion.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desconectar de la base de datos: " + ex.Message);
            }
        }

        public DataSet ejecutar(string comando)
        {
            try
            {
                Conectar();
                MySqlDataAdapter da = new MySqlDataAdapter(comando, conexion);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar el comando: " + ex.Message);
                return null;
            }
            finally
            {
                Desconectar();
            }
        }

        public bool ejecutarComando(string comando, params MySqlParameter[] parametros)
        {
            try
            {
                Conectar();
                MySqlCommand cmd = new MySqlCommand(comando, conexion);
                cmd.Parameters.AddRange(parametros);
                cmd.ExecuteNonQuery();
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar el comando: " + ex.Message);
                return false;
            }
            finally
            {

                Desconectar();

            }
        }

    }
}
