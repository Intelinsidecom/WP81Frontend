using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using System.Windows.Media;
using System.Diagnostics;
using WP81Frontend.Helpers;

namespace WP81Frontend.Views
{
    public partial class Games : PhoneApplicationPage
    {
        SoundService S = new SoundService();
        string type = "";
        public Games()
        {
            InitializeComponent();
            PopulateBoxes(20);
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (NavigationContext.QueryString.ContainsKey("Type"))
            {
                type = NavigationContext.QueryString["Type"];
            }
            Debug.WriteLine(type);
            TopText.Text = type + " Games";
            int textcount = TopText.Text.Length;
            double baseFontSize = 800;
            // ai idea
            TopText.FontSize = baseFontSize / textcount;
            Debug.WriteLine(TopText.FontSize);
            PopulateBoxes(6);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.Navigate(new Uri("/Views/GameView.xaml", UriKind.Relative));
        }

        public void PopulateBoxes(int count)
        {
            var myThickness = new Thickness();

            for (int i = 0; i < count; i++)
            {
                // llm offered this since my way wasnt good and created more than needed
                bool placed = false;
                // get all grids there currently are
                // if exists, populate in one of them
                foreach (Grid grid in Content.Children.OfType<Grid>())
                {

                    // assume it has collumn property already
                    if (grid.Children.Count < 3)
                    {
                        // move to function maybe?
                        // add the border
                        var _ = new Button();
                        grid.Children.Add(_);
                        _.BorderThickness = new Thickness(0);
                        _.Click += Button_Click;
                        // it enumerates from 0
                        _.SetValue(Grid.ColumnProperty, grid.Children.Count - 1);
                        // unhardcode to some sexy fitting color "#FFFFC700"
                        _.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xC7, 0x00));

                        myThickness.Bottom = -6;
                        myThickness.Left = -6;
                        myThickness.Right = -6;
                        myThickness.Top = -6;
                        _.Margin = myThickness;
                        // it means there was a good grid
                        placed = true;
                    }
                    else
                    {
                        // its already full, check other grid
                    }
                }
                // grr, no grid, create one and add something to it
                if (placed == false)
                {
                    // create the grid and add first element
                    var __ = new Grid();
                    Content.Children.Add(__);
                    __.MinHeight = 150;
                    __.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    __.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    __.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    // move to function maybe?
                    // add the border
                    var ___ = new Button();
                    __.Children.Add(___);
                    ___.BorderThickness = new Thickness(0);
                    ___.Click += Button_Click;
                    // it enumerates from 0
                    ___.SetValue(Grid.ColumnProperty, 0); // the first element
                                                          // unhardcode to some sexy fitting color "#FFFFC700"
                    ___.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xC7, 0x00));
                    myThickness.Bottom = -6;
                    myThickness.Left = -6;
                    myThickness.Right = -6;
                    myThickness.Top = -6;
                    ___.Margin = myThickness;
                }
            }
        }
    }
}