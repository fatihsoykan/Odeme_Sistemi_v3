using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odeme_Simulatoru
{
    public enum OdemeTuru
    {
        KrediKarti,
        // Nakit ve Havaleyi siz ekleyiniz. Not, havale ödemelerinde %5 kesinti uygulanacak, bunu da KrediKarti sınıfında yaptığımız gibi Havaleyi temsil eden sınıfta yapabilirsiniz.
        // Nakit ödemelerde herhangi bir kesinti olmayacak, o yüzden Nakit sınıfında tutar üzerinde herhangi bir işlem yapmanıza gerek yok, sadece ödemenin alındığına dair mesajı döndürmeniz yeterli olacaktır.
    }
}
