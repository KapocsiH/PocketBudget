using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PocketBudget.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    bool isBusy;
}