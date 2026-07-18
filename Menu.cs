using GTA;
using LemonUI;
using LemonUI.Menus;
using System;
using System.Windows.Forms;

namespace NavAi
{
    public class Menu
    {
        private readonly ObjectPool pool = new ObjectPool();

        private readonly NativeMenu menu;

        private bool isPressed;

        private NativeCheckboxItem voiceAnnouncements;

        private ScriptSettings settings;

        private NativeSliderItem volumeSlider;

        private Keys menuKey;

        public Menu()
        {
            settings = ScriptSettings.Load("scripts\\RoutePilot.ini");


            string keyName = settings.GetValue("Navigation", "Key", "K");

            if (!Enum.TryParse(keyName, true, out menuKey))
            {
                menuKey = Keys.K;
            }

            menu = new NativeMenu("RoutePilot", "GPS Assistant");

            bool enabled = settings.GetValue("Navigation", "VoiceAnnouncements", true);

            int value = settings.GetValue("Navigation", "Volume", 20);

            voiceAnnouncements = new NativeCheckboxItem("Voice Announcements", enabled);

            volumeSlider = new NativeSliderItem("Volume", 100, value);

            menu.Add(voiceAnnouncements);

            menu.Add(volumeSlider);

            voiceAnnouncements.CheckboxChanged += OnVoiceChanged;

            volumeSlider.ValueChanged += OnVolumeChanged;

            pool.Add(menu);
        }

        public void Process()
        {
            
            if (Game.IsKeyPressed(menuKey)){
                if (!isPressed)
                {
                    menu.Visible = !menu.Visible;
                    isPressed = true;
                }
            }
            else
            {
                isPressed = false;
            }

            pool.Process();
        }

        private void OnVoiceChanged(object sender, EventArgs e)
        {
            settings.SetValue("Navigation", "VoiceAnnouncements", voiceAnnouncements.Checked);
            settings.Save();
        }

        private void OnVolumeChanged(object sender, EventArgs e)
        {
            settings.SetValue("Navigation", "Volume", volumeSlider.Value);
            settings.Save();
        }
    }
}
