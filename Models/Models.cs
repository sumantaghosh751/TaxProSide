using System.ComponentModel.DataAnnotations;

namespace TaxProSide.Models
{
    // ── Visitor Log Model ──────────────────────────────────────────────
    public class TBL_MST_VisitorLog
    {
        public int VisitorID { get; set; }
        public string? IPAddress { get; set; }
        public string? PCName { get; set; }
        public string? Location { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Browser { get; set; }
        public string? OS { get; set; }
        public string? PageVisited { get; set; }
        public DateTime VisitDateTime { get; set; }
        public string? ISP { get; set; }
    }

    // ── Free Quote Model ──────────────────────────────────────────────
    public class TBL_MST_FreeQuote
    {
        public int QuoteID { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Company Name is required")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Service is required")]
        public string ServiceType { get; set; } = string.Empty;

        public string? Message { get; set; }
        public string? TurnoverRange { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsContacted { get; set; }
    }

    // ── Product Model ──────────────────────────────────────────────────
    public class TBL_MST_Product
    {
        public int ProductID { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ShortDescription { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public string? Category { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedOn { get; set; }
        public string? Features { get; set; }
        public string? ValidityPeriod { get; set; }
        public int? MaxUsers { get; set; }
    }

    // ── Order Model ────────────────────────────────────────────────────
    public class TBL_MST_Order
    {
        public int OrderID { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required]
        public string CustomerPhone { get; set; } = string.Empty;
        public string? CompanyName { get; set; }
        public string? GSTIN { get; set; }
        public string? BillingAddress { get; set; }
        public decimal Amount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = "Pending";
        public string? PaymentID { get; set; }
        public string? PaymentMethod { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string OrderStatus { get; set; } = "New";
    }

    // ── Payment Model ──────────────────────────────────────────────────
    public class TBL_MST_Payment
    {
        public int PaymentID { get; set; }
        public int OrderID { get; set; }
        public string PaymentReference { get; set; } = string.Empty;
        public string GatewayOrderID { get; set; } = string.Empty;
        public string? GatewayPaymentID { get; set; }
        public string? GatewaySignature { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public string Status { get; set; } = "Initiated";
        public DateTime InitiatedOn { get; set; }
        public DateTime? CompletedOn { get; set; }
        public string? FailureReason { get; set; }
    }

    // ── Service Model ──────────────────────────────────────────────────
    public class TBL_MST_Service
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconClass { get; set; }
        public string? ColorClass { get; set; }
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
    }

    // ── ViewModels ─────────────────────────────────────────────────────
    public class ProductPurchaseViewModel
    {
        public TBL_MST_Product Product { get; set; } = new();
        public TBL_MST_Order Order { get; set; } = new();
        public string? RazorpayKeyId { get; set; }
        public string? GatewayOrderId { get; set; }
    }

    public class PaymentResultViewModel
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? OrderNumber { get; set; }
        public string? PaymentID { get; set; }
        public decimal Amount { get; set; }
    }

    public class HomeViewModel
    {
        public List<TBL_MST_Service> Services { get; set; } = new();
        public List<TBL_MST_Product> FeaturedProducts { get; set; } = new();
        public TBL_MST_FreeQuote QuoteModel { get; set; } = new();
    }
}
