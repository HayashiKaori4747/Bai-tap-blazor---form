using System.ComponentModel.DataAnnotations;

namespace BlazorForm1.Models;

public class FormDangKyKhoaHoc
{
    [Required(ErrorMessage = "Họ tên là bắt buộc.")]
    [MinLength(3, ErrorMessage = "Họ tên phải có ít nhất 3 ký tự.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Email là bắt buộc.")]
    [EmailAddress(ErrorMessage = "Vui lòng nhập địa chỉ email hợp lệ.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Số điện thoại là bắt buộc.")]
    [RegularExpression(@"^\d{10,12}$", ErrorMessage = "Số điện thoại phải từ 10-12 chữ số.")]
    public string PhoneNumber { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng chọn một khóa học.")]
    public string SelectedCourse { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng chọn hình thức học.")]
    public string HinhThucHoc { get; set; } = "Online";

    [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu.")]
    public DateTime? NgayBatDau { get; set; }

    public string GhiChu { get; set; } = "";

    [BatBuocChon(ErrorMessage = "Bạn phải đồng ý trước khi đăng ký.")]
    public bool AgreeTerms { get; set; }
}
