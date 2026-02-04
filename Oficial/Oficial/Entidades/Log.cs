using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oficial.Entidades
{
    internal class Log
    {
        public void EscribirLog(string message)
        {
            string ruta = "D:\\PROYECTO\\logger\\"; 
            string nombreArchivo = "registro.log";

            string rutaCompleta = ruta + nombreArchivo;
            File.AppendAllText(rutaCompleta, "\n" + message);
        }
        public void EscribirError(string message)
        {
            var fechaActual = DateTime.Now;
            string fechaFormateada = fechaActual.ToString("yyyy_MM_dd");
            string fechaFormateada2 = fechaActual.ToString("yyyy_MM_dd HH:mm:ss");

            string ruta = "D:\\PROYECTO\\logger\\"; 
            string nombreArchivo = $"error_{fechaFormateada}.log";

            string rutaCompleta = ruta + nombreArchivo;
            File.AppendAllText(rutaCompleta, $"\n{fechaFormateada2} - {message}");
        }
    }
}

