namespace AutoHandel.Domain.Common;

/// <summary>Kind of place a car is bought from (PurchaseSource.Type, CK_PurchaseSource_Type).</summary>
public enum PurchaseSourceType : byte
{
    Portal = 1,
    Auction = 2,
    Dealer = 3,
    Private = 4,
}
