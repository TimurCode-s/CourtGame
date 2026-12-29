using CourtGame.Models;
using CourtGame.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace CourtGame.ViewModels
{
    public class LevelMasterViewModelPage : ViewModelBase
    {
        #region Fields

        int count = 0;
        private bool typing;

        private List<string> image;

        public List<string> Images
        {
            get => image;
            set
            {
                image = value;
                OnPropertyChanged();
            }
        }

        private string date;

        public string Date
        {
            get => date;
            set
            {
                date = value;
                OnPropertyChanged();
            }
        }

        private List<string> names;

        public List<string> Names
        {
            get => names;
            set
            {
                names = value;
                OnPropertyChanged();
            }
        }

        private List<string> dialogs;

        public List<string> Dialogs
        {
            get => dialogs;
            set
            {
                dialogs = value;
                OnPropertyChanged();
            }
        }

        

        private string location;

        public string Location
        {
            get => location;
            set
            {
                location = value;
                OnPropertyChanged();
            }
        }

        // Description
        private string description;

        public string Description
        {
            get => description;
            set
            {
                description = value;
                OnPropertyChanged();
            }
        }

        // Dialogue text
        private string dialogText;

        public string DialogText
        {
            get => dialogText;
            set
            {
                dialogText = value;
                OnPropertyChanged();
            }
        }

        // Dialogue visibility
        private bool visible;

        public bool DialogWindowVisible
        {
            get => visible;
            set
            {
                visible = value;
                OnPropertyChanged();
            }
        }

        // Folder visibility
        private bool isFolderVisible = false;

        public bool IsFolderVisible
        {
            get => isFolderVisible;
            set
            {
                isFolderVisible = value;
                OnPropertyChanged();
            }
        }
        private bool isBookVisible = false;
        public bool IsBookVisible
        {
            get => isBookVisible;
            set
            {
                isBookVisible = value;
                OnPropertyChanged();
            }
        }

        private string crimeTitle;
        public string CrimeTitle
        {
            get => crimeTitle;
            set
            {
                crimeTitle = value;
                OnPropertyChanged();
            }
        }

        private string crimeDescription;
        public string CrimeDescription
        {
            get => crimeDescription;
            set
            {
                crimeDescription = value;
                OnPropertyChanged();
            }
        }

        private string crimeExamples;
        public string CrimeExamples
        {
            get => crimeExamples;
            set
            {
                crimeExamples = value;
                OnPropertyChanged();
            }
        }

        private string crimePunishment;
        public string CrimePunishment
        {
            get => crimePunishment;
            set
            {
                crimePunishment = value;
                OnPropertyChanged();
            }
        }

        #endregion


        #region Commands

        public Command MicroCommand { get; set; }
        public Command DialogCommmand { get; set; }
        public Command FolderWithCaseCommand { get; set; }
        public Command CloseFolderCommand { get; set; }
        public Command BookWithLawsCommand { get; set; }
        public Command CloseBookCommand { get; set; }
        public Command ShowCrimeCommand { get; set; }

        #endregion


        #region Constructor

        public LevelMasterViewModelPage(int num)
        {
            Case jcase = DataRepository.GetCaseAccordingCaseID(num);

            Images = jcase.Images;
            Dialogs = jcase.Dialogs;
            Description = jcase.Description;
            Date = jcase.Date;
            Location = jcase.Location;

            MicroCommand = new Command(Micro);
            DialogCommmand = new Command(WritingDialog);
            FolderWithCaseCommand = new Command(FolderWithCase);
            CloseFolderCommand = new Command(CloseFolder);
            CloseBookCommand = new Command(CloseBook);
            BookWithLawsCommand = new Command(BookWithLaws);
            ShowCrimeCommand = new Command<string>(ShowCrime);
        }

        #endregion


        #region Methods
        public async void ShowCrime(string crime)
        {
            switch (crime)
            {
                case "Theft":

                    CrimeTitle = "THEFT";

                    CrimeDescription =
                        "Theft is taking another person's property without permission and with the intention of keeping it or depriving the owner of it.";

                    CrimeExamples =
                        "• Taking someone's wallet.\n\n" +
                        "• Stealing a phone from a shop.\n\n" +
                        "• Taking another person's belongings.";

                    CrimePunishment =
                        "Possible penalties may include a fine, restitution to the victim, probation or imprisonment, depending on the circumstances and applicable law.";

                    break;


                case "Murder":

                    CrimeTitle = "MURDER";

                    CrimeDescription =
                        "Murder is the unlawful killing of another person with the required intent or mental element under the applicable law.";

                    CrimeExamples =
                        "• Intentionally killing another person.\n\n" +
                        "• Planning and carrying out an unlawful killing.";

                    CrimePunishment =
                        "Murder can carry the most severe criminal penalties, potentially including life imprisonment, depending on the jurisdiction.";

                    break;


                case "Assault":

                    CrimeTitle = "ASSAULT";

                    CrimeDescription =
                        "Assault generally involves intentionally causing or attempting to cause unlawful physical harm, or threatening immediate harm, depending on the legal definition.";

                    CrimeExamples =
                        "• Punching another person.\n\n" +
                        "• Hitting someone during an argument.\n\n" +
                        "• Threatening someone with immediate physical violence.";

                    CrimePunishment =
                        "Possible penalties include a fine, probation or imprisonment. The severity depends on the injuries and circumstances.";

                    break;


                case "Robbery":

                    CrimeTitle = "ROBBERY";

                    CrimeDescription =
                        "Robbery generally involves taking another person's property using force or threats.";

                    CrimeExamples =
                        "• Taking someone's bag by threatening them.\n\n" +
                        "• Using force to steal money.\n\n" +
                        "• Threatening a shop employee to take valuables.";

                    CrimePunishment =
                        "Possible penalties include imprisonment and restitution. The use of weapons, threats or serious injury can increase the severity.";

                    break;


                case "Fraud":

                    CrimeTitle = "FRAUD";

                    CrimeDescription =
                        "Fraud involves intentionally deceiving another person to obtain money, property or another benefit.";

                    CrimeExamples =
                        "• Using false information to obtain money.\n\n" +
                        "• Selling something using knowingly false claims.\n\n" +
                        "• Pretending to be another person to gain a benefit.";

                    CrimePunishment =
                        "Possible penalties include fines, restitution, probation or imprisonment, depending on the amount involved and the circumstances.";

                    break;
            }
        }
        private async void Micro()
        {
            DialogWindowVisible = true;
            WritingDialog();
        }
        private async void CloseBook()
        {
            IsBookVisible = false;
        }
        private async void BookWithLaws()
        {
            IsBookVisible = true;
        }

        private async void FolderWithCase()
        {
            IsFolderVisible = true;
            //using var audioFile = new AudioFileReader
            //using var player = new WasapiPlayerBuilder().Build();
            //player.Init(audioFile);
            //player.Play();
            //while (player.PlaybackState == PlaybackState.Playing)
            //{
            //    Thread.Sleep(500);
            //}
        }

        private async void CloseFolder()
        {
            IsFolderVisible = false;
        }

        private async void WritingDialog()
        {
            if (typing)
                return;

            DialogText = "";

            if (Dialogs == null || Dialogs.Count == 0)
            {
                DialogWindowVisible = false;
                return;
            }

            if (count >= Dialogs.Count)
            {
                count = 0;
                DialogWindowVisible = false;
            }
            else
            {
                typing = true;

                for (int j = 0; j < Dialogs[count].Length; j++)
                {
                    DialogText += Dialogs[count][j];

                    await Task.Delay(50);
                }

                typing = false;
                count++;
            }
        }

        #endregion
    }
}
