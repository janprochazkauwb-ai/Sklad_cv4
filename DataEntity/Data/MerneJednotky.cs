using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.Data
{
    [AddINotifyPropertyChangedInterface]
    [Table("MerneJednotky")]
    public class MerneJednotky
    {
        [Key]
        public int MernaJednotkaId { get; set; }
        // primární klíč

        [StringLength(50, ErrorMessage ="Popis maximálně na 50 znaků")]
        //kdyz text presahne 50 znaku, vyhodi chybu
        public string Popis { get; set; } = string.Empty;
        public virtual ObservableCollection<Material> Materialy { get; set; } = null!;
        // navigační vlastnost - kolekce materiálů
    }
}
