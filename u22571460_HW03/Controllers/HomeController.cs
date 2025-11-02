using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Threading.Tasks;
using u22571460_HW03.Models;

namespace u22571460_HW03.Controllers
{
    public class HomeController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        public async Task<ActionResult> Index(int staffPage = 1, int custPage = 1, int? brandId = null, int? categoryId = null, int? productId = null)
        {
            const int pageSize = 1;
            var staffQ = db.staffs.OrderBy(s => s.first_name);
            var staffTotal = await staffQ.CountAsync();
            var staffOne = await staffQ.Skip((staffPage - 1) * pageSize).Take(pageSize).Select(s => new StaffCardVM
            {
                StaffId = s.staff_id,
                FirstName = s.first_name,
                LastName = s.last_name,
                Email = s.email,
                Phone = s.phone,
                Active = s.active,     

   
                StoreName = s.store.store_name,
                StoreCity = s.store.city,
                StorePhone = s.store.phone,

        
                ManagerFullName = db.staffs.Where(m => m.staff_id == s.manager_id).Select(m => m.first_name + " " + m.last_name).FirstOrDefault()
        }).FirstOrDefaultAsync();

            var custQ = db.customers.OrderBy(c => c.first_name);
            var custTotal = await custQ.CountAsync();
            var custOne = await custQ.Skip((custPage - 1) * pageSize).Take(pageSize).Select(c => new CustomerCardVM
            {
                CustomerId = c.customer_id,
                FirstName = c.first_name,
                LastName = c.last_name,
                Email = c.email,
                Phone = c.phone,
                Street = c.street,
                City = c.city,
                State = c.state,
                ZipCode = c.zip_code
            }).FirstOrDefaultAsync();


            var brands = await db.brands.OrderBy(b => b.brand_name).ToListAsync();
            var categories = await db.categories.OrderBy(c => c.category_name).ToListAsync();
            var stores = await db.stores.OrderBy(s => s.store_name).ToListAsync();

            var q = db.products.Include(p => p.brand).Include(p => p.category).AsQueryable();
            if (brandId.HasValue) q = q.Where(p => p.brand_id == brandId.Value);
            if (categoryId.HasValue) q = q.Where(p => p.category_id == categoryId.Value);
            var productList = await q.OrderBy(p => p.product_name).Select(p => new { p.product_id, p.product_name }).ToListAsync();


            var productOptions = productList
                .Select(p => new SelectListItem
                {
                    Value = p.product_id.ToString(),
                    Text = p.product_name,
                    Selected = (productId.HasValue && p.product_id == productId.Value)
                })
                .ToList();

            
            int? chosenId = productId ?? productList.FirstOrDefault()?.product_id;

            ProductRow productCard = null;
            if (chosenId.HasValue)
            {
                productCard = await db.products
                    .Where(p => p.product_id == chosenId.Value)
                    .Select(p => new ProductRow
                    {
                        ProductId = p.product_id,
                        ProductName = p.product_name,
                        BrandName = p.brand.brand_name,         
                        CategoryName = p.category.category_name,   
                        ModelYear = p.model_year,
                        ListPrice = p.list_price,
                        ImageUrl = "/Bikes-Images/" + p.brand.brand_name + ".jpg"
                    })
                    .FirstOrDefaultAsync();
            }

            var vm = new HomeViewModel
            {
                StaffCurrent = staffOne,
                StaffPage = staffPage,
                StaffTotalPages = Math.Max(1, (int)Math.Ceiling(staffTotal / (double)pageSize)),

                CustomerCurrent = custOne,
                CustomerPage = custPage,
                CustomerTotalPages = Math.Max(1, (int)Math.Ceiling(custTotal / (double)pageSize)),

                SelectedProductId = chosenId,
                ProductOptions = productOptions,
                ProductCurrent = productCard,
                BrandId = brandId,
                CategoryId = categoryId,
                BrandOptions = new SelectList(brands, "brand_id", "brand_name", brandId),
                CategoryOptions = new SelectList(categories, "category_id", "category_name", categoryId),

                StoreOptions = new SelectList(stores, "store_id", "store_name")
            };

            if (staffOne!=null)
            {
                var lastSoldNames = await (
                    from o in db.orders
                    where o.staff_id == staffOne.StaffId
                    orderby o.order_date descending, o.order_id descending
                    from oi in o.order_items
                    orderby oi.item_id descending
                    select oi.product.product_name
                ).Distinct().Take(5).ToListAsync();

                vm.StaffSoldItems = lastSoldNames.Any()
                    ? lastSoldNames.Select(p => $"Sold {p}").ToList()
                    : new List<string> { "No recent sales" };
            }

            if (custOne != null)
            {
                var lastBoughtNames = await (
                    from o in db.orders
                    where o.customer_id == custOne.CustomerId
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
        public async Task<ActionResult> CreateStaff(HomeViewModel vm, int staffPage = 1, int custPage = 1, int? brandId = null, int? categoryId = null)
        {
            var s = vm.NewStaff; 
            if (!s.manager_id.HasValue || s.manager_id == 0) s.manager_id = null;

            if (ModelState.IsValid)
            {
                db.staffs.Add(s);
                await db.SaveChangesAsync();
                return RedirectToAction("Index", new { staffPage, custPage, brandId, categoryId });
            }
            TempData["Error"] = "Please correct the staff details.";
            return RedirectToAction("Index", new { staffPage, custPage, brandId, categoryId });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer(HomeViewModel vm, int staffPage = 1,int custPage = 1,int? brandId = null,int? categoryId = null)
        {
            var c = vm.NewCustomer;

            if (ModelState.IsValid)
            {
                db.customers.Add(c);
                await db.SaveChangesAsync();
                return RedirectToAction("Index", new { staffPage, custPage, brandId, categoryId });
            }

            TempData["Error"] = "Please correct the customer details.";
            return RedirectToAction("Index", new { staffPage, custPage, brandId, categoryId });
        }




    }
}