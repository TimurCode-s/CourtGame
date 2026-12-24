namespace CourtGame.Views;
using CourtGame.ViewModels;
public partial class AccountPage : ContentPage
{
	public AccountPage()
	{
		InitializeComponent();
		BindingContext = new AccountViewModelPage();
    }
}