using Odeme_Simulatoru;
using System.Reflection.PortableExecutable;
using System.Runtime.ConstrainedExecution;
using System.Security.Policy;
using System.Xml.Linq;


namespace Odeme_Simulatoru
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbOdemeTuru.DataSource = Enum.GetValues(typeof(OdemeTuru)); //Enum değerlerini combo box'a doldurduk. Böylece combo box'ta enum değerleri görünecek ve kullanıcı istediğini seçebilecek.
            lblsonuc.Text = ""; //form çalıştığında işlem yapana kadar sonuc label'inde birşey yazmasın.
      
     
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
           
            
           
        }



        private void label1_Click(object sender, EventArgs e)
        {
        }



        private void btnode_Click(object? sender, EventArgs e)
        {

            if (!decimal.TryParse(txtTutar.Text, out decimal tutar) || tutar <= 0) //Kullanıcının girdiği tutar geçerli bir ondalık sayı değilse veya sıfırdan küçükse hata mesajı göster ve işlemi durdur.
            {
                MessageBox.Show("Tutar pozitif bir sayı olmalı.");
                return;
            }

            OdemeTuru tur = (OdemeTuru)cmbOdemeTuru.SelectedItem; //Combo box'ta seçilen ödeme türünü al ve OdemeTuru enum'ına dönüştür. Böylece hangi ödeme türünün seçildiğini öğrenebiliriz.

            Odeme odeme = OdemeFactory.Olustur(tur);
            //Seçilen ödeme türüne göre bir ödeme nesnesi oluşturmak için Factory'yi kullan. Artık Form1, hangi sınıfın örnekleneceğinden tamamen bağımsız hale geldi.
            //Sadece Factory'ye "Bana bu türde bir ödeme nesnesi ver" deriz, o da bize verir.
            odeme.Tutar = tutar; //Oluşturulan ödeme nesnesinin Tutar özelliğine, kullanıcı tarafından girilen tutarı atarız. Artık ödeme nesnesi, işlem için gerekli olan tüm bilgilere sahiptir.

            lblsonuc.Text = odeme.IslemiGerceklestir(); //Oluşturulan ödeme nesnesinin IslemiGerceklestir() metodunu çağırarak işlemi gerçekleştiririz ve sonucu lblsonuc label'ine yazdırırız. Böylece kullanıcı, yaptığı ödemenin sonucunu görebilir.





            /*
            Eğer Factory kullanmasaydık, şöyle yazacaktık;

            Odeme odemeNesnesi = null;

            if (secim == "Nakit")
            {
                odemeNesnesi = new NakitOdeme();
            }
            else if (secim == "KrediKarti")
            {
                odemeNesnesi = new KrediKartiOdeme();
            }
            else if (secim == "Havale")
            {
                odemeNesnesi = new HavaleOdeme();
            }

            Bu kod şu sorunlara yol açacaktı:

            1) Sürekli Bağımlılık : Form1  NakitOdeme, KrediKartiOdeme gibi tüm alt sınıfları bilmek ve tek tek tanımak zorundadır. Yeni bir ödeme yöntemi (Örn: KriptoOdeme) eklendiğinde Form1 kodlarını açıp değiştirmemiz gerekir.
            2) SRP'nin (Tek Sorumluluk Prensibi) İhlali: Form1'in görevi; sadece arayüzdeki TextBox'tan veriyi almak ve sonucu ekrana yazmaktır. Hangi nesnenin "new" (inşa) edileceğine karar vermek Form1'in görevi olmamalıdır.
            3) Kod Tekrarı ve Bakım Zorluğu: Projede 5 farklı form ekranında ödeme alınıyorsa, yukarıdaki if-else bloğunu her ekrana tekrar kopyalamak gerekir.

            Factory neden uygun seçim oldu? 
            OdemeFactory.cs kullanarak nesne üretme işini bir "Usta"ya devrettik. Form1 sadece ustanın yanına gidip "Bana bir Kredi Kartı ödeme nesnesi ver" der. Ustanın içeride bunu nasıl ürettiği Form1'in umurunda değildir.

            // Form1 içindeki Factory kullanımı (ÇOK TEMİZ!)
                Odeme odemeNesnesi = OdemeFactory.Olustur(secilenTipEnum); // Nesne fabrikadan geldi.

            Artık sisteme "Kripto Ödeme" ekleneceği zaman Form1.cs dosyasına HİÇ DOKUNMAYIZ. Sadece Factory içine yeni bir case ekleriz. 
            Bu da yazılımdaki en ünlü kurallardan biri olan Open/Closed Principle (Açık/Kapalı Prensibi)'ne tam uyumluluk sağlar (Gelişime açık, değişime kapalı). (2. SOLID prensibi)

            */




        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
