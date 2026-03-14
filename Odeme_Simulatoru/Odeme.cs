using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odeme_Simulatoru
{
    public abstract class Odeme   // Soyut sınıf, kendisinden nesne oluşturulamaz, sadece kalıtım yoluyla kullanılır. Ana sınıf yaratmak amacıyla kullanılır.
    {
        public decimal Tutar { get; set; } // Ortak özellik. İsteğe bağlı kullanım. Şu an için tüm ödeme türleri aynı şekilde tutar göstereceği için virtua veya abstract yapmadık.
                                           // İleride farklı ödeme türlerinde tutar gösterimi farklı olabilir, o zaman virtual yapılabilir. Şimdilik ortak kullanım için normal property olarak bıraktık.


        public abstract string IslemiGerceklestir(); // Zorunlu davranış. Her ödeme türü bu işlemi kendine göre gerçekleştireceği için abstract yaptık. Böylece her alt sınıf bu metodu kendine göre implement etmek zorunda kalır.

        protected string TutarYaz() => $"{Tutar:0.00} TL";  //Bunu herkes olduğu gibi kullansın, değiştirilmesini istemiyoruz. Bu yüzden abstract veya virtual kullanmadık.
    }
}
