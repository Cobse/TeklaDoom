# TeklaDoom

A Tekla Structures plugin that allows you to play Doom from within Tekla!

## Architecture

This project uses a two-part architecture to work around .NET version compatibility:

1. **TeklaDoomUI** (.NET Framework 4.8) - The Tekla plugin that integrates with Tekla Structures
2. **managed-doom** (.NET 8.0) - The actual Doom game engine (external dependency)

The plugin launches Doom as a separate process, allowing the modern .NET 8.0 Doom engine to run alongside the .NET Framework 4.8 Tekla plugin.

## Build Process

The build automatically copies all necessary files to:
```
C:\TeklaStructures\2024.0\Environments\common\extensions\TeklaDoom
```

This includes:
- TeklaDoomUI.dll (the Tekla plugin)
- managed-doom.exe (the Doom game executable)
- All required dependencies for both components

## Usage

1. Build the solution (builds both ManagedDoom and TeklaDoomUI)
2. Open Tekla Structures 2024.0
3. Load the TeklaDoom plugin
4. Call `DoomWindow.Show()` to launch Doom in a separate window

## Components

- **DoomWindow.cs** - Simple launcher that starts the Doom executable as a separate process
- **DoomPlugin.cs** - Tekla plugin entry point
- **MainWindow.xaml** - WPF interface for the plugin

## Requirements

- Tekla Structures 2024.0
- .NET Framework 4.8 (for the plugin)
- .NET 8.0 Runtime (for Doom engine)
