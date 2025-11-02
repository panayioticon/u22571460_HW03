using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using u22571460_HW03.Models;

namespace u22571460_HW03.Controllers
{
    public class MaintainController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        public async Task<ActionResult> Index(int? staffId = null, int? customerId = null, int? productId = null, int? brandId = null,int? categoryId = null)
        {
            var staffOptions = await db.staffs
                .OrderBy(s => s.first_name).ThenBy(s => s.last_name)
                .Select(s => new { s.staff_id, Name = s.first_name + " " + s.last_name })
                .ToListAsync();

            var customerOptions = await db.customers
                .OrderBy(c => c.first_name).ThenBy(c => c.last_name)
                .Select(c => new { c.customer_id, Name = c.first_name + " " + c.last_name })
                .ToListAsync();

            var productsQuery = db.products.AsQueryable();
            if (brandId.HasValue) productsQuery = productsQuery.Where(p => p.brand_id == brandId.Value);
            if (categoryId.HasValue) productsQuery = productsQuery.Where(p => p.category_id == categoryId.Value);

            var productOptions = await productsQuery
                .OrderBy(p => p.product_name)
                .Select(p => new { p.product_id, p.product_name })
                .ToListAsync();

            staff staffCur = null;
            if (staffId.HasValue)
            {
                staffCur = await db.staffs
                    .Include(s => s.store)   
                    .Include(s => s.staff1)  
                    .FirstOrDefaultAsync(s => s.staff_id == staffId.Value);
            }

            customer custCur = null;
            if (customerId.HasValue)
            {
                custCur = await db.customers
                    .FirstOrDefaultAsync(c => c.customer_id == customerId.Value);
            }

            product prodCur = null;
            if (productId.HasValue)
            {
                prodCur = await db.products
                    .Include(p => p.brand)
                    .Include(p => p.category)
                    .FirstOrDefaultAsync(p => p.product_id == productId.Value);
            }

            var stores = await db.stores.OrderBy(s => s.store_name).ToListAsync();
            var brands = await db.brands.OrderBy(b => b.brand_name).ToListAsync();
            var cats = await db.categories.OrderBy(c => c.category_name).ToListAsync();



            var vm = new MaintainVM
            {

                StaffOptions = new SelectList(staffOptions, "staff_id", "Name", staffId),
                CustomerOptions = new SelectList(customerOptions, "customer_id", "Name", customerId),
                ProductOptions = new SelectList(productOptions, "product_id", "product_name", productId),

                SelectedStaffId = staffId,
                SelectedCustomerId = customerId,
                SelectedProductId = productId,

                StaffCurrent = staffCur,
                CustomerCurrent = custCur,
                ProductCurrent = prodCur,

                StoreOptions = new SelectList(stores, "store_id", "store_name", staffCur?.store_id),

                ManagerOptions = new SelectList(staffOptions, "staff_id", "Name", staffCur?.manager_id),
                BrandOptions = new SelectList(brands, "brand_id", "brand_name", prodCur?.brand_id),
                CategoryOptions = new SelectList(cats, "category_id", "category_name", prodCur?.category_id),
                BrandId = brandId,
                CategoryId = categoryId
            };

            if (staffId.HasValue)
            {
                var lastSoldNames = await (
                    from o in db.orders
                    where o.staff_id == staffId.Value
                    orderby o.order_date descending, o.order_id descending
                    from oi in o.order_items
                    orderby oi.item_id descending
                    select oi.product.product_name
                ).Distinct().Take(5).ToListAsync();

                vm.StaffSoldItems = lastSoldNames.Any()
                    ? lastSoldNames.Select(p => $"Sold {p}").ToList()
                    : new List<string> { "No recent sales" };
            }

            if (customerId.HasValue)
            {
                var lastBoughtNames = await (
                    from o in db.orders
                    where o.customer_id == customerId.Value
                    orderby o.order_date descending, o.order_id descending
                    from oi in o.order_items
                    orderby oi.item_id descending
                    select oi.product.product_name
                ).Distinct().Take(5).ToListAsync();

                vm.CustomerBoughtItems = lastBoughtNames.Any()
                    ? lastBoughtNames.Select(p => $"Purchased {p}").ToList()
                    : new List<string> { "No recent purchases" };
            }




            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateStaff(staff model, int? staffId, int? customerId, int? productId)
        {

            if (model.manager_id == 0) model.manager_id = null;

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please correct the staff details.";
                return RedirectToAction("Index", new { staffId = model.staff_id, customerId, productId });
            }

            var s = await db.staffs.FindAsync(model.staff_id);
            if (s == null)
            {
                TempData["Error"] = "Staff not found.";
                return RedirectToAction("Index", new { staffId = (int?)null, customerId, productId });
            }

            s.first_name = model.first_name;
            s.last_name = model.last_name;
            s.email = model.email;
            s.phone = model.phone;
            s.active = model.active;
            s.store_id = model.store_id;
            s.manager_id = model.manager_id;

            await db.SaveChangesAsync();
            TempData["Success"] = "Staff updated.";
            return RedirectToAction("Index", new { staffId = model.staff_id, customerId, productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateCustomer(customer model, int? staffId, int? customerId, int? productId)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please correct the customer details.";
                return RedirectToAction("Index", new { staffId, customerId = model.customer_id, productId });
            }

            var c = await db.customers.FindAsync(model.customer_id);
            if (c == null)
            {
                TempData["Error"] = "Customer not found.";
                return RedirectToAction("Index", new { staffId, customerId = (int?)null, productId });
            }

            c.first_name = model.first_name;
            c.last_name = model.last_name;
            c.email = model.email;
            c.phone = model.phone;
            c.street = model.street;
            c.city = model.city;
            c.state = model.state;
            c.zip_code = model.zip_code;

            await db.SaveChangesAsync();
            TempData["Success"] = "Customer updated.";
            return RedirectToAction("Index", new { staffId, customerId = model.customer_id, productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateProduct(product model, int? staffId, int? customerId, int? productId)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please correct the product details.";
                return RedirectToAction("Index", new { staffId, customerId, productId = model.product_id });
            }

            var p = await db.products.FindAsync(model.product_id);
            if (p == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction("Index", new { staffId, customerId, productId = (int?)null });
            }

            p.product_name = model.product_name;
            p.brand_id = model.brand_id;
            p.category_id = model.category_id;
            p.model_year = model.model_year;
            p.list_price = model.list_price;

            await db.SaveChangesAsync();
            TempData["Success"] = "Product updated.";
            return RedirectToAction("Index", new { staffId, customerId, productId = model.product_id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaff(int id, int? staffId, int? customerId, int? productId)
        {
            try
            {
                var s = await db.staffs.FindAsync(id);
                if (s != null)
                {
                    db.staffs.Remove(s);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Staff deleted.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not delete staff. " + ex.Message;
            }

            return RedirectToAction("Index", new { staffId = (int?)null, customerId, productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCustomer(int id, int? staffId, int? customerId, int? productId)
        {
            try
            {
                var c = await db.customers.FindAsync(id);
                if (c != null)
                {
                    db.customers.Remove(c);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Customer deleted.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not delete customer. " + ex.Message;
            }

            return RedirectToAction("Index", new { staffId, customerId = (int?)null, productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteProduct(int id, int? staffId, int? customerId, int? productId)
        {
            try
            {
                var p = await db.products.FindAsync(id);
                if (p != null)
                {
                    db.products.Remove(p);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Product deleted.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not delete product. " + ex.Message;
            }

            return RedirectToAction("Index", new { staffId, customerId, productId = (int?)null });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
