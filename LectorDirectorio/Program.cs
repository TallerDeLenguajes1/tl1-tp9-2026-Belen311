using InfoArchivos;
Console.WriteLine("Ingrese el path de un directorio: ");
string ruta = Console.ReadLine();

    /*Console.WriteLine("La ruta no existe");
    Console.WriteLine("Ingrese el path de un directorio valido: ");
    ruta = Console.ReadLine();*/
    
if(System.IO.Directory.Exists(ruta)){
    List<string> carpeta = new(Directory.GetDirectories(ruta));//Entrega un arreglo de todas las rutas de las carpetas
    List<string> archivos = new(Directory.GetFiles(ruta));//Entrega un arreglo de todos los archivos de la ruta
    List<InfoArchivo> info = new();
    if (carpeta.Count != 0)
    {
        foreach (var item in carpeta)
        {
            FileInfo carpInfo = new(item);
            Console.WriteLine(carpInfo.Name);
        }
    } else {
        Console.WriteLine("No se encontraron carpetas");
    }
    if (archivos.Count != 0)
    {
        foreach (var item in archivos)
        {
            FileInfo archInfo = new(item);
            Console.WriteLine(archInfo.Name);
            Console.WriteLine(Math.Round((double)archInfo.Length/1024, 2));//Devuelve tamaño de los archivos en bytes
        }
    } else {
        Console.WriteLine("No se encontraron archivos");
    }
} 

