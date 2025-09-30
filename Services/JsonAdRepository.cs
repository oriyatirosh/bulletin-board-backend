using BulletinBoardApi.Models;

namespace BulletinBoardApi.Services
{
    public class JsonAdRepository : IAdRepository
    {
        private readonly string _path;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public JsonAdRepository(string path)
        {
            _path = path;
            if (!File.Exists(_path)) File.WriteAllText(_path, "[]");
        }

        private async Task<List<Ad>> ReadAllAsync()
        {
            await _lock.WaitAsync();
            try
            {
                var txt = await File.ReadAllTextAsync(_path);
                return System.Text.Json.JsonSerializer.Deserialize<List<Ad>>(txt) ?? new();
            }
            finally { _lock.Release(); }
        }

        private async Task WriteAllAsync(List<Ad> ads)
        {
            await _lock.WaitAsync();
            try
            {
                var txt = System.Text.Json.JsonSerializer.Serialize(ads, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(_path, txt);
            }
            finally { _lock.Release(); }
        }

        public async Task<IEnumerable<Ad>> GetAllAsync() => await ReadAllAsync();
        public async Task<Ad?> GetByIdAsync(Guid id) => (await ReadAllAsync()).FirstOrDefault(a => a.Id == id);
        public async Task AddAsync(Ad ad) { var list = await ReadAllAsync(); list.Add(ad); await WriteAllAsync(list); }
        public async Task UpdateAsync(Ad ad) { var list = await ReadAllAsync(); var idx = list.FindIndex(a => a.Id == ad.Id); if (idx >= 0) { list[idx] = ad; await WriteAllAsync(list); } }
        public async Task DeleteAsync(Guid id) { var list = await ReadAllAsync(); list.RemoveAll(a => a.Id == id); await WriteAllAsync(list); }
    }
}
