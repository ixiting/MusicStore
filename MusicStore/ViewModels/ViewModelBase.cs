using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using R3;

namespace MusicStore.ViewModels;

public abstract class ViewModelBase : INotifyPropertyChanged, IDisposable
{
    protected CompositeDisposable Disposable { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!Equals(field, value))
        {
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        return false;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Disposable.Dispose();
        }
    }

    ~ViewModelBase()
    {
        Dispose(false);
    }
}