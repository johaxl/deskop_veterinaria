using Oficial.Configuracion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oficial.Entidades
{
    public class Consulta
    {
        public int IdConsulta { get; set; }
        public int NumCliente { get; set; }
        public int NumMascota { get; set; }
        public int IdVeterinario { get; set; }
        public string? Sintomas { get; set; }
        public string? MotivoConsulta { get; set; }
        public string? Tratamiento { get; set; }
        public DateTime FechaConsulta { get; set; }

        // CREAR CONSULTA
        public void CrearConsulta(Consulta c)
        {
            try
            {
                string sql =
                    $"INSERT INTO consultas " +
                    $"(num_cliente, num_mascota, id_veterinario, sintomas, motivo_consulta, tratamiento, fecha_consulta) " +
                    $"VALUES ({c.NumCliente}, {c.NumMascota}, {c.IdVeterinario}, " +
                    $"'{c.Sintomas}', '{c.MotivoConsulta}', '{c.Tratamiento}', '{c.FechaConsulta:yyyy-MM-dd HH:mm:ss}')";

                var con = new ConexionMySql();
                con.Insertar(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear consulta: {ex.Message}");
            }
        }

        // ACTUALIZAR CONSULTA
        public void ActualizarConsulta(Consulta c)
        {
            try
            {
                string sql =
                    $"UPDATE consultas SET " +
                    $"num_cliente = {c.NumCliente}, " +
                    $"num_mascota = {c.NumMascota}, " +
                    $"id_veterinario = {c.IdVeterinario}, " +
                    $"sintomas = '{c.Sintomas}', " +
                    $"motivo_consulta = '{c.MotivoConsulta}', " +
                    $"tratamiento = '{c.Tratamiento}', " +
                    $"fecha_consulta = '{c.FechaConsulta:yyyy-MM-dd HH:mm:ss}' " +
                    $"WHERE id_consulta = {c.IdConsulta}";

                var con = new ConexionMySql();
                con.Modificar(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar consulta: {ex.Message}");
            }
        }

        // ELIMINAR CONSULTA
        public void EliminarConsulta(int idConsulta)
        {
            try
            {
                string sql = $"DELETE FROM consultas WHERE id_consulta = {idConsulta}";
                var con = new ConexionMySql();
                con.Modificar(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar consulta: {ex.Message}");
            }
        }

        // LISTAR TODAS LAS CONSULTAS
        public List<Consulta> ListarConsultas()
        {
            List<Consulta> lista = new List<Consulta>();
            try
            {
                string sql = "SELECT * FROM consultas";
                var con = new ConexionMySql();
                con.AbrirConexion();
                var data = con.Select(sql);

                while (data.Read())
                {
                    lista.Add(new Consulta
                    {
                        IdConsulta = Convert.ToInt32(data["id_consulta"]),
                        NumCliente = Convert.ToInt32(data["num_cliente"]),
                        NumMascota = Convert.ToInt32(data["num_mascota"]),
                        IdVeterinario = Convert.ToInt32(data["id_veterinario"]),
                        Sintomas = data["sintomas"].ToString(),
                        MotivoConsulta = data["motivo_consulta"].ToString(),
                        Tratamiento = data["tratamiento"].ToString(),
                        FechaConsulta = Convert.ToDateTime(data["fecha_consulta"])
                    });
                }

                con.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al listar consultas: {ex.Message}");
            }
            return lista;
        }

        // LISTAR CONSULTAS CON NOMBRES (JOIN con clientes, mascotas y veterinarios)

        public List<dynamic> ListarConsultasConNombres()
        {
            List<dynamic> lista = new List<dynamic>();
            try
            {
                string sql = @"
            SELECT c.id_consulta,
                   CONCAT(cl.nombre, ' ', cl.apellido) AS nombre_cliente,
                   m.nombre AS nombre_mascota,
                   CONCAT(v.nombre, ' ', v.apellido) AS nombre_veterinario,
                   c.fecha_consulta
            FROM consultas c
            INNER JOIN clientes cl ON c.num_cliente = cl.num_cliente
            INNER JOIN mascotas m ON c.num_mascota = m.num_mascota
            INNER JOIN veterinarios v ON c.id_veterinario = v.id_veterinario
        ";

                var con = new ConexionMySql();
                con.AbrirConexion();
                var data = con.Select(sql);

                while (data.Read())
                {
                    lista.Add(new
                    {
                        IdConsulta = Convert.ToInt32(data["id_consulta"]),
                        NombreCliente = data["nombre_cliente"].ToString(),
                        NombreMascota = data["nombre_mascota"].ToString(),
                        NombreVeterinario = data["nombre_veterinario"].ToString(),
                        Fecha = Convert.ToDateTime(data["fecha_consulta"])
                    });
                }

                con.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar consultas con nombres: " + ex.Message);
            }

            return lista;
        }

        // OBTENER CONSULTA POR ID
        public Consulta ObtenerPorId(int idConsulta)
        {
            try
            {
                string sql = $"SELECT * FROM consultas WHERE id_consulta = {idConsulta}";
                var con = new ConexionMySql();
                con.AbrirConexion();
                var data = con.Buscar(sql);

                if (data.Read())
                {
                    return new Consulta
                    {
                        IdConsulta = Convert.ToInt32(data["id_consulta"]),
                        NumCliente = Convert.ToInt32(data["num_cliente"]),
                        NumMascota = Convert.ToInt32(data["num_mascota"]),
                        IdVeterinario = Convert.ToInt32(data["id_veterinario"]),
                        Sintomas = data["sintomas"].ToString(),
                        MotivoConsulta = data["motivo_consulta"].ToString(),
                        Tratamiento = data["tratamiento"].ToString(),
                        FechaConsulta = Convert.ToDateTime(data["fecha_consulta"])
                    };
                }

                con.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener consulta: {ex.Message}");
            }

            return null;
        }
    }
}
