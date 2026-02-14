using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;

namespace Vijai_Rohit_CalcApp.PageModels;

public partial class MainPageModel : ObservableObject
{
    [ObservableProperty]
    private bool isBusy;

    public ObservableCollection<CategoryData> TodoCategoryData { get; set; } = new ObservableCollection<CategoryData>();
    
    // Add this property to your MainPageModel class
    public ObservableCollection<Brush> TodoCategoryColors { get; set; } = new ObservableCollection<Brush>();
}

public class CategoryData
{
    public string Title { get; set; }
    public int Count { get; set; }
}