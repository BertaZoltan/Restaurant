using Microsoft.EntityFrameworkCore;
using Restaurant.DataAccess.Exceptions;
using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess.Services
{
    internal class TablesService : ITablesService
    {

        private readonly RestaurantDbContext _context;

        public TablesService(RestaurantDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Table table)
        {
            try
            {
                await _context.Tables.AddAsync(table);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new SaveFailedException("Failed to create table.", ex);
            }
        }

        public async Task CloseTableAsync(int tableId)
        {
            var session = await GetCurrentTableSessionByTableIdAsync(tableId);

            var hasUnfinishedOrders = session.Orders.Any(o => o.Status != OrderStatus.Served && o.Status != OrderStatus.Rejected);

            if (hasUnfinishedOrders)
            {
                throw new InvalidOperationException("Cannot close the table with unfinished orders.");
            }

            session.ClosedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var table = await GetTableByIdAsync(id);

            var hasOpenSession = await _context.TableSessions
                .AnyAsync(ts => ts.TableId == id && !ts.ClosedAt.HasValue);

            if (hasOpenSession)
            {
                throw new InvalidOperationException("Cannot delete a table with an active open session.");
            }

            table.DeletedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new SaveFailedException("Failed to delete table.", ex);
            }
        }

        public async Task<IReadOnlyCollection<Table>> GetAllTablesAsync()
        {
            return await _context.Tables.Where(t => !t.DeletedAt.HasValue).ToListAsync();
        }

        public async Task<TableSession> GetCurrentTableSessionByTableIdAsync(int id)
        {
            var session = await _context.TableSessions.FirstOrDefaultAsync(ts => ts.TableId == id && !ts.ClosedAt.HasValue);

            if (session is null)
            {
                throw new EntityNotFoundException(nameof(TableSession));
            }

            return session;
        }

        public async Task<Table> GetTableByIdAsync(int id)
        {
            var table = await _context.Tables.FirstOrDefaultAsync(t => t.Id == id && !t.DeletedAt.HasValue);

            if (table is null)
            {
                throw new EntityNotFoundException(nameof(Table));
            }

            return table;
        }

        public async Task<Table> GetTableByTableCodeAsync(string tableCode)
        {
            var table = await _context.Tables.FirstOrDefaultAsync(t => t.TableCode == tableCode && !t.DeletedAt.HasValue);

            if (table is null)
            {
                throw new EntityNotFoundException(nameof(Table));
            }

            return table;
        }

        public async Task<IReadOnlyCollection<TableSession>> GetTableSessionsByTableAsync(int id)
        {
            await GetTableByIdAsync(id);

            return await _context.TableSessions
                .Where(ts => ts.TableId == id)
                .OrderByDescending(ts => ts.OpenedAt)
                .ToListAsync();
        }

        public async Task OpenTableAsync(int tableId)
        {
            await GetTableByIdAsync(tableId);

            var isAlreadyOpen = await _context.TableSessions
                .AnyAsync(ts => ts.TableId == tableId && !ts.ClosedAt.HasValue);

            if (isAlreadyOpen)
            {
                throw new InvalidOperationException("The table is already open.");
            }

            var newSession = new TableSession
            {
                TableId = tableId,
                OpenedAt = DateTime.UtcNow
            };

            await _context.TableSessions.AddAsync(newSession);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Table table)
        {
            var existingTable = await GetTableByIdAsync(table.Id);

            existingTable.Name = table.Name;
            existingTable.TableCode = table.TableCode;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new SaveFailedException("Failed to update table.", ex);
            }
        }
    }
}
