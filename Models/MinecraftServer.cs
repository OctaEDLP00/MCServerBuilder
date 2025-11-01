using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;

namespace MCServerBuilder.Models
{
  public class MinecraftServer : INotifyPropertyChanged
  {
    private string _serverName = "Minecraft Server";
    private string _motd = "A Minecraft Server";
    private string _difficulty = "normal";
    private string _gameMode = "survival";
    private int _port = 25565;
    private int _maxPlayers = 20;
    private string _ramAmount = "4G";
    private bool _isRunning;
    private string _folderName = "minecraft_server";
    private bool _enablePlugins;
    private bool _enableMods;

    public string ServerName
    {
      get => _serverName;
      set => SetProperty(ref _serverName, value);
    }

    public string Motd
    {
      get => _motd;
      set => SetProperty(ref _motd, value);
    }

    public string Difficulty
    {
      get => _difficulty;
      set => SetProperty(ref _difficulty, value);
    }

    public string GameMode
    {
      get => _gameMode;
      set => SetProperty(ref _gameMode, value);
    }

    public int Port
    {
      get => _port;
      set => SetProperty(ref _port, value);
    }

    public int MaxPlayers
    {
      get => _maxPlayers;
      set => SetProperty(ref _maxPlayers, value);
    }

    public string RamAmount
    {
      get => _ramAmount;
      set => SetProperty(ref _ramAmount, value);
    }

    public bool IsRunning => _isRunning;

    public string FolderName
    {
      get => _folderName;
      set => SetProperty(ref _folderName, value);
    }

    public bool EnablePlugins
    {
      get => _enablePlugins;
      set => SetProperty(ref _enablePlugins, value);
    }

    public bool EnableMods
    {
      get => _enableMods;
      set => SetProperty(ref _enableMods, value);
    }

    public void SetRunningState(bool state)
    {
      if (_isRunning != state)
      {
        _isRunning = state;
        OnPropertyChanged(nameof(IsRunning));
      }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
      PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
      if (EqualityComparer<T>.Default.Equals(field, value)) return false;
      field = value;
      OnPropertyChanged(propertyName);
      return true;
    }
  }
}
