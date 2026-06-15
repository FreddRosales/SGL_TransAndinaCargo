using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SGL_TransAndinaCargo
{
    public class Cliente
    {
        public string codigo { get; set; }
        public string nombre { get; set; }
        public string paterno { get; set; }
        public string materno { get; set; }
        public string dni { get; set; }
        public string telefono { get; set; }
        public string direccion { get; set; }

        public Cliente(string codigo, string nombre, string paterno, string materno, string dni, string telefono, string direccion)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.paterno = paterno;
            this.materno = materno;
            this.dni = dni;
            this.telefono = telefono;
            this.direccion = direccion;
        }
        public override string ToString()
        {
            return $"Código: {codigo} | Nombres: {nombre} | Apellido:{paterno} | DNI: {dni} | Tel: {telefono} | Dir: {direccion}";
        }
    }
}
