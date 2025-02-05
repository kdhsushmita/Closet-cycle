using ClosetCycle.Models.Authentication;
using ClosetCycle.Models.OrderModel;
using ClosetCycle.Models.ProductModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.Data
{
    public class DbConfig
    {
        private readonly SQLiteAsyncConnection _Connection;

        public DbConfig()
        {
            var dbPath = GetDatabasePath();
            _Connection = new SQLiteAsyncConnection(dbPath, SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.SharedCache);
        }

        private string GetDatabasePath()
        {
#if WINDOWS
            return Path.Combine("F:\\Databases", "Closetcycle.db3");
#elif ANDROID
            var downloadPath = Path.Combine(Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads).AbsolutePath, "Closetcycle.db3");
            return downloadPath;
#else
            throw new InvalidOperationException("Unsupported platform");
#endif
        }

        public SQLiteAsyncConnection GetConnection()
        {
            return _Connection;
        }

        public async Task InitializeDatabaseAsync()
        {
            await _Connection.CreateTableAsync<User>();
            await _Connection.CreateTableAsync<Product>();
            await _Connection.CreateTableAsync<Order>();
            //await _Connection.CreateTableAsync<CategoryModel>();
            await _Connection.CreateTableAsync<FavoriteModel>();
        }

    }
}
