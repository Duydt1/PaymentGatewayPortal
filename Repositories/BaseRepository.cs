using Azure.Core;
using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using System.Linq.Expressions;

namespace PaymentGatewayPortal.Repositories
{
	public interface IBaseRepository<T> where T : BaseEntity
	{
		Task<(IEnumerable<T> Items, int TotalItems)> GetListAsync(BaseFilterRequest filterRequest);
		Task<T?> GetByIdAsync(Guid id);
		Task<List<T>> GetAllAsync();
		Task<T> CreateAsync(T entity);
		Task<IEnumerable<T>> CreateRangeAsync(IEnumerable<T> entities);
		Task<T> UpdateAsync(T entity);
		Task<IEnumerable<T>> UpdateRangeAsync(IEnumerable<T> entities);
		Task DeleteAsync(Guid id);
		Task DeleteRangeAsync(IEnumerable<Guid> ids);
	}
	public class BaseRepository<T>(PaymentGatewayDbContext context) : IBaseRepository<T> where T : BaseEntity
	{
		private readonly PaymentGatewayDbContext _context = context;
		private readonly DbSet<T> _dbSet = context.Set<T>();

		public async Task<(IEnumerable<T> Items, int TotalItems)> GetListAsync(BaseFilterRequest filterRequest)
		{
			IQueryable<T> query = _dbSet;

			query = ApplyFilter(query, filterRequest);

			var totalItems = await query.CountAsync();

			var items = await query
				.OrderByDescending(e => e.CreatedDate)
				.Skip((filterRequest.Page - 1) * filterRequest.PageSize)
				.Take(filterRequest.PageSize)
				.ToListAsync();

			return (items, totalItems);
		}

		protected virtual IQueryable<T> ApplyFilter(IQueryable<T> query, BaseFilterRequest filterRequest)
		{
			if (filterRequest.OwnerId != null)
			{
				query = query.Where(e => e.OwnerId == filterRequest.OwnerId);
			}

			return query;
		}

		public async Task<List<T>> GetAllAsync()
		{
			return await _dbSet.ToListAsync();
		}
		public async Task<T?> GetByIdAsync(Guid id)
		{
			return await _dbSet.FindAsync(id);
		}

		public async Task<T> CreateAsync(T entity)
		{
			try
			{
				entity.CreatedDate = DateTime.UtcNow;
				entity.UpdatedDate = DateTime.UtcNow;
				await _dbSet.AddAsync(entity);
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException ex)
			{
				throw new InvalidOperationException($"Failed to create entity with Id {entity.Id}.", ex);
			}

			return entity;
		}

		public async Task<IEnumerable<T>> CreateRangeAsync(IEnumerable<T> entities)
		{
			try
			{
				await _dbSet.AddRangeAsync(entities);
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException ex)
			{
				throw new InvalidOperationException($"Failed to create entitys.", ex);
			}

			return entities;
		}

		public async Task<T> UpdateAsync(T entity)
		{
			try
			{
				entity.UpdatedDate = DateTime.UtcNow;
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException ex)
			{
				throw new InvalidOperationException($"Failed to update entity with Id {entity.Id}.", ex);
			}

			return entity;
		}
		public async Task<IEnumerable<T>> UpdateRangeAsync(IEnumerable<T> entities)
		{
			try
			{
				foreach (var entity in entities)
				{
					_dbSet.Attach(entity);
					_context.Entry(entity).State = EntityState.Modified;

					entity.UpdatedDate = DateTime.UtcNow;
				}

				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException ex)
			{
				throw new InvalidOperationException($"Failed to update entities:", ex);
			}

			return entities;
		}

		public async Task DeleteAsync(Guid id)
		{
			var entity = await _dbSet.FindAsync(id);
			if (entity == null)
			{
				throw new KeyNotFoundException($"{nameof(entity)} with Id {id} not found.");
			}

			_dbSet.Remove(entity);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteRangeAsync(IEnumerable<Guid> ids)
		{
			if (ids == null || !ids.Any())
			{
				throw new ArgumentException("The list of IDs to delete cannot be null or empty.");
			}

			// Fetch entities that match the IDs
			var entities = await _dbSet.Where(entity => ids.Contains(entity.Id)).ToListAsync();

			if (entities.Count == 0)
			{
				throw new KeyNotFoundException("No entities found for the provided IDs.");
			}

			// Remove entities from DbSet
			_dbSet.RemoveRange(entities);

			// Save changes to database
			await _context.SaveChangesAsync();
		}

	}
}
