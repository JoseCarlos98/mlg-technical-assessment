namespace MLG.Business.Services
{
    public enum CustomerDeleteResult
    {
        Deleted,
        NotFound,
        HasPurchases,
            AdminProtected
    }
}