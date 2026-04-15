using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using AvaloniaApp.Data;
using AvaloniaApp.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaApp.ViewModels;

public partial class PersonnelViewModel : ViewModelBase
{
    [ObservableProperty]
    private ObservableCollection<Personnel> _personnels = new();

    [ObservableProperty]
    private ObservableCollection<AffairePersonnelTache> _tachesCalendrier = new();

    [ObservableProperty]
    private ObservableCollection<PersonnelConge> _congesCalendrier = new();

    [ObservableProperty]
    private Personnel? _selectedPersonnel;

    [ObservableProperty]
    private DateTime _selectedDate = DateTime.Now;

    [ObservableProperty]
    private string _selectedView = "calendrier"; // calendrier, liste, conges

    [ObservableProperty]
    private bool _isCalendrierSelected = true;

    [ObservableProperty]
    private bool _isListeSelected = false;

    [ObservableProperty]
    private bool _isCongesSelected = false;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public PersonnelViewModel()
    {
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            using var context = new AppDbContext();

            // Charger tous les personnels
            var personnels = context.Personnels.ToList();

            Personnels.Clear();
            foreach (var personnel in personnels)
            {
                Personnels.Add(personnel);
            }

            LoadCalendrierData();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors du chargement des données : {ex.Message}";
        }
    }

    private void LoadCalendrierData()
    {
        try
        {
            using var context = new AppDbContext();

            // Charger les tâches pour le mois en cours
            var startOfMonth = new DateTime(SelectedDate.Year, SelectedDate.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            var taches = context.AffairePersonnelTaches
                .Include(t => t.AffairePersonnel!)
                .ThenInclude(ap => ap.Personnel!)
                .Include(t => t.AffairePersonnel!)
                .ThenInclude(ap => ap.Affaire!)
                .Where(t => t.DateDebut >= startOfMonth && t.DateDebut <= endOfMonth)
                .ToList();

            TachesCalendrier.Clear();
            foreach (var tache in taches)
            {
                TachesCalendrier.Add(tache);
            }

            // Charger les congés pour le mois en cours
            var conges = context.PersonnelConges
                .Include(c => c.Personnel)
                .Where(c => c.DateDebut >= startOfMonth && c.DateDebut <= endOfMonth)
                .ToList();

            CongesCalendrier.Clear();
            foreach (var conge in conges)
            {
                CongesCalendrier.Add(conge);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors du chargement du calendrier : {ex.Message}";
        }
    }

    [RelayCommand]
    public void SelectCalendrier()
    {
        SelectedView = "calendrier";
        IsCalendrierSelected = true;
        IsListeSelected = false;
        IsCongesSelected = false;
        LoadCalendrierData();
    }

    [RelayCommand]
    public void SelectListe()
    {
        SelectedView = "liste";
        IsCalendrierSelected = false;
        IsListeSelected = true;
        IsCongesSelected = false;
    }

    [RelayCommand]
    public void SelectConges()
    {
        SelectedView = "conges";
        IsCalendrierSelected = false;
        IsListeSelected = false;
        IsCongesSelected = true;
        LoadCalendrierData();
    }

    [RelayCommand]
    public void PreviousMonth()
    {
        SelectedDate = SelectedDate.AddMonths(-1);
        LoadCalendrierData();
    }

    [RelayCommand]
    public void NextMonth()
    {
        SelectedDate = SelectedDate.AddMonths(1);
        LoadCalendrierData();
    }

    [RelayCommand]
    public void Today()
    {
        SelectedDate = DateTime.Now;
        LoadCalendrierData();
    }

    [RelayCommand]
    public void SelectPersonnel(Personnel personnel)
    {
        SelectedPersonnel = personnel;
    }

    [RelayCommand]
    public void AddConge()
    {
        // TODO: Ouvrir une boîte de dialogue pour ajouter un congé
    }

    [RelayCommand]
    public void AddAbsence()
    {
        // TODO: Ouvrir une boîte de dialogue pour ajouter une absence
    }

    [RelayCommand]
    public void AddRetard()
    {
        // TODO: Ouvrir une boîte de dialogue pour ajouter un retard
    }
}