using SistemaPedidos;

// Datos inventados para probar el panel sin tocar los datos reales (modo --demo).
// Se cargan una sola vez, cuando la base de demostración está vacía.
public static class DatosDemo
{
    public static void Sembrar(PanelServicio servicio)
    {
        if (servicio.ListarProductos().Count > 0 || servicio.Resumen().Ventas > 0)
        {
            return;
        }

        (string nombre, decimal costo, decimal precio)[] catalogo =
        {
            ("Mate Imperial", 18000, 38000),
            ("Mate Camionero", 15000, 32000),
            ("Bombilla Acero con Pala", 4000, 8000),
            ("Bombillon Alpaca", 14000, 28900),
            ("Termo Acero 1L", 22000, 45000),
            ("Yerba Artesanal 1kg", 3000, 6000),
            ("Chaulata de Cuerina", 9000, 18000),
        };
        List<ProductoDto> productos = new List<ProductoDto>();
        foreach (var p in catalogo)
        {
            productos.Add(servicio.CrearProducto(new ProductoNuevoDto { Nombre = p.nombre, Costo = p.costo, Precio = p.precio }));
        }

        Random azar = new Random(7);
        DateTime hoy = DateTime.Today;
        for (int i = 0; i < 36; i++)
        {
            int diasAtras = (int)(150 - i * 4.1) + azar.Next(0, 3);
            DateTime fecha = hoy.AddDays(-Math.Max(diasAtras, 1));
            List<ItemNuevoDto> items = new List<ItemNuevoDto>();
            int cuantos = azar.Next(1, 4);
            for (int k = 0; k < cuantos; k++)
            {
                ProductoDto p = productos[azar.Next(productos.Count)];
                if (items.Exists(x => x.ProductoId == p.Id)) continue;
                items.Add(new ItemNuevoDto { ProductoId = p.Id, Cantidad = azar.Next(1, 3) });
            }

            // Las ventas más recientes quedan sin pagar o sin entregar, para que haya pendientes
            int estado = diasAtras > 20 ? 3 : (diasAtras > 12 ? 2 : 1);
            servicio.CrearVenta(new VentaNuevaDto
            {
                Fecha = fecha.ToString("yyyy-MM-dd"),
                Items = items,
                Bolsa = 500,
                Sticker = azar.Next(0, 2) == 0 ? 200 : 0,
                Tarjeta = azar.Next(0, 2) == 0 ? 300 : 0,
                Medio = azar.Next(0, 5) == 0 ? 2 : 1,
                Estado = estado,
            });
        }
    }
}
