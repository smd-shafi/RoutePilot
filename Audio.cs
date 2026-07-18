using System;
using System.IO;
using GTA;
using NAudio.Wave;

namespace NavAi
{
    public class AudioPlayer
    {
        private WaveOutEvent output;
        private AudioFileReader reader;

        
        public void Play(string fileName)
        {

            ScriptSettings settings = ScriptSettings.Load("scripts\\RoutePilot.ini");


            int volume = settings.GetValue(
                "Navigation",
                "Volume",
                20);
            try
            {
                string path = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "nav_audios",
                    fileName + ".mp3"
                );

                if (!File.Exists(path))
                    return;

                Stop();

                reader = new AudioFileReader(path);
                output = new WaveOutEvent();

                output.Init(reader);
                float volumeLevel = volume / 100f;
                reader.Volume = volumeLevel;

                output.PlaybackStopped += OnPlaybackStopped;

                output.Play();
            }
            catch
            {
            }
        }

        private void OnPlaybackStopped(object sender, StoppedEventArgs e)
        {
            output?.Dispose();
            reader?.Dispose();

            output = null;
            reader = null;
        }

        public void Stop()
        {
            if (output != null)
            {
                output.PlaybackStopped -= OnPlaybackStopped;
                output.Stop();
                output.Dispose();
                output = null;
            }

            if (reader != null)
            {
                reader.Dispose();
                reader = null;
            }
        }
    }
}