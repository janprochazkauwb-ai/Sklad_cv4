using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.Data.Enums
{
    public class Enums
    {

        public enum PaletaTyp
        {
            [Description("Malá")]
            Mala = 0,
            [Description("Velká")]
            Velka = 1,
            [Description("Dělená (pro tyčový materiál")]
            Delena = 2
        }
        public enum PaletaStav
        {
            [Description("Zaskladněná")]
            Zaskladnena = 0,
            [Description("Vyskladněná")]
            Vyskladnena = 1,
            [Description("V Dopravě")]
            VDoprave = 2,
        }
    }
}
