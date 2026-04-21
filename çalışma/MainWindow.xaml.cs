
using çalışma.classlar;
using çalışma.UKontraller;
using System.Windows;
using System.Windows.Input;

namespace çalışma
{
    /// <summary>
    /// MainWindow.xaml etkileşim mantığı
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.MaxWidth = SystemParameters.MaximizedPrimaryScreenWidth;
            this.MaxHeight = SystemParameters.MaximizedPrimaryScreenHeight;
        }

        private void btn_kapat_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void brd_sagust_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (Mouse.LeftButton == MouseButtonState.Pressed)
                this.DragMove();
        }

       

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            uc_cagir.Uc_Ekle(Content_icerik, new ucKitapListesi());
            
        }

        private void btn_SimgeDurumu_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btn_TamEkran_Click(object sender, RoutedEventArgs e)
        {
            if(this.WindowState == WindowState.Normal)
            {
                this.WindowState = WindowState.Maximized;
                
            }
            else
            {
                this.WindowState = WindowState.Normal;
                
            }
        }

        private void btn_hamburgerMenu_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (btn_hamburgerMenu.Width != 60)
            {
                GridLength grd = new GridLength(80, GridUnitType.Pixel);
                grdClmn_menu.Width = grd;

                lbl_menu1.Visibility = Visibility.Hidden;
                lbl_menu2.Visibility = Visibility.Hidden;
                lbl_menu3.Visibility = Visibility.Hidden;
                lbl_menu4.Visibility = Visibility.Hidden;
                lbl_menu5.Visibility = Visibility.Hidden;
                lbl_menu6.Visibility = Visibility.Hidden;

                lbl_logoyazi.Width = 0;
                btn_hamburgerMenu.Width = 60;
                menu_altlabel_border.Visibility = Visibility.Hidden;
            }
            else 
            {
                GridLength grd = new GridLength(220, GridUnitType.Pixel);
                grdClmn_menu.Width = grd;

                lbl_menu1.Visibility = Visibility.Visible;
                lbl_menu2.Visibility = Visibility.Visible;
                lbl_menu3.Visibility = Visibility.Visible;
                lbl_menu4.Visibility = Visibility.Visible;
                lbl_menu5.Visibility = Visibility.Visible;
                lbl_menu6.Visibility = Visibility.Visible;

                lbl_logoyazi.Width = 150;
                btn_hamburgerMenu.Width = 100;
                menu_altlabel_border.Visibility = Visibility.Visible;
            }
            

        }

        private void btn_AnaEkleButton_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void btn_hamburgerMenu_MouseDown_1(object sender, MouseButtonEventArgs e)
        {

        }

        //Menu butonları - Menu buttons

        #region menubutonlar

        int secimdurumu;
        private void menubuton_kitaplistesi_Click(object sender, RoutedEventArgs e)
        {   
            secimdurumu = 1;
            secilendurum();
            uc_cagir.Uc_Ekle(Content_icerik, new ucKitapListesi());
            
        }
        private void menubuton_okuyuculistesi_Click(object sender, RoutedEventArgs e)
        {
            secimdurumu = 2;
            secilendurum();
            
        }

        private void menubuton_emanetlistesi_Click(object sender, RoutedEventArgs e)
        {
            secimdurumu = 3;
            secilendurum();
        }

        private void menubuton_zamanıdolanlar_Click(object sender, RoutedEventArgs e)
        {
            secimdurumu = 4;
            secilendurum();
        }

        private void menubuton_ayarlar_Click(object sender, RoutedEventArgs e)
        {
            secimdurumu = 5;
            secilendurum();
        }

        private void menubuton_hakkında_Click(object sender, RoutedEventArgs e)
        {
            secimdurumu = 6;
            secilendurum();
        }

        // checked status - secilen durumu
        void secilendurum()
        {
            if(secimdurumu == 1)
            {
                menubuton_kitaplistesi.IsChecked = true;
            } else
            {
                menubuton_kitaplistesi.IsChecked = false;
            }

            if (secimdurumu == 2)
            {
                menubuton_okuyuculistesi.IsChecked = true;
            }
            else
            {
                menubuton_okuyuculistesi.IsChecked = false;
            }

            if (secimdurumu == 3)
            {
                menubuton_emanetlistesi.IsChecked = true;
            }
            else
            {
                menubuton_emanetlistesi.IsChecked = false;
            }

            if (secimdurumu == 4)
            {
                menubuton_zamanıdolanlar.IsChecked = true;
            }
            else
            {
                menubuton_zamanıdolanlar.IsChecked = false;
            }

            if (secimdurumu == 5)
            {
                menubuton_ayarlar.IsChecked = true;
            }
            else
            {
                menubuton_ayarlar.IsChecked = false;
            }

            if (secimdurumu == 6)
            {
                menubuton_hakkında.IsChecked = true;
            }
            else
            {
                menubuton_hakkında.IsChecked = false;
            }

        }

        #endregion
    }
}
