using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using lgavidiaT3.Models;

namespace lgavidiaT3.ViewModels;

public class ContactoVM : INotifyPropertyChanged
{
    private Contacto _contacto = new();
    public Contacto Contacto
    {
        get => _contacto;
        set { _contacto = value; OnPropertyChanged(); }
    }

    public List<string> TiposIdentificacion { get; } = new() { "CI", "RUC", "Pasaporte" };

    public Dictionary<string, string> Errores { get; } = new();

    public bool Validar()
    {
        Errores.Clear();

        if (string.IsNullOrWhiteSpace(Contacto.IdentificacionTipo))
            Errores[nameof(Contacto.IdentificacionTipo)] = "Seleccione un tipo de identificación.";

        if (string.IsNullOrWhiteSpace(Contacto.NumeroIdentificacion))
            Errores[nameof(Contacto.NumeroIdentificacion)] = "Ingrese el número de identificación.";
        else
        {
            if (Contacto.IdentificacionTipo == "CI" && !Regex.IsMatch(Contacto.NumeroIdentificacion, @"^\d{10}$"))
                Errores[nameof(Contacto.NumeroIdentificacion)] = "La CI debe tener 10 dígitos numéricos.";
            if (Contacto.IdentificacionTipo == "RUC" && !Regex.IsMatch(Contacto.NumeroIdentificacion, @"^\d{13}$"))
                Errores[nameof(Contacto.NumeroIdentificacion)] = "El RUC debe tener 13 dígitos numéricos.";
        }

        if (string.IsNullOrWhiteSpace(Contacto.Nombres))
            Errores[nameof(Contacto.Nombres)] = "Ingrese nombres.";
        if (string.IsNullOrWhiteSpace(Contacto.Apellidos))
            Errores[nameof(Contacto.Apellidos)] = "Ingrese apellidos.";

        if (Contacto.Fecha > DateTime.Today)
            Errores[nameof(Contacto.Fecha)] = "La fecha no puede ser futura.";

        if (string.IsNullOrWhiteSpace(Contacto.Correo) ||
            !Regex.IsMatch(Contacto.Correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            Errores[nameof(Contacto.Correo)] = "Correo no válido.";

        if (Contacto.Salario <= 0)
            Errores[nameof(Contacto.Salario)] = "El salario debe ser mayor a 0.";

        OnPropertyChanged(nameof(Errores));
        return Errores.Count == 0;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

