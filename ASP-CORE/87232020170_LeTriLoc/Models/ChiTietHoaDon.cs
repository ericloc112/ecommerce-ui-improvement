using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _87232020170_LeTriLoc.Models;

public class ChiTietHoaDon
{
    [Key]
    public int MaChiTietHoaDon { get; set; }

    [ForeignKey("HoaDonObj")]
    public int MaHoaDon { get; set; }

    public virtual HoaDon HoaDonObj { get; set; }

    [ForeignKey("MovieObj")]
    public int MaMovie { get; set; }

    public virtual Movie MovieObj { get; set; }

    public int SoLuong { get; set; }
}