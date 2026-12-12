using TiendaApi.Domain.Enums;

namespace TiendaApi.Application.Features.Purchases.Request;

public record CreatePurchaseRequest(
    Guid? SupplierId,
    PurchasePaymentType PaymentType,
    List<CreatePurchaseItemRequest> Items,
    string? InvoiceNumber = null
);

public record CreatePurchaseItemRequest(
    Guid? ProductId,
    int Quantity,
    decimal UnitCost,
    CreateInlineProductRequest? NewProduct = null
);

public record CreateInlineProductRequest(
    string Name,
    Guid CategoryId,
    decimal SalePrice,
    int MinStock
);