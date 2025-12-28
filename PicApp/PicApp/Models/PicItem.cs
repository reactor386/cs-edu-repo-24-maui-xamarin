//-
using System;
using System.IO;
using System.ComponentModel;


namespace PicApp.Models;

/// <summary>
/// Модель для использования в ObservableCollection
/// </summary>
public class PicItem : INotifyPropertyChanged
{
    public Guid Id { get; set; }
    public string PicturePath { get; set; } = null!;
    public string? PictureFileName { get; set; }
    public DateTime? PictureDate { get; set; }


    // Обновления этого свойства получают все страницы
    private string? _description;

    public string? Description
    {
        get { return _description; }

        set
        {
            if (_description != value)
            {
                _description = value;
                // Вызов уведомления при изменении
                OnPropertyChanged("Description");
            }
        }
    }


    public PicItem(string picturePath,
        string? description = null)
    {
        Id = Guid.NewGuid();
        PicturePath = picturePath;

        PictureFileName = Path.GetFileNameWithoutExtension(picturePath);
        PictureDate = File.GetCreationTime(picturePath);

        Description = description;
    }


    // Реализация интерфейса INotifyPropertyChanged
    //  для автоматического обновления интерфейса во всех страницах
    //  при обновлении модели

    /// <summary>
    /// Делегат, указывающий на метод-обработчик события PropertyChanged,
    ///  возникающего при изменении свойств компонента
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Метод, вызывающий событие PropertyChanged
    /// </summary>
    public void OnPropertyChanged(string prop = "")
    {
        if (PropertyChanged != null)
            PropertyChanged(this, new PropertyChangedEventArgs(prop));
    }
}
