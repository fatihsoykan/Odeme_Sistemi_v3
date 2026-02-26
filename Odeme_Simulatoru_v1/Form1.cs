using System.Reflection.PortableExecutable;
using System.Runtime.ConstrainedExecution;
using System.Security.Policy;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
//Ödeme_Simülatörü__abstract_class_ve_enum_
namespace Odeme_Simulatoru
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


            odemeSecenekleri();

        }


        private void odemeSecenekleri()
        {
            cmbOdemeTuru.Items.Add("Nakit");
            cmbOdemeTuru.Items.Add("Havale/EFT");
            //Havale/EFT ile ödemiyi buraya siz ekleyiniz.
            cmbOdemeTuru.SelectedIndex = 0; //form çalıştığında otomatik olarak 0. indeksteki bilgi (nakit) gösterilsin.

            lblsonuc.Text = ""; //form çalıştığında işlem yapana kadar sonuc label'inde birşey yazmasın.

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }



        private void label1_Click(object sender, EventArgs e)
        {
        }



        private void btnode_Click(object sender, EventArgs e)
        {

            if (!decimal.TryParse(txtTutar.Text, out decimal tutar) || tutar <= 0)
                //TryParse: Güvenli dönüştürmek içindir. Hatalı çeviri olduğunda sonuc false olur, program hata vermez.
                //Convert kullansaydık, hata mesajı için try-catch yapısı gerekecekti.
            {
                MessageBox.Show("Tutar pozitif bir sayı olmalı.");
                return;
            }

            string secim = cmbOdemeTuru.SelectedItem.ToString();

            // KÖTÜ: Tüm iş tek yerde, if-else uzar gider
            if (secim == "Nakit")
            {
                lblsonuc.Text = $"Nakit ödeme alındı. Tutar: {tutar:0.00} TL";
            }
            else if (secim == "Havale/EFT")
            {
                // Öğrenci burayı daha sonra dolduracak (şimdilik eksik)
                lblsonuc.Text = $"Kredi Kartı ile ödeme alındı. Tutar: {tutar:0.00} TL";
            }
            //Havale/EFT ile ödemiyi buraya siz ekleyiniz.
            else
            {
                lblsonuc.Text = "Bilinmeyen ödeme türü!";
            }











            //BU KOD YAPISI NEDEN KÖTÜ?
            //1. Magic string: "Kredi Kartı" gibi sabit string kullanmak kırılgan. Yazım değişirse kod bozulur.

            //2. Form1 içine sürekli else if eklemek gerekir, kod uzar, bakım zorlaşır.

            //3.İş mantığı UI(User Interface) içinde → tek sorumluluk yok, test edilemez.

            //Yazılım geliştirmede Single Responsibility Principle(SRP) diye bir kural vardır:
            //“Her sınıfın tek bir sorumluluğu olmalı.”
            //Form1’in sorumluluğu aslında sadece UI’yi yönetmek olmalı.
            //Ama bu örnekte Form1 aynı zamanda ödeme mantığını da içeriyor.
            //Bu yüzden tek sorumluluk kuralı bozuluyor.
            //Eğer ödeme mantığı ayrı bir sınıfta olsaydı(Odeme, KrediKartiOdeme, NakitOdeme gibi),
            //bu sınıfları bağımsız test etmek kolay olurdu.
            //İş mantığı Form1’in içinde olduğu için, bu mantığı ayrı birim testleriyle test etmek çok zor. 
            //Çünkü her seferinde tüm kodlar çalışıyor. Kodları(işleri) ayrı ayrı çalıştırıp denemek çok zor oluyor.








        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
