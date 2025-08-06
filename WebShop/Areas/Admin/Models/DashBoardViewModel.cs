// Areas/Admin/Models/DashBoardViewModel.cs
using System;
using System.Collections.Generic;

namespace WebShop.Areas.Admin.Models
{
    public class RevenueByWeek
    {
        public string Week { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class DashBoardViewModel
    {
        public string tongsp { get; set; }
        public string tongdh { get; set; }
        public string tongdhchuaduyet { get; set; }
        public string tongnguoidung { get; set; }
        public int SelectedMonth { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public List<RevenueByWeek> RevenueByWeek { get; set; }
    }
}