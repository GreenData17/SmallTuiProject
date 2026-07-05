# ConsoleTUI

A lightweight C# console TUI with a scrolling message history, a live text input line, and per-line color support. Rendering and input run on background threads so your main thread stays free.

## Basic usage

```csharp
using ConsoleTUI;

var tui = new TUI();

// React to user input
tui.OnInputSubmitted += (_, e) => {
    tui.AddMessage($"You said: {e.Input}");
};

// React to the user pressing Escape
tui.OnTuiQuitted += (_, _) => {
    // clean up / exit
};

// Keep the app alive while the TUI is running
while (tui.IsRunning) Thread.Sleep(100);
```

## Adding messages

```csharp
// Default white text on black background
tui.AddMessage("Hello, world!");

// Custom colors
tui.AddMessage("Warning!", ConsoleColor.Yellow, ConsoleColor.Black);
tui.AddMessage("Error!", ConsoleColor.White, ConsoleColor.Red);
```

## Keybindings

| Key       | Action                              |
|-----------|-------------------------------------|
| Enter     | Submit the current input line       |
| Backspace | Delete the last character           |
| Escape    | Quit the TUI                        |

## Events

| Event             | When it fires                          | Args                  |
|-------------------|----------------------------------------|-----------------------|
| `OnInputSubmitted` | User presses Enter                    | `InputEventArgs.Input` — the submitted text |
| `OnTuiQuitted`    | User presses Escape                    | `EventArgs.Empty`     |

## Notes

- The TUI requires at least 6 terminal rows to render. If the window is smaller it shows a resize warning instead.
- History scrolls automatically — only the lines that fit the current terminal height are shown, newest at the bottom.
