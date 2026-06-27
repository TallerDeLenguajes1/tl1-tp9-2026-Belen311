namespace Id3v1T;

public class Id3v1Tag
{
    private string titulo;
    private string artista;
    private string album;
    private string anio;

    public string Titulo { get => titulo; set => titulo = value; }
    public string Artista { get => artista; set => artista = value; }
    public string Anio { get => anio; set => anio = value; }
    public string Album { get => album; set => album = value; }
}