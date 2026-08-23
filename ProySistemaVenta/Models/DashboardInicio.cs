namespace ProySistemaVenta.Models
{
    public class DashboardInicio
    {
        public int VentasHoy { get; set; }
        public decimal IngresosHoy { get; set; }
        public int GarantiasHoy { get; set; }
        public int TotalVentas { get; set; }
        public int TotalGarantias { get; set; }

        public List<Venta> UltimasVentas { get; set; } = new List<Venta>();
        public List<Garantia> UltimasGarantias { get; set; } = new List<Garantia>();
    }

}
