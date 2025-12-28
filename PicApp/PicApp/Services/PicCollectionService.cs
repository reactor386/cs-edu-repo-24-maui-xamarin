//-
using System;
using System.Collections.ObjectModel;

using PicApp.Models;
using PicApp.Data;


namespace PicApp.Services;

/// <summary>
/// Класс для обеспечения актуального состояния между файлами,
///  списком изображений и данными в базе
/// </summary>
public static class PicCollectionService
{

    /// <summary>
    /// Чтение в PicCollection данных об изображениях
    ///  по данным имеющихся файлов и базе данных связанных с файлами
    /// </summary>
    internal static async Task UpdateList(ObservableCollection<PicItem> PicCollection)
    {
        string directoryPath = string.Empty;

        if (DeviceInfo.Platform == DevicePlatform.WinUI)
        {
            directoryPath = @"C:\TEMP";
        }
        else if (DeviceInfo.Platform == DevicePlatform.Android)
        {
            // ask for permissions in runtime

            if (await AndroidLimitedFileService.GetPermissionAllowed())
                directoryPath = @"storage/emulated/0/Pictures";
        }

        if (!string.IsNullOrWhiteSpace(directoryPath) && Path.Exists(directoryPath))
        {
            // загрузка данных из базы
            PictureEntity[] picturesFromDb = await App.PicRepo.GetItems();

            // search images including subdirectories
            string[] allImgFiles = AndroidLimitedFileService.GetFiles(
                directoryPath, "*.jpg|*.png|*.bmp", SearchOption.AllDirectories);

            // актуализируем данные, полученные из базы
            for (int i = picturesFromDb.Length - 1; i >= 0; i--)
            {
                PictureEntity itm = picturesFromDb[i];

                // в ходе переименования файлов может оказаться,
                //  что данные относятся к прежнему файлу
                // удаляем такие записи
                if (PicCollection.Any(x =>
                    x.PicturePath == itm.PicturePath && x.Id != itm.Id))
                {
                    itm.PicturePath = string.Empty;
                }

                string filePath = itm.PicturePath;

                // находим записи в базе, которые относятся к удаленным файлам
                if (!string.IsNullOrWhiteSpace(filePath)
                    && !allImgFiles.Contains(filePath, StringComparer.OrdinalIgnoreCase))
                {
                    itm.PicturePath = string.Empty;
                }

                if (string.IsNullOrWhiteSpace(itm.PicturePath))
                {
                    await App.PicRepo.DeleteItem(itm);
                }
            }

            // очищаем список от устаревших записей
            picturesFromDb = picturesFromDb.Where(x => !string.IsNullOrWhiteSpace(x.PicturePath)).ToArray();

            // ObservableCollection
            // сразу обновляем связанный список
            // очищаем от устаревших записей
            foreach (PicItem itm in PicCollection
                .Where(x => !picturesFromDb.Select(a => a.PicturePath)
                .Contains(x.PicturePath, StringComparer.OrdinalIgnoreCase)).ToList())
            {
                PicCollection.Remove(itm);
            }

            // ObservableCollection
            // сразу обновляем связанный список
            // записываем в список данные из базы
            for (int i = 0; i < picturesFromDb.Length; i++)
            {
                PictureEntity itm = picturesFromDb[i];
                string filePath = itm.PicturePath;

                if (!string.IsNullOrWhiteSpace(filePath)
                    && !PicCollection.Select(x => x.PicturePath)
                    .Contains(filePath, StringComparer.OrdinalIgnoreCase))
                {
                    PicCollection.Add(App.Mapper.Map<Models.PicItem>(itm));
                }
            }

            // ObservableCollection
            // сразу обновляем связанный список
            // дополняем вновь найденными файлами
            foreach (string filePath in allImgFiles)
            {
                if (!string.IsNullOrWhiteSpace(filePath)
                    && !PicCollection.Select(x => x.PicturePath)
                    .Contains(filePath, StringComparer.OrdinalIgnoreCase))
                {
                    PicCollection.Add(new PicItem(filePath));
                }
            }
        }
    }


    /// <summary>
    /// Чтение из PicCollection данных об изображениях
    ///  и запись в базу данных связанных с файлами
    /// </summary>
    internal static async Task UpdateData(ObservableCollection<PicItem> PicCollection)
    {
        // загрузка данных из базы
        PictureEntity[] picturesFromDb = await App.PicRepo.GetItems();

        // актуализируем данные, полученные из базы
        for (int i = picturesFromDb.Length - 1; i >= 0; i--)
        {
            PictureEntity itm = picturesFromDb[i];

            // в ходе переименования файлов может оказаться,
            //  что данные относятся к прежнему файлу
            // удаляем такие записи
            if (PicCollection.Any(x =>
                x.PicturePath == itm.PicturePath && x.Id != itm.Id))
            {
                itm.PicturePath = string.Empty;
            }

            if (string.IsNullOrWhiteSpace(itm.PicturePath))
            {
                await App.PicRepo.DeleteItem(itm);
            }
        }

        // ObservableCollection
        // сохраняем все содержимое коллекции в базу
        foreach (PicItem itm in PicCollection)
        {
            string filePath = itm.PicturePath;

            if (!string.IsNullOrWhiteSpace(filePath)
                && picturesFromDb.Select(x => x.PicturePath)
                .Contains(filePath, StringComparer.OrdinalIgnoreCase))
            {
                await App.PicRepo.UpdateItem(App.Mapper.Map<Data.PictureEntity>(itm));
            }
            else
            {
                await App.PicRepo.AddItem(App.Mapper.Map<Data.PictureEntity>(itm));
            }
        }
    }
}
