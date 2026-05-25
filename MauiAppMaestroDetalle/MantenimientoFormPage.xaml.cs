namespace MauiAppMaestroDetalle;

public partial class MantenimientoFormPage : ContentPage
{
    private Mantenimientos _mantenimientosService;
    private int _vehiculoId;
    private int _mantenimientoId;

    public MantenimientoFormPage(int vehiculoId, int mantenimientoId = 0)
    {
        InitializeComponent();
        _mantenimientosService = new Mantenimientos();
        _vehiculoId = vehiculoId;
        _mantenimientoId = mantenimientoId;

        if (_mantenimientoId != 0)
        {
            Title = "Editar Mantenimiento";
            CargarMantenimiento();
        }
        else
        {
            Title = "Nuevo Mantenimiento";
            txtFecha.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }
    }

    private void CargarMantenimiento()
    {
        var mantenimiento = _mantenimientosService.ReadByID(_mantenimientoId);
        if (mantenimiento != null)
        {
            txtTipo.Text = mantenimiento.Tipo;
            txtFecha.Text = mantenimiento.Fecha;
            txtCosto.Text = mantenimiento.Costo.ToString();
        }
    }

    private async void cmdGuardar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTipo.Text) || string.IsNullOrWhiteSpace(txtFecha.Text) || string.IsNullOrWhiteSpace(txtCosto.Text))
        {
            await DisplayAlert("Error", "Todos los campos son obligatorios.", "OK");
            return;
        }

        if (!double.TryParse(txtCosto.Text, out double costo))
        {
            await DisplayAlert("Error", "El costo debe ser un valor numérico.", "OK");
            return;
        }

        try
        {
            if (_mantenimientoId == 0)
            {
                _mantenimientosService.Crear(_vehiculoId, txtFecha.Text, txtTipo.Text, costo);
                await DisplayAlert("Éxito", "Mantenimiento registrado", "OK");
            }
            else
            {
                _mantenimientosService.Update(_mantenimientoId, txtFecha.Text, txtTipo.Text, costo);
                await DisplayAlert("Éxito", "Mantenimiento actualizado", "OK");
            }
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}