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

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            // insert games
            FillUpGameSections(Featured, 9);
        }

        private void Button_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Source - https://stackoverflow.com/a/4567065
            // Posted by thomasmartinsen
            // Retrieved 2026-09-24, License - CC BY-SA 2.5
            if (sender != CarouselForward && sender != FavoriteButton)
            {
                Uri uri = new Uri(Strings.BackImageHold, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
            else if (sender == FavoriteButton || sender == FavoriteButton1)
            {
                Uri uri = new Uri(Strings.FavoritedImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

            }
            else
            {
                Uri uri = new Uri(Strings.ForwardImageHold, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }

        }

        private void BackImage_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender != CarouselForward && sender != FavoriteButton)
            {
                Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
            else if (sender == FavoriteButton || sender == FavoriteButton1)
            {
                Uri uri = new Uri(Strings.FavoriteImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

            }
            else
            {
                Uri uri = new Uri(Strings.ForwardImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }

        }

        private void BackImage_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            if (NavigationService.CanGoBack)
                S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.GoBack();

        }

        private void BackImage_LostMouseCapture(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (sender != CarouselForward && sender != FavoriteButton)
            {
                Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
            else if (sender == FavoriteButton || sender == FavoriteButton1)
            {
                Uri uri = new Uri(Strings.FavoriteImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

            }
            else
            {
                Uri uri = new Uri(Strings.ForwardImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
        }

        private void BackImage_ManipulationStarted(object sender, System.Windows.Input.ManipulationStartedEventArgs e)
        {

            if (sender != CarouselForward && sender != FavoriteButton)
            {
                Uri uri = new Uri(Strings.BackImageHold, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
            else if (sender == FavoriteButton || sender == FavoriteButton1)
            {
                Uri uri = new Uri(Strings.FavoritedImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

            }
            else
            {
                Uri uri = new Uri(Strings.ForwardImageHold, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
        }

        private void BackImage_ManipulationCompleted(object sender, System.Windows.Input.ManipulationCompletedEventArgs e)
        {

            if (sender != CarouselForward && sender != FavoriteButton)
            {
                Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
            else if (sender == FavoriteButton || sender == FavoriteButton1)
            {
                Uri uri = new Uri(Strings.FavoriteImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

            }
            else
            {
                Uri uri = new Uri(Strings.ForwardImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
        }
        void FillUpGameSections(StackPanel WhichGrid, int count)
        {
            var myThickness = new Thickness();
            // 3 should work as you cant scroll them and can only click them
            for (int i = 0; i < count; i++)
            {

                // assume it has collumn property already
                if (WhichGrid.Children.Count < count)
                {
                    // move to function maybe?
                    // add the border
                    var _ = new Border();
                    WhichGrid.Children.Add(_);
                    // it enumerates from 0
                    _.Width = 170;
                    _.Height = 170;
                    _.SetValue(Grid.ColumnProperty, WhichGrid.Children.Count - 1);
                    // unhardcode to some sexy fitting color "#FFFFC700"
                    _.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xC7, 0x00));

                    myThickness.Bottom = 6;
                    myThickness.Left = 6;
                    myThickness.Right = 6;
                    myThickness.Top = 6;
                    _.Margin = myThickness;
                }
                else
                {
                }

            }
        }
    }
}