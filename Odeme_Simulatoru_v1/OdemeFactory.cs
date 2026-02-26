using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ödeme_Simülatörü__abstract_class_ve_enum_
{
    public static class OdemeFactory
    {
        public static Odeme Olustur(OdemeTuru tur)
        {
            switch (tur)
            {
                case OdemeTuru.Nakit:
                    return new NakitOdeme();

                // KrediKarti ve HavaleEFT'ti siz ekleyiniz:
                // case OdemeTuru.KrediKarti: return new KrediKartiOdeme();
                // case OdemeTuru.HavaleEFT: return new HavaleEftOdeme();

                default:
                    throw new NotSupportedException("Bu ödeme türü henüz eklenmedi.");
            }
        }
    }
}
