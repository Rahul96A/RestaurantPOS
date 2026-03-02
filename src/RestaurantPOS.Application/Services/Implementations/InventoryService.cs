using RestaurantPOS.Application.DTOs.Inventory;
using RestaurantPOS.Application.Services.Interfaces;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Common.Exceptions;
using RestaurantPOS.Domain.Entities.Inventory;
using RestaurantPOS.Domain.Interfaces;
using RestaurantPOS.Domain.Interfaces.Repositories;

namespace RestaurantPOS.Application.Services.Implementations;

public class InventoryService : IInventoryService
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IPurchaseOrderRepository _poRepository;
    private readonly IUnitOfWork _unitOfWork;

    public InventoryService(
        IStockItemRepository stockItemRepository,
        ISupplierRepository supplierRepository,
        IPurchaseOrderRepository poRepository,
        IUnitOfWork unitOfWork)
    {
        _stockItemRepository = stockItemRepository;
        _supplierRepository = supplierRepository;
        _poRepository = poRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<StockItemDto>> GetAllStockItemsAsync(CancellationToken ct = default)
    {
        var items = await _stockItemRepository.GetAllAsync(ct);
        return items.Select(MapStockItemToDto).ToList();
    }

    public async Task<List<StockItemDto>> GetLowStockItemsAsync(CancellationToken ct = default)
    {
        var items = await _stockItemRepository.GetLowStockItemsAsync(ct);
        return items.Select(MapStockItemToDto).ToList();
    }

    public async Task<StockItemDto> CreateStockItemAsync(CreateStockItemRequest request, CancellationToken ct = default)
    {
        var item = new StockItem
        {
            Name = request.Name, Sku = request.Sku, Unit = request.Unit,
            CurrentStock = request.CurrentStock, MinimumStock = request.MinimumStock,
            CostPerUnit = request.CostPerUnit, SupplierId = request.SupplierId
        };
        await _stockItemRepository.AddAsync(item, ct);
        return MapStockItemToDto(item);
    }

    public async Task<StockItemDto> UpdateStockItemAsync(Guid id, UpdateStockItemRequest request, CancellationToken ct = default)
    {
        var item = await _stockItemRepository.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException("StockItem", id);
        item.Name = request.Name;
        item.Unit = request.Unit;
        item.MinimumStock = request.MinimumStock;
        item.CostPerUnit = request.CostPerUnit;
        item.SupplierId = request.SupplierId;
        await _stockItemRepository.UpdateAsync(item, ct);
        return MapStockItemToDto(item);
    }

    public async Task DeleteStockItemAsync(Guid id, CancellationToken ct = default)
        => await _stockItemRepository.DeleteAsync(id, ct);

    public async Task<List<SupplierDto>> GetSuppliersAsync(CancellationToken ct = default)
    {
        var suppliers = await _supplierRepository.GetActiveAsync(ct);
        return suppliers.Select(s => new SupplierDto(s.Id, s.Name, s.ContactPerson, s.Email, s.Phone, s.Address, s.GstNumber, s.IsActive)).ToList();
    }

    public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierRequest request, CancellationToken ct = default)
    {
        var supplier = new Supplier
        {
            Name = request.Name, ContactPerson = request.ContactPerson,
            Email = request.Email, Phone = request.Phone,
            Address = request.Address, GstNumber = request.GstNumber
        };
        await _supplierRepository.AddAsync(supplier, ct);
        return new SupplierDto(supplier.Id, supplier.Name, supplier.ContactPerson, supplier.Email, supplier.Phone, supplier.Address, supplier.GstNumber, supplier.IsActive);
    }

    public async Task<PurchaseOrderDto> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken ct = default)
    {
        var poNumber = await _poRepository.GeneratePoNumberAsync(ct);
        var po = new PurchaseOrder
        {
            PoNumber = poNumber, SupplierId = request.SupplierId,
            ExpectedDeliveryDate = request.ExpectedDeliveryDate, Notes = request.Notes
        };

        foreach (var itemReq in request.Items)
        {
            var poItem = new PurchaseOrderItem
            {
                PurchaseOrderId = po.Id, StockItemId = itemReq.StockItemId,
                OrderedQuantity = itemReq.OrderedQuantity, UnitPrice = itemReq.UnitPrice, Unit = itemReq.Unit
            };
            poItem.CalculateTotal();
            po.Items.Add(poItem);
        }

        po.RecalculateTotal();
        await _poRepository.AddAsync(po, ct);
        return await GetPurchaseOrderAsync(po.Id, ct);
    }

    public async Task<PurchaseOrderDto> GetPurchaseOrderAsync(Guid id, CancellationToken ct = default)
    {
        var po = await _poRepository.GetWithItemsAsync(id, ct)
            ?? throw new EntityNotFoundException("PurchaseOrder", id);
        return MapPoToDto(po);
    }

    public async Task<PurchaseOrderDto> ReceivePurchaseOrderAsync(Guid id, ReceivePurchaseOrderRequest request, CancellationToken ct = default)
    {
        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            var po = await _poRepository.GetWithItemsAsync(id, ct)
                ?? throw new EntityNotFoundException("PurchaseOrder", id);

            foreach (var receiveItem in request.Items)
            {
                var poItem = po.Items.FirstOrDefault(i => i.Id == receiveItem.PurchaseOrderItemId)
                    ?? throw new EntityNotFoundException("PurchaseOrderItem", receiveItem.PurchaseOrderItemId);
                poItem.ReceivedQuantity += receiveItem.ReceivedQuantity;

                var stockItem = await _stockItemRepository.GetByIdAsync(poItem.StockItemId, ct);
                stockItem?.Restock(receiveItem.ReceivedQuantity);
            }

            var allReceived = po.Items.All(i => i.ReceivedQuantity >= i.OrderedQuantity);
            po.Status = allReceived ? PurchaseOrderStatus.Received : PurchaseOrderStatus.PartiallyReceived;

            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitTransactionAsync(ct);
            return MapPoToDto(po);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(ct);
            throw;
        }
    }

    public async Task<RecipeCostDto> GetRecipeCostAsync(Guid menuItemId, CancellationToken ct = default)
    {
        // Simplified - would need a recipe repository
        return new RecipeCostDto(menuItemId, string.Empty, 0, []);
    }

    private static StockItemDto MapStockItemToDto(StockItem item) => new(
        item.Id, item.Name, item.Sku, item.Unit,
        item.CurrentStock, item.MinimumStock, item.CostPerUnit,
        item.Currency, item.CurrentStock <= item.MinimumStock, item.Supplier?.Name);

    private static PurchaseOrderDto MapPoToDto(PurchaseOrder po) => new(
        po.Id, po.PoNumber, po.SupplierId, po.Supplier?.Name ?? string.Empty,
        po.Status, po.TotalAmount, po.Currency,
        po.ExpectedDeliveryDate, po.Notes, po.CreatedAt,
        po.Items.Select(i => new PurchaseOrderItemDto(
            i.Id, i.StockItemId, i.StockItem?.Name ?? string.Empty,
            i.OrderedQuantity, i.ReceivedQuantity, i.UnitPrice, i.TotalPrice, i.Unit)).ToList());
}
