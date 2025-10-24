namespace Pizzaria.View;

public partial class Produtos : ContentPage
{
	public Produtos()
	{
		InitializeComponent();
	}
    private void Afa(object sender, EventArgs e)
    {
        DisplayAlert("Aviso", "Funcionalidade à fazer.", "OK");
    }
}