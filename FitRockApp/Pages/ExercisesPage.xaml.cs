using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using FitRockApp.Models;

namespace FitRockApp.Pages
{
    public partial class ExercisesPage : ContentPage
    {
        private readonly List<ExerciseInfo> _items;

        public ExercisesPage()
        {
            InitializeComponent();

            _items = new List<ExerciseInfo>
            {
                new ExerciseInfo
                {
                    Name = "Squat",
                    ImageFile = "Exercises/squat.jpg",
                    Description = "Kalça geriye, dizler ayakla ayný yönde.",
                    StepsText =
                        "1) Ayaklar omuz geniþliði.\n" +
                        "2) Kalçayý geriye ver.\n" +
                        "3) Dizleri çok içeri kýrma.\n" +
                        "4) Topuktan kuvvet alarak kalk."
                },

                new ExerciseInfo
                {
                    Name = "Deadlift",
                    ImageFile = "Exercises/deadlift.jpg",
                    Description = "Sýrt düz, aðýrlýk vücuda yakýn.",
                    StepsText =
                        "1) Ayaklar kalça geniþliði.\n" +
                        "2) Kalçayý geriye ver.\n" +
                        "3) Sýrt düz.\n" +
                        "4) Diz ve kalça birlikte açýlarak kalk."
                },

                new ExerciseInfo
                {
                    Name = "Plank",
                    ImageFile = "Exercises/plank.jpg",
                    Description = "Karýn sýký, bel çökmesin.",
                    StepsText =
                        "1) Dirsekler omuz altýnda.\n" +
                        "2) Boyun nötr.\n" +
                        "3) Karýn ve kalçayý sýk.\n" +
                        "4) 20–60 saniye sabit dur."
                },

                new ExerciseInfo
                {
                    Name = "Push-up",
                    ImageFile = "Exercises/pushup.jpg",
                    Description = "Dirsekler 45°, vücut düz çizgi.",
                    StepsText =
                        "1) Eller göðüs hizasýnda.\n" +
                        "2) Kontrollü þekilde in.\n" +
                        "3) Göðüs yere yaklaþýnca it.\n" +
                        "4) Bel çökmesin."
                },

                new ExerciseInfo
                {
                    Name = "Burpee",
                    ImageFile = "Exercises/burpee.jpg",
                    Description = "Akýcý yap, iniþ–kalkýþ kontrollü.",
                    StepsText =
                        "1) Çömel.\n" +
                        "2) Eller yere koy.\n" +
                        "3) Ayaklarý geriye at.\n" +
                        "4) Plank pozisyonu.\n" +
                        "5) Geri topla.\n" +
                        "6) Zýpla."
                },

                new ExerciseInfo
                {
                    Name = "Mountain Climbers",
                    ImageFile = "Exercises/mountain_climbers.jpg",
                    Description = "Kalça sabit, dizleri hýzlý çek.",
                    StepsText =
                        "1) Plank pozisyonu al.\n" +
                        "2) Dizleri sýrayla göðse çek.\n" +
                        "3) Kalçayý çok kaldýrma.\n" +
                        "4) Ritmi koru."
                },

                new ExerciseInfo
                {
                    Name = "Jumping Jacks",
                    ImageFile = "Exercises/jumping_jacks.jpg",
                    Description = "Yumuþak iniþ, ritmi koru.",
                    StepsText =
                        "1) Ayaklar bitiþik.\n" +
                        "2) Zýplayarak ayaklarý aç.\n" +
                        "3) Kollarý yukarý kaldýr.\n" +
                        "4) Tekrar kapat."
                },

                new ExerciseInfo
                {
                    Name = "Lunge",
                    ImageFile = "Exercises/lunge.jpg",
                    Description = "Ön diz 90°, arka diz yere yaklaþýr.",
                    StepsText =
                        "1) Bir adým öne çýk.\n" +
                        "2) Kontrollü alçal.\n" +
                        "3) Ön diz ayak ucunu geçmesin.\n" +
                        "4) Topuktan iterek kalk."
                }
            };

            CvExercises.ItemsSource = _items;
        }

        private async void OnSelect(object sender, SelectionChangedEventArgs e)
        {
            var item = e.CurrentSelection?.FirstOrDefault() as ExerciseInfo;
            if (item == null)
                return;

            ((CollectionView)sender).SelectedItem = null;

            await Navigation.PushAsync(new ExerciseDetailPage(item));
        }
    }
}
