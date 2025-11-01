namespace lgavidiaT3.Models;

public class Contacto
{
    public string IdentificacionTipo { get; set; } = ""; // CI | RUC | Pasaporte
    public string NumeroIdentificacion { get; set; } = "";
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Today;
    public string Correo { get; set; } = "";
    public decimal Salario { get; set; }

    // 9.45% aporte personal IESS (Ecuador)
    public decimal AporteIess => Math.Round(Salario * 0.0945m, 2);

    public override string ToString()
    {
        return $"Tipo: {IdentificacionTipo}\n" +
               $"Número: {NumeroIdentificacion}\n" +
               $"Nombres: {Nombres}\n" +
               $"Apellidos: {Apellidos}\n" +
               $"Fecha: {Fecha:yyyy-MM-dd}\n" +
               $"Correo: {Correo}\n" +
               $"Salario: {Salario:C2}\n" +
               $"Aporte IESS (9.45%): {AporteIess:C2}";
    }
}

