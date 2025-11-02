using System;
using System.Collections.Generic;

namespace u22571460_HW03.Models
{
    public class ReportViewModel
    {
        public string Title { get; set; } = "Sales by Brand (Units Sold)";
        public List<string> Labels { get; set; } = new List<string>();
        public List<int> Data { get; set; } = new List<int>();

        public List<ReportRow> Rows { get; set; } = new List<ReportRow>();
        public List<ArchiveItem> Archive { get; set; } = new List<ArchiveItem>();
    }

    public class ReportRow
    {
        public string Label { get; set; }
        public int Quantity { get; set; }
    }

    public class ArchiveItem
    {
        public string FileName { get; set; }
        public string FileType { get; set; }
        public long SizeKB { get; set; }
        public DateTime Created { get; set; }
    }
}
