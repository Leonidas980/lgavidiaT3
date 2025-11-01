using lgavidiaT3.ViewModels;
using lgavidiaT3.Views;

namespace lgavidiaT3.Views;

public partial class vIessPrincipal : ContentPage
{
    public vIessPrincipal()
    {
        InitializeComponent();
    }

    private async void OnValidarYVerResumen(object sender, EventArgs e)
    {
        if (BindingContext is ContactoVM vm)
        {
            if (!vm.Validar())
            {
                await DisplayAlert("Validación",
                    string.Join("\n", vm.Errores.Values.Distinct()),
                    "OK");
                return;
            }

            // ✅ Navegación por NavigationPage
            await Navigation.PushAsync(new vSalario
            {
                Contacto = vm.Contacto   // pasa el modelo
            });
        }
    }
}

