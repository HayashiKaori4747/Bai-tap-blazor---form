using System.ComponentModel.DataAnnotations;

namespace BlazorForm1.Models;

public class FormLienHeKhachHang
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

    [KiemTraDoDaiTuyChon(5, ErrorMessage = "Địa chỉ phải có ít nhất 5 ký tự.")]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "Nội dung tin nhắn là bắt buộc.")]
    [MinLength(10, ErrorMessage = "Nội dung phải có ít nhất 10 ký tự.")]
    public string Message { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng chọn một dịch vụ.")]
    public string SelectedService { get; set; } = "";

    [BatBuocChon(ErrorMessage = "Bạn phải đồng ý trước khi gửi.")]
    public bool AgreeTerms { get; set; }
}

public class KiemTraDoDaiTuyChonAttribute : ValidationAttribute
{
    private readonly int _doDaiToiThieu;

    public KiemTraDoDaiTuyChonAttribute(int doDaiToiThieu)
    {
        _doDaiToiThieu = doDaiToiThieu;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            return ValidationResult.Success;

        if (value.ToString()!.Length < _doDaiToiThieu)
            return new ValidationResult(ErrorMessage ?? $"Phải có ít nhất {_doDaiToiThieu} ký tự.");

        return ValidationResult.Success;
    }
}

public class BatBuocChonAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is bool giaTriBool && giaTriBool)
            return ValidationResult.Success;

        return new ValidationResult(ErrorMessage ?? "Trường này bắt buộc phải chọn.");
    }
}
