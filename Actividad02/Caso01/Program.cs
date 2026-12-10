using System;

namespace Caso1_Farmacia
{
    public sealed class Configuracion
    {
        private static Configuracion? _instancia;
        private static readonly object _bloqueo = new object();

        public string Sucursal { get; set; } = "Central";
        public decimal Impuesto { get; set; } = 0.13m;

        private Configuracion()
        {
            Console.WriteLine("Leyendo configuración del disco...");
        }

        public static Configuracion Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    lock (_bloqueo)
                    {
                        if (_instancia == null)
                        {
                            _instancia = new Configuracion();
                        }
                    }
                }
                return _instancia;
            }
        }
    }

    public class ModuloVentas
    {
        public decimal TotalConImpuesto(decimal importe) 
            => importe * (1 + Configuracion.Instancia.Impuesto);
    }

    public class ModuloReportes
    {
        public string Encabezado() 
            => $"Sucursal {Configuracion.Instancia.Sucursal} - impuesto {Configuracion.Instancia.Impuesto:P0}";
    }

    public class ModuloAdministracion
    {
        public void CambiarImpuesto(decimal nuevo) 
            => Configuracion.Instancia.Impuesto = nuevo;
    }

    class Program
    {
        static void Main()
        {
            var ventas = new ModuloVentas();
            var reportes = new ModuloReportes();
            var administracion = new ModuloAdministracion();

            administracion.CambiarImpuesto(0.15m);

            Console.WriteLine(reportes.Encabezado());
            Console.WriteLine($"Total venta (100 Bs): {ventas.TotalConImpuesto(100m)}");
        }
    }
}