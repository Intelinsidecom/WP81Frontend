using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Resources;
using Microsoft.Xna.Framework.Audio;

namespace WP81Frontend.Helpers
{
    public class SoundService
    {
        private SoundEffect Audio;


        private static Stream OpenResourceStream(string path)
        {
            try
            {
                StreamResourceInfo info = Application.GetResourceStream(new Uri(path, UriKind.Relative));
                return info != null ? info.Stream : null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Failed to load sound resource '" + path + "': " + ex);
                return null;
            }
        }

        public void PlayAudio(string path)
        {
            // my deadass thought the audio file was incorrect, no, it wasnt even included
            if (OpenResourceStream(path) != null)
            {
                try
                {
                    Audio = SoundEffect.FromStream(OpenResourceStream(path));
                    if (Audio != null)
                        Audio.Play();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Failed to play sound: " + ex);
                }
            }
            else
            {
                Debug.WriteLine("Audio File Doesnt exist...");
            }
        }
    }
}