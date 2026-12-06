using System.Reflection;
using CodeMade.ClockLib.AutoStart;
using Avalonia;
using Avalonia.Media;
using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.Reactive.Throttling;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.Graphics.Timed;
using CommunityToolkit.Mvvm.Input;
using NodaTime;
using SkiaSharp;

namespace CodeMade.ClockLib;

/// <summary>
/// ViewModel for the SettingsWindow that provides properties for skin pack and skin selection.
/// </summary>
public partial class SettingsViewModel : ViewModel<SettingsViewModel>, ITimeProvider, IDisposable
{
    private readonly ISettings _settings;
    private readonly SkinPackCollection _skinPacks;
    private readonly IDialogService _dialogService;
    private readonly IAutoStartService _autoStart;
    private bool _startAtLogin;
    private string? _selectedSkinPack;
    private string? _selectedSkin;
    private readonly Dictionary<string, List<SkinItemViewModel>> _skinsByPack;
    private List<string> _skinPackList;
    private List<SkinItemViewModel> _skins;

    /// <summary>
    /// Collection of available skin pack names.
    /// </summary>
    public List<string> SkinPackList
    {
        get => _skinPackList;
        set => this.RaiseAndSetIfChanged(ref _skinPackList, value);
    }

    /// <summary>
    /// Currently selected skin pack.
    /// </summary>
    public string? SelectedSkinPack
    {
        get => _selectedSkinPack;
        set => this.RaiseAndSetIfChanged(ref _selectedSkinPack, value);
    }

    /// <summary>
    /// Currently selected skin.
    /// </summary>
    public string? SelectedSkin
    {
        get => _selectedSkin;
        set => this.RaiseAndSetIfChanged(ref _selectedSkin, value);
    }

    /// <summary>
    /// Collection of skin items for the currently selected skin pack.
    /// </summary>
    public IReadOnlyList<SkinItemViewModel> Skins
    {
        get => _skins;
        private set => this.RaiseAndSetIfChanged(ref _skins, value.ToList());
    }

    /// <summary>
    /// Whether the clock can be set to start at login on this platform.
    /// </summary>
    public bool IsStartAtLoginSupported => _autoStart.IsSupported;

    /// <summary>
    /// Why starting at login is not available, if it isn't.
    /// </summary>
    public string? StartAtLoginUnavailableReason => _autoStart.UnavailableReason;

    /// <summary>
    /// Whether the clock should start at login. Applied to the system when the settings are saved.
    /// </summary>
    public bool StartAtLogin
    {
        get => _startAtLogin;
        set => this.RaiseAndSetIfChanged(ref _startAtLogin, value);
    }

    /// <summary>
    /// Implements ITimeProvider.GetTime() to provide a fixed time for preview rendering.
    /// </summary>
    public Instant GetTime()
    {
        // Fixed time for consistent preview: 10:10:33
        var today = LocalDate.FromDateTime(DateTime.Today);
        var previewLocalTime = today.At(new LocalTime(10, 10, 33));
        return previewLocalTime.InZoneStrictly(DateTimeZoneProviders.Tzdb.GetSystemDefault()).ToInstant();
    }

    public SettingsViewModel(ISettings settings, SkinPackCollection skinPacks, IDialogService dialogService, ITimeProvider? timeProvider = null, IAutoStartService? autoStart = null)
    {
        _settings = settings;
        _skinPacks = skinPacks;
        _dialogService = dialogService;
        _autoStart = autoStart ?? new NullAutoStartService("Not available.");
        _startAtLogin = _autoStart.IsSupported && _autoStart.IsEnabled;
        _skinsByPack = new Dictionary<string, List<SkinItemViewModel>>();
        _selectedSkinPack = _settings.SelectedSkinpack;
        _selectedSkin = _settings.SelectedSkin;

        _skinPackList = new List<string>();
        _skins = new List<SkinItemViewModel>();

        LoadSkinPacks();

        // Set up reactive updates for skin pack selection
        this.WhenAnyChanges(
            x => x.SelectedSkinPack,
            ((Action)LoadSkinsForSelectedPack).WithUIThrottling(TimeSpan.FromMilliseconds(100)));

        // Set up reactive updates for skin selection
        this.WhenAnyChanges(
            x => x.SelectedSkin,
            ((Action)UpdateSelectedSkin).WithUIThrottling(TimeSpan.FromMilliseconds(100)));

        LoadSkinsForSelectedPack();
    }

    /// <summary>
    /// Loads all available skin packs.
    /// </summary>
    private void LoadSkinPacks()
    {
        SkinPackList.Clear();
        _skinsByPack.Clear();

        foreach (var packName in _skinPacks.PackNames)
        {
            SkinPackList.Add(packName);
            LoadSkinsForPack(packName);
        }

        // Ensure selected skin pack is valid
        if (!string.IsNullOrEmpty(_selectedSkinPack) && !SkinPackList.Contains(_selectedSkinPack))
        {
            _selectedSkinPack = SkinPackList.FirstOrDefault();
        }
    }

    /// <summary>
    /// Loads skins for a specific skin pack.
    /// </summary>
    private void LoadSkinsForPack(string packName)
    {
        var skinPack = _skinPacks.Find(packName);
        if (skinPack == null) return;

        var skinItems = new List<SkinItemViewModel>();
        
        foreach (var skin in skinPack.Skins)
        {
            try
            {
                var preview = RenderSkinPreview(skin, _scaling);
                var skinItem = new SkinItemViewModel
                {
                    Skin = skin,
                    Name = skin.Name,
                    Description = skin.Description,
                    PreviewImage = preview,
                    IsSelected = skin.Name == _selectedSkin && packName == _selectedSkinPack
                };

                // Set up selection handling via PropertyChanged event
                skinItem.PropertyChanged += (sender, e) =>
                {
                    if (e.PropertyName == nameof(SkinItemViewModel.IsSelected) && 
                        sender is SkinItemViewModel item && 
                        item.IsSelected)
                    {
                        // Deselect all other skins in this pack when one is selected
                        foreach (var otherSkin in skinItems.Where(s => s != item))
                        {
                            otherSkin.IsSelected = false;
                        }
                        SelectedSkin = item.Name;
                    }
                };

                skinItems.Add(skinItem);
            }
            catch (Exception ex)
            {
                // Log error and continue with other skins
                Console.WriteLine($"Error creating preview for skin {skin.Name}: {ex.Message}");
                
                var skinItem = new SkinItemViewModel
                {
                    Skin = skin,
                    Name = skin.Name,
                    Description = skin.Description,
                    PreviewImage = null,
                    IsSelected = skin.Name == _selectedSkin && packName == _selectedSkinPack
                };

                // Set up selection handling via PropertyChanged event
                skinItem.PropertyChanged += (sender, e) =>
                {
                    if (e.PropertyName == nameof(SkinItemViewModel.IsSelected) && 
                        sender is SkinItemViewModel item && 
                        item.IsSelected)
                    {
                        // Deselect all other skins in this pack when one is selected
                        foreach (var otherSkin in skinItems.Where(s => s != item))
                        {
                            otherSkin.IsSelected = false;
                        }
                        SelectedSkin = item.Name;
                    }
                };

                skinItems.Add(skinItem);
            }
        }

        _skinsByPack[packName] = skinItems;
    }

    /// <summary>
    /// Loads skins for the currently selected skin pack.
    /// </summary>
    private void LoadSkinsForSelectedPack()
    {
        if (string.IsNullOrEmpty(_selectedSkinPack) || !_skinsByPack.TryGetValue(_selectedSkinPack, out var skins))
        {
            return;
        }

        Skins = skins;

        UpdateSelectedSkin();
    }

    /// <summary>
    /// Updates the selected state of skin items.
    /// </summary>
    private void UpdateSelectedSkin()
    {
        foreach (var skin in Skins)
        {
            var shouldBeSelected = skin.Name == _selectedSkin;
            if (skin.IsSelected != shouldBeSelected)
            {
                skin.IsSelected = shouldBeSelected;
            }
        }
        
        // Also update the cached skins in _skinsByPack
        if (!string.IsNullOrEmpty(_selectedSkinPack) && _skinsByPack.TryGetValue(_selectedSkinPack, out var cachedSkins))
        {
            foreach (var skin in cachedSkins)
            {
                skin.IsSelected = skin.Name == _selectedSkin;
            }
        }
    }
    
    /// <summary>
    /// Name of the paid skin pack advertised in the "Get More Skins!" tab, as its skinpack.json gives it.
    /// </summary>
    private const string MidnightExpressPackName = "Midnight Express";

    /// <summary>
    /// Whether the Midnight Express skin pack is installed. The settings window advertises it while it is not.
    /// </summary>
    public bool IsMidnightExpressInstalled => _skinPacks.Find(MidnightExpressPackName) != null;

    /// <summary>
    /// Renders a preview image for a skin.
    /// </summary>
    private DisposableWrapper<SKBitmap>? RenderSkinPreview(Skin skin, float scaling)
    {
        try
        {
            if (skin.Canvas == null) return null;

            var canvas = new ClockCanvas(this, skin.Canvas);
            canvas.Update();
            return canvas.Draw((int)(192 * scaling)).Wrap();
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Adds a new skin pack from a file.
    /// </summary>
    public async Task AddSkinPackAsync()
    {
        try
        {
            var result = await _dialogService.ShowOpenFileDialogAsync(
                "Load Skinpack", 
                "Skinpack files|*.skinpack");

            if (!string.IsNullOrEmpty(result))
            {
                var directory = Path.GetDirectoryName(result);
                var fileName = Path.GetFileName(result);
                
                if (directory != null && fileName != null)
                {
                    _skinPacks.Import(new CombinedFileReader(directory), fileName);
                    
                    // Reload skin packs to include the new one
                    LoadSkinPacks();
                    OnPropertyChanged(nameof(IsMidnightExpressInstalled));
                    
                    // Select the newly added pack
                    var newPackName = SkinPackList.LastOrDefault();
                    if (newPackName != null)
                    {
                        SelectedSkinPack = newPackName;
                    }
                }
            }
        }
        catch (SkinPackCollection.DuplicatePackException ex)
        {
            await _dialogService.ShowErrorAsync(ex.Message, "Duplicate Skin Pack");
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync($"Error loading skin pack: {ex.Message}", "Error");
        }
    }

    /// <summary>
    /// Saves the current settings.
    /// </summary>
    public void SaveChanges()
    {
        if (_selectedSkinPack != null)
        {
            _settings.SelectedSkinpack = _selectedSkinPack;
        }
        
        if (_selectedSkin != null)
        {
            _settings.SelectedSkin = _selectedSkin;
        }
        
        _settings.Save();
        ApplyStartAtLogin();
    }

    private void ApplyStartAtLogin()
    {
        if (!_autoStart.IsSupported || _startAtLogin == _autoStart.IsEnabled)
            return;

        try
        {
            if (_startAtLogin)
                _autoStart.Enable();
            else
                _autoStart.Disable();
        }
        catch (Exception ex)
        {
            _ = _dialogService.ShowErrorAsync($"Could not change the start at login setting: {ex.Message}", "Error");
        }
    }



    public string MidnightExpressUrl => "https://www.buymeacoffee.com/codemade/e/194709";
    public string GitHubUrl => $"https://github.com/{Constants.GitHubUser}/{Constants.GitHubRepo}";
    public string CodeMadeUrl => "https://codemade.net";
    public string IssuesUrl => $"https://github.com/{Constants.GitHubUser}/{Constants.GitHubRepo}/issues";
    public string BuyMeACoffeeUrl => "https://buymeacoffee.com/codemade";
    public string Version => "Version " +
                             (Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "Development");
    public string? HasUpdateText { get; }


    private void OpenUrl(string url)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo(url)
            {
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(psi);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error opening {url}: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Opens the Midnight Express download page.
    /// </summary>
    [RelayCommand]
    public void OpenDownloadPage() => OpenUrl(MidnightExpressUrl);
    
    /// <summary>
    /// Opens the BuyMeACoffee page for donations
    /// </summary>
    [RelayCommand]
    public void BuyMeACoffee() => OpenUrl(BuyMeACoffeeUrl);
    
    [RelayCommand]
    public void OpenIssues() => OpenUrl(IssuesUrl);
    
    [RelayCommand]
    public void OpenGithub() => OpenUrl(GitHubUrl);
    
    [RelayCommand]
    public void OpenCodeMade() => OpenUrl(CodeMadeUrl);
    

    public new void Dispose()
    {
        // Dispose preview images
        foreach (var skinList in _skinsByPack.Values)
        {
            foreach (var skin in skinList)
            {
                skin.Dispose();
            }
        }
        
        base.Dispose();
    }

    float _scaling = 1;

    public void UpdateRenderScaling(float scaling)
    {
        if (Math.Abs(scaling - _scaling) > 0.01f)
        {
            _scaling = scaling;
            // Re-render every pack, not just the visible one: previews are cached per pack
            foreach (var skin in _skinsByPack.Values.SelectMany(skins => skins))
            {
                var bmp = RenderSkinPreview(skin.Skin, _scaling);
                skin.PreviewImage = bmp;
            }
        }
    }
}

/// <summary>
/// ViewModel for individual skin items in the settings.
/// </summary>
public class SkinItemViewModel : ViewModel<SkinItemViewModel>, IDisposable
{
    private string _name = string.Empty;
    private string _description = string.Empty;
    private DisposableWrapper<SKBitmap>? _previewImage;
    private bool _isSelected;
    private float _scaling;

    public required Skin Skin { get; init; }

    /// <summary>
    /// Name of the skin.
    /// </summary>
    public string Name
    {
        get => _name;
        set => this.RaiseAndSetIfChanged(ref _name, value);
    }

    public float Scaling
    {
        get => _scaling;
        set => this.RaiseAndSetIfChanged(ref _scaling, value);
    }

    /// <summary>
    /// Description of the skin.
    /// </summary>
    public string Description
    {
        get => _description;
        set => this.RaiseAndSetIfChanged(ref _description, value);
    }

    /// <summary>
    /// Preview image of the skin.
    /// </summary>
    public DisposableWrapper<SKBitmap>? PreviewImage
    {
        get => _previewImage;
        set
        {
            var oldPreview = _previewImage;
            if (this.RaiseAndSetIfChanged(ref _previewImage, value))
            {
                if (oldPreview != null)
                {
                    oldPreview.Dispose();
                }
                this.OnPropertyChanged(nameof(PreviewAvaloniaImage));
            }
        }
    }

    /// <summary>
    /// Avalonia image for binding.
    /// </summary>
    public IImage? PreviewAvaloniaImage => PreviewImage.ToAvaloniaImage();

    /// <summary>
    /// Whether this skin is currently selected.
    /// </summary>
    public bool IsSelected
    {
        get => _isSelected;
        set => this.RaiseAndSetIfChanged(ref _isSelected, value);
    }

    public new void Dispose()
    {
        _previewImage?.Dispose();
        _previewImage = null;
        base.Dispose();
    }
}
