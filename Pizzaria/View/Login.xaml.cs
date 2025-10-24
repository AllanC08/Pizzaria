namespace Pizzaria.View;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}
	private async void Entrar(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Produtos());
	}
	private void Afa(object sender, EventArgs e)
	{
		DisplayAlert("Aviso", "Funcionalidade à fazer.", "OK");
	}
	private void Inf(object sender, EventArgs e)
	{
		DisplayAlert("Aviso", "Infelizmente todos nós temos problemas...", "Você está bem?");
	}
}