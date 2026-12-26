using CourtGame.Models;
using CourtGame.Services;
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CourtGame.Services.DataRepository;

namespace CourtGame.ViewModels
{
    class AccountViewModelPage : ViewModelBase
    {
        #region Fields
        private string text;

        public string Text
        {
            get { return text; }
            set { text = value; }
        }

        private string user;
        public User User
        {
            get { return DataRepository.authUser; }

        }
        #endregion

        #region Constructor
        public AccountViewModelPage()
        {
            
           // Still needs to be fixed
           Text = $"Welcome {DataRepository.authUser.Name}!\nYour email is: {DataRepository.authUser.Email}\nYour behavior is: {DataRepository.authUser.Behavior}\nYour justice is: {DataRepository.authUser.Justice}";

            _ = UpdateUserInfo();
        }
        public async Task UpdateUserInfo()
        {
            var fb_user = await DataRepository.fireBaseConnectionClient.Child("users").Child(DataRepository.authUser.Id).OnceSingleAsync<FB_User>();
            DataRepository.fireBaseConnectionClient.Child("users").Child(DataRepository.authUser.Id).PutAsync(new FB_User
            {
                email = DataRepository.authUser.Email
            });

        }

        #endregion

        #region Commands

        #endregion

        #region Methods

        #endregion



    }             
}
