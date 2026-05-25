namespace MauiAppMaestroDetalle;

public partial class MantenimientosPage : ContentPage
{
    private Mantenimientos _mantenimientosService;
    private int _vehiculoId;

    public MantenimientosPage(int vehiculoId)
    {
        InitializeComponent();
        _mantenimientosService = new Mantenimientos();
        _vehiculoId = vehiculoId;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarMantenimientos();
    }

    private void CargarMantenimientos()
    {
        try
        {
            var lista = _mantenimientosService.ReadByVehiculoId(_vehiculoId);
            collectionViewMantenimientos.ItemsSource = lista;
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void ToolbarItem_Nuevo_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MantenimientoFormPage(_vehiculoId));
    }

    private async void CmdEditar_Clicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        int id = (int)btn.CommandParameter;
        await Navigation.PushAsync(new MantenimientoFormPage(_vehiculoId, id));
    }

    private async void CmdEliminar_Clicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Confirmar", "¿Está seguro de eliminar este mantenimiento?", "Sí", "No");
        if (confirm)
        {
            var btn = (Button)sender;
            int id = (int)btn.CommandParameter;
            try
            {
                _mantenimientosService.Delete(id);
                CargarMantenimientos();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}