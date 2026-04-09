using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.VisualBasic;

namespace ErolBucks
{
    public partial class Form1 : Form

    {
        class sqlconnection
        {
            public MySqlConnection connect() // class içinde baglan adında fonksiyon oluşturuldu.
            {
                MySqlConnection connection = new MySqlConnection("Server = localhost; Database = erolbucks; Uid = root;Pwd = Adi?08062005#");
                // Bağlantı yolu verildi.
                connection.Open();// Bağlantı açıldı.
                MySqlConnection.ClearPool(connection);// Bundan önceki bağlantılar temizlendi.
                return (connection);// Çağrıldığı yere bağlantı gönderildi.
            }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void siparisTamamlaButton_Click(object sender, EventArgs e)
        {
            try
            {
                //kullanılacak değişkenleri atandı
                int dongu = 0;
                int ucret = 0;

                // updown blogundan alınan veriler depolandı
                int ice_latte = Convert.ToInt16(numericUpDownIceLatte.Value);
                int ice_americano = Convert.ToInt16(numericUpDownIceAmericano.Value);
                int iced_mocha = Convert.ToInt16(numericUpDownIceMocha.Value);
                int iced_choco = Convert.ToInt16(numericUpDownIceChoco.Value);
                int iced_pumpkin = Convert.ToInt16(numericUpDownPumpkin.Value);
                int iced_frappe = Convert.ToInt16(numericUpDownFrappe.Value);

                int latte = Convert.ToInt16(numericUpDownLatte.Value);
                int mocha = Convert.ToInt16(numericUpDownMocha.Value);
                int americano = Convert.ToInt16(numericUpDownAmericano.Value);
                int espresso = Convert.ToInt16(numericUpDownEspresso.Value);
                int turk_kahvesi = Convert.ToInt16(numericUpDownTurkKahvesi.Value);
                int nutella = Convert.ToInt16(numericUpDownNutella.Value);

                int ckek = Convert.ToInt16(numericUpDownCkek.Value);
                int havuc = Convert.ToInt16(numericUpDownHKek.Value);
                int limon = Convert.ToInt16(numericUpDownLkek.Value);
                int cikolatapasta = Convert.ToInt16(numericUpDownCPasta.Value);
                int cilekpasta = Convert.ToInt16(numericUpDownCilekPasta.Value);
                int dondurma = Convert.ToInt16(numericUpDownDondurma.Value);

                
                
                //alınan veriler bir Array'e yüklendi
                int[] kahvedepo = new int[] { ice_latte, ice_americano, iced_mocha, iced_choco, iced_pumpkin, iced_frappe, latte, mocha, americano, espresso, turk_kahvesi, nutella, ckek, havuc, limon, cikolatapasta, cilekpasta, dondurma };

                //Sql serverına bağlandıldı
                sqlconnection sc = new sqlconnection();
                MySqlConnection conn = sc.connect();
                DataTable dtdepo = new DataTable();


                // depo tablosu okundu
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM erolbucks.depo", conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(dtdepo);

                // tablonun içindeki adet isimli sutün okundu
                foreach (DataRow row in dtdepo.Rows)
                {
                    // adet kolonunu cekip güncelliyor
                    int deposayi = Convert.ToInt16(row["adet"].ToString());

                    if(deposayi < kahvedepo[dongu]) { 
                        MessageBox.Show("Stok Yetersiz");
                    }

                    else {
                    deposayi = deposayi - kahvedepo[dongu];
                    deposayi.ToString();
                    dongu = dongu + 1;
                    }

                    //tablonun içindeki adet isimli sütun güncellendi
                    MySqlCommand updcommand = new MySqlCommand("UPDATE erolbucks.depo SET adet = @adet WHERE kahveid = @kahveid", conn);
                    updcommand.Parameters.AddWithValue("@adet", deposayi);
                    updcommand.Parameters.AddWithValue("@kahveid", dongu);
                    updcommand.ExecuteNonQuery();
                }

                // veri tabanındaki odeme isimli tabloya bağlanıldı
                DataTable dtodeme = new DataTable();
                dongu = 0;
                // musterinin odeyecegi ucret
                foreach (DataRow row in dtdepo.Rows)
                {
                    int fiyat = Convert.ToInt16(row["fiyat"].ToString());
                    ucret = ucret + fiyat * kahvedepo[dongu];
                    dongu = dongu + 1;
                }

                //odeme ekranini tablosunu cagırma
                MySqlCommand cagırma = new MySqlCommand("SELECT * FROM erolbucks.odeme", conn);
                MySqlDataAdapter da4 = new MySqlDataAdapter(cagırma);
                da4.Fill(dtodeme);

                // textbox'dan isim cekiyor
                string musteri_ismi = isimTextBox.Text;
                

                //sipariş kontrol ediliyor
                if(ucret<0 || ucret == 0)
                {
                    MessageBox.Show("0 TL sipariş oluşturulamaz");
                }

                else
                {

                    //isim boş mu kontrol ediliyor
                    if(musteri_ismi == "")
                    {
                        MessageBox.Show("Lütfen Bir İsim Giriniz");
                    }

                    else
                    {

                    // odeme turu secme
                    bool checkboxKartchecked = Convert.ToBoolean(checkBoxKart.CheckState);
                    bool checkboxNakitchecked = Convert.ToBoolean(checkBoxNakit.CheckState);
                    string odemeturusecim = "";

                    if (checkboxKartchecked && checkboxNakitchecked ==false)
                    {
                        odemeturusecim = "Kart";
                        //Sql'e kayit etme 
                        MySqlCommand savecommand = new MySqlCommand("INSERT INTO erolbucks.odeme(musteriisim, ucret, odemeturu) VALUES (@musteriisim, @ucret, @odemeturusecim)", conn);
                        savecommand.Parameters.AddWithValue("@musteriisim", musteri_ismi);
                        savecommand.Parameters.AddWithValue("@ucret", ucret);
                        savecommand.Parameters.AddWithValue("@odemeturusecim", odemeturusecim);
                        savecommand.ExecuteNonQuery();
                        MessageBox.Show("Siparişiniz Kaydedildi");
                        checkBoxKart.CheckState = 0;
                        checkBoxNakit.CheckState = 0;
                    }


                    else if (checkboxNakitchecked && checkboxKartchecked == false)
                    {
                        odemeturusecim = "Nakit";
                        //Sql'e kayit etme 
                        MySqlCommand savecommand = new MySqlCommand("INSERT INTO erolbucks.odeme(musteriisim, ucret, odemeturu) VALUES (@musteriisim, @ucret, @odemeturusecim)", conn);
                        savecommand.Parameters.AddWithValue("@musteriisim", musteri_ismi);
                        savecommand.Parameters.AddWithValue("@ucret", ucret);
                        savecommand.Parameters.AddWithValue("@odemeturusecim", odemeturusecim);
                        savecommand.ExecuteNonQuery();
                        MessageBox.Show("Siparişiniz Kaydedildi");
                        checkBoxKart.CheckState = 0;
                        checkBoxNakit.CheckState = 0;
                    }


                    else if(checkboxKartchecked && checkboxNakitchecked)
                    {
                        MessageBox.Show("Lütfen 1 tane ödeme yöntemi seçiniz");
                    }


                    else
                    {
                        MessageBox.Show("Lütfen Ödeme Türü Seçiniz");
                    }
                }

                conn.Close();

                }
            }

            catch (Exception)
            {
                throw;
            }
        }


        //aktif siparişleri yüklüyor
        public void loadaktifsiparisler()
        {
            try
            {
                int toplam = 0;

                sqlconnection sc = new sqlconnection();
                MySqlConnection conn = sc.connect();
                DataTable dtodeme = new DataTable();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM erolbucks.odeme", conn);
                da.Fill(dtodeme);

                dataGridView1.DataSource = dtodeme;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.AllowUserToAddRows = false;

                foreach(DataRow row in dtodeme.Rows)
                {
                    int dongu = Convert.ToInt16(row["odemeid"]);
                    toplam = toplam + dongu;
                }


            }
            catch (Exception)
            {
                MessageBox.Show("VERİ TABANI GÜNCELLENİRKEN HATA OLUŞTU !");
            }
        }

        //aktif siparişleri datagridview'da gösteriyor
        private void btn_aktif_siparisler_Click(object sender, EventArgs e)
        {
            loadaktifsiparisler();
        }


        //Seçilen siparişi siliyor
        private void btn_siparis_tamamlandı_Click(object sender, EventArgs e)
        {
            try
                
            {

            int selectedrow = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
            
            sqlconnection sc = new sqlconnection();
            MySqlConnection conn = sc.connect();

            

            string delete_query = "DELETE FROM erolbucks.odeme WHERE odemeid =@odemeid";
            MySqlCommand deletecommand = new MySqlCommand(delete_query, conn);
            deletecommand.Parameters.AddWithValue("odemeid",selectedrow);
            deletecommand.ExecuteNonQuery();
            loadaktifsiparisler();
            }
            catch (Exception)
            {
                MessageBox.Show("Sipariş Tamamlanırken Sorun Oluştu");
            }
        }
        // depo stoklarını yüklüyor
        public void loadstock()
        {
            sqlconnection sc = new sqlconnection();
            MySqlConnection conn = sc.connect();
            DataTable dtdepo = new DataTable();
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM erolbucks.depo", conn);
            da.Fill(dtdepo);

            dataGridView2.DataSource = dtdepo;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AllowUserToAddRows = false;
        }

        //datagridview 2 de depoyu gösteriyor
        private void buttonStokGor_Click(object sender, EventArgs e)
        {
            loadstock();
        }

        private void button_stocktazele_Click(object sender, EventArgs e)
        {
            try
            {

                int selectedrow = Convert.ToInt16(dataGridView2.CurrentRow.Cells[0].Value);
                sqlconnection sc = new sqlconnection();
                MySqlConnection conn = sc.connect();

                int adetgirisi =Convert.ToInt32(Interaction.InputBox("Adet Girişi", "Güncel Stok Sayınızı Giriniz", "Örn: 100", 500, 300));

                string update_query = "UPDATE erolbucks.depo SET adet =@adet WHERE kahveid =@kahveid";
                MySqlCommand updatecommand = new MySqlCommand(update_query, conn);
                updatecommand.Parameters.AddWithValue("@kahveid", selectedrow);
                updatecommand.Parameters.AddWithValue("@adet",adetgirisi);
                updatecommand.ExecuteNonQuery();
                loadstock();
            }
            catch (Exception)
            {
                MessageBox.Show("Depo Yenilenemedi");
            }
        }
    }
}
