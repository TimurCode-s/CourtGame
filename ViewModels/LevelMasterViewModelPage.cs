using CourtGame.Models;
using CourtGame.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NAudio.Wave;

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

        private List<string> dialogs1;

        public List<string> Dialogs1
        {
            get => dialogs1;
            set
            {
                dialogs1 = value;
                OnPropertyChanged();
            }
        }

        private List<string> dialogs2;

        public List<string> Dialogs2
        {
            get => dialogs2;
            set
            {
                dialogs2 = value;
                OnPropertyChanged();
            }
        }

        private List<string> dialogs3;

        public List<string> Dialogs3
        {
            get => dialogs3;
            set
            {
                dialogs3 = value;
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

        #endregion


        #region Commands

        public Command MicroCommand { get; set; }

        public Command DialogCommmand { get; set; }

        public Command FolderWithCaseCommand { get; set; }

        public Command CloseFolderCommand { get; set; }

        #endregion


        #region Constructor

        public LevelMasterViewModelPage(int num)
        {
            Case jcase = DataRepository.GetCaseAccordingCaseID(num);

            Images = jcase.Images;
            Dialogs1 = jcase.Dialogs1;
            Description = jcase.Description;
            Date = jcase.Date;
            Location = jcase.Location;

            MicroCommand = new Command(Micro);

            DialogCommmand = new Command(WritingDialog);

            FolderWithCaseCommand = new Command(FolderWithCase);

            CloseFolderCommand = new Command(CloseFolder);
        }

        #endregion


        #region Methods

        private async void Micro()
        {
            DialogWindowVisible = true;
            WritingDialog();
        }

        private async void FolderWithCase()
        {
            IsFolderVisible = true;
            using var audioFile = new AudioFileReader("myfile.mp3");
            using var player = new WasapiPlayerBuilder().Build();
            player.Init(audioFile);
            player.Play();
            while (player.PlaybackState == PlaybackState.Playing)
            {
                Thread.Sleep(500);
            }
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

            if (Dialogs1 == null || Dialogs1.Count == 0)
            {
                DialogWindowVisible = false;
                return;
            }

            if (count >= Dialogs1.Count)
            {
                count = 0;
                DialogWindowVisible = false;
            }
            else
            {
                typing = true;

                for (int j = 0; j < Dialogs1[count].Length; j++)
                {
                    DialogText += Dialogs1[count][j];

                    await Task.Delay(50);
                }

                typing = false;
                count++;
            }
        }

        #endregion
    }
}
