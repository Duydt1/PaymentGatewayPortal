using Azure.Core;
using NuGet.Protocol.Core.Types;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using System.Linq.Expressions;
using System.Security.Claims;

namespace PaymentGatewayPortal.Services
{
	public interface IBaseService<TEntity, TRequest>
		where TEntity : BaseEntity
		where TRequest : BaseRequest
	{
		Task<BaseApiResponse<IEnumerable<TEntity>>> GetAllAsync(
			BaseFilterRequest filter);
		Task<BaseApiResponse<List<TEntity>>> GetAllAsync();
		Task<BaseApiResponse<TEntity>> GetByIdAsync(Guid id);
		Task<BaseApiResponse<TEntity>> CreateAsync(TRequest request);
		Task<BaseApiResponse<IEnumerable<TEntity>>> CreateRangeAsync(IEnumerable<TRequest> requests);

		Task<BaseApiResponse<TEntity>> UpdateAsync(Guid id, TRequest request);
		Task<BaseApiResponse<bool>> DeleteAsync(Guid id);
		Task<BaseApiResponse<bool>> DeleteRangeAsync(IEnumerable<Guid> ids);
	}

	public abstract class BaseService<TEntity, TRequest>(IServiceProvider serviceProvider, ILogger<BaseService<TEntity, TRequest>> logger) : IBaseService<TEntity, TRequest>
		where TEntity : BaseEntity, new()
		where TRequest : BaseRequest, new()
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly ILogger<BaseService<TEntity, TRequest>> _logger = logger;

		protected abstract TEntity ConvertRequestToEntity(TRequest request, TEntity? existingEntity = null);

		public virtual async Task<BaseApiResponse<IEnumerable<TEntity>>> GetAllAsync(BaseFilterRequest filter)
		{
			var repository = _serviceProvider.GetRequiredService<IBaseRepository<TEntity>>();
			var (items, totalItems) = await repository.GetListAsync(filter);

			_logger.LogInformation("Fetched {Count} {EntityName}(s) with filter: {@Filter}", totalItems, typeof(TEntity).Name, filter);

			return new BaseApiResponse<IEnumerable<TEntity>>
			{
				Status = ApiStatus.Success.ToString(),
				Data = items,
				IsSuccess = totalItems > 0,
				TotalItems = totalItems
			};
		}

		public virtual async Task<BaseApiResponse<List<TEntity>>> GetAllAsync()
		{
			var repository = _serviceProvider.GetRequiredService<IBaseRepository<TEntity>>();
			var items = await repository.GetAllAsync();
			return new BaseApiResponse<List<TEntity>>
			{
				Status = items.Count > 0 ? ApiStatus.Success.ToString() : ApiStatus.Error.ToString(),
				Data = items,
				IsSuccess = items.Count > 0,
				TotalItems = items.Count
			};
		}

		public virtual async Task<BaseApiResponse<TEntity>> GetByIdAsync(Guid id)
		{
			var result = new BaseApiResponse<TEntity>();
			var repository = _serviceProvider.GetService<IBaseRepository<TEntity>>();
			var entity = await repository.GetByIdAsync(id);
			if (entity == null)
			{
				_logger.LogWarning("{EntityName} not found with ID: {Id}", typeof(TEntity).Name, id);

				result.Status = ApiStatus.NotFound.ToString();
				result.Message = $"{nameof(TEntity)} not found with ID: {id}";
				return result;
			}
			_logger.LogInformation("Fetched {EntityName} with ID: {Id}", typeof(TEntity).Name, id);

			result.Data = entity;
			return result;
		}

		public virtual async Task<BaseApiResponse<TEntity>> CreateAsync(TRequest request)
		{
			var result = new BaseApiResponse<TEntity>();
			try
			{
				// Convert TRequest to TEntity
				var entity = ConvertRequestToEntity(request);
				var repository = _serviceProvider.GetService<IBaseRepository<TEntity>>();
				await repository.CreateAsync(entity);

				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
				result.Data = entity;

				_logger.LogInformation("Created new {EntityName} with ID: {Id}", typeof(TEntity).Name, entity.Id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating {EntityName}: {Error}", typeof(TEntity).Name, ex.Message);
				result.Status = ApiStatus.Error.ToString();
				result.Message = ex.Message;
			}
			return result;
		}

		public virtual async Task<BaseApiResponse<IEnumerable<TEntity>>> CreateRangeAsync(IEnumerable<TRequest> requests)
		{
			var result = new BaseApiResponse<IEnumerable<TEntity>>();
			try
			{
				// Convert TRequest to TEntity
				var entities = new List<TEntity>();
				foreach (var item in requests)
				{
					var entity = ConvertRequestToEntity(item);
					entity.CreatedDate = DateTime.UtcNow;
					entity.UpdatedDate = DateTime.UtcNow;
					entities.Add(entity);
				}
				var repository = _serviceProvider.GetService<IBaseRepository<TEntity>>();
				await repository.CreateRangeAsync(entities);

				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
				result.Data = entities;
				_logger.LogInformation("Created {Count} new {EntityName}(s)", entities.Count, typeof(TEntity).Name);

			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating range of {EntityName}: {Error}", typeof(TEntity).Name, ex.Message);
				result.Status = ApiStatus.Error.ToString();
				result.Message = ex.Message;
			}
			return result;
		}


		public virtual async Task<BaseApiResponse<TEntity>> UpdateAsync(Guid id, TRequest request)
		{
			var result = new BaseApiResponse<TEntity>();
			try
			{
				var repository = _serviceProvider.GetService<IBaseRepository<TEntity>>();
				// Fetch existing entity
				if (id == Guid.Empty)
				{
					result.Status = ApiStatus.NotFound.ToString();
					result.Message = $"Entity Id cannot be empty.";
					_logger.LogWarning("Update failed for {EntityName}: Empty ID", typeof(TEntity).Name);
					return result;
				}

				var existingEntity = await repository.GetByIdAsync(id);
				if (existingEntity == null)
				{
					result.Status = ApiStatus.NotFound.ToString();
					result.Message = $"{nameof(TEntity)} not found with ID: {id}";
					_logger.LogWarning("Update failed: {EntityName} with ID {Id} not found", typeof(TEntity).Name, id);
					return result;
				}

				// Update fields from request
				var updatedEntity = ConvertRequestToEntity(request, existingEntity);
				await repository.UpdateAsync(updatedEntity);
				result.IsSuccess = true;
				result.Status = ApiStatus.Success.ToString();
				result.Data = updatedEntity;
				_logger.LogInformation("Updated {EntityName} with ID: {Id}", typeof(TEntity).Name, id);

			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error updating {EntityName} with ID {Id}: {Error}", typeof(TEntity).Name, id, ex.Message);
				result.Status = ApiStatus.Error.ToString();
				result.Message = ex.Message;
			}
			return result;
		}

		public virtual async Task<BaseApiResponse<bool>> DeleteAsync(Guid id)
		{
			var result = new BaseApiResponse<bool>();
			try
			{
				var repository = _serviceProvider.GetService<IBaseRepository<TEntity>>();
				await repository.DeleteAsync(id);
				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
				_logger.LogInformation("Deleted {EntityName} with ID: {Id}", typeof(TEntity).Name, id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error deleting {EntityName} with ID {Id}: {Error}", typeof(TEntity).Name, id, ex.Message);
				result.Message += ex.Message;
				result.Status = ApiStatus.Error.ToString();
			}

			return result;
		}

		public virtual async Task<BaseApiResponse<bool>> DeleteRangeAsync(IEnumerable<Guid> ids)
		{
			var result = new BaseApiResponse<bool>();
			try
			{
				var repository = _serviceProvider.GetService<IBaseRepository<TEntity>>();
				await repository.DeleteRangeAsync(ids);
				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
				_logger.LogInformation("Deleted {Count} {EntityName}(s)", ids.Count(), typeof(TEntity).Name);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error deleting range of {EntityName}: {Error}", typeof(TEntity).Name, ex.Message);
				result.Message += ex.Message;
				result.Status = ApiStatus.Error.ToString();
			}

			return result;
		}
	}

}
