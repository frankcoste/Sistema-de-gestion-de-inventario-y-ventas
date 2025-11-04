using Sistema.Negocios;
using Sistema.Entidad;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public class Variables
    {
        public Ingresos per = new Ingresos();
        public Persona obj = new Persona();
        public static int IdUser { get; set; }
        public static int IdProveedor { get; set; }
        public static string NombreProveedor { get; set; }
        public Variables()
        {
            obj.IdPersona = IdProveedor;
            obj.Nombre = NombreProveedor;
            per.IdUsuario = IdUser;
        }
    }
}
