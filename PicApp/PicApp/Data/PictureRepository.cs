//-
using System;
using System.Threading.Tasks;
using SQLite;


namespace PicApp.Data;

/// <summary>
/// Repository for an one table database
/// </summary>
/// <typeparam name="TEntity">Entity type</typeparam>
public class PictureRepository<TEntity> where TEntity : IPictureEntity, new()
{
    // Асинхронное подключение к Базе данных
    private SQLiteAsyncConnection _dbConnection;


    public PictureRepository(string databasePath)
    {
        // Создаем подключение в методе-конструкторе
        _dbConnection = new SQLiteAsyncConnection(databasePath);
    }


    /// <summary>
    /// Проверяем на наличие таблицы и создаем в случае необходимости
    /// </summary>
    public async Task InitDatabase()
    {
        // _dbConnection.CreateTableAsync<TEntity>().Wait(); // ensure the table exists
        await _dbConnection.CreateTableAsync<TEntity>();
    }


    /// <summary>
    /// Получение всех записей
    /// </summary>
    public async Task<TEntity[]> GetItems()
    {
        return await _dbConnection.Table<TEntity>().ToArrayAsync();
    }


    /// <summary>
    /// Поиск записи по идентификатору
    /// </summary>
    public async Task<TEntity> GetItem(int id)
    {
        return await _dbConnection.GetAsync<TEntity>(id);
    }


    /// <summary>
    /// Поиск записи по значению
    /// </summary>
    public async Task<TEntity> GetItem(string path)
    {
        return await _dbConnection.GetAsync<TEntity>(x => x.PicturePath == path);
    }


    /// <summary>
    /// Удаление записи
    /// </summary>
    public async Task<int> DeleteItem(TEntity item)
    {
        return await _dbConnection.DeleteAsync(item);
    }


    /// <summary>
    /// Добавление записи
    /// </summary>
    public async Task<int> AddItem(TEntity item)
    {
        return await _dbConnection.InsertAsync(item);
    }


    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<int> UpdateItem(TEntity item)
    {
        return await _dbConnection.UpdateAsync(item);
    }
}
