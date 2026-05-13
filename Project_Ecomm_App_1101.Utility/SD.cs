namespace Project_Ecomm_App_1101.Utility
{
    public static class SD
    {
        // CoverType Stored Procedure
        public const string SP_GetCoverTypes = "GetCoverTypes";
        public const string SP_GetCoverType = "GetCoverType";
        public const string SP_CreateCoverType = "CreateCoverType";
        public const string SP_UpdateCoverType = "UpdateCoverType";
        public const string SP_DeleteCoverType = "DeleteCoverType";

        //Roles
        public const string Role_Admin = "Admin";
        public const string Role_Employee = "Employee User";
        public const string Role_Company = "Company User";
        public const string Role_Individual = "Individual User";
        //Session
        public const string Ss_CartSessionCount = "Cart Count Session";

        //Order Status
        public const string OrderStatusPending = "Pending";
        public const string OrderStatusApproved = "Approved";
        public const string OrderStatusInProgress = "Processing";
        public const string OrderStatusShipped = "Shipped";
        public const string OrderStatusCancelled = "Cancelled";
        public const string OrderStatusRefunded = "Refunded";
        //Payment Status
        public const string PaymentStatusPending = "Pending";
        public const string PaymentStatusApproved = "Approved";
        public const string PaymentStatusDelayed = "PaymentStatusDelay";
        public const string PaymentStatusRejected = "Rejected";
        public const string PaymentStatusRefunded = "Refunded";


        //PriceCalculator
        public static double GetPriceBasedOnQuantity(double quantity, double price, double price50, double price100)
        {
            if (quantity < 50)
                return price;
            else if (quantity < 100)
                return price50;
            else return price100;
        }
    }
}