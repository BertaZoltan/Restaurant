using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess.Services
{
    public interface ITablesService
    {
        Task AddAsync(Table table);
        Task UpdateAsync(Table table);
        Task DeleteAsync(int id);

        Task<IReadOnlyCollection<Table>> GetAllTablesAsync();

        Task<Table> GetTableByIdAsync(int id);

        Task<Table> GetTableByTableCodeAsync(string tableCode);

        Task<IReadOnlyCollection<TableSession>> GetTableSessionsByTableAsync(int id);
        Task<TableSession> GetCurrentTableSessionByTableIdAsync(int id);

        Task OpenTableAsync(int tableId);

        Task CloseTableAsync(int tableId);
    }
}
