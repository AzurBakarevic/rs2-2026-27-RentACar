using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using RentACar.Model.Exceptions;
using RentACar.Model.Requests;
using RentACar.Model.Responses;
using RentACar.Model.SearchObjects;
using RentACar.Services.Database;
using RentACar.Services.Helpers;
using RentACar.Services.Interfaces;

namespace RentACar.Services.Implementations;

public class RoleService
    : BaseCRUDService<Role, RoleResponse, RoleSearchObject, RoleInsertRequest, RoleUpdateRequest>, IRoleService
{
    public RoleService(
        RentACarDbContext dbContext,
        IMapper mapper,
        IValidator<RoleInsertRequest> insertValidator,
        IValidator<RoleUpdateRequest> updateValidator) : base(dbContext, mapper, insertValidator, updateValidator)
    {
    }

    protected override IQueryable<Role> ApplyFilters(IQueryable<Role> query, RoleSearchObject search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(x => x.Name.Contains(search.Name));
        }

        return query;
    }

    protected override IQueryable<Role> ApplyOrdering(IQueryable<Role> query) => query.OrderBy(x => x.Name);

    protected override Task BeforeInsertAsync(RoleInsertRequest request, Role entity) => EnsureNameIsUniqueAsync(entity);

    protected override async Task BeforeUpdateAsync(RoleUpdateRequest request, Role entity)
    {
        EnsureNotSystemRole(_dbContext.Entry(entity).Property(x => x.Name).OriginalValue);

        await EnsureNameIsUniqueAsync(entity);
    }

    protected override async Task BeforeDeleteAsync(Role entity)
    {
        EnsureNotSystemRole(entity.Name);

        if (await _dbContext.Users.AnyAsync(x => x.RoleId == entity.Id))
        {
            throw new ClientException(DeleteBlockedReasons.RoleInUse);
        }
    }

    private static void EnsureNotSystemRole(string name)
    {
        if (SystemRoles.Names.Contains(name))
        {
            throw new ClientException(SystemRoles.LockedReason);
        }
    }

    private async Task EnsureNameIsUniqueAsync(Role entity)
    {
        entity.Name = entity.Name.Trim();

        if (await _dbContext.Roles.AnyAsync(x => x.Name == entity.Name && x.Id != entity.Id))
        {
            throw new ClientException("Uloga s ovim nazivom već postoji.");
        }
    }
}
