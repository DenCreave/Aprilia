using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Aprilia.Engines.Glance.Content;

public partial class OutroContent : ObservableObject, IGlanceContent
{
    public GlancePage PageName => GlancePage.Outro;

    public DateTime? HideAt { get; set; }

    [ObservableProperty] private double _pageOpacity;

    [ObservableProperty] private bool _isActivePage = false;

    [ObservableProperty] private int _zIndex;

    [ObservableProperty] private bool _isAtTop = true;
    [ObservableProperty] private bool _isAtBottom = true;
    
    public string Farewell => "You've reached the end of data.\n.:Welcome to the void:.";
}