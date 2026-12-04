using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clc.Api.Models
{
    public class CatalogItemCopy
    {
        public int AssignedBranchID { get; set; }
        public string AssignedBranchName { get; set; } = string.Empty;
        public int ItemStatusID { get; set; }
        public string ItemStatusDescription { get; set; } = string.Empty;
        public int ItemRecordID { get; set; }
        public string MaterialType { get; set; } = string.Empty;
        public string Collection { get; set; } = string.Empty;
        public string ShelfLocation { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public DateTime? FirstAvailableDate { get; set; }
        public DateTime? LastCkoDate { get; set; }

        public int YTDInHouseUseCount { get; set; }
        public int YTDCircCount { get; set; }
        public int PrevYearInHouseUseCount { get; set; }
        public int PrevYearCircCount { get; set; }

        public int LifetimeInHouseUseCount { get; set; }
        public int LifetimeCircCount { get; set; }

        /// <summary>Renewals included in the copy's year-to-date circulation, or null if unavailable.</summary>
        public int? YTDRenewalCount { get; set; }

        /// <summary>Renewals included in the copy's previous-year circulation, or null if unavailable.</summary>
        public int? PrevYearRenewalCount { get; set; }

        /// <summary>Renewals included in the copy's lifetime circulation, or null if unavailable.</summary>
        public int? LifetimeRenewalCount { get; set; }
    }
}
