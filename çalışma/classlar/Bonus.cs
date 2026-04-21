using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;

namespace çalışma.classlar
{
    public class Bonus
    {
        public static void sesCal()
        {
            MediaPlayer mplayer = new MediaPlayer();
            mplayer.Open(new Uri("music/popup.wav", UriKind.Relative));
            mplayer.Play();

        }
        public static void PopupShow(Popup popup)
        {
            sesCal();
            popup.IsOpen = true;

            DispatcherTimer timer = new DispatcherTimer()
            {
                Interval = TimeSpan.FromSeconds(4)
            };

            timer.Tick += delegate (object sender, EventArgs e)
            {
                ((DispatcherTimer)timer).Stop();
                if (popup.IsOpen) sesCal(); popup.IsOpen = false;
            };

            timer.Start();
        }
    }
}
