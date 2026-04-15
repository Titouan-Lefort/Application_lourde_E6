using CommunityToolkit.Mvvm.ComponentModel;
using AvaloniaApp.Data;
using AvaloniaApp.Models;
using System.Linq;
using System;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaApp.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    [ObservableProperty]
    private int _usersCount;

    [ObservableProperty]
    private int _societesCount;

    [ObservableProperty]
    private int _affairesCount;

    [ObservableProperty]
    private int _materielsCount;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public ObservableCollection<Cde> RecentOrders { get; } = new();

    public DashboardViewModel()
    {
        LoadData();
    }

    private async void LoadData()
    {
        try
        {
            await Task.Run(() =>
            {
                using var context = new AppDbContext();
                
                // Stats
                UsersCount = context.Users.Count(u => u.DeletedAt == null);
                SocietesCount = context.Societes.Count();
                AffairesCount = context.Affaires.Count();
                MaterielsCount = context.Materiels.Count();

                // Recent Orders
                var orders = context.Cdes
                    .Include(c => c.Statut)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(20)
                    .ToList();

                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    RecentOrders.Clear();
                    foreach (var order in orders)
                    {
                        RecentOrders.Add(order);
                    }
                });
            });
        }
        catch (Exception ex)
        {
            ErrorMessage = "Erreur lors du chargement des données.";
            System.Diagnostics.Debug.WriteLine($"Error loading data: {ex.Message}");
        }
    }
}
