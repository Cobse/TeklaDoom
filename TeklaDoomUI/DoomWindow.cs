using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using Tekla.Structures;

namespace TeklaDoomUI
{
    public class DoomWindow
    {
        private Process? doomProcess;

        public void Show()
        {
            try
            {
                string? pluginDirectory = null;

                // Try using Tekla's PropertyFileDirectories to find the plugin path
                try
                {
                    var teklaFiles = new TeklaStructuresFiles();
                    var propertyDirs = teklaFiles.PropertyFileDirectories;
                    
                    // Look for the extensions folder in the property directories
                    foreach (var dir in propertyDirs)
                    {
                        // Check if this is an extensions path
                        if (dir.Contains("extensions"))
                        {
                            var teklaDoomPath = Path.Combine(dir, "TeklaDoomUI");
                            if (Directory.Exists(teklaDoomPath))
                            {
                                pluginDirectory = teklaDoomPath;
                                break;
                            }
                        }
                    }

                    // If not found in extensions, try building path from any property directory
                    if (string.IsNullOrEmpty(pluginDirectory))
                    {
                        foreach (var dir in propertyDirs)
                        {
                            // Try to find the root Tekla directory and build path to extensions
                            var dirInfo = new DirectoryInfo(dir);
                            while (dirInfo != null && dirInfo.Name != "2024.0")
                            {
                                dirInfo = dirInfo.Parent;
                            }

                            if (dirInfo != null)
                            {
                                var extensionsPath = Path.Combine(dirInfo.FullName, "Environments", "common", "extensions", "TeklaDoomUI");
                                if (Directory.Exists(extensionsPath))
                                {
                                    pluginDirectory = extensionsPath;
                                    break;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the error but continue with fallback methods
                    System.Diagnostics.Debug.WriteLine($"Error using TeklaStructuresFiles: {ex.Message}");
                }

                // Fallback to assembly location methods
                if (string.IsNullOrEmpty(pluginDirectory))
                {
                    var assembly = Assembly.GetExecutingAssembly();
                    
                    if (!string.IsNullOrEmpty(assembly.Location))
                    {
                        pluginDirectory = Path.GetDirectoryName(assembly.Location);
                    }
                    else if (!string.IsNullOrEmpty(assembly.CodeBase))
                    {
                        var uri = new Uri(assembly.CodeBase);
                        pluginDirectory = Path.GetDirectoryName(uri.LocalPath);
                    }
                }

                // Last resort: hardcoded paths
                if (string.IsNullOrEmpty(pluginDirectory))
                {
                    var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    var searchPaths = new[]
                    {
                        Path.Combine(baseDir, "Environments", "common", "extensions", "TeklaDoomUI"),
                        Path.Combine(baseDir, "..", "Environments", "common", "extensions", "TeklaDoomUI"),
                        @"C:\TeklaStructures\2024.0\Environments\common\extensions\TeklaDoomUI"
                    };

                    pluginDirectory = searchPaths.FirstOrDefault(path => Directory.Exists(path));
                }

                if (string.IsNullOrEmpty(pluginDirectory) || !Directory.Exists(pluginDirectory))
                {
                    var assembly = Assembly.GetExecutingAssembly();
                    var propertyDirsDebug = "";
                    try
                    {
                        var teklaFiles = new TeklaStructuresFiles();
                        propertyDirsDebug = string.Join("\n", teklaFiles.PropertyFileDirectories);
                    }
                    catch { }

                    MessageBox.Show($"Could not locate plugin directory!\n\nProperty Directories:\n{propertyDirsDebug}\n\nAssembly Location: {assembly.Location}\nBase Directory: {AppDomain.CurrentDomain.BaseDirectory}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var doomExePath = Path.Combine(pluginDirectory, "managed-doom.exe");
                
                if (!File.Exists(doomExePath))
                {
                    MessageBox.Show($"Doom executable not found at: {doomExePath}\n\nPlugin directory: {pluginDirectory}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Check for IWAD file
                var iwadFiles = new[] { "DOOM2.WAD", "PLUTONIA.WAD", "TNT.WAD", "DOOM.WAD", "DOOM1.WAD", "FREEDOOM2.WAD", "FREEDOOM1.WAD" };
                var iwadPath = iwadFiles.Select(name => Path.Combine(pluginDirectory, name))
                                        .FirstOrDefault(path => File.Exists(path));

                // Also check in freedoom-0.13.0 subfolder
                if (string.IsNullOrEmpty(iwadPath))
                {
                    var freedoomFiles = new[] { "freedoom2.wad", "freedoom1.wad" };
                    iwadPath = freedoomFiles.Select(name => Path.Combine(pluginDirectory, "freedoom-0.13.0", name))
                                            .FirstOrDefault(path => File.Exists(path));
                }

                if (string.IsNullOrEmpty(iwadPath))
                {
                    var result = MessageBox.Show(
                        "No IWAD file found!\n\n" +
                        "To play Doom, you need a game data file (IWAD).\n\n" +
                        "FREE OPTION:\n" +
                        "1. Download Freedoom from: https://freedoom.github.io/download.html\n" +
                        "2. Extract FREEDOOM2.WAD or FREEDOOM1.WAD\n" +
                        "3. Copy it to: " + pluginDirectory + "\n\n" +
                        "Or use an original Doom WAD file (DOOM.WAD, DOOM2.WAD, etc.)\n\n" +
                        "Open download page in browser?",
                        "IWAD File Required",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Information);

                    if (result == MessageBoxResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = "https://freedoom.github.io/download.html",
                            UseShellExecute = true
                        });
                    }
                    return;
                }

                var startInfo = new ProcessStartInfo
                {
                    FileName = doomExePath,
                    Arguments = $"-iwad \"{iwadPath}\"",
                    WorkingDirectory = pluginDirectory,
                    UseShellExecute = false
                };

                doomProcess = Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting Doom: {ex.Message}\n\nStack trace:\n{ex.StackTrace}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void Close()
        {
            if (doomProcess != null && !doomProcess.HasExited)
            {
                doomProcess.Kill();
                doomProcess.Dispose();
            }
        }
    }
}