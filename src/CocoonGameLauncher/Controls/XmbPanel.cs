using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace CocoonGameLauncher.Controls;

public sealed class XmbPanel : Panel
{
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<XmbPanel, Orientation>(nameof(Orientation), inherits: true);

    public static readonly StyledProperty<double> PositionProperty =
        AvaloniaProperty.Register<XmbPanel, double>(nameof(Position));

    public static readonly StyledProperty<double> ItemSpacingProperty =
        AvaloniaProperty.Register<XmbPanel, double>(nameof(ItemSpacing), 10, true);

    public static readonly StyledProperty<double> SelectedGapProperty =
        AvaloniaProperty.Register<XmbPanel, double>(nameof(SelectedGap), 30, true);

    public static readonly StyledProperty<double> AnchorProperty =
        AvaloniaProperty.Register<XmbPanel, double>(nameof(Anchor), 0.5, true);
    
    public static readonly StyledProperty<int?> VisibleCountProperty =
        AvaloniaProperty.Register<XmbPanel, int?>(nameof(VisibleCount), null, true);

    static XmbPanel()
    {
        AffectsMeasure<XmbPanel>(OrientationProperty);
        AffectsArrange<XmbPanel>(OrientationProperty, PositionProperty, ItemSpacingProperty,
            SelectedGapProperty, AnchorProperty, VisibleCountProperty);
    }

    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public double Position { get => GetValue(PositionProperty); set => SetValue(PositionProperty, value); }
    public double ItemSpacing { get => GetValue(ItemSpacingProperty); set => SetValue(ItemSpacingProperty, value); }
    public double SelectedGap { get => GetValue(SelectedGapProperty); set => SetValue(SelectedGapProperty, value); }
    public double Anchor { get => GetValue(AnchorProperty); set => SetValue(AnchorProperty, value); }
    public int? VisibleCount { get => GetValue(VisibleCountProperty); set => SetValue(VisibleCountProperty, value); }

    protected override Size MeasureOverride(Size availableSize)
    {
        var vertical = Orientation == Orientation.Vertical;

        var childConstraint = vertical
            ? new Size(availableSize.Width, double.PositiveInfinity)
            : new Size(double.PositiveInfinity, availableSize.Height);

        var cross = 0.0;
        foreach (var child in Children)
        {
            child.Measure(childConstraint);
            cross = Math.Max(cross, vertical ? child.DesiredSize.Width : child.DesiredSize.Height);
        }

        if (double.IsInfinity(cross))
            cross = 0;

        return vertical
            ? new Size(cross, double.IsInfinity(availableSize.Height) ? 0 : availableSize.Height)
            : new Size(double.IsInfinity(availableSize.Width) ? 0 : availableSize.Width, cross);
    }
    
    private (double Before, double After) ComputeHalves(double length, double center, bool vertical)
    {
        var maxChildSize = Children
            .Select(child => vertical ? child.DesiredSize.Height : child.DesiredSize.Width)
            .Prepend(0.0)
            .Max();

        var pitch = maxChildSize + ItemSpacing;
        if (pitch <= 0)
            return (1, 1);

        var maxBefore = StepsFor(center);
        var maxAfter = StepsFor(length - center);

        var before = maxBefore;
        var after = maxAfter;

        if (VisibleCount is > 0 and var count)
        {
            var budget = count - 1;

            if (maxBefore + maxAfter > budget)
            {
                before = (int)Math.Ceiling(budget * (double)maxBefore / (maxBefore + maxAfter));
                after = budget - before;

                if (before > maxBefore) { after += before - maxBefore; before = maxBefore; }
                if (after > maxAfter)   { before += after - maxAfter; after = maxAfter; }
            }
        }

        return (before + 1, after + 1);

        int StepsFor(double side)
        {
            var steps = Math.Floor((side - SelectedGap - maxChildSize / 2) / pitch);
            return (int)Math.Max(0, steps);
        }
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var vertical = Orientation == Orientation.Vertical;
        var length = vertical ? finalSize.Height : finalSize.Width;
        var center = length * Anchor;
        var (halfBefore, halfAfter) = ComputeHalves(length, center, vertical);

        for (var i = 0; i < Children.Count; i++)
        {
            var child = Children[i];
            var d = i - Position;
            var abs = Math.Abs(d);

            var size = child.DesiredSize;

            var rect = vertical
                ? new Rect(0, center + d * (size.Height + ItemSpacing) + Math.Clamp(d, -1, 1) * SelectedGap - size.Height / 2, finalSize.Width, size.Height)
                : new Rect(center + d * (size.Width + ItemSpacing) + Math.Clamp(d, -1, 1) * SelectedGap - size.Width / 2, 0, size.Width, finalSize.Height);

            child.Arrange(rect);

            var half = d < 0 ? halfBefore : halfAfter;
            var t = abs / half;
            child.Opacity = t >= 1 ? 0 : 1 - t;
            child.IsHitTestVisible = t < 1;
        }
        return finalSize;
    }
}