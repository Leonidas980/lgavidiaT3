using lgavidiaT3.Models;
using System.Text;

namespace lgavidiaT3.Views;

[QueryProperty(nameof(Contacto), nameof(Contacto))]
public partial class vSalario : ContentPage
{
    private Contacto? _contacto;
    public Contacto? Contacto
    {
        get => _contacto;
        set { _contacto = value; Cargar(); }
    }

    public vSalario()
    {
        InitializeComponent();
    }

    private void Cargar()
    {
        if (_contacto is null) return;

        lblTipo.Text = $"Tipo de ID: {_contacto.IdentificacionTipo}";
        lblNumero.Text = $"Número: {_contacto.NumeroIdentificacion}";
        lblNombres.Text = $"Nombres: {_contacto.Nombres}";
        lblApellidos.Text = $"Apellidos: {_contacto.Apellidos}";
        lblFecha.Text = $"Fecha: {_contacto.Fecha:yyyy-MM-dd}";
        lblCorreo.Text = $"Correo: {_contacto.Correo}";
        lblSalario.Text = $"Salario: {_contacto.Salario:C2}";
        lblIess.Text = $"Aporte IESS (9.45%): {_contacto.AporteIess:C2}";
    }

    private async void OnExportar(object sender, EventArgs e)
    {
        if (_contacto is null)
        {
            await DisplayAlert("Aviso", "No hay datos para exportar.", "OK");
            return;
        }

        try
        {
            var fileName = $"Contacto_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            var path = Path.Combine(FileSystem.AppDataDirectory, fileName);
            await File.WriteAllTextAsync(path, _contacto.ToString(), Encoding.UTF8);

            await DisplayAlert("Exportado", $"Archivo guardado en:\n{path}", "OK");

            // Compartir (opcional)
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Compartir TXT",
                File = new ShareFile(path)
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
