namespace Semana03Ejercicio
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            string[] telefonosUno = new string[3] { "0991112233", "0984445566", "022778899" };
            Estudiante est1 = new Estudiante(
                id: "EST-001",
                nombres: "Terrence",
                apellidos: "Mayorga",
                direccion: "Av. Principal 123",
                telefonos: telefonosUno
            );

            string[] telefonosDos = { "0963332211", "0958887744", "072556677" };
            Estudiante est2 = new Estudiante(
                id: "EST-002",
                nombres: "Mariuxi Jessenia",
                apellidos: "Tejada",
                direccion: "Calle Central 456",
                telefonos: telefonosDos
            );

            est1.MostrarInformacion();
            est2.MostrarInformacion();
        }
    }
}
