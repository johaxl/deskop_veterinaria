using Oficial.Configuracion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oficial.Entidades
{
    public class Veterinarios
    {
        public class Veterinario
        {
            public int IdVeterinario { get; set; }
            public string? Cedula { get; set; }
            public string? Nombre { get; set; }
            public string? Apellido { get; set; }
            public string? Direccion { get; set; }
            public string? Telefono { get; set; }

            public string NombreCompleto
            {
                get { return Nombre + " " + Apellido; }
            }

            // Crear veterinario
            public void CrearVeterinario(Veterinario v)
            {
                try
                {
                    string sql = $"INSERT INTO veterinarios " +
                                 $"(cedula, nombre, apellido, direccion, telefono) " +
                                 $"VALUES ('{v.Cedula}', '{v.Nombre}', '{v.Apellido}', '{v.Direccion}', '{v.Telefono}')";
                    var con = new ConexionMySql();
                    con.Insertar(sql);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al crear veterinario: {ex.Message}");
                }
            }

            // Actualizar veterinario
            public void ActualizarVeterinario(Veterinario v)
            {
                try
                {
                    string sql = $"UPDATE veterinarios SET " +
                                 $"cedula = '{v.Cedula}', " +
                                 $"nombre = '{v.Nombre}', " +
                                 $"apellido = '{v.Apellido}', " +
                                 $"direccion = '{v.Direccion}', " +
                                 $"telefono = '{v.Telefono}' " +
                                 $"WHERE id_veterinario = {v.IdVeterinario}";
                    var con = new ConexionMySql();
                    con.Modificar(sql);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al actualizar veterinario: {ex.Message}");
                }
            }

            // Eliminar veterinario
            public void EliminarVeterinario(int idVeterinario)
            {
                try
                {
                    string sql = $"DELETE FROM veterinarios WHERE id_veterinario = {idVeterinario}";
                    var con = new ConexionMySql();
                    con.Modificar(sql);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar veterinario: {ex.Message}");
                }
            }

            // Listar todos los veterinarios
            public List<Veterinario> ListarVeterinarios()
            {
                List<Veterinario> lista = new List<Veterinario>();

                try
                {
                    string sql = "SELECT * FROM veterinarios";
                    var con = new ConexionMySql();
                    con.AbrirConexion();
                    var data = con.Select(sql);

                    while (data.Read())
                    {
                        lista.Add(new Veterinario
                        {
                            IdVeterinario = Convert.ToInt32(data["id_veterinario"]),
                            Cedula = data["cedula"].ToString(),
                            Nombre = data["nombre"].ToString(),
                            Apellido = data["apellido"].ToString(),
                            Direccion = data["direccion"] != DBNull.Value ? data["direccion"].ToString() : null,
                            Telefono = data["telefono"] != DBNull.Value ? data["telefono"].ToString() : null
                        });
                    }

                    con.CerrarConexion();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al listar veterinarios: {ex.Message}");
                }

                return lista;
            }

            // Obtener veterinario por ID
            public Veterinario ObtenerPorId(int idVeterinario)
            {
                try
                {
                    string sql = $"SELECT * FROM veterinarios WHERE id_veterinario = {idVeterinario}";
                    var con = new ConexionMySql();
                    con.AbrirConexion();
                    var data = con.Buscar(sql);

                    if (data.Read())
                    {
                        return new Veterinario
                        {
                            IdVeterinario = Convert.ToInt32(data["id_veterinario"]),
                            Cedula = data["cedula"].ToString(),
                            Nombre = data["nombre"].ToString(),
                            Apellido = data["apellido"].ToString(),
                            Direccion = data["direccion"] != DBNull.Value ? data["direccion"].ToString() : null,
                            Telefono = data["telefono"] != DBNull.Value ? data["telefono"].ToString() : null
                        };
                    }

                    con.CerrarConexion();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al obtener veterinario: {ex.Message}");
                }

                return null;
            }

            // Buscar veterinarios por nombre o apellido (opcional)
            public List<Veterinario> BuscarPorNombre(string texto)
            {
                List<Veterinario> lista = new List<Veterinario>();

                try
                {
                    string sql = $"SELECT * FROM veterinarios " +
                                 $"WHERE nombre LIKE '%{texto}%' OR apellido LIKE '%{texto}%'";
                    var con = new ConexionMySql();
                    con.AbrirConexion();
                    var data = con.Buscar(sql);

                    while (data.Read())
                    {
                        lista.Add(new Veterinario
                        {
                            IdVeterinario = Convert.ToInt32(data["id_veterinario"]),
                            Cedula = data["cedula"].ToString(),
                            Nombre = data["nombre"].ToString(),
                            Apellido = data["apellido"].ToString(),
                            Direccion = data["direccion"] != DBNull.Value ? data["direccion"].ToString() : null,
                            Telefono = data["telefono"] != DBNull.Value ? data["telefono"].ToString() : null
                        });
                    }

                    con.CerrarConexion();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al buscar veterinarios: {ex.Message}");
                }

                return lista;
            }

        }
    }
}
