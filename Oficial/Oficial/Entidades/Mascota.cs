using Oficial.Configuracion;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Oficial.Entidades
{
    public class Mascota
    {
        public int NumMascota { get; set; }
        public string? Nombre { get; set; }
        public string? Especie { get; set; }
        public string? Raza { get; set; }
        public string? Caracteristicas { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? Sexo { get; set; }
        public string? Imagen { get; set; }
        public int NumCliente { get; set; }

        // Propiedad para mostrar en el ComboBox

        public string NombreCompleto
        {
            get
            {
                // Maneja que Nombre o Raza
                string nom = string.IsNullOrEmpty(Nombre) ? "SinNombre" : Nombre;
                string raza = string.IsNullOrEmpty(Raza) ? "" : $" ({Raza})";
                return nom + raza;
            }
        }


        // CREAR MASCOTA

        public void CrearMascota(Mascota m)
        {
            try
            {
                string sql =
                    $"INSERT INTO mascotas " +
                    $"(nombre, especie, raza, caracteristicas, fecha_nacimiento, sexo, imagen, num_cliente) " +
                    $"VALUES (" +
                    $"'{m.Nombre}', '{m.Especie}', '{m.Raza}', '{m.Caracteristicas}', " +
                    $"'{m.FechaNacimiento:yyyy-MM-dd}', '{m.Sexo}', '{m.Imagen}', {m.NumCliente})";

                var con = new ConexionMySql();
                con.Insertar(sql);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ACTUALIZAR MASCOTA
        public void ActualizarMascota(Mascota m)
        {
            try
            {
                string sql =
                    $"UPDATE mascotas SET " +
                    $"nombre = '{m.Nombre}', " +
                    $"especie = '{m.Especie}', " +
                    $"raza = '{m.Raza}', " +
                    $"caracteristicas = '{m.Caracteristicas}', " +
                    $"fecha_nacimiento = '{m.FechaNacimiento:yyyy-MM-dd}', " +
                    $"sexo = '{m.Sexo}', " +
                    $"imagen = '{m.Imagen}', " +
                    $"num_cliente = {m.NumCliente} " +
                    $"WHERE num_mascota = {m.NumMascota}";

                var con = new ConexionMySql();
                con.Modificar(sql);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ELIMINAR MASCOTA
        public void EliminarMascota(int numMascota)
        {
            try
            {
                string sql = $"DELETE FROM mascotas WHERE num_mascota = {numMascota}";
                var con = new ConexionMySql();
                con.Modificar(sql);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // LISTAR TODAS LAS MASCOTAS

        public List<Mascota> ListarMascotas()
        {
            List<Mascota> lista = new List<Mascota>();

            try
            {
                string sql = "SELECT * FROM mascotas";
                var con = new ConexionMySql();
                con.AbrirConexion();
                var data = con.Select(sql);

                while (data.Read())
                {
                    var mascota = new Mascota
                    {
                        NumMascota = Convert.ToInt32(data["num_mascota"]),
                        Nombre = data["nombre"].ToString(),
                        Especie = data["especie"].ToString(),
                        Raza = data["raza"].ToString(),
                        // Manejar DBNull.Value
                        Caracteristicas = data["caracteristicas"] != DBNull.Value
                                        ? data["caracteristicas"].ToString()
                                        : null,
                        // Manejar fecha NULL
                        FechaNacimiento = data["fecha_nacimiento"] != DBNull.Value
                                        ? Convert.ToDateTime(data["fecha_nacimiento"])
                                        : DateTime.MinValue,
                        Sexo = data["sexo"].ToString(),
                        // Manejar imagen NULL
                        Imagen = data["imagen"] != DBNull.Value
                                ? data["imagen"].ToString()
                                : null,
                        NumCliente = Convert.ToInt32(data["num_cliente"])
                    };

                    lista.Add(mascota);
                }

                con.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al listar mascotas: {ex.Message}");
            }

            return lista;
        }

        // BUSCAR MASCOTAS POR CLIENTE

        public List<Mascota> BuscarPorCliente(int numCliente)
        {
            List<Mascota> lista = new List<Mascota>();

            try
            {
                string sql = $"SELECT * FROM mascotas WHERE num_cliente = {numCliente}";
                var con = new ConexionMySql();
                con.AbrirConexion();
                var data = con.Buscar(sql);

                while (data.Read())
                {
                    lista.Add(new Mascota
                    {
                        NumMascota = Convert.ToInt32(data["num_mascota"]),
                        Nombre = data["nombre"] != DBNull.Value ? data["nombre"].ToString() : "",
                        Especie = data["especie"] != DBNull.Value ? data["especie"].ToString() : "",
                        Raza = data["raza"] != DBNull.Value ? data["raza"].ToString() : "",
                        Caracteristicas = data["caracteristicas"] != DBNull.Value ? data["caracteristicas"].ToString() : "",
                        FechaNacimiento = data["fecha_nacimiento"] != DBNull.Value ? Convert.ToDateTime(data["fecha_nacimiento"]) : DateTime.MinValue,
                        Sexo = data["sexo"] != DBNull.Value ? data["sexo"].ToString() : "",
                        Imagen = data["imagen"] != DBNull.Value ? data["imagen"].ToString() : "",
                        NumCliente = Convert.ToInt32(data["num_cliente"])
                    });
                }


                con.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return lista;
        }
        // OBTENER MASCOTA POR ID
        public Mascota ObtenerPorId(int idMascota)
        {
            try
            {
                string sql = $"SELECT * FROM mascotas WHERE num_mascota = {idMascota}";
                var con = new ConexionMySql();
                con.AbrirConexion();
                var data = con.Buscar(sql);

                if (data.Read())
                {
                    return new Mascota
                    {
                        NumMascota = Convert.ToInt32(data["num_mascota"]),
                        Nombre = data["nombre"].ToString(),
                        Especie = data["especie"].ToString(),
                        Raza = data["raza"].ToString(),
                        Caracteristicas = data["caracteristicas"] != DBNull.Value
                                        ? data["caracteristicas"].ToString()
                                        : null,
                        FechaNacimiento = data["fecha_nacimiento"] != DBNull.Value
                                        ? Convert.ToDateTime(data["fecha_nacimiento"])
                                        : DateTime.MinValue,
                        Sexo = data["sexo"].ToString(),
                        Imagen = data["imagen"] != DBNull.Value
                                ? data["imagen"].ToString()
                                : null,
                        NumCliente = Convert.ToInt32(data["num_cliente"])
                    };
                }

                con.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener mascota: {ex.Message}");
            }

            return null;
        }
    }
}
