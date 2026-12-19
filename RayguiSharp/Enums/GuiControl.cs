// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Gui controls. Up to 16 controls are supported.
/// </summary>
public enum GuiControl
{
    /// <summary>
    /// Populates to all controls when set.
    /// </summary>
    Default = 0,

    /// <summary>
    /// Label control, used also for GuiLabelButton().
    /// </summary>
    Label = 1,

    /// <summary>
    /// Button control.
    /// </summary>
    Button = 2,

    /// <summary>
    /// Toggle control, used also for GuiToggleGroup().
    /// </summary>
    Toggle = 3,

    /// <summary>
    /// Slider control, used also for GuiSliderBar() and GuiToggleSlider().
    /// </summary>
    Slider = 4,

    /// <summary>
    /// Progress bar control.
    /// </summary>
    ProgressBar = 5,

    /// <summary>
    /// Check box control.
    /// </summary>
    CheckBox = 6,

    /// <summary>
    /// Combo box control.
    /// </summary>
    ComboBox = 7,

    /// <summary>
    /// Dropdown box control.
    /// </summary>
    DropdownBox = 8,

    /// <summary>
    /// Text box control, used also for multiline text boxes.
    /// </summary>
    TextBox = 9,

    /// <summary>
    /// Value box control.
    /// </summary>
    ValueBox = 10,

    /// <summary>
    /// Tab bar control.
    /// </summary>
    TabBar = 11,

    /// <summary>
    /// List view control.
    /// </summary>
    ListView = 12,

    /// <summary>
    /// Color picker control.
    /// </summary>
    ColorPicker = 13,

    /// <summary>
    /// Scroll bar control.
    /// </summary>
    ScrollBar = 14,

    /// <summary>
    /// Status bar control.
    /// </summary>
    StatusBar = 15
}
