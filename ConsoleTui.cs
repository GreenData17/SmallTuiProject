using System;

namespace ConsoleTUI {
    /// <summary>Event arguments carrying the text submitted from the TUI input line.</summary>
    class InputEventArgs : EventArgs {
        /// <summary>The text that was in the input field when Enter was pressed.</summary>
        public string Input { get; }

        /// <summary>Creates a new <see cref="InputEventArgs"/> with the given input text.</summary>
        public InputEventArgs(string input) => Input = input;
    }

    /// <summary>A line of output to be rendered in the TUI history, including its colors.</summary>
    class OutputObject {
        /// <summary>The text content of this output line.</summary>
        public string Output { get; }

        /// <summary>The foreground (text) color for this line.</summary>
        public ConsoleColor Foreground { get; }

        /// <summary>The background color for this line.</summary>
        public ConsoleColor Background { get; }

        /// <summary>Creates a new <see cref="OutputObject"/> with the given text and colors.</summary>
        public OutputObject(string ouput, ConsoleColor foreground, ConsoleColor background) {
            Output = ouput;
            Foreground = foreground;
            Background = background;
        }
    }

    /// <summary>
    /// A simple console TUI with a scrolling message history, a text input line, and color support.
    /// Rendering and input are handled on background threads.
    /// </summary>
    class TUI {
        private bool _isRunning = true;

        /// <summary>Whether the TUI is still active. False after Escape is pressed.</summary>
        public bool IsRunning {get { return _isRunning; } }

        private int _bufferHeight = 0;
        private int _bufferWidth = 0;

        private List<OutputObject> _output = [];
        private string _input = "";

        private List<Task> _tasks = [];

        /// <summary>Fired when the user presses Enter. The event args carry the submitted input text.</summary>
        public event EventHandler<InputEventArgs>? OnInputSubmitted;

        /// <summary>Fired when the user presses Escape to quit the TUI.</summary>
        public event EventHandler? OnTuiQuitted;

        /// <summary>Starts the TUI, launching background threads for rendering and input handling.</summary>
        public TUI() {
            _tasks.Add(Task.Run(() => DetectChanges()));
            _tasks.Add(Task.Run(() => Update()));
        }

        /// <summary>Appends a message to the history using the default white-on-black colors.</summary>
        public void AddMessage(string message) {
            _output.Add(new(message, ConsoleColor.White, ConsoleColor.Black));
        }

        /// <summary>Appends a message to the history with the specified foreground and background colors.</summary>
        public void AddMessage(string message, ConsoleColor foreground = ConsoleColor.White, ConsoleColor background = ConsoleColor.Black) {
            _output.Add(new(message, foreground, background));
        }

        /// <summary>Render loop running on a background thread. Redraws the TUI every 50ms.</summary>
        private void Update() {
            while (_isRunning) {
                if (Console.BufferHeight != _bufferHeight) _bufferHeight = Console.BufferHeight;
                if (Console.BufferWidth != _bufferWidth) _bufferWidth = Console.BufferWidth;

                UpdateTUI();
                Thread.Sleep(50);
            }
        }

        /// <summary>Clears the console and redraws the message history, separator, input line, and hint.</summary>
        private void UpdateTUI() {
            Console.Clear();
            ResetConsoleColor();
            int realBufferHeight = _bufferHeight-4;

            if (realBufferHeight <= 2) {
                DrawWarning();
                return;
            }

            OutputObject[] output;
            if (_output.Count < realBufferHeight) {
                output = _output.ToArray();
                Console.SetCursorPosition(0, realBufferHeight - _output.Count);
            } else {
                output = _output.GetRange(_output.Count - realBufferHeight, realBufferHeight).ToArray();
            }

            foreach(OutputObject outputLine in output) {
                SetConsoleColor(outputLine.Foreground, outputLine.Background);
                Console.WriteLine(outputLine.Output);
            }

            ResetConsoleColor();

            Console.WriteLine(new String('─', _bufferWidth));
            Console.WriteLine("> " + _input);
            SetConsoleColor(ConsoleColor.DarkGray);
            Console.WriteLine("Press Esc to end the TUI");
            ResetConsoleColor();
            Console.SetCursorPosition(2 + _input.Length, realBufferHeight + 1);
        }

        /// <summary>Displays a warning message when the terminal window is too small to render the TUI.</summary>
        private void DrawWarning() {
            Console.WriteLine();
            Console.WriteLine(" -- Window height is too small --");
        }

        /// <summary>Input loop running on a background thread. Handles Enter, Escape, Backspace, and character input.</summary>
        private void DetectChanges() {
            while (_isRunning) {
                ConsoleKeyInfo input = Console.ReadKey(intercept: true);

                if (input.Key == ConsoleKey.Escape) {
                    OnTuiQuitted?.Invoke(this, new());
                    _isRunning = false;
                    Console.Clear();
                } else if (input.Key == ConsoleKey.Enter) {
                    OnInputSubmitted?.Invoke(this, new InputEventArgs(_input));
                    _input = "";
                } else if (input.Key == ConsoleKey.Backspace){
                    if (_input.Count() == 0) continue;
                    _input = _input.Remove(_input.Count() - 1);
                } else {
                    _input += input.KeyChar;
                }
            }
        }

        /// <summary>Sets the console foreground and background colors.</summary>
        private void SetConsoleColor(ConsoleColor foregorund = ConsoleColor.White, ConsoleColor background = ConsoleColor.Black) {
            Console.ForegroundColor = foregorund;
            Console.BackgroundColor = background;
        }

        /// <summary>Resets the console colors to white-on-black.</summary>
        private void ResetConsoleColor() {
            SetConsoleColor(ConsoleColor.White, ConsoleColor.Black);
        }

        /// <summary>Stops the background threads, waits for them to finish, disposes their tasks, and resets the console.</summary>
        ~TUI() {
            _isRunning = false;
            Task.WaitAll([.. _tasks]);
            foreach (Task task in _tasks) {
                task.Dispose();
            }
            Console.Clear();
            ResetConsoleColor();
        }
    }
}
