using System;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

using MusicStore.ViewModels;
using MusicStore.Views;
using MusicStore.Messages;
using MusicStore.Notification;

namespace MusicStore;

public class App : Application
{
    private SimpleNavigationService? _navigationService;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = new MainWindow();
            desktop.MainWindow = mainWindow;

            var host = mainWindow.FindControl<ContentControl>("ContentArea");
            if (host != null)
            {
                InitializeNavigation(host);
                InitializeNotifications(mainWindow);
                NavigateToPage(typeof(MainViewModel));
            }
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void InitializeNavigation(ContentControl host)
    {
        _navigationService = new SimpleNavigationService(host);

        MessageBus.Subscribe<NavigateToPageMessage>(msg =>
        {
            if (msg.PageType != null)
            {
                NavigateToPage(msg.PageType);
            }
        });

        MessageBus.Subscribe<MusicStoreClosedMessage>(_ =>
        {
            NavigateToPage(typeof(MainViewModel));
        });
    }

    private void InitializeNotifications(MainWindow window)
    {
        MessageBus.Subscribe<NotificationMessage>(msg => {
            NotificationService.Initialize(window);
            NotificationService.Show(msg.Message, Avalonia.Controls.Notifications.NotificationType.Warning);
        });
    }

    private void NavigateToPage(Type viewModelType)
    {
        _navigationService?.NavigateTo(viewModelType);
    }

    private class SimpleNavigationService
    {
        private readonly ContentControl _host;
        private readonly System.Collections.Generic.Dictionary<Type, Type> _vmToViewMap = new();

        public SimpleNavigationService(ContentControl host)
        {
            _host = host;
            RegisterAllViews();
        }

        private void RegisterAllViews()
        {
            _vmToViewMap[typeof(MainViewModel)] = typeof(MainPage);
            _vmToViewMap[typeof(MusicStoreViewModel)] = typeof(MusicStorePage);
            
            System.Diagnostics.Debug.WriteLine($"Registered {_vmToViewMap.Count} view mappings:");
            foreach (var kvp in _vmToViewMap)
            {
                System.Diagnostics.Debug.WriteLine($"  {kvp.Key.Name} -> {kvp.Value.Name}");
            }
        }

        public void NavigateTo(Type viewModelType)
        {
            if (!_vmToViewMap.TryGetValue(viewModelType, out var viewType))
                throw new InvalidOperationException($"No view registered for {viewModelType.Name}");

            object vm;
            if (viewModelType == typeof(MainViewModel))
            {
                vm = MainViewModel.Instance;
            }
            else
            {
                vm = Activator.CreateInstance(viewModelType) ?? throw new InvalidOperationException($"Failed to create {viewModelType.Name}");
            }

            var view = Activator.CreateInstance(viewType) as Control 
                ?? throw new InvalidOperationException($"Failed to create {viewType.Name}");

            view.DataContext = vm;
            _host.Content = view;
        }
    }
}

