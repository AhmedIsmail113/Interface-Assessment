using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Payroll.Application.Contracts;
using Payroll.Domain.Common;

namespace Payroll.Api.OData
{
    public abstract class ModifiableEntityODataController<TEntity, TDto>(IRepository<TEntity> repository, ILogger logger) : ODataController
        where TEntity : ModifiableEntity
        where TDto : class
    {
        protected readonly IRepository<TEntity> Repository = repository;
        protected readonly ILogger Logger = logger;

        [HttpGet]
        [EnableQuery]
        public virtual IQueryable<TEntity> Get()
        {
            Logger.LogInformation("Fetching {Entity} with OData query.", typeof(TEntity).Name);
            return Repository.GetAll();
        }

        [HttpGet("{id}")]
        [EnableQuery]
        public virtual async Task<IActionResult> Get(Guid id)
        {
            Logger.LogInformation("Fetching {Entity} with Id: {Id}.", typeof(TEntity).Name, id);

            TEntity? entity = await Repository.GetByIdAsync(id);

            if (entity is null || entity.IsDeleted)
            {
                Logger.LogWarning("{Entity} with Id {Id} not found.", typeof(TEntity).Name, id);
                return NotFound($"{typeof(TEntity).Name} with Id '{id}' was not found.");
            }

            return Ok(entity);
        }
    }
}
