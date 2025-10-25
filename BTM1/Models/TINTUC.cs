namespace BTM1.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TINTUC")]
    public partial class TINTUC
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IDTIN { get; set; }

        public int? IDLOAI { get; set; }

        [StringLength(100)]
        public string TIEUDETIN { get; set; }

        [Column(TypeName = "ntext")]
        public string NOIDUNGTIN { get; set; }

        public virtual THELOAITIN THELOAITIN { get; set; }
    }
}
