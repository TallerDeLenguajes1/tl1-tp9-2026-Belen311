namespace InfoArchivos;
public class InfoArchivo
{
    private string nombre;
    private double tamanio;
    private DateTime fecha;

    public string Nombre { get => nombre; set => nombre = value; }
    public double Tamanio { get => tamanio; set => tamanio = value; }
    public DateTime Fecha { get => fecha; set => fecha = value; }
}