using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CourtGame.Models;
using System.Text.RegularExpressions;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;
using User = CourtGame.Models.User;

namespace CourtGame.Services
{
    internal class DataRepository
    {
        private static FirebaseAuthClient authConnectionClient;
        private static FirebaseClient fireBaseConnectionClient;

        private static User authUser = new User();


        public static void Init()
        {
            var config = new FirebaseAuthConfig {

                ApiKey = "AIzaSyCb6tRTBIsoq9F55RW-N2ZyIA9JIJ0FynI",
                AuthDomain = "database-5bc43.firebaseapp.com",
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                },

            };
            authConnectionClient = new FirebaseAuthClient(config);

            fireBaseConnectionClient =
                new FirebaseClient(@"https://database-5bc43-default-rtdb.firebaseio.com",
                new FirebaseOptions
                {
                    AuthTokenAsyncFactory = () => Task.FromResult(authConnectionClient.User.Credential.IdToken)
                });
        }
        public class FB_User
        {
            public int cases { get; set; }
            public string name { get; set; }

        }
        public static async Task<bool> TryToLogIn(string email, string password)
        {
            email = email.ToLower();
            if (email == null || password == null)
            {
                return false;
            }
            try
            {
                var respond = await authConnectionClient.SignInWithEmailAndPasswordAsync(email, password);
                string uuid = respond.User.Uid;

               

                authUser.Id = uuid;
                authUser.Email = email;

                var fb_user = await fireBaseConnectionClient.Child("users").Child(uuid).OnceSingleAsync<FB_User>();
                authUser.Cases = fb_user.cases;
                authUser.Name = fb_user.name;


                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static Case GetCaseAccordingCaseID(int caseID)
        {
            return cases[caseID];
        }
        //public static List<Case> cases { get; set; } = new List<Case>();
        //public static List<User> users { get; set; } = new List<User>()
        //{
        //    new User { Name = "Timur", Password = "1234", Email = "fe@gmail.com"},
        //    new User { Name = "Ben", Password = "3423", Email = "Benchick@gmail.com"},
        //    new User { Name = "ELdan", Password = "Eldan", Email = "Eldan@gmail.com"},
        //    new User { Name = "Ilya", Password = "67ila", Email = "Sigma@gmail.com"}
        //};
        public static List<Case> cases { get; set; } = new List<Case>()
        {
            new Case {
                Images = new List<string> { "defendant1.png", "lawyer1.png", "prosecutor1.png" },
                Description = "Late one night, a valuable diamond necklace disappeared from the Riverside Museum. The security alarm was triggered at 11:45 PM, and security cameras showed a suspicious figure leaving the building shortly afterward.\r\n\r\nDaniel Carter, a former museum employee, was arrested after his fingerprints were discovered near the display case.\r\n\r\nHowever, Daniel strongly denies the accusations. He claims he was nowhere near the museum that night and believes someone is trying to frame him.\r\n\r\nThe prosecution argues that the fingerprints, security footage, and witness testimony prove his guilt.\r\n\r\nThe defense believes there is more to this story than meets the eye.",
                Date = "October 14, 2026",
                Names = new List<string> { "Daniel Carter", "lawyer Sarah", "Museum Curator" },
                Dialogs1 = new List<string> { "Hello, I'm lawyer Sarah.", "Hi, I'm Daniel Carter." },
                Dialogs2 = new List<string> { "We need to investigate the crime scene.", "I understand." },
                Dialogs3 = new List<string> { "The evidence is clear.", "I still maintain my innocence." },
                Location = "Riverside Museum",
            },
            new Case {
                Images = new List<string> { "defendant1.png", "lawyer1.png", "prosecutor1.png" },
                Description = "Late one night, a valuable diamond necklace disappeared from the Riverside Museum. The security alarm was triggered at 11:45 PM, and security cameras showed a suspicious figure leaving the building shortly afterward.\r\n\r\nDaniel Carter, a former museum employee, was arrested after his fingerprints were discovered near the display case.\r\n\r\nHowever, Daniel strongly denies the accusations. He claims he was nowhere near the museum that night and believes someone is trying to frame him.\r\n\r\nThe prosecution argues that the fingerprints, security footage, and witness testimony prove his guilt.\r\n\r\nThe defense believes there is more to this story than meets the eye.",
                Date = "October 14, 2026",
                Names = new List<string> { "Max Power", "lawyer Sarah", "Museum Curator" },
                Dialogs1 = new List<string> { "Hello, I'm Max Power.", "Hi, I'm Daniel Carter." },
                Dialogs2 = new List<string> { "We need to investigate the crime scene.", "I understand." },
                Dialogs3 = new List<string> { "The evidence is clear.", "I still maintain my innocence." },
                Location = "Riverside Museum",
            }


        };

        //public static Task<bool> AddUser(string Name, string Password, string Email)
        //{
        //    string pattern = @"^[a-zA-Z0-9]+$";

        //    if (users.Any(u => u.Name == Name) || !Regex.IsMatch(Name, pattern) || users.Any(u => u.Email == Email))
        //    {
        //        return Task.FromResult(false);
        //    }
        //    users.Add(new User { Name = Name, Password = Password, Email = Email });
        //    return Task.FromResult(true);
        //}

        //public static Task<bool> LoginUser(string Name, string Password, string Email)
        //{
        //    return Task.FromResult(users.Any(u => u.Name == Name && u.Password == Password && u.Email == Email));
        //}


    }
}
