using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odeme_Simulatoru
{
    public sealed class KrediKarti : Odeme
    {
        public override string IslemiGerceklestir()
        {
            
            return $"Nakit ödeme alındı. Tutar: {TutarYaz()}";
        }
    }
}
