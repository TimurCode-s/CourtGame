using com.sun.tools.javac.util;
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
            public string name { get; set; }
            public string behavior { get; set; }
            public string justice { get; set; }
            public string email { get; set; }
            public string password { get; set; }

        }
        public static async Task<bool> TryToLogIn(string email, string password)
        {
            email = email.ToLower();
            if (password == null || email == null)
            {
                return false;
            }
            try
            {
                var respond = await authConnectionClient.SignInWithEmailAndPasswordAsync(email, password);
                string uuid = respond.User.Uid;

                var fb_user = await fireBaseConnectionClient.Child("users").Child(uuid).OnceSingleAsync<FB_User>();

                authUser.Id = uuid;
                authUser.Email = email;
                authUser.Name = fb_user.name;
                
                var fb_behavior = await fireBaseConnectionClient.Child("judgesbehaviors").Child(uuid).OnceSingleAsync<FB_User>();
                authUser.Behavior = fb_behavior.behavior;
                authUser.Justice = fb_behavior.justice;

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public static async Task<bool> TryToRegist(string email, string password, string name)
        {
            email = email.ToLower();
            if(password == null || email == null || name == null)
            {
                return false;
            }
            try
            {
                var newUser = await authConnectionClient.CreateUserWithEmailAndPasswordAsync(email, password);
               
                string uuid = newUser.User.Uid;

                await fireBaseConnectionClient.Child("users").Child(uuid).PutAsync(new FB_User
                {
                    email = email,
                    name = name,

                });

                await fireBaseConnectionClient.Child("judgesbehaviors").Child(uuid).PutAsync(new FB_User
                {
                    behavior = "",
                    justice = ""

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
                Images = new List<string>
                {
                    "defendant1.png",
                    "lawyer1.png",
                    "prosecutor1.png"
                },

                Description = "Late one night, a valuable diamond necklace disappeared from the Riverside Museum. The security alarm was triggered at 11:45 PM. Daniel Carter, a former museum employee, was arrested after his fingerprints were discovered near the display case. Daniel denies the accusations and believes someone is trying to frame him.",

                Date = "October 14, 2026",

                Location = "Riverside Museum",

                Characters = new List<Character>
                {
                    new Character
                    {
                        Name = "The Judge",

                        Description = "A fair and experienced judge who controls the trial, questions witnesses and makes the final decision.",

                        Dialogs = new List<string>
                        {
                            "Where were you on the night of October 14?",
                            "Ms. Williams, do you have evidence supporting your client?",
                            "The court will examine this information carefully."
                        }
                    },

                    new Character
                    {
                        Name = "Sarah Williams",

                        Description = "Daniel's defense lawyer. She is intelligent, confident and determined to prove that her client is innocent.",

                        Dialogs = new List<string>
                        {
                            "Good morning, Your Honor. I represent Daniel Carter.",
                            "My client strongly denies the accusations.",
                            "Daniel, where were you on the night of the theft?",
                            "So you were no longer employed at the museum?",
                            "Your Honor, we believe the fingerprints may have been left months before the theft.",
                            "We would like to examine the security footage again."
                        }
                    },

                    new Character
                    {
                        Name = "Daniel Carter",

                        Description = "A former museum employee accused of stealing a diamond necklace. He is nervous and frustrated but insists that he is innocent.",

                        Dialogs = new List<string>
                        {
                            "Good morning, Your Honor. I hope I can prove that I'm innocent.",
                            "I was at home that night. I didn't enter the museum.",
                            "I had already left my job weeks before the theft.",
                            "My fingerprints could have been left there months ago!",
                            "Your Honor, there's something else I haven't mentioned.",
                            "I saw someone acting strangely near the display case a few days before the theft."
                        }
                    }
                }
            }
        };
    }
}
