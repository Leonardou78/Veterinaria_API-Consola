using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static string urlBase = "http://localhost:5036";
    static HttpClient cliente = new HttpClient();

    static async Task Main(string[] args)
    {
        cliente.BaseAddress = new Uri(urlBase);

        int opcion = -1;

        while (opcion != 0)
        {
            Console.WriteLine("\n---- MENU VETERINARIA ----");
            Console.WriteLine("1. Duenios");
            Console.WriteLine("2. Animales");
            Console.WriteLine("3. Atenciones");
            Console.WriteLine("4. Medicamentos");
            Console.WriteLine("0. Salir");
            Console.Write("Elegir opcion: ");

            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
                await MenuDuenios();
            else if (opcion == 2)
                await MenuAnimales();
            else if (opcion == 3)
                await MenuAtenciones();
            else if (opcion == 4)
                await MenuMedicamentos();
            else if (opcion != 0)
                Console.WriteLine("Opcion invalida");
        }

        Console.WriteLine("Saliendo...");
    }


    //  DUENIOS

    static async Task MenuDuenios()
    {
        Console.WriteLine("\n-- Duenios --");
        Console.WriteLine("1. Ver todos");
        Console.WriteLine("2. Buscar por ID");
        Console.WriteLine("3. Crear duenio");
        Console.Write("Elegir opcion: ");

        int opcion = int.Parse(Console.ReadLine());

        if (opcion == 1)
        {
            string respuesta = await cliente.GetStringAsync("duenios");
            Console.WriteLine(respuesta);
        }
        else if (opcion == 2)
        {
            Console.Write("Ingresar ID: ");
            int id = int.Parse(Console.ReadLine());

            var respuesta = await cliente.GetAsync($"duenios/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                string contenido = await respuesta.Content.ReadAsStringAsync();
                Console.WriteLine(contenido);
            }
            else
            {
                Console.WriteLine("No se encontro el duenio");
            }
        }
        else if (opcion == 3)
        {
            await CrearDuenio();
        }
    }

    static async Task CrearDuenio()
    {
        Console.WriteLine("\n-- Crear Duenio --");
        Console.Write("DNI: ");
        string dni = Console.ReadLine();

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Apellido: ");
        string apellido = Console.ReadLine();

        // armamos el objeto con los datos ingresados
        var duenio = new
        {
            Dni = dni,
            Nombre = nombre,
            Apellido = apellido
        };

        string json = JsonSerializer.Serialize(duenio);
        var contenido = new StringContent(json, Encoding.UTF8, "application/json");

        var respuesta = await cliente.PostAsync("duenios", contenido);

        if (respuesta.IsSuccessStatusCode)
            Console.WriteLine("Duenio creado correctamente");
        else
            Console.WriteLine("Error al crear duenio: " + respuesta.StatusCode);
    }

    //  ANIMALES

    static async Task MenuAnimales()
    {
        Console.WriteLine("\n-- Animales --");
        Console.WriteLine("1. Ver todos");
        Console.WriteLine("2. Buscar por ID");
        Console.WriteLine("3. Crear animal");
        Console.WriteLine("4. Modificar animal");
        Console.WriteLine("5. Eliminar animal");
        Console.Write("Elegir opcion: ");

        int opcion = int.Parse(Console.ReadLine());

        if (opcion == 1)
        {
            // aca traemos todos los animales
            string respuesta = await cliente.GetStringAsync("animales");
            Console.WriteLine(respuesta);
        }
        else if (opcion == 2)
        {
            Console.Write("Ingresar ID: ");
            int id = int.Parse(Console.ReadLine());

            var respuesta = await cliente.GetAsync($"animales/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                string contenido = await respuesta.Content.ReadAsStringAsync();
                Console.WriteLine(contenido);
            }
            else
            {
                Console.WriteLine("No se encontro el animal");
            }
        }
        else if (opcion == 3)
        {
            await CrearAnimal();
        }
        else if (opcion == 4)
        {
            await ModificarAnimal();
        }
        else if (opcion == 5)
        {
            await EliminarAnimal();
        }
    }

    static async Task CrearAnimal()
    {
        Console.WriteLine("\n-- Crear Animal --");
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Sexo (M/H): ");
        string sexo = Console.ReadLine();

        Console.Write("Edad: ");
        int edad = int.Parse(Console.ReadLine());

        Console.Write("ID Raza: ");
        int idRaza = int.Parse(Console.ReadLine());

        Console.Write("ID Tipo Animal: ");
        int idTipoAnimal = int.Parse(Console.ReadLine());

        Console.Write("ID Duenio: ");
        int duenioId = int.Parse(Console.ReadLine());

        var animal = new
        {
            Nombre = nombre,
            Sexo = sexo,
            Edad = edad,
            IdRaza = idRaza,
            IdTipoAnimal = idTipoAnimal,
            DuenioId = duenioId
        };

        string json = JsonSerializer.Serialize(animal);
        var contenido = new StringContent(json, Encoding.UTF8, "application/json");

        var respuesta = await cliente.PostAsync("animales", contenido);

        if (respuesta.IsSuccessStatusCode)
            Console.WriteLine("Animal creado correctamente");
        else
            Console.WriteLine("Error al crear animal: " + respuesta.StatusCode);
    }

    static async Task ModificarAnimal()
    {
        Console.WriteLine("\n-- Modificar Animal --");
        Console.Write("ID del animal a modificar: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Sexo (M/H): ");
        string sexo = Console.ReadLine();

        Console.Write("Edad: ");
        int edad = int.Parse(Console.ReadLine());

        Console.Write("ID Raza: ");
        int idRaza = int.Parse(Console.ReadLine());

        Console.Write("ID Tipo Animal: ");
        int idTipoAnimal = int.Parse(Console.ReadLine());

        Console.Write("ID Duenio: ");
        int duenioId = int.Parse(Console.ReadLine());

        var animal = new
        {
            Nombre = nombre,
            Sexo = sexo,
            Edad = edad,
            IdRaza = idRaza,
            IdTipoAnimal = idTipoAnimal,
            DuenioId = duenioId
        };

        string json = JsonSerializer.Serialize(animal);
        var contenido = new StringContent(json, Encoding.UTF8, "application/json");

        // mandamos el put con el id y los nuevos datos
        var respuesta = await cliente.PutAsync($"animales/{id}", contenido);

        if (respuesta.IsSuccessStatusCode)
            Console.WriteLine("Animal modificado correctamente");
        else if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
            Console.WriteLine("No se encontro el animal con ese ID");
        else
            Console.WriteLine("Error al modificar: " + respuesta.StatusCode);
    }

    static async Task EliminarAnimal()
    {
        Console.WriteLine("\n-- Eliminar Animal --");
        Console.Write("ID del animal a eliminar: ");
        int id = int.Parse(Console.ReadLine());

        var respuesta = await cliente.DeleteAsync($"animales/{id}");

        if (respuesta.IsSuccessStatusCode)
            Console.WriteLine("Animal eliminado correctamente");
        else if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
            Console.WriteLine("No se encontro el animal con ese ID");
        else
            Console.WriteLine("Error al eliminar: " + respuesta.StatusCode);
    }

    //  ATENCIONES

    static async Task MenuAtenciones()
    {
        Console.WriteLine("\n-- Atenciones --");
        Console.WriteLine("1. Ver todas");
        Console.WriteLine("2. Buscar por ID");
        Console.WriteLine("3. Crear atencion");
        Console.Write("Elegir opcion: ");

        int opcion = int.Parse(Console.ReadLine());

        if (opcion == 1)
        {
            string respuesta = await cliente.GetStringAsync("atenciones");
            Console.WriteLine(respuesta);
        }
        else if (opcion == 2)
        {
            Console.Write("Ingresar ID: ");
            int id = int.Parse(Console.ReadLine());

            var respuesta = await cliente.GetAsync($"atenciones/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                string contenido = await respuesta.Content.ReadAsStringAsync();
                Console.WriteLine(contenido);
            }
            else
            {
                Console.WriteLine("No se encontro la atencion");
            }
        }
        else if (opcion == 3)
        {
            await CrearAtencion();
        }
    }

    static async Task CrearAtencion()
    {
        Console.WriteLine("\n-- Crear Atencion --");
        Console.Write("ID del Animal: ");
        int animalId = int.Parse(Console.ReadLine());

        Console.Write("Motivo: ");
        string motivo = Console.ReadLine();

        Console.Write("ID Tratamiento: ");
        int idTratamiento = int.Parse(Console.ReadLine());

        Console.Write("ID Medicamento: ");
        int idMedicamento = int.Parse(Console.ReadLine());

        // la fecha la ponemos automaticamente con la fecha de hoy
        var atencion = new
        {
            AnimalId = animalId,
            Motivo = motivo,
            IdTratamiento = idTratamiento,
            IdMedicamento = idMedicamento,
            Fecha = DateTime.Now
        };

        string json = JsonSerializer.Serialize(atencion);
        var contenido = new StringContent(json, Encoding.UTF8, "application/json");

        var respuesta = await cliente.PostAsync("atenciones", contenido);

        if (respuesta.IsSuccessStatusCode)
            Console.WriteLine("Atencion creada correctamente");
        else
            Console.WriteLine("Error al crear atencion: " + respuesta.StatusCode);
    }

    //  MEDICAMENTOS

    static async Task MenuMedicamentos()
    {
        // solo se pide consultar medicamentos
        Console.WriteLine("\n-- Medicamentos --");
        string respuesta = await cliente.GetStringAsync("medicamentos");
        Console.WriteLine(respuesta);
    }
}