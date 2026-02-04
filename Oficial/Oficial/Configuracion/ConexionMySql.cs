using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.IO;

namespace Oficial.Configuracion
{
    public class ConexionMySql : IDisposable
    {
        private MySqlConnection mysql;
        private bool disposed = false;

        public ConexionMySql()
        {
            string ruta = @"D:\PROYECTO\Oficial\";
            string nombreArchivo = "conexion.txt";
            string rutaCompleta = Path.Combine(ruta, nombreArchivo);

            if (!File.Exists(rutaCompleta))
                throw new Exception("No se encontró el archivo de conexión");

            string contenido = File.ReadAllText(rutaCompleta);
            mysql = new MySqlConnection(contenido);
        }

        // ABRIR Y CERRAR CONEXION
        public void AbrirConexion()
        {
            if (mysql.State == ConnectionState.Closed)
                mysql.Open();
        }

        public void CerrarConexion()
        {
            if (mysql.State == ConnectionState.Open)
                mysql.Close();
        }

        // INSERTAR
        public void Insertar(string sql, Dictionary<string, object> parametros = null)
        {
            try
            {
                AbrirConexion();
                using (var cmd = new MySqlCommand(sql, mysql))
                {
                    AgregarParametros(cmd, parametros);
                    int filas = cmd.ExecuteNonQuery();

                    if (filas == 0)
                        throw new Exception("No se insertó ningún registro");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar en MySQL", ex);
            }
            finally
            {
                CerrarConexion();
            }
        }

        // MODIFICAR / ELIMINAR
        public void Modificar(string sql, Dictionary<string, object> parametros = null)
        {
            try
            {
                AbrirConexion();
                using (var cmd = new MySqlCommand(sql, mysql))
                {
                    AgregarParametros(cmd, parametros);
                    int filas = cmd.ExecuteNonQuery();

                    if (filas == 0)
                        throw new Exception("No se modificó/eliminó ningún registro");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar/eliminar en MySQL", ex);
            }
            finally
            {
                CerrarConexion();
            }
        }

        // SELECT
        public MySqlDataReader Select(string sql, Dictionary<string, object> parametros = null)
        {
            try
            {
                AbrirConexion();
                var cmd = new MySqlCommand(sql, mysql);
                AgregarParametros(cmd, parametros);
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar MySQL", ex);
            }
        }

        // BUSCAR
        public MySqlDataReader Buscar(string sql, Dictionary<string, object> parametros = null)
        {
            return Select(sql, parametros);
        }

        // SELECT GENÉRICO
        public List<T> SeleccionaDatos<T>(string sql, Dictionary<string, object> parametros = null) where T : new()
        {
            var lista = new List<T>();
            try
            {
                AbrirConexion();
                using (var cmd = new MySqlCommand(sql, mysql))
                {
                    AgregarParametros(cmd, parametros);
                    using (var reader = cmd.ExecuteReader())
                    {
                        var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                        while (reader.Read())
                        {
                            var obj = new T();
                            foreach (var p in props)
                            {
                                if (!reader.IsDBNull(reader.GetOrdinal(p.Name)))
                                    p.SetValue(obj, reader[p.Name]);
                            }
                            lista.Add(obj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al seleccionar datos", ex);
            }
            finally
            {
                CerrarConexion();
            }
            return lista;
        }

        // PARÁMETROS
        private void AgregarParametros(MySqlCommand cmd, Dictionary<string, object> parametros)
        {
            if (parametros == null) return;

            foreach (var par in parametros)
            {
                cmd.Parameters.AddWithValue(par.Key, par.Value ?? DBNull.Value);
            }
        }

        // DISPOSE
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing && mysql != null)
                {
                    mysql.Dispose();
                    mysql = null;
                }
                disposed = true;
            }
        }

        ~ConexionMySql()
        {
            Dispose(false);
        }
    }
}
