using System.Text;

namespace MauiFormattedStringCrash;

public partial class MainPage : ContentPage
{
    private static readonly string[] Paragraphs =
    [
        "Paddle through Harbor Inlet and along the marsh edge where osprey nests and shorebird habitat are visible at low tide.",
        "The numbered route notes include launch alternatives and short detours, but parking at several access points can fill quickly on weekends.",
        "Stops are listed in clockwise order for orientation only; paddlers can start at any public launch and build a shorter loop.",
        "Some points are water-access only, so weather, current, and skill level should guide route planning before departure."
    ];

    private static readonly string LinkText = "Open the route notes and safety checklist";

    private int _reloadCount;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnShowSafeClicked(object? sender, EventArgs e)
    {
        var formatted = CreateFormattedText();
        SafeLabel.FormattedText = formatted;
        CrashyLabel.FormattedText = null;
        StatusLabel.Text = "Safe version rendered. It uses the same FormattedText content, but avoids MaxLines/TailTruncation and is only visually clipped by HeightRequest.";
    }

    private void OnTriggerUnsafeClicked(object? sender, EventArgs e)
    {
        // Recreate text repeatedly to increase likelihood of hitting the Android layout bug
        // after the user explicitly triggers it.
        for (int i = 0; i < 8; i++)
        {
            CrashyLabel.FormattedText = CreateFormattedText();
        }

        SafeLabel.FormattedText = null;
        StatusLabel.Text = "Unsafe version triggered. This applies FormattedText + MaxLines + TailTruncation to the same content and may throw during Android layout.";
    }

    private void OnClearClicked(object? sender, EventArgs e)
    {
        SafeLabel.FormattedText = null;
        CrashyLabel.FormattedText = null;
        StatusLabel.Text = "Cleared both labels. Use Show safe version first, then Trigger unsafe version.";
    }

    private FormattedString CreateFormattedText()
    {
        _reloadCount++;

        var formatted = new FormattedString();

        var body = new StringBuilder();
        foreach (var p in Paragraphs)
        {
            body.Append(p);
            body.Append("\n\n");
        }
        body.Append($"Reload cycle: {_reloadCount}. ");

        formatted.Spans.Add(new Span
        {
            Text = body.ToString(),
            TextColor = Colors.White
        });

        var linkSpan = new Span
        {
            Text = LinkText,
            TextColor = Colors.LightSkyBlue,
            TextDecorations = TextDecorations.Underline
        };

        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) =>
        {
            await Launcher.Default.OpenAsync("https://example.com/repro-water-route");
        };
        linkSpan.GestureRecognizers.Add(tap);

        formatted.Spans.Add(linkSpan);

        return formatted;
    }
}
