using System;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;

namespace CocoonGameLauncher.Controls;

public class XmbListBox : ListBox
{
    private static readonly StyledProperty<Orientation> OrientationProperty =
        XmbPanel.OrientationProperty.AddOwner<XmbListBox>();
    private static readonly StyledProperty<double> ItemSpacingProperty =
        XmbPanel.ItemSpacingProperty.AddOwner<XmbListBox>();
    private static readonly StyledProperty<double> SelectedGapProperty =
        XmbPanel.SelectedGapProperty.AddOwner<XmbListBox>();
    private static readonly StyledProperty<double> AnchorProperty =
        XmbPanel.AnchorProperty.AddOwner<XmbListBox>();
    private static readonly StyledProperty<int?> VisibleCountProperty =
        XmbPanel.VisibleCountProperty.AddOwner<XmbListBox>();

    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public double ItemSpacing { get => GetValue(ItemSpacingProperty); set => SetValue(ItemSpacingProperty, value); }
    public double SelectedGap { get => GetValue(SelectedGapProperty); set => SetValue(SelectedGapProperty, value); }
    public double Anchor { get => GetValue(AnchorProperty); set => SetValue(AnchorProperty, value); }
    public int? VisibleCount { get => GetValue(VisibleCountProperty); set => SetValue(VisibleCountProperty, value); }

    static XmbListBox()
    {
        TemplateProperty.OverrideDefaultValue<XmbListBox>(
            new FuncControlTemplate<XmbListBox>((owner, scope) =>
                new ItemsPresenter
                {
                    Name = "PART_ItemsPresenter",
                    [~ItemsPresenter.ItemsPanelProperty] = owner[~ItemsPanelProperty],
                    ItemsPanel = new FuncTemplate<Panel?>(() => CreatePanel(owner))
                }.RegisterInNameScope(scope)));
    }

    private static XmbPanel CreatePanel(XmbListBox owner)
    {
        var panel = new XmbPanel
        {
            Transitions =
            [
                new DoubleTransition
                {
                    Property = XmbPanel.PositionProperty,
                    Duration = TimeSpan.FromMilliseconds(250),
                    Easing = new CubicEaseOut()
                }
            ]
        };
        
        panel.Bind(XmbPanel.PositionProperty, new Binding(nameof(SelectedIndex)) { Mode = BindingMode.OneWay, Source = owner });
        
        return panel;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        var previous = Orientation is Orientation.Vertical ? Key.Up : Key.Left;
        var next = Orientation is Orientation.Vertical ? Key.Down : Key.Right;

        if (e.Key == previous)  { Move(-1); e.Handled = true; }
        else if (e.Key == next) { Move(+1); e.Handled = true; }
        else base.OnKeyDown(e);
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        Move(e.Delta.Y > 0 ? -1 : +1);
        e.Handled = true;
    }

    public void Move(int delta)
    {
        if (ItemCount is 0) 
            return;
        
        var newIndex = (SelectedIndex + delta) % ItemCount;
        
        if(newIndex < 0)
            newIndex = ItemCount - 1;

        SelectedIndex = newIndex;
    }
}