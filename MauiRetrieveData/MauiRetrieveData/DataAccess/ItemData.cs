using SQLite;
using MauiRetrieveData.Model;

namespace MauiRetrieveData.DataAccess
{
    public class ItemData
    {
        SQLiteAsyncConnection database;

        async Task Init()
        {
            if (database is not null)
            {
                return;
            }
            database = new SQLiteAsyncConnection(DatabaseConstants.DatabasePath, DatabaseConstants.Flags);
            await database.CreateTableAsync<Item>();
        }

        public async Task<List<Item>> GetItemsAsync()
        {
            await Init();
            return await database.Table<Item>().ToListAsync();
        }

        public async Task<Item> GetItemAsync(int id)
        {
            await Init();
            return await database.Table<Item>().Where(i => i.ID == id).FirstOrDefaultAsync();
        }

        public async Task SaveItemAsync(Item item)
        {
            await Init();
            if (item.ID != 0)
            {
                await database.UpdateAsync(item);
            }
            else
            {
                await database.InsertAsync(item);
            }
        }
    }
}
