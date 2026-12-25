using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using TheCityGuidebook.Models;

namespace TheCityGuidebook.Views;

public sealed class LinkedTextBlock : TextBlock
{
    private static readonly Regex LinkPattern = new(
        @"\[\[(term|district):([^|\]]+)\|([^\]]+)\]\]",
        RegexOptions.Compiled);

    public static readonly DependencyProperty ContentTextProperty =
        DependencyProperty.Register(
            nameof(ContentText),
            typeof(string),
            typeof(LinkedTextBlock),
            new PropertyMetadata("", OnContentTextChanged));

    public static readonly DependencyProperty LinkCommandProperty =
        DependencyProperty.Register(
            nameof(LinkCommand),
            typeof(ICommand),
            typeof(LinkedTextBlock),
            new PropertyMetadata(null, OnLinkCommandChanged));


    public string ContentText
    {
        get => (string)GetValue(ContentTextProperty);
        set => SetValue(ContentTextProperty, value);
    }

    public ICommand? LinkCommand
    {
        get => (ICommand?)GetValue(LinkCommandProperty);
        set => SetValue(LinkCommandProperty, value);
    }

    private static void OnContentTextChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs e)
    {
        ((LinkedTextBlock)dependencyObject).BuildInlines();
    }

    private static void OnLinkCommandChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
    {
        ((LinkedTextBlock)dependencyObject).BuildInlines();
    }

    private void BuildInlines()
    {
        Inlines.Clear();

        var text = ContentText ?? "";
        var position = 0;

        foreach (Match match in LinkPattern.Matches(text))
        {
            if (match.Index > position)
                Inlines.Add(new Run(text[position..match.Index]));

            var type = match.Groups[1].Value;
            var target = match.Groups[2].Value.Trim();
            var label = match.Groups[3].Value;

            InternalLinkTarget? linkTarget = type switch
            {
                "term" when target.Length > 0 =>
                    new(InternalLinkKind.Term, target),

                "district" when int.TryParse(target, out var districtNumber)
                    && districtNumber > 0 =>
                    new(InternalLinkKind.District, districtNumber.ToString()),

                _ => null
            };

            if (linkTarget is null)
            {
                Inlines.Add(new Run(match.Value));
            }
            else
            {
                Inlines.Add(new Hyperlink(new Run(label))
                {
                    Command = LinkCommand,
                    CommandParameter = linkTarget
                });
            }

            position = match.Index + match.Length;
        }

        if (position < text.Length)
            Inlines.Add(new Run(text[position..]));
    }
}