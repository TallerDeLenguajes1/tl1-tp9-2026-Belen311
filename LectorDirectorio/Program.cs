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
            InfoArchivo infoArch = new(archInfo.Name, Math.Round((double)archInfo.Length/1024, 2), archInfo.LastWriteTime);
            /*infoArch.Nombre = archInfo.Name;
            infoArch.Fecha = archInfo.LastWriteTime;//fecha de ultima modificacion
            infoArch.Tamanio = Math.Round((double)archInfo.Length/1024, 2);*/
            info.Add(infoArch);
        }
    } else {
        Console.WriteLine("No se encontraron archivos");
    }
    //Path.Combine("reporte_archivos.csv", "..")
    using (StreamWriter reporte = new(@"../reporte_archivos.csv"))//Crea un archivo .csv, debo pasar como parametro la ruta
    {
        foreach (var i in info)
        {
            reporte.WriteLine($"{i.Nombre}, {i.Tamanio}, {i.Fecha:d}");//d fecha corta = xx/xx/xx
        }
    }
    
} 

