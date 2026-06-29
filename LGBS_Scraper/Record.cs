namespace LGBS_Scraper
{
    public class Record
    {
        // Context
        public string County { get; set; }
        public string State { get; set; }
        public string Address { get; set; }
        public string DateTimeCaptured { get; set; }

        // Summary block
        public string SaleType { get; set; }
        public string SaleDate { get; set; }
        public string AccountNo { get; set; }
        public string AdjudgedValue { get; set; }
        public string EstMinBid { get; set; }
        public string Status { get; set; }

        

        // Sale Information block
        public string SaleNumber { get; set; }
        public string BookNumber { get; set; }
        public string WritNumber { get; set; }
        public string CauseNumber { get; set; }
        public string CourtNumber { get; set; }
        public string Precinct { get; set; }
        public string CaseStyle { get; set; }
        public string JudgmentDate { get; set; }
        public string LegalDescription { get; set; }
        public string PropertyType { get; set; }
        public string ClassCode { get; set; }
        public string SchoolDistrict { get; set; }
        public string StruckOffAmount { get; set; }
        public string StruckOffDate { get; set; }
        public string SaleNotes { get; set; }
    }
}
