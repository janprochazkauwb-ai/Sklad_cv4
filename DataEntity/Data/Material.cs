using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataEntity.Data.Base;
using PropertyChanged;

namespace DataEntity.Data
{
    [AddINotifyPropertyChangedInterface]
    [Table("Materialy")]
    public class Material: BaseModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaterialId { get; set; }

        [Required, StringLength(60)]
        public string Nazev { get; set; } = string.Empty;

        [Required, Range(0, int.MaxValue)]         // INT >= 0
        public int MnozPoj { get; set; } = 0;

        [Required, Range(0, int.MaxValue)]         // INT >= 0
        public int MnozDoPal { get; set; } = 0;

        

        public string Komentar { get; set; } = string.Empty;       // ještě NOT NULL (nullable změníme v 004)

        public int MernaJednotkaId { get; set; }           // cizí klíč

        [ForeignKey(nameof(MernaJednotkaId))]               // mapování FK
        public virtual required MerneJednotky MernaJednotka{ get; set; } // navigace na jednotku

    }
}
