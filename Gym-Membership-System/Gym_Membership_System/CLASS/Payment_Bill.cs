public class Payment_Bill
{
    public double Membership_Fee { get; set; }
    private float dsct;
    public float Discount
    {
        get { return dsct * 100; } // Return the discount as a percentage
        set { dsct = value / 100; } // Convert percentage to decimal
    }

    // Default Constructor
    public Payment_Bill()
    {
        Membership_Fee = 0.0;
        Discount = 0.0f; // Initialize Discount to 0.0f
    }

    public Payment_Bill(MemberInfo.ENUMMembershipType? memberType, MemberInfo.ENUMMembershipPlan? memberPlan, float discount)
    {
        if (memberType == MemberInfo.ENUMMembershipType.Silver) Membership_Fee = 1000.0; // Standard membership fee

        if (memberType == MemberInfo.ENUMMembershipType.Gold) Membership_Fee = 1500.0; // Premium membership fee
      
        if (memberType == MemberInfo.ENUMMembershipType.Platinum) Membership_Fee = 2000.0; // VIP membership fee

        if (memberPlan == MemberInfo.ENUMMembershipPlan.Monthly) Membership_Fee *= 25.0; // Monthly plan fee

        if (memberPlan == MemberInfo.ENUMMembershipPlan.Weekly) Membership_Fee *= 6.0; // Weekly plan fee

        if (memberPlan == MemberInfo.ENUMMembershipPlan.Yearly) Membership_Fee *= 200.0; // Yearly plan fee
    }

    
}
