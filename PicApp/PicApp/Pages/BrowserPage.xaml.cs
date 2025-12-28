//-
using PicApp.Models;


namespace PicApp.Pages;

public partial class BrowserPage : ContentPage
{
    // Ссылка на выбранный объект
    private PicItem? _selectedItem = null;


    public BrowserPage()
    {
        // для связи с ListView используем ObservableCollection,
        //  которую размещаем в App: {Binding PicCollection}
        // BindingContext = this;
        BindingContext = App.Current;

        InitializeComponent();
    }


    /// <summary>
    /// Событие возникает при переключении между страницами,
    ///  но не возникает при возвращении в приложение после переключения
    ///  на другое приложение
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_selectedItem is null)
        {
            RemovePictureBtn.IsEnabled = false;
            GoToViewPageBtn.IsEnabled = false;
        }
        else
        {
            RemovePictureBtn.IsEnabled = true;
            GoToViewPageBtn.IsEnabled = true;
        }
    }


    /// <summary>
    /// Обработчик выбора
    /// </summary>
    private void OnPictureList_ItemSelected(
        object sender, SelectedItemChangedEventArgs e)
    {
        // распаковка модели из объекта
        _selectedItem = (PicItem)e.SelectedItem;

        // уведомление
        // DisplayAlert("Выбор", $"Вы выбрали {_selectedItem.PictureFileName}", "OK");

        RemovePictureBtn.IsEnabled = true;
        GoToViewPageBtn.IsEnabled = true;
    }


    private async void OnRemovePictureBtn_Clicked(object sender, EventArgs e)
    {
        // проверяем, выбрал ли пользователь элемент списка
        if (_selectedItem is null)
        {
            await DisplayAlert(null, $"Пожалуйста, выберите изображение!", "OK");
            return;
        }

        // уведомление
        await DisplayAlert("Удаление", $"Вы удаляете {_selectedItem.PictureFileName}", "OK");

        if (File.Exists(_selectedItem.PicturePath))
        {
            try
            {
                File.Delete(_selectedItem.PicturePath);
            }
            catch
            {
                await DisplayAlert(null, $"Error", "OK");
            }
        }

        if (!File.Exists(_selectedItem.PicturePath))
        {
            await App.PicRepo.DeleteItem(App.Mapper.Map<Data.PictureEntity>(_selectedItem));
            ((App)App.Current!).PicCollection.Remove(_selectedItem);
        }
        else
        {
            await DisplayAlert(null, $"Удаление не удалось", "OK");
        }

        RemovePictureBtn.IsEnabled = false;
        GoToViewPageBtn.IsEnabled = false;
    }


    private async void OnGoToViewPageBtn_Clicked(object sender, EventArgs e)
    {
        // проверяем, выбрал ли пользователь элемент списка
        if (_selectedItem is null)
        {
            await DisplayAlert(null, $"Пожалуйста, выберите изображение!", "OK");
            return;
        }
        
        await Shell.Current.Navigation.PushAsync(new ViewPage(_selectedItem));
    }
}
