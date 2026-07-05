using ConsoleTUI;

namespace SmallTuiProject {
    class Program {
        private static TUI tui = new();

        private static void Main(string[] args) {
            tui.OnInputSubmitted += HandleInput;

            tui.AddMessage("Hello World");

            while(tui.IsRunning) {}
        }

        private static void HandleInput(object? sender, InputEventArgs e) {
            if (e.Input.StartsWith("#")) {
                string input = e.Input.Remove(0, 1);
                tui.AddMessage(input, ConsoleColor.Green);
            } else {
                tui.AddMessage(e.Input);
            }
        }
    }
}