using Microsoft.AspNetCore.Mvc;
using TaxProSide.Data;
using TaxProSide.Models;
using TaxProSide.Helpers;

namespace TaxProSide.Controllers
{
    public class ServicesController : Controller
    {
        private readonly DatabaseHelper _db;

        public ServicesController(DatabaseHelper db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            List<TBL_MST_Service> services;
            try
            {
                var dt = await _db.ExecuteStoredProcedureAsync("SP_MST_GetAllServices");
                services = DataTableHelper.MapToList<TBL_MST_Service>(dt);
            }
            catch
            {
                services = GetDefaultServices();
            }
            return View(services);
        }

        private static List<TBL_MST_Service> GetDefaultServices() => new()
        {
            new() { ServiceID=1, ServiceName="TDS Filing", IconClass="fas fa-file-invoice", ColorClass="color-blue",
                Description="Accurate and timely TDS return filing for all deductors. We handle Form 24Q (Salary), 26Q (Non-Salary), 27Q (Foreign Payments), and 27EQ (TCS) with full compliance assurance. Our experts ensure zero-error filing.", DisplayOrder=1 },
            new() { ServiceID=2, ServiceName="TCS Compliance", IconClass="fas fa-shield-alt", ColorClass="color-green",
                Description="Complete TCS collection and return filing services. We cover all TCS provisions under Section 206C including sale of goods, liquor, timber, minerals, and high-value transactions.", DisplayOrder=2 },
            new() { ServiceID=3, ServiceName="TAN Registration", IconClass="fas fa-id-card", ColorClass="color-orange",
                Description="Quick TAN registration for businesses required to deduct TDS. Our team handles the entire online application process with minimal documentation required from you.", DisplayOrder=3 },
            new() { ServiceID=4, ServiceName="Lower Deduction Certificate", IconClass="fas fa-percent", ColorClass="color-purple",
                Description="Assistance in obtaining Form 13 – the lower/nil TDS deduction certificate from the Income Tax Department, saving significant cash flow for eligible taxpayers.", DisplayOrder=4 },
            new() { ServiceID=5, ServiceName="TDS Refund Processing", IconClass="fas fa-undo-alt", ColorClass="color-red",
                Description="Expert assistance in claiming excess TDS deducted through proper ITR filing, rectification requests, and follow-up with the tax department.", DisplayOrder=5 },
            new() { ServiceID=6, ServiceName="TDS Audit & Advisory", IconClass="fas fa-search-dollar", ColorClass="color-teal",
                Description="Comprehensive TDS audit to identify mismatches, short deductions, late deposits, and compliance gaps. Get advisory on optimizing your TDS obligations legally.", DisplayOrder=6 },
            new() { ServiceID=7, ServiceName="26AS Reconciliation", IconClass="fas fa-balance-scale", ColorClass="color-indigo",
                Description="Detailed reconciliation of Form 26AS with books of accounts to identify discrepancies, claim proper credits, and avoid tax demand notices.", DisplayOrder=7 },
            new() { ServiceID=8, ServiceName="TDS on Property", IconClass="fas fa-home", ColorClass="color-brown",
                Description="Specialized service for TDS deduction on property purchase (Section 194-IA). We handle Form 26QB filing and issuance of Form 16B to sellers.", DisplayOrder=8 }
        };
    }
}
