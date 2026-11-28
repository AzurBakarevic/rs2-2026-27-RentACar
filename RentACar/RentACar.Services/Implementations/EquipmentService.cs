using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using RentACar.Model.Constants;
using RentACar.Model.Exceptions;
using RentACar.Model.Requests;
using RentACar.Model.Responses;
using RentACar.Model.SearchObjects;
using RentACar.Services.Database;
using RentACar.Services.Helpers;
using RentACar.Services.Interfaces;

namespace RentACar.Services.Implementations;

public class EquipmentService
    : BaseCRUDService<Equipment, EquipmentResponse, EquipmentSearchObject, EquipmentInsertRequest, EquipmentUpdateRequest>,
      IEquipmentService
{
    private readonly IAuthenticatedUserAccessor _authenticatedUser;

    public EquipmentService(
        RentACarDbContext dbContext,
        IMapper mapper,
        IValidator<EquipmentInsertRequest> insertValidator,
        IValidator<EquipmentUpdateRequest> updateValidator,
        IAuthenticatedUserAccessor authenticatedUser) : base(dbContext, mapper, insertValidator, updateValidator)
    {
        _authenticatedUser = authenticatedUser;
    }

    protected override IQueryable<Equipment> GetQuery()
    {
        var query = base.GetQuery();
        return _authenticatedUser.IsInRole(RoleNames.Administrator) ? query : query.Where(x => x.IsActive);
    }

    protected override IQueryable<Equipment> ApplyFilters(IQueryable<Equipment> query, EquipmentSearchObject search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(x => x.Name.Contains(search.Name));
        }

        if (search.IsActive.HasValue)
        {
            query = query.Where(x => x.IsActive == search.IsActive.Value);
        }

        return query;
    }

    protected override IQueryable<Equipment> ApplyOrdering(IQueryable<Equipment> query) => query.OrderBy(x => x.Name);

    protected override Task BeforeInsertAsync(EquipmentInsertRequest request, Equipment entity) => EnsureNameIsUniqueAsync(entity);

    public override async Task<EquipmentResponse> UpdateAsync(int id, EquipmentUpdateRequest request)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        await _dbContext.Database.ExecuteSqlAsync($"SELECT Id FROM Equipment WITH (UPDLOCK, ROWLOCK) WHERE Id = {id}");

        var response = await base.UpdateAsync(id, request);

        await transaction.CommitAsync();

        return response;
    }

    protected override async Task BeforeUpdateAsync(EquipmentUpdateRequest request, Equipment entity)
    {
        await EnsureNameIsUniqueAsync(entity);
        await EnsureQuantityCoversBookingsAsync(entity);
    }

    protected override async Task BeforeDeleteAsync(Equipment entity)
    {
        if (await _dbContext.ReservationEquipment.AnyAsync(x => x.EquipmentId == entity.Id))
        {
            throw new ClientException(DeleteBlockedReasons.EquipmentInUse);
        }
    }

    private async Task EnsureNameIsUniqueAsync(Equipment entity)
    {
        entity.Name = entity.Name.Trim();

        if (await _dbContext.Equipment.AnyAsync(x => x.Name == entity.Name && x.Id != entity.Id))
        {
            throw new ClientException("Oprema s ovim nazivom već postoji.");
        }
    }

    private async Task EnsureQuantityCoversBookingsAsync(Equipment entity)
    {
        if (entity.Quantity >= _dbContext.Entry(entity).Property(x => x.Quantity).OriginalValue)
        {
            return;
        }

        var bookings = await _dbContext.ReservationEquipment
            .AsNoTracking()
            .Where(x => x.EquipmentId == entity.Id && ReservationStatuses.Active.Contains(x.Reservation.Status))
            .Select(x => new EquipmentBooking(x.EquipmentId, x.Quantity, x.Reservation.PickupAt, x.Reservation.ReturnAt))
            .ToListAsync();

        var booked = EquipmentAvailability.GetPeakBookedQuantity(bookings);

        if (entity.Quantity < booked)
        {
            throw new ClientException($"Količina ne može biti manja od {booked}, jer je toliko komada već rezervisano u istom periodu.");
        }
    }
}
