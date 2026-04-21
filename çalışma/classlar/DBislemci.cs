using çalışma.classlar.Parametreler;
using çalışma.Siniflar;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;

namespace çalışma.classlar
{
    public class DBislemci
    {
        //datagrid doldurma metodumuz
        public static bool GridDoldur(System.Windows.Controls.DataGrid grd)
        {
            sbyte i = 0;
            SQLiteConnection con = new SQLiteConnection(DBbaglanti.DBadres);

            string komutSatiri = "SELECT Barkod, KitapAdi, YazarAdi FROM tbl_KitapListesi";

            SQLiteCommand com = new SQLiteCommand(komutSatiri, con);


            SQLiteCommand com1 = new SQLiteCommand("SELECT  tbl_KitapListesi.YazarAdi, tbl_KitapListesi.YayinEviAdi, tbl_KitapListesi.ID, " +
                                                  " tbl_KitapListesi.Barkod, tbl_KitapListesi.KitapTuru, " +
                                                  " tbl_KitapListesi.BaskiYeri, tbl_KitapListesi.BaskiTarihi, " +
                                                  " tbl_KitapListesi.TeminTuru, tbl_KitapListesi.TeminTarihi, " +
                                                  " tbl_KitapListesi.Resim, tbl_KitapListesi.KitapAdi, " +
                                                  " tbl_Uyeler.ID, tbl_Uyeler.AdSoyad, tbl_Uyeler.Sifre, tbl_Uyeler.Kadi, tbl_Uyeler.Email, tbl_Uyeler.Telefon, tbl_Uyeler.Unvan " +
                                                  " FROM tbl_KitapListesi " +
                                                  

                                                  " INNER JOIN tbl_Uyeler ", con);
            try
            {
                SQLiteDataAdapter adp = new SQLiteDataAdapter(com1);
                DataTable dt = new DataTable();
                adp.Fill(dt);
                grd.ItemsSource = null; 
                grd.ItemsSource = dt.DefaultView;
            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show(e.ToString());
            
            }
            finally
            {
                con.Dispose();
            }
            if (i > 0) return true; else return false;
        }


        //ekleme işlemi/ insert / veri ekleme 
        public static bool EklemeISlemi(Prm veri)
        {
            sbyte i = 0;
            SQLiteConnection con = new SQLiteConnection(DBbaglanti.DBadres);
            SQLiteCommand com = new SQLiteCommand("Insert into tbl_KitapListesi " +
                "(Barkod, YazarAdi, KitapAdi, Kitapturu, KitapKonusu, YayinEviAdi, BaskiYeri,BaskiSayisi,BaskiTarihi,TeminTuru,TeminTarihi,SayfaSayisi,Resim,EkleyenID,YayinEviID,YazarAdiID) values  " +
                "(@Barkod, @YazarAdi, @KitapAdi, @Kitapturu, @KitapKonusu, @YayinEviAdi, @BaskiYeri, @BaskiSayisi, @BaskiTarihi, @TeminTuru, @TeminTarihi, @SayfaSayisi, @Resim, @EkleyenID, @YayinEviID, @YazarAdiID)", con);

            com.Parameters.AddWithValue("@Barkod", veri.Barkod);
            com.Parameters.AddWithValue("@YazarAdi", veri.YazarAdiSoyadi);
            com.Parameters.AddWithValue("@KitapAdi", veri.KitapAdi);
            com.Parameters.AddWithValue("@Kitapturu", veri.KitapTuru);
            com.Parameters.AddWithValue("@KitapKonusu", veri.Konusu);
            com.Parameters.AddWithValue("@YayinEviAdi", veri.YayinEvi);
            com.Parameters.AddWithValue("@BaskiYeri", veri.BaskiYeri);
            com.Parameters.AddWithValue("@BaskiSayisi", veri.BaskiSayisi);
            com.Parameters.AddWithValue("@BaskiTarihi", veri.BaskiTarihi);
            com.Parameters.AddWithValue("@TeminTuru", veri.TeminTuru);
            com.Parameters.AddWithValue("@TeminTarihi", veri.TeminTarihi);
            com.Parameters.AddWithValue("@SayfaSayisi", veri.SayfaSayisi);
            com.Parameters.AddWithValue("@Resim", veri.Resim);
            com.Parameters.AddWithValue("@EkleyenID", veri.EkleyenID);
            com.Parameters.AddWithValue("@YayinEviID", veri.YayinEviID);
            com.Parameters.AddWithValue("@YazarAdiID", veri.YazarAdiID );
            try
            {
                con.Open();
                i = (sbyte)com.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.ToString());
            }
            finally 
            {
                con.Dispose();
            }
            if (i > 0) return true; else return false;
        }

    }
}
