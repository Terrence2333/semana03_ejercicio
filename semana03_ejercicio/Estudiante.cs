namespace Semana03Ejercicio
{
    public class Estudiante
    {
        public string Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Direccion { get; set; }
        public string[] Telefonos { get; private set; }

        public Estudiante(string id, string nombres, string apellidos, string direccion, string[] telefonos)
        {
            if (telefonos == null || telefonos.Length != 3)
            {
                throw new ArgumentException("Debe proporcionar exactamente tres números de teléfono.", nameof(telefonos));
            }

            Id = id;
            Nombres = nombres;
            Apellidos = apellidos;
            Direccion = direccion;
            Telefonos = telefonos;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine($"ID        : {Id}");
            Console.WriteLine($"Nombres   : {Nombres}");
            Console.WriteLine($"Apellidos : {Apellidos}");
            Console.WriteLine($"Dirección : {Direccion}");
            Console.WriteLine("Teléfonos :");

            for (int i = 0; i < Telefonos.Length; i++)
            {
                Console.WriteLine($"  [{i + 1}] {Telefonos[i]}");
            }
            Console.WriteLine("-----------------------------------------\n");
        }
    }
}
