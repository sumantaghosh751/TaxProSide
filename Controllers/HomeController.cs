using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TaxProSide.Data;
using TaxProSide.Models;
using TaxProSide.Helpers;

namespace TaxProSide.Controllers
{
    public class HomeController : Controller
    {
        private readonly DatabaseHelper _db;
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public HomeController(DatabaseHelper db, ILogger<HomeController> logger,
            IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _db = db;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            // Log visitor on first page open
            await LogVisitorAsync();

            var model = new HomeViewModel();

            try
            {
                // Load services
                var svcDt = await _db.ExecuteStoredProcedureAsync("SP_MST_GetAllServices");
                model.Services = DataTableHelper.MapToList<TBL_MST_Service>(svcDt);

                // Load featured products
                var prodDt = await _db.ExecuteStoredProcedureAsync("SP_MST_GetFeaturedProducts");
                model.FeaturedProducts = DataTableHelper.MapToList<TBL_MST_Product>(prodDt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading home page data");
                // Use fallback static data
                model.Services = GetDefaultServices();
                model.FeaturedProducts = GetDefaultProducts();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFreeQuote([FromBody] TBL_MST_FreeQuote model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Please fill all required fields." });

            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@FullName", model.FullName),
                    new SqlParameter("@Email", model.Email),
                    new SqlParameter("@Phone", model.Phone),
                    new SqlParameter("@CompanyName", model.CompanyName),
                    new SqlParameter("@ServiceType", model.ServiceType),
                    new SqlParameter("@Message", (object?)model.Message ?? DBNull.Value),
                    new SqlParameter("@TurnoverRange", (object?)model.TurnoverRange ?? DBNull.Value)
                };

                await _db.ExecuteNonQueryAsync("SP_MST_SaveFreeQuote", parameters);
                return Json(new { success = true, message = "Thank you! Our expert will contact you within 24 hours." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving free quote");
                return Json(new { success = false, message = "Something went wrong. Please try again." });
            }
        }

        private async Task LogVisitorAsync()
        {
            try
            {
                string ip = IpHelper.GetClientIp(HttpContext);
                string userAgent = Request.Headers["User-Agent"].ToString();
                string pcName = IpHelper.GetHostName(ip);
                string browser = IpHelper.GetBrowser(userAgent);
                string os = IpHelper.GetOS(userAgent);
                string page = Request.Path.ToString();

                // Get geo-location from IP
                string city = "Unknown", country = "Unknown", isp = "Unknown", location = "Unknown";
                try
                {
                    var client = _httpClientFactory.CreateClient();
                    client.Timeout = TimeSpan.FromSeconds(5);
                    var geoResponse = await client.GetStringAsync($"http://ip-api.com/json/{ip}?fields=status,city,country,isp,regionName");
                    var geo = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(geoResponse);
                    if (geo != null && geo["status"]?.ToString() == "success")
                    {
                        city = geo["city"]?.ToString() ?? "Unknown";
                        country = geo["country"]?.ToString() ?? "Unknown";
                        isp = geo["isp"]?.ToString() ?? "Unknown";
                        location = $"{geo["regionName"]}, {country}";
                    }
                }
                catch { /* geo lookup failed, continue */ }

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@IPAddress", ip),
                    new SqlParameter("@PCName", pcName),
                    new SqlParameter("@Location", location),
                    new SqlParameter("@City", city),
                    new SqlParameter("@Country", country),
                    new SqlParameter("@Browser", browser),
                    new SqlParameter("@OS", os),
                    new SqlParameter("@PageVisited", page),
                    new SqlParameter("@ISP", isp)
                };

                await _db.ExecuteNonQueryAsync("SP_MST_SaveVisitorLog", parameters);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Visitor log failed (non-critical)");
            }
        }

        public IActionResult Privacy() => View();
        public IActionResult Error() => View();

        // ── Fallback static data ──────────────────────────────────────
        private static List<TBL_MST_Service> GetDefaultServices() => new()
        {
            new() { ServiceID=1, ServiceName="TDS Filing", IconClass="fas fa-file-invoice", ColorClass="color-blue",
                Description="Accurate and timely TDS return filing for all deductors. We handle Form 24Q, 26Q, 27Q, and 27EQ with compliance assurance.", DisplayOrder=1 },
            new() { ServiceID=2, ServiceName="TCS Compliance", IconClass="fas fa-shield-alt", ColorClass="color-green",
                Description="Complete TCS collection and return filing services. Covers all TCS provisions under Section 206C.", DisplayOrder=2 },
            new() { ServiceID=3, ServiceName="TAN Registration", IconClass="fas fa-id-card", ColorClass="color-orange",
                Description="Quick TAN registration for businesses required to deduct TDS. Online application with minimal documentation.", DisplayOrder=3 },
            new() { ServiceID=4, ServiceName="Lower Deduction Certificate", IconClass="fas fa-percent", ColorClass="color-purple",
                Description="Assistance in obtaining Form 13 certificate for lower or nil TDS deduction from the Income Tax Department.", DisplayOrder=4 },
            new() { ServiceID=5, ServiceName="TDS Refund", IconClass="fas fa-undo-alt", ColorClass="color-red",
                Description="Expert assistance in claiming TDS refund through proper ITR filing and rectification.", DisplayOrder=5 },
            new() { ServiceID=6, ServiceName="TDS Audit & Advisory", IconClass="fas fa-search-dollar", ColorClass="color-teal",
                Description="Comprehensive TDS audit to identify mismatches, short deductions, and compliance gaps.", DisplayOrder=6 }
        };

        private static List<TBL_MST_Product> GetDefaultProducts() => new()
        {
            new() { ProductID=1, ProductName="TDS Basic Plan", Price=2999, DiscountPrice=1999,
                ShortDescription="Ideal for small businesses", Category="TDS Software", ValidityPeriod="1 Year",
                Features="TDS Filing|Form 16 Generation|Challan Management|Email Support" },
            new() { ProductID=2, ProductName="TDS Professional Plan", Price=7999, DiscountPrice=5999,
                ShortDescription="For growing enterprises", Category="TDS Software", ValidityPeriod="1 Year",
                Features="All Basic Features|TCS Filing|Multi-Branch|Priority Support|Audit Trail" },
            new() { ProductID=3, ProductName="TDS Enterprise Suite", Price=19999, DiscountPrice=14999,
                ShortDescription="Complete tax compliance suite", Category="TDS Software", ValidityPeriod="1 Year",
                Features="All Pro Features|Dedicated Manager|API Integration|Custom Reports|24x7 Support" }
        };
    }
}
