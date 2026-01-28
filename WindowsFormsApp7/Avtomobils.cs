namespace WindowsFormsApp7
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Avtomobils
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string Nomer { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string Vladelec { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string Marka { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string Vozrast { get; set; }
    }
}
