using System;
using System.Collections.Generic;

namespace Caso3_Ferreteria
{
    public interface IObservadorStock
    {
        void Actualizar(string producto, int stock);
    }

    public class AreaCompras : IObservadorStock
    {
        public void Actualizar(string producto, int stock)
            => Console.WriteLine($"[Compras] Pedir reposición de {producto} (quedan {stock})");
    }

    public class PanelGerente : IObservadorStock
    {
        public void Actualizar(string producto, int stock)
            => Console.WriteLine($"[Panel] Alerta: {producto} con stock {stock}");
    }

    public class Bitacora : IObservadorStock
    {
        public void Actualizar(string producto, int stock)
            => Console.WriteLine($"[Bitácora] {DateTime.Now:HH:mm} Stock bajo de {producto}: {stock}");
    }

    public class NotificadorProveedorCorreo : IObservadorStock
    {
        private readonly string _correoProveedor;
        public NotificadorProveedorCorreo(string correoProveedor) => _correoProveedor = correoProveedor;

        public void Actualizar(string producto, int stock)
            => Console.WriteLine($"[Correo a {_correoProveedor}] Solicitud urgente de reposición: {producto} (Stock actual: {stock})");
    }

    public class Producto
    {
        private readonly List<IObservadorStock> _observadores = new();

        public string Nombre { get; }
        public int Stock { get; private set; }
        public int StockMinimo { get; }

        public Producto(string nombre, int stock, int stockMinimo)
        {
            Nombre = nombre;
            Stock = stock;
            StockMinimo = stockMinimo;
        }

        public void Suscribir(IObservadorStock observador)
        {
            if (!_observadores.Contains(observador))
                _observadores.Add(observador);
        }

        public void Desuscribir(IObservadorStock observador)
        {
            _observadores.Remove(observador);
        }

        private void NotificarStockBajo()
        {
            foreach (var observador in _observadores)
            {
                observador.Actualizar(Nombre, Stock);
            }
        }

        public void Vender(int cantidad)
        {
            Stock -= cantidad;
            Console.WriteLine($"--- Venta de {cantidad} unid. de {Nombre}. Stock restante: {Stock} ---");

            if (Stock < StockMinimo)
            {
                NotificarStockBajo();
            }
        }
    }

    class Program
    {
        static void Main()
        {
            var cemento = new Producto("Cemento 50 kg", stock: 12, stockMinimo: 10);

            var compras = new AreaCompras();
            var panel = new PanelGerente();
            var bitacora = new Bitacora();
            var proveedor = new NotificadorProveedorCorreo("ventas@cementos.bo");

            cemento.Suscribir(compras);
            cemento.Suscribir(panel);
            cemento.Suscribir(bitacora);
            cemento.Suscribir(proveedor);

            cemento.Vender(1);
            cemento.Vender(3);

            Console.WriteLine("\n>> Desuscribiendo Panel del Gerente...\n");
            cemento.Desuscribir(panel);

            cemento.Vender(2);
        }
    }
}