namespace AgenteRRHH.Models
{
    public class Empleado
    {
        public string Nombre { get; set; } = "";
        public string Puesto { get; set; } = "";
        public string Correo { get; set; } = "";
        public int Vacaciones { get; set; }
        public string? Ciudad { get; set; }
    }
}