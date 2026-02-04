using Oficial.Configuracion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oficial.Entidades;
using System.Windows.Forms;



namespace Oficial.Entidades
{
    public class Cliente
    {
        public int NumCliente { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Cedula { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }

        // CREAR CLIENTE
        public void CrearCli(Cliente x)
        {
            try
            {
                string sql =
                    $"INSERT INTO clientes(nombre, apellido, cedula, telefono, direccion) " +
                    $"VALUES('{x.Nombre}','{x.Apellido}','{x.Cedula}','{x.Telefono}','{x.Direccion}')";

                var mysqlconection = new ConexionMySql();
                mysqlconection.Insertar(sql);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                var log = new Log();
                log.EscribirLog(ex.Message);
            }
        }
        // ACTUALIZAR CLIENTE
        public void ActualizarCli(Cliente x)
        {
            try
            {
                string sql =
                    $"UPDATE clientes SET " +
                    $"nombre = '{x.Nombre}', " +
                    $"apellido = '{x.Apellido}', " +
                    $"cedula = '{x.Cedula}', " +
                    $"telefono = '{x.Telefono}', " +
                    $"direccion = '{x.Direccion}' " +
                    $"WHERE num_cliente = '{x.NumCliente}'";

                var mysqlconection = new ConexionMySql();
                mysqlconection.Modificar(sql);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                var log = new Log();
                log.EscribirLog(ex.Message);
            }
        }
        // ELIMINAR CLIENTE
        public void DeleteCli(Cliente x)
        {
            try
            {
                string sql =
                    $"DELETE FROM clientes WHERE num_cliente = '{x.NumCliente}'";

                var mysqlconection = new ConexionMySql();
                mysqlconection.Modificar(sql);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                var log = new Log();
                log.EscribirLog(ex.Message);
            }
        }

        // LISTAR CLIENTES
        public List<Cliente> ListarCli()
        {
            try
            {
                string sql = "SELECT * FROM clientes";

                var conexionMysql = new ConexionMySql();
                conexionMysql.AbrirConexion();
                var data = conexionMysql.Select(sql);

                List<Cliente> lista = new List<Cliente>();

                while (data.Read())
                {
                    var x = new Cliente();
                    x.NumCliente = Convert.ToInt32(data["num_cliente"]);
                    x.Nombre = data["nombre"].ToString();
                    x.Apellido = data["apellido"].ToString();
                    x.Cedula = data["cedula"].ToString();
                    x.Telefono = data["telefono"].ToString();
                    x.Direccion = data["direccion"].ToString();

                    lista.Add(x);
                }

                conexionMysql.CerrarConexion();
                return lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                var log = new Log();
                log.EscribirLog(ex.Message);
                return new List<Cliente>();
            }
        }

        // BUSCAR CLIENTE POR CÉDULA
        public List<Cliente> BuscarCli(Cliente x)
        {
            try
            {
                string sql =
                    $"SELECT * FROM clientes WHERE cedula = '{x.Cedula}'";

                var conexionMysql = new ConexionMySql();
                conexionMysql.AbrirConexion();
                var data = conexionMysql.Buscar(sql);

                List<Cliente> lista = new List<Cliente>();

                while (data.Read())
                {
                    var cli = new Cliente();
                    cli.NumCliente = Convert.ToInt32(data["num_cliente"]);
                    cli.Nombre = data["nombre"].ToString();
                    cli.Apellido = data["apellido"].ToString();
                    cli.Cedula = data["cedula"].ToString();
                    cli.Telefono = data["telefono"].ToString();
                    cli.Direccion = data["direccion"].ToString();

                    lista.Add(cli);
                }

                conexionMysql.CerrarConexion();
                return lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                var log = new Log();
                log.EscribirLog(ex.Message);
                return new List<Cliente>();
            }
        }
        public string NombreCompleto
        {
            get { return Nombre + " " + Apellido; }
        }
        public string ObtenerNombrePorId(int numCliente)
        {
            string nombre = "";
            try
            {
                var lista = this.ListarCli();
                var cli = lista.FirstOrDefault(c => c.NumCliente == numCliente);
                if (cli != null)
                    nombre = cli.NombreCompleto;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener cliente: " + ex.Message);
            }
            return nombre;
        }


    }
}
