using System.Linq.Expressions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TheirVoiceServer.Entities;

namespace TheirVoiceServer.Services;

public class DBService
{
    private readonly TheirVoiceServerContext _db;

    public DBService(TheirVoiceServerContext db) 
        => _db = db;

    #region Table accessors

    public IQueryable<Language> Languages => _db.Languages;
    public IQueryable<MetaEntry> Meta => _db.Meta;
    public IQueryable<Prompt> Prompts => _db.Prompts;
    public IQueryable<PromptLoc> PromptLocs => _db.PromptLocs;
    public IQueryable<PromptTestLogging> PromptTestLoggings => _db.PromptTestLoggings;

    #endregion

    #region CRUD

    public T? Find<T>(object pk) where T : class
        => _db.Find<T>(pk);

    public T? Find<T>(Expression<Func<T, bool>> predicate) where T : class
        => _db.Set<T>().FirstOrDefault(predicate);

    public async Task InsertAsync<T>(T obj) where T : class
    {
        _db.Add(obj);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync<T>(T obj) where T : class
    {
        _db.Update(obj);
        await _db.SaveChangesAsync();
    }

    // Loads the existing record by PK, updates its values in place, or inserts if absent.
    public async Task UpsertAsync<T, TKey>(T obj, TKey pk) where T : class
    {
        var existing = _db.Find<T>(pk!);
        if (existing != null)
            _db.Entry(existing).CurrentValues.SetValues(obj);
        else
            _db.Add(obj);
        await _db.SaveChangesAsync();
    }

    public async Task UpsertMetaAsync(string key, string? value)
    {
        var existing = await _db.Meta.FindAsync(key);
        if (existing != null)
            existing.Value = value;
        else
            _db.Meta.Add(new MetaEntry { Key = key, Value = value });
        await _db.SaveChangesAsync();
    }

    #endregion

    #region Prompt queries

    public IQueryable<Prompt> GetSystemPrompts()
        => Prompts.Where(p => p.Name.StartsWith('_'));

    public bool LangHasAllSystemPrompts(int langId)
    {
        var systemPromptIds = Prompts
            .Where(p => p.Name.StartsWith('_'))
            .Select(p => p.Id)
            .ToHashSet();

        if (systemPromptIds.Count == 0)
            return true;

        return systemPromptIds.All(id =>
            PromptLocs.Any(pl 
                => pl.LangId == langId 
                && pl.PromptId == id 
                && pl.Available));
    }

    public IEnumerable<Language> GetLanguagesWithAvailablePromptLocs()
    {
        var systemPromptIds = Prompts
            .Where(p => p.Name.StartsWith('_'))
            .Select(p => p.Id)
            .ToHashSet();

        var availableByLang = PromptLocs
            .Where(pl => pl.Available)
            .Select(pl => new { pl.LangId, pl.PromptId })
            .ToList();

        var validNonSystemIds = Prompts
            .Where(p => p.ActiveIfAvailable && !p.Name.StartsWith('_'))
            .Select(p => p.Id)
            .ToHashSet();

        return Languages.ToList().Where(l =>
        {
            var covered = availableByLang
                .Where(pl => pl.LangId == l.Id)
                .Select(pl => pl.PromptId)
                .ToHashSet();
            return systemPromptIds.All(id => covered.Contains(id))
                && validNonSystemIds.Any(id => covered.Contains(id));
        });
    }

    public IEnumerable<Prompt> GetReadyToUseNonSystemPromptsInLanguage(int langId)
    {
        var availableIds = PromptLocs
            .Where(pl 
                => pl.LangId == langId 
                && pl.Available)
            .Select(pl => pl.PromptId)
            .ToHashSet();

        return Prompts
            .Where(p 
                => p.ActiveIfAvailable 
                && !p.Name.StartsWith('_') 
                && availableIds.Contains(p.Id))
            .ToList();
    }

    public string GetPromptLocText(int promptId, int langId)
    {
        return PromptLocs
            .Where(pl 
                => pl.PromptId == promptId 
                && pl.LangId == langId 
                && pl.Available)
            .Select(pl => pl.Text)
            .FirstOrDefault()
            ?? $"PromptLoc not found for prompt {promptId} in language {langId}.";
    }

    #endregion

    #region PromptTestLogging

    public bool NeedsToLogFull(int promptId, int langId)
        => PromptTestLoggings
            .Any(ptl
                => ptl.PromptId == promptId 
                && ptl.LangId == langId 
                && ptl.FullLogNextTime);

    public async Task ToggleNeedToLogFullAsync(PromptTestLogging promptTestLogging)
    {
        promptTestLogging.FullLogNextTime = !promptTestLogging.FullLogNextTime;
        _db.Update(promptTestLogging);
        await _db.SaveChangesAsync();
    }

    #endregion

    #region Backup

    // Uses SQLite VACUUM INTO for a clean, live-safe copy.
    public bool BackUpDB(string destinationDir)
    {
        try
        {
            var conn = (SqliteConnection)_db.Database.GetDbConnection();
            var dbPath = Path.GetFullPath(conn.DataSource);
            if (!File.Exists(dbPath))
                return false;

            Directory.CreateDirectory(destinationDir);
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var destPath = Path.Combine(destinationDir, $"{Path.GetFileNameWithoutExtension(dbPath)}_{timestamp}.db");

            _db.Database.OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"VACUUM INTO '{destPath.Replace("'", "''")}';";
            cmd.ExecuteNonQuery();
            return true;
        }
        catch
        {
            return false;
        }
    }

    #endregion
}