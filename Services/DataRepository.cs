using CourtGame.Models;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static CourtGame.Services.DataRepository;
using User = CourtGame.Models.User;

namespace CourtGame.Services
{
    internal class DataRepository
    {
        private static FirebaseAuthClient authConnectionClient;
        public static FirebaseClient fireBaseConnectionClient;

        public static User authUser = new User();
        public static string uuidForAcc = string.Empty;
        private static CourtGame.Models.Behavior authBehavior = new CourtGame.Models.Behavior();
        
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
            public string behavior { get; set; }
            public string justice { get; set; }
            public string email { get; set; }
            public string password { get; set; }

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

                uuidForAcc = uuid;// Store the UUID for later use

                authUser.Id = uuid;
                authUser.Email = email;
                

                var fb_user = await fireBaseConnectionClient.Child("users").Child(uuidForAcc).OnceSingleAsync<FB_User>();

                var fb_behavior = await fireBaseConnectionClient.Child("judgesbehaviors").Child(uuid).OnceSingleAsync<FB_User>();
                authBehavior.behavior = fb_behavior.behavior;
                authBehavior.justice = fb_behavior.justice;


                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public static async Task<bool> TryToRegist(string email, string password)
        {
            email = email.ToLower();
            if (email == null || password == null)
            {
                return false;
            }
            try
            {
                var newUser = await authConnectionClient.CreateUserWithEmailAndPasswordAsync(email, password);
                string uuid = newUser.User.Uid;
                await fireBaseConnectionClient.Child("users").Child(uuid).PutAsync(new FB_User
                {
                    //put sht here

    
                });                                                                             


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
    }
}
