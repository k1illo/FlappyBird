using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlappyBird
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new picBackground(0));
        }
    }
    public static class GameSettings
    {
        // Звук и музыка
        public static int Volume { get; set; } = 50;          // 0..100
        public static bool JumpSoundEnabled { get; set; } = true;
        public static bool MenuMusicEnabled { get; set; } = true;
        public static bool GameMusicEnabled { get; set; } = false;

        // Физика игры
        public static int JumpForce { get; set; } = 13;       // Сила прыжка
        public static int Gravity { get; set; } = 1;          // Гравитация
        public static int PlayerSpeedBonus { get; set; } = 0; // Бонус скорости (-2..+5)

        // Экран
        public static bool IsFullScreen { get; set; } = false;

        // Сброс настроек на стандартные
        public static void ResetToDefaults()
        {
            Volume = 50;
            JumpSoundEnabled = true;
            MenuMusicEnabled = true;
            GameMusicEnabled = false;
            JumpForce = 13;
            Gravity = 1;
            PlayerSpeedBonus = 0;
            IsFullScreen = false;
        }
    }

    public static class MusicManager
    {
        private static WMPLib.WindowsMediaPlayer menuPlayer = new WMPLib.WindowsMediaPlayer();
        private static System.Media.SoundPlayer jumpPlayer = new System.Media.SoundPlayer(Properties.Resources.fly);
        private static System.Media.SoundPlayer deathPlayer = new System.Media.SoundPlayer(Properties.Resources.die);
        private static System.Media.SoundPlayer coinPlayer = new System.Media.SoundPlayer(Properties.Resources.point);

        private static bool isInitialized = false;

        public static void ApplyVolume()
        {
            menuPlayer.settings.volume = GameSettings.Volume;
            if (!GameSettings.MenuMusicEnabled)
            {
                menuPlayer.controls.stop();
            }
        }

        public static void PlayMenuMusic()
        {
            if (!GameSettings.MenuMusicEnabled)
            {
                menuPlayer.controls.stop();
                return;
            }

            if (!isInitialized)
            {
                string tempPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "flappy_menu_music.wav");
                using (var fileStream = System.IO.File.Create(tempPath))
                {
                    Properties.Resources.music_menu.CopyTo(fileStream);
                }
                menuPlayer.URL = tempPath;
                menuPlayer.settings.setMode("loop", true);
                isInitialized = true;
            }

            menuPlayer.settings.volume = GameSettings.Volume;
            if (menuPlayer.playState != WMPLib.WMPPlayState.wmppsPlaying)
            {
                menuPlayer.controls.play();
            }
        }

        public static void StopMusic()
        {
            menuPlayer.controls.stop();
        }

        public static void PlayJump()
        {
            if (GameSettings.JumpSoundEnabled && GameSettings.Volume > 0)
                jumpPlayer.Play();
        }

        public static void PlayDeath()
        {
            if (GameSettings.Volume > 0)
                deathPlayer.Play();
        }

        public static void PlayCoin()
        {
            if (GameSettings.Volume > 0)
                coinPlayer.Play();
        }
    }
}
