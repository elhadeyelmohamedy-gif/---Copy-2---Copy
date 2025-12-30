using System.ComponentModel.DataAnnotations;

namespace BasetWeb.Models
{
    public class Customer
    {
        // معرفات
        public int Id { get; set; }
        public int CustomerID { get { return Id; } set { Id = value; } }

        // الاسم
        [Required(ErrorMessage = "اسم العميل مطلوب")]
        [Display(Name = "اسم العميل")]
        public string Name { get; set; } = string.Empty;
public string? VATNumber { get; set; }

        // Alias مستخدم في المشروع
        public string CustomerName
        {
            get { return Name; }
            set { Name = value; }
        }

        // الهاتف
        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Display(Name = "رقم الهاتف")]
        [StringLength(15, MinimumLength = 10)]
        [RegularExpression(@"^[0-9+\-\s()]+$")]
        public string PhoneNumber { get; set; } = string.Empty;

        // ❌ لم يعد Required
        public string Password { get; set; } = string.Empty;
        public string cus_password
        {
            get { return Password; }
            set { Password = value; }
        }

        // البريد
        [EmailAddress]
        [Display(Name = "البريد الإلكتروني")]
        public string? Email { get; set; }

        // العنوان
        [Display(Name = "العنوان")]
        public string? Address { get; set; }

        // المدينة
        [Display(Name = "المدينة")]
        public string? City { get; set; }

        // الدولة
        [Display(Name = "الدولة")]
        public string? Country { get; set; } = "جمهورية مصر العربية";

        // الرمز البريدي
        [Display(Name = "الرمز البريدي")]
        public string? PostalCode { get; set; }

        // ❌ الرقم الضريبي تمت إزالته نهائيًا

        // ملاحظات
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }

        // حالة
        [Display(Name = "نشط")]
        public bool IsActive { get; set; } = true;

        // تواريخ
        [Display(Name = "تاريخ الإنشاء")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "تاريخ التعديل")]
        public DateTime? ModifiedDate { get; set; }
    }
}
