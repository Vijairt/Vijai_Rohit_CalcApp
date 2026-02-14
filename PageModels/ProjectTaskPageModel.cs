using CommunityToolkit.Mvvm.ComponentModel;

namespace Vijai_Rohit_CalcApp.PageModels;

public partial class ProjectTaskPageModel : ObservableObject
{
    [ObservableProperty]
    private bool isBusy;
}