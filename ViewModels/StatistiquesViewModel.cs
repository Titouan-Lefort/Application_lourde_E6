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

public partial class StatistiquesViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _selectedType = "affaires";

    [ObservableProperty]
    private bool _isAffairesSelected = true;

    [ObservableProperty]
    private bool _isCommandesSelected = false;

    [ObservableProperty]
    private bool _isMaterielsSelected = false;

    [ObservableProperty]
    private bool _isDdpsSelected = false;

    [RelayCommand]
    public void SelectAffaires()
    {
        SelectedType = "affaires";
        IsAffairesSelected = true;
        IsCommandesSelected = false;
        IsMaterielsSelected = false;
        IsDdpsSelected = false;
        LoadStatistiques();
    }

    [RelayCommand]
    public void SelectCommandes()
    {
        SelectedType = "commandes";
        IsAffairesSelected = false;
        IsCommandesSelected = true;
        IsMaterielsSelected = false;
        IsDdpsSelected = false;
        LoadStatistiques();
    }

    [RelayCommand]
    public void SelectMateriels()
    {
        SelectedType = "materiels";
        IsAffairesSelected = false;
        IsCommandesSelected = false;
        IsMaterielsSelected = true;
        IsDdpsSelected = false;
        LoadStatistiques();
    }

    [RelayCommand]
    public void SelectDdps()
    {
        SelectedType = "ddps";
        IsAffairesSelected = false;
        IsCommandesSelected = false;
        IsMaterielsSelected = false;
        IsDdpsSelected = true;
        LoadStatistiques();
    }

    [ObservableProperty]
    private int _totalAffaires;

    [ObservableProperty]
    private decimal _montantTotalHT;

    [ObservableProperty]
    private decimal _budgetTotal;

    [ObservableProperty]
    private decimal _montantMoyen;

    [ObservableProperty]
    private int _affairesEnCours;

    [ObservableProperty]
    private int _affairesEnAttente;

    [ObservableProperty]
    private int _affairesTerminees;

    [ObservableProperty]
    private int _affairesDepasses;

    [ObservableProperty]
    private ObservableCollection<AffaireParMois> _affairesParMois = new();

    [ObservableProperty]
    private ObservableCollection<Affaire> _dernieresAffaires = new();

    [ObservableProperty]
    private int _totalCommandes;

    [ObservableProperty]
    private decimal _montantTotalCommandes;

    [ObservableProperty]
    private decimal _totalTtcCommandes;

    [ObservableProperty]
    private decimal _montantMoyenCommandes;

    [ObservableProperty]
    private int _commandesEnAttente;

    [ObservableProperty]
    private int _commandesEnCours;

    [ObservableProperty]
    private int _commandesTerminees;

    [ObservableProperty]
    private int _commandesAutres;

    [ObservableProperty]
    private ObservableCollection<AffaireParMois> _commandesParMois = new();

    [ObservableProperty]
    private ObservableCollection<Cde> _dernieresCommandes = new();

    [ObservableProperty]
    private int _totalDdps;

    [ObservableProperty]
    private int _ddpsEnAttente;

    [ObservableProperty]
    private int _ddpsEnCours;

    [ObservableProperty]
    private int _ddpsRefusees;

    [ObservableProperty]
    private int _ddpsAutres;

    [ObservableProperty]
    private ObservableCollection<AffaireParMois> _ddpsParMois = new();

    [ObservableProperty]
    private ObservableCollection<Ddp> _dernieresDdps = new();

    [ObservableProperty]
    private int _totalMateriels;

    [ObservableProperty]
    private int _materielsActifs;

    [ObservableProperty]
    private int _materielsInactifs;

    [ObservableProperty]
    private ObservableCollection<AffaireParMois> _materielsParMois = new();

    [ObservableProperty]
    private ObservableCollection<Materiel> _dernieresMateriels = new();

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public StatistiquesViewModel()
    {
        LoadStatistiques();
    }

    private void LoadStatistiques()
    {
        try
        {
            using var context = new AppDbContext();

            LoadAffairesStatistiques(context);
            LoadCommandesStatistiques(context);
            LoadDdpsStatistiques(context);
            LoadMaterielsStatistiques(context);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors du chargement des statistiques : {ex.Message}";
        }
    }

    private void LoadAffairesStatistiques(AppDbContext context)
    {
        var allAffaires = context.Affaires.ToList();

        TotalAffaires = allAffaires.Count;
        MontantTotalHT = allAffaires.Sum(a => a.TotalHt ?? 0);
        BudgetTotal = allAffaires.Sum(a => a.Budget ?? 0);
        MontantMoyen = TotalAffaires > 0 ? MontantTotalHT / TotalAffaires : 0;

        AffairesEnAttente = allAffaires.Count(a =>
            a.Statut?.ToLower().Contains("attente") == true);

        AffairesEnCours = allAffaires.Count(a =>
            a.Statut?.ToLower().Contains("cours") == true);

        AffairesTerminees = allAffaires.Count(a =>
            a.Statut?.ToLower().Contains("termin") == true);

        AffairesDepasses = allAffaires.Count(a =>
            (a.Budget ?? 0) > 0 &&
            (a.TotalHt ?? 0) > (a.Budget ?? 0) &&
            a.Statut?.ToLower() != "annulee" &&
            a.Statut?.ToLower() != "annulée");

        var now = DateTime.Now;
        var affairesParMoisData = allAffaires
            .Where(a => a.CreatedAt.HasValue && a.CreatedAt.Value >= now.AddMonths(-6))
            .GroupBy(a => new { a.CreatedAt!.Value.Year, a.CreatedAt.Value.Month })
            .Select(g => new AffaireParMois
            {
                Mois = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                Nombre = g.Count(),
                Montant = g.Sum(a => a.TotalHt ?? 0),
                Budget = g.Sum(a => a.Budget ?? 0)
            })
            .OrderBy(d => d.Mois)
            .ToList();

        AffairesParMois.Clear();
        foreach (var item in affairesParMoisData)
        {
            AffairesParMois.Add(item);
        }

        var dernieres = allAffaires
            .OrderByDescending(a => a.CreatedAt ?? DateTime.MinValue)
            .Take(10)
            .ToList();

        DernieresAffaires.Clear();
        foreach (var affaire in dernieres)
        {
            DernieresAffaires.Add(affaire);
        }
    }

    private void LoadCommandesStatistiques(AppDbContext context)
    {
        var allCommandes = context.Cdes
            .Include(c => c.Statut)
            .ToList();

        TotalCommandes = allCommandes.Count;
        MontantTotalCommandes = allCommandes.Sum(c => c.TotalHt ?? 0);
        TotalTtcCommandes = allCommandes.Sum(c => c.TotalTtc ?? 0);
        MontantMoyenCommandes = TotalCommandes > 0 ? MontantTotalCommandes / TotalCommandes : 0;

        CommandesEnAttente = allCommandes.Count(c =>
            c.Statut?.Nom.ToLower().Contains("attente") == true);

        CommandesEnCours = allCommandes.Count(c =>
            c.Statut?.Nom.ToLower().Contains("cours") == true);

        CommandesTerminees = allCommandes.Count(c =>
            c.Statut?.Nom.ToLower().Contains("termin") == true ||
            c.Statut?.Nom.ToLower().Contains("livré") == true ||
            c.Statut?.Nom.ToLower().Contains("reçu") == true);

        CommandesAutres = TotalCommandes - CommandesEnAttente - CommandesEnCours - CommandesTerminees;
        if (CommandesAutres < 0) CommandesAutres = 0;

        var now = DateTime.Now;
        var commandesParMoisData = allCommandes
            .Where(c => c.CreatedAt.HasValue && c.CreatedAt.Value >= now.AddMonths(-6))
            .GroupBy(c => new { c.CreatedAt!.Value.Year, c.CreatedAt.Value.Month })
            .Select(g => new AffaireParMois
            {
                Mois = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                Nombre = g.Count(),
                Montant = g.Sum(c => c.TotalHt ?? 0),
                Budget = g.Sum(c => c.TotalTtc ?? 0)
            })
            .OrderBy(d => d.Mois)
            .ToList();

        CommandesParMois.Clear();
        foreach (var item in commandesParMoisData)
        {
            CommandesParMois.Add(item);
        }

        var dernieres = allCommandes
            .OrderByDescending(c => c.CreatedAt ?? DateTime.MinValue)
            .Take(10)
            .ToList();

        DernieresCommandes.Clear();
        foreach (var commande in dernieres)
        {
            DernieresCommandes.Add(commande);
        }
    }

    private void LoadDdpsStatistiques(AppDbContext context)
    {
        var allDdps = context.Ddps
            .Include(d => d.Statut)
            .ToList();

        TotalDdps = allDdps.Count;
        DdpsEnAttente = allDdps.Count(d =>
            d.Statut?.Nom.ToLower().Contains("attente") == true);

        DdpsEnCours = allDdps.Count(d =>
            d.Statut?.Nom.ToLower().Contains("cours") == true);

        DdpsRefusees = allDdps.Count(d =>
            d.Statut?.Nom.ToLower().Contains("refus") == true ||
            d.Statut?.Nom.ToLower().Contains("annul") == true);

        DdpsAutres = TotalDdps - DdpsEnAttente - DdpsEnCours - DdpsRefusees;
        if (DdpsAutres < 0) DdpsAutres = 0;

        var now = DateTime.Now;
        var ddpsParMoisData = allDdps
            .Where(d => d.CreatedAt.HasValue && d.CreatedAt.Value >= now.AddMonths(-6))
            .GroupBy(d => new { d.CreatedAt!.Value.Year, d.CreatedAt.Value.Month })
            .Select(g => new AffaireParMois
            {
                Mois = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                Nombre = g.Count(),
                Montant = 0,
                Budget = 0
            })
            .OrderBy(d => d.Mois)
            .ToList();

        DdpsParMois.Clear();
        foreach (var item in ddpsParMoisData)
        {
            DdpsParMois.Add(item);
        }

        var dernieres = allDdps
            .OrderByDescending(d => d.CreatedAt ?? DateTime.MinValue)
            .Take(10)
            .ToList();

        DernieresDdps.Clear();
        foreach (var ddp in dernieres)
        {
            DernieresDdps.Add(ddp);
        }
    }

    private void LoadMaterielsStatistiques(AppDbContext context)
    {
        var allMateriels = context.Materiels.ToList();

        TotalMateriels = allMateriels.Count;
        MaterielsActifs = allMateriels.Count(m =>
            !m.Desactive && m.Status?.ToLower() == "actif");
        MaterielsInactifs = allMateriels.Count(m =>
            m.Desactive || m.Status?.ToLower() != "actif");

        var now = DateTime.Now;
        var materielsParMoisData = allMateriels
            .Where(m => m.CreatedAt.HasValue && m.CreatedAt.Value >= now.AddMonths(-6))
            .GroupBy(m => new { m.CreatedAt!.Value.Year, m.CreatedAt.Value.Month })
            .Select(g => new AffaireParMois
            {
                Mois = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                Nombre = g.Count(),
                Montant = 0,
                Budget = 0
            })
            .OrderBy(d => d.Mois)
            .ToList();

        MaterielsParMois.Clear();
        foreach (var item in materielsParMoisData)
        {
            MaterielsParMois.Add(item);
        }

        var dernieres = allMateriels
            .OrderByDescending(m => m.CreatedAt ?? DateTime.MinValue)
            .Take(10)
            .ToList();

        DernieresMateriels.Clear();
        foreach (var materiel in dernieres)
        {
            DernieresMateriels.Add(materiel);
        }
    }
}

public class AffaireParMois
{
    public string Mois { get; set; } = string.Empty;
    public int Nombre { get; set; }
    public decimal Montant { get; set; }
    public decimal Budget { get; set; }
}
