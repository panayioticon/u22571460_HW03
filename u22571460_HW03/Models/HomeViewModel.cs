using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace u22571460_HW03.Models
{
	public class HomeViewModel
	{
        public StaffCardVM StaffCurrent { get; set; }
        public int StaffPage { get; set; }
        public int StaffTotalPages { get; set; }

        public CustomerCardVM CustomerCurrent { get; set; }
        public int CustomerPage { get; set; }
        public int CustomerTotalPages { get; set; }

        public int? SelectedProductId { get; set; }
        public IEnumerable<SelectListItem> ProductOptions { get; set; }
        public ProductRow ProductCurrent { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public SelectList BrandOptions { get; set; }
        public SelectList CategoryOptions { get; set; }
        public SelectList StoreOptions { get; set; }

        public staff NewStaff { get; set; } = new staff();
        public customer NewCustomer { get; set; } = new customer();
        public List<string> StaffSoldItems { get; set; }
        public List<string> CustomerBoughtItems { get; set; }
    }

    public class ProductRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; } 
        public int ModelYear { get; set; }
        public decimal ListPrice { get; set; }
        public string ImageUrl { get; set; }
    }


    public class StaffCardVM
    {
        public int StaffId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public byte Active { get; set; }

        public string ActiveText => Active == 1 ? "Active" : "Inactive";

        public string StoreName { get; set; }
        public string StoreCity { get; set; }
        public string StorePhone { get; set; }
        public string ManagerFullName { get; set; }
    }

    public class CustomerCardVM
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }

        public string AddressOneLine => $"{Street}, {City}, {State}, {ZipCode}";
    }


}
