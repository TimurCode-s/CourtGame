using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourtGame.ViewModels
{
    class OptionViewModelPage : ViewModelBase
    {
        #region Fields

        #endregion

        #region Commands
        public Command BackCommand {  get; }


        #endregion


        #region Constructor
        public OptionViewModelPage()
        {
            BackCommand = new Command(GoBack);
        }

        #endregion

        #region Methods
        private async void GoBack()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new Views.HomePage());
        }
        #endregion
    }
}
