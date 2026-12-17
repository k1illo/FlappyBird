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
    public static class MusicManager
    {
        // Независимый плеер для музыки меню (не конфликтует со звуками игры)
        private static WMPLib.WindowsMediaPlayer menuPlayer = new WMPLib.WindowsMediaPlayer();

        // Быстрые плееры для прыжка и смерти
        private static System.Media.SoundPlayer jumpPlayer = new System.Media.SoundPlayer(Properties.Resources.fly);
        private static System.Media.SoundPlayer deathPlayer = new System.Media.SoundPlayer(Properties.Resources.die);
        private static System.Media.SoundPlayer coinPlayer = new System.Media.SoundPlayer(Properties.Resources.point);

        private static bool isInitialized = false;

        public static void PlayMenuMusic()
        {
            if (!isInitialized)
            {
                // Сохраняем музыку из ресурсов во временный файл для WindowsMediaPlayer
                string tempPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "flappy_menu_music.wav");
                using (var fileStream = System.IO.File.Create(tempPath))
                {
                    Properties.Resources.music_menu.CopyTo(fileStream);
                }
                menuPlayer.URL = tempPath;
                menuPlayer.settings.setMode("loop", true); // Бесконечный повтор
                menuPlayer.settings.volume = 50; // Громкость (от 0 до 100)
                isInitialized = true;
            }

            // Запускаем только если музыка сейчас НЕ играет (не перезапускается при кликах!)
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
            jumpPlayer.Play();
        }

        public static void PlayDeath()
        {
            deathPlayer.Play();
        }
        public static void PlayCoin()
        {
            coinPlayer.Play();
        }
    }
}
