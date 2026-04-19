using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingPhieuHoachToanChiTiet
{
    public long ChiTietPhieuHoachToanId { get; set; }

    public long? PhieuHoachToanId { get; set; }

    public string? MauLot { get; set; }

    public double? Yard { get; set; }

    public double? Met { get; set; }

    /// <summary>
    /// (((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))
    /// </summary>
    public double? ThucTe { get; set; }

    /// <summary>
    /// (case when ((((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)))&gt;(0) AND ((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))&gt;(0) then (((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)) when ((((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)))&lt;=(14) AND ((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))=(0) then (((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)) else (0) end)
    /// </summary>
    public double? Thua { get; set; }

    /// <summary>
    /// (case when ((((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)))&lt;(0) AND ((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))&gt;(0) then (((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)) else (0) end)
    /// </summary>
    public double? Thieu { get; set; }

    public int? SoLopTrai { get; set; }

    public double? TieuHaoThucTe { get; set; }

    public double? ThuHoiMot { get; set; }

    public double? ThuHoiHai { get; set; }

    public double? ThuHoiBa { get; set; }

    /// <summary>
    /// (case when ((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))=(0) AND (isnull([Met],(0))-isnull([TieuHaoThucTe],(0)))&gt;(14) then isnull([Met],(0))-isnull([TieuHaoThucTe],(0)) else (0) end)
    /// </summary>
    public double? NguyenCay { get; set; }

    public int? SoBtp { get; set; }

    public string? MaCay { get; set; }

    public double? DauKhuc { get; set; }

    public double? ThayThan { get; set; }

    public double? Cay { get; set; }

    public double? DaTraKho { get; set; }

    public bool? DaXem { get; set; }

    public bool? DaDuyetCbmh { get; set; }

    public string? Cbmhduyet { get; set; }

    public DateTime? NgayGioDuyet { get; set; }

    public string? NoiDungXuLyThieuVai { get; set; }

    public double? ThuHoiMot1 { get; set; }

    public double? ThuHoiHai1 { get; set; }

    public double? ThuHoiBa1 { get; set; }

    public double? ThuHoiMot2 { get; set; }

    public double? ThuHoiHai2 { get; set; }

    public double? ThuHoiBa2 { get; set; }

    public double? ThuHoiMot3 { get; set; }

    public double? ThuHoiHai3 { get; set; }

    public double? ThuHoiBa3 { get; set; }

    public DateTime? NgayTaoCt { get; set; }

    public virtual CuttingPhieuHoachToan? PhieuHoachToan { get; set; }
}
