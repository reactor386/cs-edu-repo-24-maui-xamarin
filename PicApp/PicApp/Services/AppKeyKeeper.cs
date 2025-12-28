//-
using System;
using System.Text.Json;


namespace PicApp.Services;

/// <summary>
/// Класс для работы с Preferences и Secure Storage
/// </summary>
public static class AppKeyKeeper
{
    // Microsoft.Maui.Storage.Preferences
    // Microsoft.Maui.Storage.SecureStorage

    // the Preferences.Default.Set method is used to store simple data types
    //  in key-value pairs. It does not directly support storing complex objects.
    //  However, you can store complex objects by serializing them
    //  into a string format, such as JSON, and then saving that string to preferences

    // Be aware! System.Text.Json only serializes public properties, not fields, by default

    // Preferences vs Secure Storage:
    // Preferences do not provide encryption, so they should not be used
    //  for storing sensitive information such as passwords or authentication tokens.
    //  Instead, they are ideal for configuration settings
    //  and general application data that do not require high security

    private static readonly JsonSerializerOptions _jsonOptions
        = new() { WriteIndented = false };


    /// <summary>
    /// Чтение экземпляра объекта указанного типа из словаря Preferences
    /// </summary>
    internal static T ReadObjectFromPreferences<T>() where T : notnull, new()
    {
        // string keyName = nameof(T);
        string keyName = typeof(T).Name;

        // set default
        T userObject = new();

        // Serialize the object to a JSON string
        string jsonDefaultUserObject = JsonSerializer.Serialize(userObject, _jsonOptions);

        // проверяем, есть ли в словаре значение
        if (Preferences.Default.ContainsKey(keyName))
        {
            // читаем, если есть
            string jsonUserObject = Preferences.Default.Get(keyName, jsonDefaultUserObject);

            // Deserialize the object from a JSON string
            userObject = JsonSerializer.Deserialize<T>(jsonUserObject) ?? userObject;
        }
        else
        {
            // добавляем, если нет
            Preferences.Default.Set(keyName, jsonDefaultUserObject);
        }

        return userObject;
    }


    /// <summary>
    /// Запись текущего состояния объекта указанного типа в словарь Preferences
    /// </summary>
    internal static void WriteObjectToPreferences<T>(T userObject) where T : notnull, new()
    {
        // string keyName = nameof(T);
        string keyName = typeof(T).Name;

        // Serialize the object to a JSON string
        string jsonUserObject = JsonSerializer.Serialize(userObject, _jsonOptions);

        // записываем значение
        Preferences.Default.Set(keyName, jsonUserObject);
    }


    /// <summary>
    /// Очистка словаря Preferences от объекта указанного типа
    /// </summary>
    internal static async Task ClearPreferencesFromObject<T>() where T : notnull, new()
    {
        // string keyName = nameof(T);
        string keyName = typeof(T).Name;

        // Preferences is not designed to be iterated through

        if (Preferences.Default.ContainsKey(keyName))
            Preferences.Default.Remove(keyName);

        // string jsonUserObject = await Preferences.Default.GetAsync(keyName)?? string.Empty;
        // System.Diagnostics.Debug.WriteLine($"jsonUserObject: [{jsonUserObject}]");

        // must have to get proper result on Android
        await Task.Delay(100);
    }


    /// <summary>
    /// Очистка словаря Preferences от всех ключей
    /// </summary>
    internal static async Task ClearAllPreferences()
    {
        Preferences.Default.Clear();

        // must have to get proper result on Android
        await Task.Delay(100);
    }


    /// <summary>
    /// Чтение экземпляра объекта указанного типа из словаря SecureStorage
    /// </summary>
    internal static async Task<T> ReadObjectFromSecureStorage<T>() where T : notnull, new()
    {
        // string keyName = nameof(T);
        string keyName = typeof(T).Name;

        // set default
        T userObject = new();

        // Serialize the object to a JSON string
        string jsonDefaultUserObject = JsonSerializer.Serialize(userObject, _jsonOptions);

        // проверяем, есть ли в словаре значение
        // the SecureStorage API does not have a built-in ContainsKey method

        // читаем, если есть
        string jsonUserObject = await SecureStorage.Default.GetAsync(keyName)?? string.Empty;

        if (!string.IsNullOrWhiteSpace(jsonUserObject))
        {
            // Deserialize the object from a JSON string
            userObject = JsonSerializer.Deserialize<T>(jsonUserObject) ?? userObject;
        }
        else
        {
            // добавляем, если нет
            await SecureStorage.Default.SetAsync(keyName, jsonDefaultUserObject);
        }

        return userObject;
    }


    /// <summary>
    /// Запись текущего состояния объекта указанного типа в словарь SecureStorage
    /// </summary>
    internal static async Task WriteObjectToSecureStorage<T>(T userObject) where T : notnull, new()
    {
        // string keyName = nameof(T);
        string keyName = typeof(T).Name;

        // Serialize the object to a JSON string
        string jsonUserObject = JsonSerializer.Serialize(userObject, _jsonOptions);

        // записываем значение
        await SecureStorage.Default.SetAsync(keyName, jsonUserObject);
    }


    /// <summary>
    /// Очистка словаря SecureStorage от объекта указанного типа
    /// </summary>
    internal static async Task ClearSecureStorageFromObject<T>() where T : notnull, new()
    {
        // string keyName = nameof(T);
        string keyName = typeof(T).Name;

        // unlike .GetAsync() and .SetAsync(), the .Remove() method is synchronous

        // returns a boolean indicating if the key/value pair was found and removed
        // bool wasFoundAndRemoved = SecureStorage.Default.Remove(keyName);

        SecureStorage.Default.Remove(keyName);

        // string jsonUserObject = await SecureStorage.Default.GetAsync(keyName)?? string.Empty;
        // System.Diagnostics.Debug.WriteLine($"jsonUserObject: [{jsonUserObject}]");

        // must have to get proper result on Android
        await Task.Delay(100);
    }


    /// <summary>
    /// Очистка словаря SecureStorage от всех ключей
    /// </summary>
    internal static async Task ClearAllSecureStorage()
    {
        SecureStorage.Default.RemoveAll();

        // must have to get proper result on Android
        await Task.Delay(100);
    }
}
