namespace Common
{
    public static class Library
    {
        public enum ResourceType
        {
            ERP = 1,
            Sugar = 2,
            IOSIpad = 3
        }

        public enum OperationMode
        {
            Add = 0,
            Edit = 1,
            Delete = 2
        }

        public enum ProductDocumentType
        {
            FactSheetImageORPDF = 1,
            ProductImage = 2,
            PDFLink = 3,
            RetailImageName = 4,
            ImpImageName = 5,
            Other = 0
        }

        public enum FileType
        {
            Product = 1,
            Customer = 2,
            SalesDocument = 3,
            Category = 4,
            BrandStyle = 5,
            Signature = 6,
            CallActivity = 7,
            Sqllite = 8,
            CustomerZip = 9,
            SignatureZip = 10,
            SRCZIP = 11
        }

        /// <summary>
        /// Brand and Style classification.
        /// </summary>
        /// <remarks>
        /// Brand and Style share value 1 in original code (558a2d7).
        /// Preserved for compatibility — do not "fix" to Brand=1, Style=2.
        /// </remarks>
        public enum BrandStyle
        {
            Brand = 1,
            Style = 1
        }

        public enum UserRole
        {
            TerritotyManager = 1,
            RegionManager = 2,
            ZoneManager = 3,
            KeyAccountManager = 4,
            SalesAministrator = 5,
            SalesHeadNational = 6
        }

        public enum CustomerType
        {
            DistributorDirectCustomer = 1,
            InDirectCustomer = 2
        }

        public enum SalesType
        {
            CashSale = 1,
            Prebook = 2,
            BillThrough = 3,
            SuggestedOrder = 4,
            RackPOS = 5,
            Distributor = 6,
            DistributerInvoice = 7
        }

        public enum NonCashSalesType
        {
            Prebook = 1,
            BillThrough = 2,
            SuggestedOrder = 3
        }

        public enum CallActivityType
        {
            PhoneCall = 1,
            StoreVisit = 2,
            Sales = 3,
            NarrativeWeeklyReport = 4,
            Vacation = 5,
            SickDay = 6
        }

        public enum Status
        {
            DeActive = 0,
            Active = 1,
            Delete = 2
        }
    }
}
