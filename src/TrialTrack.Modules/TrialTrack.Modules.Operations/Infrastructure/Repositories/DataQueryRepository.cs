using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Infrastructure.Repositories
{
	public class DataQueryRepository : IDataQueryRepository
	{
		private readonly OperationsDbContext _context;

		public DataQueryRepository(OperationsDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<DataQuery>> GetAllAsync()
		{
			return await _context.DataQueries
				.AsNoTracking()
				.OrderByDescending(q => q.RaisedDate)
				.ToListAsync();
		}

		public async Task<IEnumerable<DataQuery>> GetBySubjectIDAsync(int subjectId)
		{
			return await _context.DataQueries
				.AsNoTracking()
				.Where(q => q.SubjectID == subjectId)
				.OrderByDescending(q => q.RaisedDate)
				.ToListAsync();
		}

		public async Task<IEnumerable<DataQuery>> GetByVisitIDAsync(int visitId)
		{
			return await _context.DataQueries
				.AsNoTracking()
				.Where(q => q.VisitID == visitId)
				.OrderByDescending(q => q.RaisedDate)
				.ToListAsync();
		}

		public async Task<DataQuery?> GetByIdAsync(int id)
		{
			return await _context.DataQueries
				.AsNoTracking()
				.FirstOrDefaultAsync(q => q.Id == id);
		}

		public async Task<DataQuery> CreateAsync(DataQuery dataQuery)
		{
			_context.DataQueries.Add(dataQuery);
			await _context.SaveChangesAsync();
			return dataQuery;
		}

		public async Task<DataQuery> UpdateAsync(DataQuery dataQuery)
		{
			_context.DataQueries.Update(dataQuery);
			await _context.SaveChangesAsync();
			return dataQuery;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var dataQuery = await _context.DataQueries.FindAsync(id);
			if (dataQuery == null) return false;
			_context.DataQueries.Remove(dataQuery);
			await _context.SaveChangesAsync();
			return true;
		}
		// new — includes Visit for enriched response
		public async Task<IEnumerable<DataQuery>> GetAllWithVisitAsync()
			=> await _context.DataQueries
				.AsNoTracking()
				.Include(q => q.Visit)
				.OrderByDescending(q => q.RaisedDate)
				.ToListAsync();

		public async Task<DataQuery?> GetByIdWithVisitAsync(int id)
			=> await _context.DataQueries
				.AsNoTracking()
				.Include(q => q.Visit)
				.FirstOrDefaultAsync(q => q.Id == id);
	}
}
