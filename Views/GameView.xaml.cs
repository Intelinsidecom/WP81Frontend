using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using WP81Frontend.Helpers;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WP81Frontend.Views
{
    public partial class GameView : PhoneApplicationPage
    {
        SoundService S = new SoundService();
        public GameView()
        {
            InitializeComponent();
        }

        private void Button_Hold(object sender, System.Windows.Input.GestureEventArgs e)
        {

        }

        private void Button_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Source - https://stackoverflow.com/a/4567065
            // Posted by thomasmartinsen
            // Retrieved 2026-09-24, License - CC BY-SA 2.5

            Uri uri = new Uri(Strings.BackImageHold, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);

            BackImage.Source =  imgSource;

        }

        private void BackImage_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {

            Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);

            BackImage.Source = imgSource;

        }

        private void BackImage_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            if (NavigationService.CanGoBack)
                S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.GoBack();

        }

        private void BackImage_LostMouseCapture(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);

            BackImage.Source = imgSource;



        }

        private void BackImage_ManipulationStarted(object sender, System.Windows.Input.ManipulationStartedEventArgs e)
        {

            Uri uri = new Uri(Strings.BackImageHold, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);

            BackImage.Source = imgSource;
        }

        private void BackImage_ManipulationCompleted(object sender, System.Windows.Input.ManipulationCompletedEventArgs e)
        {

            Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);

            BackImage.Source = imgSource;
        }
    }
}