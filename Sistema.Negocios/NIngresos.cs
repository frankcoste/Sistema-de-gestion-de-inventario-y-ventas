using Sistema.Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sistema.Datos;
using Sistema.Entidad;

namespace Sistema.Negocios
{
    public class NIngresos
    {
        public static DataTable Listar()
        {
            DIngresos Datos = new DIngresos();
            return Datos.Listar();
        }

        public static DataTable Buscar(string Valor)
        {
            DIngresos Datos = new DIngresos();
            return Datos.Buscar(Valor);
        }

        public static DataTable ListarDetalle(int Id)
        {
            DIngresos Datos = new DIngresos();
            return Datos.ListarDetalle(Id);
        }

        public static string Insertar(int IdProveedor, int IdUsuario, string TipoComprobante, string SerieComprobante, string NumComprobante, decimal Impuesto, decimal Total, DataTable Detalles)
        {
            DIngresos Datos = new DIngresos();
            Ingresos Obj = new Ingresos();
            Obj.IdProveedor = IdProveedor;
            Obj.IdUsuario = IdUsuario;
            Obj.TipoComprobante = TipoComprobante;
            Obj.SerieComprobante = SerieComprobante;
            Obj.NumComprobante = NumComprobante;
            Obj.Impuesto = Impuesto;
            Obj.Total = Total;
            Obj.Detalles = Detalles;
            return Datos.Insertar(Obj);
        }
        public static string Anular(int Id)
        {
            DIngresos Datos = new DIngresos();
            return Datos.Anular(Id);
        }
    }
}
