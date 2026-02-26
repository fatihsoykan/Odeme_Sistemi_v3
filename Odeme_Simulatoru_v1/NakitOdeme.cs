using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ödeme_Simülatörü__abstract_class_ve_enum_
{
    public sealed class NakitOdeme : Odeme
    {
        public override string IslemiGerceklestir()
        {
            return $"Nakit ödeme alındı. Tutar: {TutarYaz()}";
        }
    }
}
