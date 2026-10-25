# Usher

Usher is a small library for Dalamud plugins that walks a player through a plugin's windows. It dims the screen, lights up one window, tab or button, points an arrow at it and shows a card that says what it is for.

- Tutorials are JSON files, shipped with the plugin. No code per tutorial.
- Windows and tabs are found by name, with no change to the plugin.
- Buttons and other controls are found by their ImGui ID, or by a region of the window.
- A step moves on with Next, or by itself when the player clicks the target, opens a window or picks a tab.
- Progress is remembered, and a ready-made list lets players start, continue or repeat a tutorial.

## Requirements

- A Dalamud plugin on API 15 and .NET 10.

## Using it

Reference the project, or build it and reference `Usher.dll`, and ship the tutorial files beside the plugin:

```xml
<ItemGroup>
  <ProjectReference Include="..\..\usher\Usher\Usher.csproj" />
  <Content Include="tutorials\*.json" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

```csharp
usher = new TutorialGuide(new GuideOptions
{
    Name = "MyPlugin",
    Folders = [Path.Combine(pluginFolder, "tutorials")],
    ProgressFile = Path.Combine(configFolder, "tutorial-progress.json"),
});
pluginInterface.UiBuilder.Draw += usher.Draw;

usher.Start("myplugin.first-steps");   // run one
usher.DrawList();                      // or draw the list inside a window of your own
```

Call `usher.Dispose()` on the way out.

## A tutorial file

```jsonc
{
  "id": "myplugin.first-steps",
  "title": "First steps",
  "plugin": "MyPlugin",
  "steps": [
    {
      "title": "Open Settings",
      "body": "Type /myplugin in chat.",
      "target": { "kind": "window", "window": "###myplugin-settings" },
      "advance": { "on": "windowOpens" }
    },
    {
      "title": "The Account tab",
      "body": "Click the Account tab.",
      "target": { "kind": "tab", "window": "###myplugin-settings", "tab": "Account" },
      "advance": { "on": "tabSelected" }
    }
  ]
}
```

A target is a `window`, a `tab`, an `item` or a `region`. A step advances on `next`, `click`, `windowOpens`, `windowCloses` or `tabSelected`. `samples\phantasmagoria.first-steps.json` is a real file, and the Inspect tick box in the list shows the names and IDs under the mouse while you write one.

## Building

Needs the .NET 10 SDK and XIVLauncher. Run `dotnet build`.

## Source

Usher is public so it can be read, and built together with [Phantasmagoria](https://github.com/phantasmagoria-xiv/Phantasmagoria). It has no licence: all rights reserved.
