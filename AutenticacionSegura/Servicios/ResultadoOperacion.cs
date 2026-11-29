namespace AutenticacionSegura.Servicios
{
    public class ResultadoOperacion
    {
        public bool Exito { get; private set; }
        public List<string> Errores { get; private set; } = new();

        public static ResultadoOperacion Ok() => new() { Exito = true };
        public static ResultadoOperacion Fallo(params string[] errores) => new() { Exito = false, Errores = errores.ToList() };
        public static ResultadoOperacion Fallo(IEnumerable<string> errores) => new() { Exito = false, Errores = errores.ToList() };
    }

    public enum ResultadoLogin { Exito, Fallido, Bloqueado }
}