namespace NguyenBaThuan_2022603360.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Employee")]
    public partial class Employee
    {
        [Key]
        [DisplayName("Mã nhân viên")]
        public int eid { get; set; }

        [StringLength(30)]
        [DisplayName("Ten nhân viên")]

        public string name { get; set; }

        [DisplayName("Tuoi nhân viên")]
        public int? age { get; set; }

        [StringLength(30)]
        [DisplayName("Dia chi nhân viên")]
        public string addr { get; set; }

        [DisplayName("Lương nhân viên")]

        public int? salary { get; set; }

        [StringLength(50)]
        [DisplayName("Hình ảnh")]
        public string image { get; set; }

        [DisplayName("Phòng ban")]

        public int? deptid { get; set; }

        public virtual Department Department { get; set; }
    }
}
