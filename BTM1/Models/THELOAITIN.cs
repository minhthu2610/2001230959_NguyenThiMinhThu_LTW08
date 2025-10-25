namespace BTM1.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("THELOAITIN")]
    public partial class THELOAITIN
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IDLOAI { get; set; }

        [StringLength(100)]
        public string TENTHELOAI { get; set; }

        public virtual TINTUC TINTUC { get; set; }
    }
}
