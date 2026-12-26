using CourtGame.Helper;
using CourtGame.Models;
using CourtGame.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourtGame.ViewModels
{
    public class RegisterViewModelPage : ViewModelBase
    {
        #region Fields 
        private string name = "";
        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                
                OnPropertyChanged();
            }
        }

        private string password = "";
        public string Password
        {
            get { return password; }
            set
            {
                password = value;
                OnPropertyChanged();
            }
        }

        private string email = "";
        public string Email
        {
            get { return email; }
            set
            {
                email = value;
                OnPropertyChanged();
            }
        }

        private bool errNameVis;
        public bool ErrName
        {
            get => errNameVis;
            set
            {
                if (errNameVis == value) return;

                errNameVis = value;
                OnPropertyChanged();
            }
        }

        private bool errEmVis;
        public bool ErrEmail
        {
            get => errEmVis;
            set
            {
                if (errEmVis == value) return;

                errEmVis = value;
                OnPropertyChanged();
            }
        }

        private bool errPassVis = false;
        public bool ErrPassword
        {
            get => errPassVis;
            set
            {
                if (errPassVis == value) return;

                errPassVis = value;
                OnPropertyChanged();
            }
        }
        private bool ispasswordvisible = true;
        public bool IsPasswordVisible
        {
            get { return ispasswordvisible; }
            set
            {
                ispasswordvisible = value;

                OnPropertyChanged();
            }
        }
        private string Icon = IconFonts.Visibility;
        public string IconVisibility
        {
            get { return Icon; }
            set
            {
                Icon = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Commands
        public Command RegisterCommand { get; }
        public Command LoginCommand { get; }
        public Command TogglePasswordCommand { get; }
        #endregion

        #region Constructor
        public RegisterViewModelPage()
        {
            RegisterCommand = new Command(TryToRegist);
            LoginCommand = new Command(TryToLogIn);
            TogglePasswordCommand = new Command(TogglePassword);

        }
        #endregion

        #region Methods
        private async void TryToRegist()
        {
            if (string.IsNullOrWhiteSpace(Password))
            {
                ErrPassword = true;
            }
            else
            {
                ErrPassword = false;
            }
            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrName = true;
            }
            else ErrName = false;
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
            {
                ErrEmail = true;
            }
            else ErrEmail = false;
            
            if(await DataRepository.TryToRegist(Email, Password, Name))
            {
                await Application.Current.MainPage.DisplayAlert("Success", "User registered successfully!", "OK");
                await Application.Current.MainPage.Navigation.PushAsync(new Views.LoginPage());
            }
            else await Application.Current.MainPage.DisplayAlert("Failed", "Something went wrong, please check your input", "OK");

        }
        private async void TryToLogIn()
        {
            // Navigate to login page
            await Application.Current.MainPage.Navigation.PushAsync(new Views.LoginPage());
        }
        private async void TogglePassword()
        {
            IsPasswordVisible = !IsPasswordVisible;
            if (IsPasswordVisible)
            {
                IconVisibility = IconFonts.Visibility;
            }
            else
            {
                IconVisibility = IconFonts.Visibility_off;
            }
        }
       
        #endregion
    }
}
