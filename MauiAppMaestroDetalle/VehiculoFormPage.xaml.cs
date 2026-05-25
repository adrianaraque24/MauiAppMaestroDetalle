namespace MauiAppMaestroDetalle;

public partial class VehiculoFormPage : ContentPage
{
    private Vehiculos _vehiculosService;
    private int _vehiculoId;

    public VehiculoFormPage(int vehiculoId = 0)
    {
        InitializeComponent();
        _vehiculosService = new Vehiculos();
        _vehiculoId = vehiculoId;

        if (_vehiculoId != 0)
        {
            Title = "Editar Vehículo";
            CargarVehiculo();
        }
        else
        {
            Title = "Nuevo Vehículo";
        }
    }

    private void CargarVehiculo()
    {
        var vehiculo = _vehiculosService.ReadByID(_vehiculoId);
        if (vehiculo != null)
        {
            txtMarca.Text = vehiculo.Marca;
            txtModelo.Text = vehiculo.Modelo;
            txtAnio.Text = vehiculo.Anio.ToString();
        }
    }

    private async void cmdGuardar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtMarca.Text) || string.IsNullOrWhiteSpace(txtModelo.Text) || string.IsNullOrWhiteSpace(txtAnio.Text))
        {
            await DisplayAlert("Error", "Todos los campos son obligatorios.", "OK");
            return;
        }

        if (!int.TryParse(txtAnio.Text, out int anio))
        {
            await DisplayAlert("Error", "El año debe ser numérico.", "OK");
            return;
        }

        try
        {
            if (_vehiculoId == 0)
            {
                _vehiculosService.CrearVehiculo(0, txtMarca.Text, txtModelo.Text, anio);
                await DisplayAlert("Éxito", "Vehículo creado", "OK");
            }
            else
            {
                _vehiculosService.Update(_vehiculoId, txtMarca.Text, txtModelo.Text, anio);
                await DisplayAlert("Éxito", "Vehículo actualizado", "OK");
            }
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}