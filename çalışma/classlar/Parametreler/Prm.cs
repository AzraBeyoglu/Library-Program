using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace çalışma.classlar.Parametreler
{
    public class Prm
    {
        #region Static Parametreler

        public static sbyte Hata;
        public static string BilgiEkraniContent;
        public static string Belgelerim_MyDocuments = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments).ToString();
        public static string ResimAdi;
        public static string BarkodNo;

        #endregion

        #region ekleParametreleri

        private string barkod;
        private string kitapAdi;
        private string yazarAdiSoyadi;
        private string yayinEvi;
        private string baskiYeri;
        private string baskiTarihi;
        private string baskiSayisi;
        private string kitapTuru;
        private string sayfaSayisi;
        private string dili;
        private string konusu;
        private string teminTuru;
        private string teminTarihi;
        private string resim;

        private int ekleyenID;
        private int yayinEviID;
        private int yazarAdiID;

        private bool emanetDurum;

        public string Barkod
        {
            get
            { 
                return barkod; 
            }
            set 
            { 
                barkod = value; 
            }
        }

        public string KitapAdi
        {
            get
            {
                return kitapAdi;
            }
            set
            {
                kitapAdi = value;
            }
        }

        public string YazarAdiSoyadi
        {
            get
            {
                return yazarAdiSoyadi;
            }
            set
            {
                yazarAdiSoyadi = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value);
            }
        }

        public string YayinEvi
        {
            get
            {
                return yayinEvi;
            }
            set
            {
                yayinEvi = CultureInfo.CurrentCulture.TextInfo.ToUpper(value);
            }
        }

        public string BaskiYeri
        {
            get
            {
                return baskiYeri;
            }
            set
            {
                baskiYeri = value;
            }
        }

        public string BaskiTarihi
        {
            get
            {
                return baskiTarihi;
            }
            set
            {
                baskiTarihi = value;
            }
        }

        public string BaskiSayisi
        {
            get
            {
                return baskiSayisi;
            }
            set
            {
                baskiSayisi = value;
            }
        }

        public string KitapTuru
        {
            get
            {
                return kitapTuru;
            }
            set
            {
                kitapTuru = CultureInfo.CurrentCulture.TextInfo.ToUpper(value);
            }
        }

        public string SayfaSayisi
        {
            get
            {
                return sayfaSayisi;
            }
            set
            {
                sayfaSayisi = value;
            }
        }

        public string Dili
        {
            get
            {
                return dili;
            }
            set
            {
                dili = value;
            }
        }

        public string Konusu
        {
            get
            {
                return konusu;
            }
            set
            {
                konusu = value;
            }
        }

        public string TeminTuru
        {
            get
            {
                return teminTuru;
            }
            set
            {
                teminTuru = CultureInfo.CurrentCulture.TextInfo.ToUpper(value);
            }
        }

        public string TeminTarihi
        {
            get
            {
                return teminTarihi;
            }
            set
            {
                teminTarihi = value;
            }
        }

        public string Resim
        {
            get
            {
                return resim;
            }
            set
            {
                resim = value;
            }
        }

          public int EkleyenID
        {
            get
            {
                return ekleyenID;
            }
            set
            {
                ekleyenID = value;
            }
        }

        public int YayinEviID
        {
            get
            {
                return yayinEviID;
            }
            set
            {
                yayinEviID = value;
            }
        }

        public int YazarAdiID
        {
            get
            {
                return yazarAdiID;
            }
            set
            {
                yazarAdiID = value;
            }
        }
         public bool EmanetDurum 
        {
            get 
            { 
                return emanetDurum; 
            }
            set
            {
                emanetDurum = value;
            }
        }
        #endregion
    }
}
