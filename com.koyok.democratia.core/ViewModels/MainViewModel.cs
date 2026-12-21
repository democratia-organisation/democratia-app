using com.koyok.democratia.Lib;
using com.koyok.democratia.Domain.Exception;
using com.koyok.democratia.Domain.Models;
using com.koyok.democratia.Extension;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using com.koyok.democratia.Domain.UseCase;

namespace com.koyok.democratia.UI
{
    public partial class MainViewModel(AuthenticateUseCase useCase) : ObservableObject
    {
        [ObservableProperty]
        public partial bool isConnected { get; set; }

        [RelayCommand]
        private async Task Connect()
        {
            try
            {
                bool restored = await useCase.TryRestoreSessionAsync();
                isConnected = restored;
                Shell.Current.AppContext.Internaute = restored ? useCase.CurrentInternaute : null;
            }
            catch (TooManyRequestException)
            {
                throw;
            }
            catch (Exception)
            {
                isConnected = false;
                Shell.Current.AppContext.Internaute = null;
                await useCase.LogoutAsync();
            }
        }
    }
}