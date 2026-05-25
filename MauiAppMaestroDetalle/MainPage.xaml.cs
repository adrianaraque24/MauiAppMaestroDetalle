namespace MauiAppMaestroDetalle
{
    public partial class MainPage : ContentPage
    {
        private Vehiculos _vehiculosService;

        public MainPage()
        {
            InitializeComponent();
            _vehiculosService = new Vehiculos();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarVehiculos();
        }

        private void CargarVehiculos()
        {
            try
            {
                var lista = _vehiculosService.ReadAll();
                collectionViewVehiculos.ItemsSource = lista;
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async void ToolbarItem_Nuevo_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VehiculoFormPage());
        }

        private async void CmdEditar_Clicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            int id = (int)btn.CommandParameter;
            await Navigation.PushAsync(new VehiculoFormPage(id));
        }

        private async void CmdEliminar_Clicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Confirmar", "¿Está seguro de eliminar este vehículo?", "Sí", "No");
            if (confirm)
            {
                var btn = (Button)sender;
                int id = (int)btn.CommandParameter;
                try
                {
                    _vehiculosService.Delete(id);
                    CargarVehiculos();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", ex.Message, "OK");
                }
            }
        }

        private async void CmdMantenimientos_Clicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            int vehiculoId = (int)btn.CommandParameter;
            await Navigation.PushAsync(new MantenimientosPage(vehiculoId));
        }
    }
}
