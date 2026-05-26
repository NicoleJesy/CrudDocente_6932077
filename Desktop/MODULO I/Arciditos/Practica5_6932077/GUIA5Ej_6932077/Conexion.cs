using System;
using System.Collections.Generic;
using System.Text;

namespace GUIA5Ej_6932077
{
    class Conexion
    {
        //Parámetros para la cadena de conexion
        public string servidor, usuario, clave, db;
        public string cadena;
        //función que tendrá la cadena de conexión

        public void conec()
        {
            servidor = "KIKITA\\SQLEXPRESS";
            db = "DB_Avanzada";
            usuario = "sa";
            clave = "123456789";
            cadena = "server=" + servidor + ";database=" + db + ";uid=" + usuario + ";pwd=" + clave + ";TrustServerCertificate=True;";
        }
    }
}
