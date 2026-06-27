using System.Text;
using Id3v1T;

string rutaCancion = @"C:\Users\sofia\Downloads\sombr - back to friends (official video).mp3";

using (FileStream cancion = new(rutaCancion, FileMode.Open, FileAccess.Read))//FileMode.Open abre el archivo, FileAccess.Read Te permite solo leer
{
    Id3v1Tag CancionMp3 = new();
    byte[] buffer = new byte[128];//Aqui guardamos los bytes que encontremos y luego lo convertimos
    cancion.Seek(-128, SeekOrigin.End);//Movemos a la posicion antes del final
    cancion.Read(buffer, 0, 128);
    string info = Encoding.ASCII.GetString(buffer, 0, 3);//Obtengo los primero 3 bytes de los 128
    if (info == "TAG")
    {
        CancionMp3.Titulo = Encoding.ASCII.GetString(buffer, 3, 30).Trim('\0', ' ');//Trim quita los espacios
        CancionMp3.Artista = Encoding.ASCII.GetString(buffer, 33, 30).Trim('\0', ' ');
        CancionMp3.Album = Encoding.ASCII.GetString(buffer, 63, 30).Trim('\0', ' ');
        CancionMp3.Anio = Encoding.ASCII.GetString(buffer, 93, 4).Trim('\0', ' ');
    }
    Console.WriteLine($"Titulo: {CancionMp3.Titulo}");
    Console.WriteLine($"Artista: {CancionMp3.Artista}");
    Console.WriteLine($"Album: {CancionMp3.Album}");
    Console.WriteLine($"Anio: {CancionMp3.Anio}");
}



