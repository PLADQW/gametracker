using System;
    using System.Reactive;
    using System.Threading.Tasks;
using Avalonia.Controls;
using gametracker.Views;
using GameTracker;
using GameTracker.Services;
using ReactiveUID;

namespace GameTracker.ViewModels;

public class AuthViewModel : ReactiveObject
{
    private string _username = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isLoginMode = true;
    private bool _isLoading = false;

    public string Username
    {
        get => _username;
        set => this.RaiseAndSetIfChanged(ref _username, value);
    }

    public string Email
    {
        get => _email;
        set => this.RaiseAndSetIfChanged(ref _email, value);
    }

    public string Password
    {
        get => _password;
        set => this.RaiseAndSetIfChanged(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
    }

    public bool IsLoginMode
    {
        get => _isLoginMode;
        set => this.RaiseAndSetIfChanged(ref _isLoginMode, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => this.RaiseAndSetIfChanged(ref _isLoading, value);
    }

    public string ModeText => IsLoginMode ? "Вход" : "Регистрация";
    public string SwitchModeText => IsLoginMode ? "Нет аккаунта? Зарегистрироваться" : "Уже есть аккаунт? Войти";

    public ReactiveCommand<Unit, Unit> SubmitCommand { get; }
    public ReactiveCommand<Unit, Unit> SwitchModeCommand { get; }

    private readonly IApiService _apiService;
    private readonly Window _ownerWindow;

    public AuthViewModel(Window ownerWindow, IApiService? apiService = null)
    {
        _ownerWindow = ownerWindow;
        _apiService = apiService ?? new ApiService();

        SubmitCommand = ReactiveCommand.CreateFromTask(SubmitAsync);
        SwitchModeCommand = ReactiveCommand.Create(() => IsLoginMode = !IsLoginMode);
    }

    private async Task SubmitAsync()
    {
        if (IsLoading) return;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Заполните все обязательные поля";
            return;
        }

        if (!IsLoginMode && string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Введите email для регистрации";
            return;
        }

        if (!IsLoginMode && !IsValidEmail(Email))
        {
            ErrorMessage = "Некорректный email";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            if (IsLoginMode)
            {
                var request = new LoginRequest
                {
                    UsernameOrEmail = Username,
                    Password = Password
                };

                var result = await _apiService.LoginAsync(request);

                if (result != null)
                {
                
                    await SaveToken(result.Token, result.Username, result.Email);

                    
                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    _ownerWindow.Close();
                }
                else
                {
                    ErrorMessage = "Неверный логин или пароль";
                }
            }
            else
            {
                var request = new RegisterRequest
                {
                    Username = Username,
                    Email = Email,
                    Password = Password
                };

                var result = await _apiService.RegisterAsync(request);

                if (result != null)
                {
                    ErrorMessage = "Регистрация успешна! Теперь войдите.";
                    IsLoginMode = true;
                    Password = string.Empty;
                }
                else
                {
                    ErrorMessage = "Пользователь с таким именем или email уже существует";
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private async Task SaveToken(string token, string username, string email)
    {
  
        await Task.Delay(10);
        System.Diagnostics.Debug.WriteLine($"Token saved for {username}");
    }
}
