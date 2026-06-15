using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGL_TransAndinaCargo
{
    public class Paquete
    {
        public string CodigoP { get; set; }
        public string Remitente { get; set; }
        public string Destinatario { get; set; }
        public string Destino { get; set; }
        public double Peso { get; set; }

        public Paquete(string codigo, string remitente, string destinatario, string destino, double peso)
        {
            CodigoP = codigo;
            Remitente = remitente;
            Destinatario = destinatario;
            Destino = destino;
            Peso = peso;
        }

        public override string ToString()
        {
            return $"{CodigoP} | De: {Remitente} -> Para: {Destinatario} | Destino: {Destino} | Peso: {Peso} kg";
        }
    }
}
