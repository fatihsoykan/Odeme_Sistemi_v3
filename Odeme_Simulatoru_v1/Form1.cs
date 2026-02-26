using Ödeme_Simülatörü__abstract_class_ve_enum_;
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
            Load += Form1_Load;
            btnode.Click += btnode_Click;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            cmbOdemeTuru.DataSource = Enum.GetValues(typeof(OdemeTuru));
            lblsonuc.Text = ""; //form çalıştığında işlem yapana kadar sonuc label'inde birşey yazmasın.
        }



        private void label1_Click(object sender, EventArgs e)
        {
        }



        private void btnode_Click(object? sender, EventArgs e)
        {

            if (!decimal.TryParse(txtTutar.Text, out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Tutar pozitif bir sayı olmalı.");
                return;
            }

            OdemeTuru tur = (OdemeTuru)cmbOdemeTuru.SelectedItem;

            Odeme odeme = OdemeFactory.Olustur(tur);
            odeme.Tutar = tutar;

            lblsonuc.Text = odeme.IslemiGerceklestir();












        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
