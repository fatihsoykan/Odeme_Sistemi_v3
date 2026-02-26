using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ödeme_Simülatörü__abstract_class_ve_enum_
{
    public abstract class Odeme
    {
        public decimal Tutar { get; set; }

        // Zorunlu davranış
        public abstract string IslemiGerceklestir();

        protected string TutarYaz() => $"{Tutar:0.00} TL";
    }
}
