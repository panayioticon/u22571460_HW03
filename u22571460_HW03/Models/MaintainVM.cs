using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace u22571460_HW03.Models
{
	public class MaintainVM
	{
        public SelectList StaffOptions { get; set; }
        public SelectList CustomerOptions { get; set; }
        public SelectList ProductOptions { get; set; }
        public int? SelectedStaffId { get; set; }
        public int? SelectedCustomerId { get; set; }
        public int? SelectedProductId { get; set; }

        public staff StaffCurrent { get; set; }
        public customer CustomerCurrent { get; set; }
        public product ProductCurrent { get; set; }

        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }

        public SelectList StoreOptions { get; set; }
        public SelectList ManagerOptions { get; set; }
        public SelectList BrandOptions { get; set; }
        public SelectList CategoryOptions { get; set; }
        public List<string> StaffSoldItems { get; set; }
        public List<string> CustomerBoughtItems { get; set; }

    }
}