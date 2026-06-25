using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TaxProSide.Data;
using TaxProSide.Models;
using TaxProSide.Helpers;
using Newtonsoft.Json;

namespace TaxProSide.Controllers
{
    public class ProductsController : Controller
    {
        private readonly DatabaseHelper _db;
        private readonly IConfiguration _config;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(DatabaseHelper db, IConfiguration config, ILogger<ProductsController> logger)
        {
            _db = db;
            _config = config;
            _logger = logger;
        }

        // GET: Products/Index
        public async Task<IActionResult> Index()
        {
            List<TBL_MST_Product> products;
            try
            {
                var dt = await _db.ExecuteStoredProcedureAsync("SP_MST_GetAllProducts");
                products = DataTableHelper.MapToList<TBL_MST_Product>(dt);
            }
            catch
            {
                products = GetDefaultProducts();
            }
            return View(products);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int id)
        {
            TBL_MST_Product? product;
            try
            {
                var parameters = new SqlParameter[] { new("@ProductID", id) };
                var dt = await _db.ExecuteStoredProcedureAsync("SP_MST_GetProductByID", parameters);
                var list = DataTableHelper.MapToList<TBL_MST_Product>(dt);
                product = list.FirstOrDefault();
            }
            catch
            {
                product = GetDefaultProducts().FirstOrDefault(p => p.ProductID == id);
            }

            if (product == null) return NotFound();
            return View(product);
        }

        // GET: Products/Purchase/5
        public async Task<IActionResult> Purchase(int id)
        {
            TBL_MST_Product? product;
            try
            {
                var parameters = new SqlParameter[] { new("@ProductID", id) };
                var dt = await _db.ExecuteStoredProcedureAsync("SP_MST_GetProductByID", parameters);
                var list = DataTableHelper.MapToList<TBL_MST_Product>(dt);
                product = list.FirstOrDefault();
            }
            catch
            {
                product = GetDefaultProducts().FirstOrDefault(p => p.ProductID == id);
            }

            if (product == null) return NotFound();

            var vm = new ProductPurchaseViewModel
            {
                Product = product,
                Order = new TBL_MST_Order { ProductID = id, ProductName = product.ProductName },
                RazorpayKeyId = _config["RazorpaySettings:KeyId"]
            };
            return View(vm);
        }

        // POST: Products/CreateOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrder([FromBody] TBL_MST_Order order)
        {
            try
            {
                // Get product to confirm price
                TBL_MST_Product? product;
                try
                {
                    var pParam = new SqlParameter[] { new("@ProductID", order.ProductID) };
                    var dt = await _db.ExecuteStoredProcedureAsync("SP_MST_GetProductByID", pParam);
                    product = DataTableHelper.MapToList<TBL_MST_Product>(dt).FirstOrDefault();
                }
                catch
                {
                    product = GetDefaultProducts().FirstOrDefault(p => p.ProductID == order.ProductID);
                }

                if (product == null)
                    return Json(new { success = false, message = "Product not found." });

                decimal finalPrice = product.DiscountPrice ?? product.Price;
                decimal taxAmount = Math.Round(finalPrice * 0.18m, 2); // 18% GST
                decimal totalAmount = finalPrice + taxAmount;

                string orderNumber = $"ORD{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(100, 999)}";

                var parameters = new SqlParameter[]
                {
                    new("@OrderNumber", orderNumber),
                    new("@ProductID", order.ProductID),
                    new("@ProductName", product.ProductName),
                    new("@CustomerName", order.CustomerName),
                    new("@CustomerEmail", order.CustomerEmail),
                    new("@CustomerPhone", order.CustomerPhone),
                    new("@CompanyName", (object?)order.CompanyName ?? DBNull.Value),
                    new("@GSTIN", (object?)order.GSTIN ?? DBNull.Value),
                    new("@BillingAddress", (object?)order.BillingAddress ?? DBNull.Value),
                    new("@Amount", finalPrice),
                    new("@TaxAmount", taxAmount),
                    new("@TotalAmount", totalAmount)
                };

                int orderId = 0;
                try
                {
                    var result = await _db.ExecuteScalarAsync("SP_MST_CreateOrder", parameters);
                    orderId = Convert.ToInt32(result);
                }
                catch
                {
                    orderId = new Random().Next(10000, 99999); // Demo mode
                }

                // Create Razorpay order (demo simulation)
                string gatewayOrderId = $"order_{Guid.NewGuid():N}".Substring(0, 20);

                try
                {
                    var payParams = new SqlParameter[]
                    {
                        new("@OrderID", orderId),
                        new("@PaymentReference", orderNumber),
                        new("@GatewayOrderID", gatewayOrderId),
                        new("@Amount", totalAmount),
                        new("@Currency", "INR")
                    };
                    await _db.ExecuteNonQueryAsync("SP_MST_InitiatePayment", payParams);
                }
                catch { /* payment log failed, continue */ }

                return Json(new
                {
                    success = true,
                    orderId = orderId,
                    orderNumber,
                    gatewayOrderId,
                    amount = (int)(totalAmount * 100), // paise
                    currency = "INR",
                    productName = product.ProductName,
                    customerName = order.CustomerName,
                    customerEmail = order.CustomerEmail,
                    customerPhone = order.CustomerPhone,
                    razorpayKeyId = _config["RazorpaySettings:KeyId"] ?? "rzp_test_demo"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                return Json(new { success = false, message = "Error creating order. Please try again." });
            }
        }

        // POST: Products/PaymentSuccess
        [HttpPost]
        public async Task<IActionResult> PaymentSuccess([FromBody] PaymentCallbackModel callback)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new("@OrderNumber", callback.OrderNumber),
                    new("@GatewayPaymentID", callback.RazorpayPaymentId),
                    new("@GatewayOrderID", callback.RazorpayOrderId),
                    new("@GatewaySignature", callback.RazorpaySignature)
                };

                await _db.ExecuteNonQueryAsync("SP_MST_UpdatePaymentSuccess", parameters);

                var vm = new PaymentResultViewModel
                {
                    Success = true,
                    Message = "Payment Successful! Your license will be emailed shortly.",
                    OrderNumber = callback.OrderNumber,
                    PaymentID = callback.RazorpayPaymentId,
                    Amount = callback.Amount
                };

                TempData["PaymentResult"] = JsonConvert.SerializeObject(vm);
                return Json(new { success = true, redirectUrl = Url.Action("OrderSuccess", "Products") });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Payment success callback error");
                return Json(new { success = false, message = "Payment recorded but error updating. Please contact support." });
            }
        }

        // GET: Products/OrderSuccess
        public IActionResult OrderSuccess()
        {
            PaymentResultViewModel? vm = null;
            if (TempData["PaymentResult"] is string json)
                vm = JsonConvert.DeserializeObject<PaymentResultViewModel>(json);

            vm ??= new PaymentResultViewModel { Success = true, Message = "Order placed successfully!", OrderNumber = "N/A" };
            return View(vm);
        }

        private static List<TBL_MST_Product> GetDefaultProducts() => new()
        {
            new() { ProductID=1, ProductName="TDS Basic Plan", Price=2999, DiscountPrice=1999,
                ShortDescription="Perfect for startups & small firms", Category="TDS Software", ValidityPeriod="1 Year", MaxUsers=2,
                Features="TDS Return Filing (24Q/26Q)|Form 16/16A Generation|Challan 281 Management|TRACES Integration|Email Support|2 Users" },
            new() { ProductID=2, ProductName="TDS Professional Plan", Price=7999, DiscountPrice=5999,
                ShortDescription="Ideal for growing businesses", Category="TDS Software", ValidityPeriod="1 Year", MaxUsers=10,
                Features="All Basic Features|TCS Filing (27EQ)|Multi-Branch Support|Priority Phone Support|Audit Trail|10 Users|Custom Reports" },
            new() { ProductID=3, ProductName="TDS Enterprise Suite", Price=19999, DiscountPrice=14999,
                ShortDescription="Comprehensive compliance suite", Category="TDS Software", ValidityPeriod="1 Year", MaxUsers=999,
                Features="All Pro Features|Dedicated Account Manager|REST API Access|Custom Integration|24x7 Support|Unlimited Users|White-label Option" },
            new() { ProductID=4, ProductName="TDS Consultancy Package", Price=4999, DiscountPrice=3499,
                ShortDescription="Expert advisory + filing", Category="Consultancy", ValidityPeriod="Quarterly",
                Features="Quarterly TDS Filing|Expert Review|Notice Handling|Compliance Calendar|Chat Support" }
        };
    }

    public class PaymentCallbackModel
    {
        public string OrderNumber { get; set; } = string.Empty;
        public string RazorpayPaymentId { get; set; } = string.Empty;
        public string RazorpayOrderId { get; set; } = string.Empty;
        public string RazorpaySignature { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
