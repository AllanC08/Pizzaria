using System;
using Pizzaria.View;

namespace Pizzaria
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Logar(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Login());
        }

    }

}
