using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using MCServerBuilder.Models;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Controls.ApplicationLifetimes;
using MCServerBuilder.Views;
using System.Text.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Diagnostics;

namespace MCServerBuilder.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private MinecraftServer _server = new();
        private string _serverPath = string.Empty;
        private string _serverOutput = string.Empty;
        private bool _showSnapshots;
        private bool _enableMods;
        private bool _enablePlugins;
        private bool _acceptEula;
        private bool _isStarting;
        private string _ramAmount = "4G";
        private ObservableCollection<string> _availableVersions = new();
        private string _selectedVersion = string.Empty;

        public MinecraftServer Server
        {
            get => _server;
            set
            {
                if (_server != value)
                {
                    _server = value;
                    OnPropertyChanged(nameof(Server));
                }
            }
        }

        public string ServerPath
        {
            get => _serverPath;
            set
            {
                if (_serverPath != value)
                {
                    _serverPath = value;
                    OnPropertyChanged(nameof(ServerPath));
                }
            }
        }

        public string ServerOutput
        {
            get => _serverOutput;
            set
            {
                if (_serverOutput != value)
                {
                    _serverOutput = value;
                    OnPropertyChanged(nameof(ServerOutput));
                }
            }
        }

        public bool ShowSnapshots
        {
            get => _showSnapshots;
            set
            {
                if (_showSnapshots != value)
                {
                    _showSnapshots = value;
                    OnPropertyChanged(nameof(ShowSnapshots));
                    Task.Run(RefreshVersions);
                }
            }
        }

        public bool EnableMods
        {
            get => _enableMods;
            set
            {
                if (_enableMods != value)
                {
                    _enableMods = value;
                    OnPropertyChanged(nameof(EnableMods));
                }
            }
        }

        public bool EnablePlugins
        {
            get => _enablePlugins;
            set
            {
                if (_enablePlugins != value)
                {
                    _enablePlugins = value;
                    OnPropertyChanged(nameof(EnablePlugins));
                }
            }
        }

        public bool AcceptEula
        {
            get => _acceptEula;
            set
            {
                if (_acceptEula != value)
                {
                    _acceptEula = value;
                    OnPropertyChanged(nameof(AcceptEula));
                }
            }
        }

        public bool IsStarting
        {
            get => _isStarting;
            set
            {
                if (_isStarting != value)
                {
                    _isStarting = value;
                    OnPropertyChanged(nameof(IsStarting));
                }
            }
        }

        public string RamAmount
        {
            get => _ramAmount;
            set
            {
                if (_ramAmount != value)
                {
                    _ramAmount = value;
                    OnPropertyChanged(nameof(RamAmount));
                }
            }
        }

        public ObservableCollection<string> AvailableVersions
        {
            get => _availableVersions;
            set
            {
                if (_availableVersions != value)
                {
                    _availableVersions = value;
                    OnPropertyChanged(nameof(AvailableVersions));
                }
            }
        }

        public string SelectedVersion
        {
            get => _selectedVersion;
            set
            {
                if (_selectedVersion != value)
                {
                    _selectedVersion = value;
                    OnPropertyChanged(nameof(SelectedVersion));
                }
            }
        }

        public MainWindowViewModel()
        {
            Server = new MinecraftServer();
            AvailableVersions = new ObservableCollection<string>();
            RamAmount = "4G";
            Task.Run(RefreshVersions);
        }

        [RelayCommand]
        private async Task SelectFolder()
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop &&
                desktop.MainWindow?.StorageProvider is { } storageProvider)
            {
                var folder = await storageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
                {
                    Title = "Seleccionar carpeta para el servidor",
                    AllowMultiple = false
                });

                if (folder.Count > 0)
                {
                    ServerPath = folder[0].Path.LocalPath;
                }
            }
        }

        [RelayCommand]
        private async Task RefreshVersions()
        {
            try
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string releasesPath = Path.Combine(baseDirectory, "Resources", "ServerJars", "Releases");
                string snapshotsPath = Path.Combine(baseDirectory, "Resources", "ServerJars", "Snapshots");

                var versions = new List<string>();

                if (Directory.Exists(releasesPath))
                {
                    versions.AddRange(Directory.GetFiles(releasesPath, "*.jar")
                        .Select(file => Path.GetFileNameWithoutExtension(file)
                            .Replace("minecraft_server.", "")));
                }

                if (ShowSnapshots && Directory.Exists(snapshotsPath))
                {
                    versions.AddRange(Directory.GetFiles(snapshotsPath, "*.jar")
                        .Select(file => Path.GetFileNameWithoutExtension(file)
                            .Replace("minecraft_server.", "")));
                }

                AvailableVersions = new ObservableCollection<string>(versions.OrderByDescending(v => v));

                if (AvailableVersions.Any())
                {
                    SelectedVersion = AvailableVersions.First();
                }
            }
            catch (Exception ex)
            {
                await ShowDialog("Error", $"Error al obtener las versiones: {ex.Message}");
            }
        }


        private async Task UpdateServerProperties()
        {
            var serverPath = Path.Combine(ServerPath, Server.FolderName);
            var propertiesPath = Path.Combine(serverPath, "server.properties");

            if (!File.Exists(propertiesPath)) return;

            var properties = new Dictionary<string, string>
            {
                ["server-port"] = Server.Port.ToString(),
                ["max-players"] = Server.MaxPlayers.ToString(),
                ["difficulty"] = Server.Difficulty,
                ["gamemode"] = Server.GameMode,
                ["motd"] = Server.Motd,
                ["server-name"] = Server.ServerName
            };

            var lines = await File.ReadAllLinesAsync(propertiesPath);
            var newLines = new List<string>();

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                {
                    newLines.Add(line);
                    continue;
                }

                var parts = line.Split('=', 2);
                if (parts.Length != 2) continue;

                var key = parts[0].Trim();
                if (properties.TryGetValue(key, out var value))
                {
                    newLines.Add($"{key}={value}");
                    properties.Remove(key);
                }
                else
                {
                    newLines.Add(line);
                }
            }

            foreach (var prop in properties)
            {
                newLines.Add($"{prop.Key}={prop.Value}");
            }

            await File.WriteAllLinesAsync(propertiesPath, newLines);
        }

        private async Task UpdateEula()
        {
            var serverPath = Path.Combine(ServerPath, Server.FolderName);
            var eulaPath = Path.Combine(serverPath, "eula.txt");

            if (!File.Exists(eulaPath)) return;

            var lines = await File.ReadAllLinesAsync(eulaPath);
            var newLines = new List<string>();

            foreach (var line in lines)
            {
                if (line.StartsWith("eula="))
                {
                    newLines.Add($"eula={AcceptEula.ToString().ToLower()}");
                }
                else
                {
                    newLines.Add(line);
                }
            }

            await File.WriteAllLinesAsync(eulaPath, newLines);
        }

        [RelayCommand]
        private async Task CreateServer()
        {
            if (string.IsNullOrEmpty(ServerPath))
            {
                await ShowDialog("Error", "Por favor, selecciona una carpeta para el servidor.");
                return;
            }

            if (!AcceptEula)
            {
                await ShowDialog("Error", "Debes aceptar el EULA de Minecraft para continuar.");
                return;
            }

            try
            {
                IsStarting = true;
                var serverPath = Path.Combine(ServerPath, Server.FolderName);
                Directory.CreateDirectory(serverPath);

                // Descargar el servidor
                var manifestPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "version_manifest.json");
                var json = await File.ReadAllTextAsync(manifestPath);
                var manifest = JsonSerializer.Deserialize<VersionManifest>(json);

                if (manifest == null)
                {
                    throw new Exception("No se pudo leer el manifest de versiones");
                }

                var version = manifest.Versions.FirstOrDefault(v => v.Id == SelectedVersion);
                if (version == null)
                {
                    throw new Exception("Versión no encontrada");
                }

                // Descargar el archivo jar del servidor
                using (var client = new HttpClient())
                {
                    var serverJar = Path.Combine(serverPath, "server.jar");
                    var response = await client.GetAsync(version.Url);
                    response.EnsureSuccessStatusCode();
                    using (var fs = new FileStream(serverJar, FileMode.Create))
                    {
                        await response.Content.CopyToAsync(fs);
                    }
                }

                // Ejecutar el servidor para generar archivos
                var startInfo = new ProcessStartInfo
                {
                    FileName = "java",
                    Arguments = $"-Xmx{RamAmount} -jar server.jar nogui",
                    WorkingDirectory = serverPath,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                var process = new Process { StartInfo = startInfo };
                process.OutputDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        ServerOutput += e.Data + Environment.NewLine;
                    }
                };
                process.ErrorDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        ServerOutput += "ERROR: " + e.Data + Environment.NewLine;
                    }
                };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                await process.WaitForExitAsync();

                // Actualizar server.properties y eula.txt
                await UpdateServerProperties();
                await UpdateEula();

                await ShowDialog("Éxito", "El servidor se ha creado correctamente.");
            }
            catch (Exception ex)
            {
                await ShowDialog("Error", $"Error al crear el servidor: {ex.Message}");
            }
            finally
            {
                IsStarting = false;
            }
        }

        private async Task ShowDialog(string title, string message)
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop &&
                desktop.MainWindow is Window mainWindow)
            {
                var dialog = new MessageBoxWindow
                {
                    Title = title,
                    Message = message
                };
                await dialog.ShowDialog(mainWindow);
            }
        }

        [RelayCommand]
        private async Task StartServer()
        {
            try
            {
                IsStarting = true;
                Server.SetRunningState(true);
                ServerOutput = "Iniciando servidor...\n";
                // Aquí iría la lógica para iniciar el servidor
            }
            catch (Exception ex)
            {
                Server.SetRunningState(false);
                await ShowDialog("Error", $"Error al iniciar el servidor: {ex.Message}");
            }
            finally
            {
                IsStarting = false;
            }
        }

        [RelayCommand]
        private async Task StopServer()
        {
            try
            {
                Server.SetRunningState(false);
                ServerOutput += "Deteniendo servidor...\n";
                // Aquí iría la lógica para detener el servidor
            }
            catch (Exception ex)
            {
                await ShowDialog("Error", $"Error al detener el servidor: {ex.Message}");
            }
        }
    }
}
