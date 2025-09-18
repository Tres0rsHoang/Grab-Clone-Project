namespace SomeSandwich.Booking.Domain.Order.Enums;

/// <summary>
/// Order status.
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// Order is created.
    /// </summary>
    Created = 0,

    /// <summary>
    /// Order is rejected by driver.
    /// </summary>
    Rejected,

    /// <summary>
    /// Order is accepted by driver.
    /// </summary>
    Accepted,

    /// <summary>
    /// Order is delivered.
    /// </summary>
    Delivered,

    /// <summary>
    /// Order is canceled.
    /// </summary>
    Canceled,

    /// <summary>
    /// Order is completed.
    /// </summary>
    Completed
}
