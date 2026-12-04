using PoznejHrademMaui.Components;
using PoznejHrademMaui.Models;
using SQLite;

namespace PoznejHrademMaui.DataManager
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db;
        private readonly SemaphoreSlim _lock = new(1, 1);

        private async Task<SQLiteAsyncConnection> GetDbAsync()
        {
            if (_db is not null) return _db;
            await _lock.WaitAsync();
            try
            {
                if (_db is not null) return _db;
                var db = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "ScannedCodes.db"));
                await db.CreateTableAsync<ScannedCode>();
                if (await db.Table<ScannedCode>().CountAsync() == 0)
                    for (int i = 0; i < EnigmaKeys.Words.Length; i++)
                        await db.InsertAsync(new ScannedCode { Id = i + 1, QRCodeText = EnigmaKeys.Words[i] });
                _db = db;
                return db;
            }
            finally { _lock.Release(); }
        }

        public async Task<List<ScannedCode>> GetScannedCodesAsync() =>
            await (await GetDbAsync()).Table<ScannedCode>().ToListAsync();

        public async Task<ScannedCode> GetScannedCodesAsync(string qrCodeText) =>
            await (await GetDbAsync()).Table<ScannedCode>().Where(c => c.QRCodeText == qrCodeText).FirstOrDefaultAsync();

        public async Task<int> UpdateScannedCodeAsync(ScannedCode code)
        {
            code.IsScanned = true;
            return await (await GetDbAsync()).UpdateAsync(code);
        }
    }
}
