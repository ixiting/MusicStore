using System;

namespace MusicStore.Messages;

public class NavigateToPageMessage
{
    public Type? PageType { get; set; }
    
    public object? Parameter { get; set; }
}
