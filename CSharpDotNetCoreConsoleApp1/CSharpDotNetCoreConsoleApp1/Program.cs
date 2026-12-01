namespace CSharpDotNetCoreConsoleApp1 {
    using System.Collections.Generic;
    using Spectre.Console;

    internal static class Program {
        private static readonly string[] Versions = [
            "v060602",
            "v060604",
            "v090700",
            "v090806",
            "v57",
            "v101102",
            "v121202",
            "v121301",
            "v12170000",
            "v12170001",
            "v12170002"
        ];

        private static readonly (int Index, string Text)[] IndexedVersions = Versions.Select((text, index) => (Index: index, Text: text)).ToArray();

        static void Main(string[] args) {
            var sprompt = new SelectionPrompt<(int Index, string Text)>()
                .Title("Select a [green]version[/]:")
                .PageSize(5)
                .WrapAround()
                .UseConverter(v => $"{v.Index:D2}. {v.Text}") // Display only the text
                .AddChoices(IndexedVersions)
                .DefaultValue(IndexedVersions[9]);

            sprompt.SearchEnabled = true;
            var version = AnsiConsole.Prompt(sprompt);

            AnsiConsole.MarkupLine($"You selected: [green]{version}[/]");
        }
    }
}
