using System;
using System.ComponentModel.DataAnnotations;

namespace dotnet_crud_api.Models.Entities
{
    public class Produk
    {
        public int Id { get; set; }

        [Required]
        public string Nama { get; set; } = string.Empty; // kasih default biar gak warning

        public decimal Harga { get; set; }

        // Foreign Key
        public int KategoriId { get; set; }
        public Kategori? Kategori { get; set; } // nullable supaya EF gak error kalau belum di-load

        public DateTime TanggalDibuat { get; set; }
    }
}
