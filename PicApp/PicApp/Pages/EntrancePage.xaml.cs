//-
using PicApp.Services;


namespace PicApp.Pages;

public partial class EntrancePage : ContentPage
{
    private readonly string SetPinDirectiveTextFirstStep
        = "При первом запуске задайте PIN-код";
    private readonly string SetPinDirectiveTextSecondStep
        = "Повторите ввод PIN-кода";
    private string _pressedNumber = null!;
    private string _storedPin = null!;
    private string _checkedPin = null!;


    // запись [Prop => v;] эквивалентна [Prop { get => v; }] эквивалентна [Prop { get { return v; } }]
    // internal bool PinIsStored => string.IsNullOrWhiteSpace(_storedPin);
    // internal bool PinIsStored { get => string.IsNullOrWhiteSpace(_storedPin); }
    internal bool PinIsStored
    {
        get
        {
            return !string.IsNullOrWhiteSpace(_storedPin)
                || !string.IsNullOrWhiteSpace(_checkedPin);
        }
    }


	public EntrancePage()
	{
		InitializeComponent();

        _pressedNumber = string.Empty;
        _storedPin = string.Empty;
        _checkedPin = string.Empty;
	}


    /// <summary>
    /// Определяем был ли задан pin-код и, в зависимости от этого,
    ///  предлагаем либо задать его, либо ввести
    /// Вызывается до того, как элемент становится видимым
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // App.PrefObject = AppKeyKeeper.ReadObjectFromPreferences<App.UserPrefObject>();
        App.PrefObject = await AppKeyKeeper.ReadObjectFromSecureStorage<App.UserPrefObject>();
        _storedPin = App.PrefObject.TextPin;

        if (string.IsNullOrWhiteSpace(_storedPin))
        {
            // нет сохраненного pin-кода, отображем предложение его задать
            SetPinDirective.Text = SetPinDirectiveTextFirstStep;
            SetPinDirective.IsVisible = true;
        }
        else
        {
            // есть сохраненный pin-код, отображаем обычное окно для ввода
            SetPinDirective.Text = string.Empty;
            SetPinDirective.IsVisible = false;
        }

        PinText.Text = string.Empty;
    }


    /// <summary>
    /// Событие при нажатии кнопок с цифрами
    /// </summary>
    private async void OnKeyBtn_Clicked(object sender, EventArgs e)
    {
        int? _pressedChar = int.TryParse(((Button)sender).Text, out int number)
            ? number : null;
        
        // if (_pressedChar is null)
        //     await DisplayAlert(null, $"Пожалуйста, введите номер!", "OK");

        if (_pressedChar is not null)
        {
            _pressedNumber += _pressedChar.ToString();
            PinText.Text += "●";
        }

        return;
    }


    /// <summary>
    /// Событие при нажатии кнопки Выход
    /// </summary>
    private async void OnExitBtn_Clicked(object sender, EventArgs e)
    {
        // можно добавить код для очищения приложения от сохраненных данных
        //  чтобы входить, если неизвестен pin-код
        // await AppKeyKeeper.ClearPreferencesFromObject<App.UserPrefObject>();
        // await AppKeyKeeper.ClearSecureStorageFromObject<App.UserPrefObject>();
        // await AppKeyKeeper.ClearAllPreferences();
        // await AppKeyKeeper.ClearAllSecureStorage();

        App.Current?.Quit();
    }


    /// <summary>
    /// Событие при нажатии кнопки Стереть
    /// </summary>
    private void OnBackSpaceBtn_Clicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_pressedNumber))
        {
            _pressedNumber = _pressedNumber[0..^1];
            PinText.Text = PinText.Text[0..^1];
        }
    }


    /// <summary>
    /// Сохраняем pin-код, если он не был задан,
    ///  либо проверяем совпадение введенного pin-кода с сохраненным
    /// Выполняется после получения 4-х значного кода
    /// </summary>
    internal async void AcceptPinCode()
    {
        PinText.Text = string.Empty;

        // в локальном хранилище нет сохраненных данных о pin-коде
        if (string.IsNullOrWhiteSpace(_storedPin))
        {
            if (string.IsNullOrWhiteSpace(_checkedPin))
            {
                // это первый введенный pin-код, запоминаем его
                //  и предлагаем пользователю задать pin-код повторно
                _checkedPin = _pressedNumber;
                _pressedNumber = string.Empty;
                SetPinDirective.Text = SetPinDirectiveTextSecondStep;
                SetPinDirective.IsVisible = true;
                return;
            }
            else if (!_checkedPin.Equals(_pressedNumber))
            {
                // второй pin-код не совпал с первым,
                //  возвращаем пользователя на первый шаг задания pin-кода
                await DisplayAlert(null, $"Введенные значения не совпадают", "OK");

                _checkedPin = string.Empty;
                _pressedNumber = string.Empty;
                SetPinDirective.Text = SetPinDirectiveTextFirstStep;
                SetPinDirective.IsVisible = true;
                return;
            }
            else
            {
                // первый и второй введенные pin-коды совпали
                //  сохраняем их в локальное хранилище
                _checkedPin = string.Empty;

                App.PrefObject.TextPin = _pressedNumber;
                // AppKeyKeeper.WriteObjectToPreferences<App.UserPrefObject>(App.PrefObject);
                await AppKeyKeeper.WriteObjectToSecureStorage<App.UserPrefObject>(App.PrefObject);
                // App.PrefObject = AppKeyKeeper.ReadObjectFromPreferences<App.UserPrefObject>();
                App.PrefObject = await AppKeyKeeper.ReadObjectFromSecureStorage<App.UserPrefObject>();
                _storedPin = App.PrefObject.TextPin;

                SetPinDirective.Text = string.Empty;
                SetPinDirective.IsVisible = false;
            }
        }

        // если сохранить pin-код не удалось,
        //  то программа ведет себя так же, как и при не совпадении
        //  первого и второго заданных pin-кодов
        //  (возвращаем пользователя на первый шаг задания pin-кода)
        if (string.IsNullOrWhiteSpace(_storedPin))
        {
            _pressedNumber = string.Empty;
            SetPinDirective.Text = SetPinDirectiveTextFirstStep;
            SetPinDirective.IsVisible = true;
            return;
        }

        // в локальном хранилище есть сохраненные данные о pin-коде
        if (_storedPin.Equals(_pressedNumber))
        {
            _pressedNumber = string.Empty;

            // переходим на главную страницу приложения
            //  не помещая страницу ввода pin-кода в стек навигации
            // await Shell.Current.Navigation.PushAsync(new BrowserPage());
            await Shell.Current.GoToAsync($"///{nameof(BrowserPage)}");
        }
        else
        {
            _pressedNumber = string.Empty;

            await DisplayAlert(null, $"Введен неверный PIN-код", "OK");
        }
    }
}
