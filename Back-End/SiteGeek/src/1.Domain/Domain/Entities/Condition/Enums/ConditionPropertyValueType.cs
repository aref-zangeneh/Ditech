namespace Domain.Entities.Condition.Enums;

/// <summary>
/// Represents the type of value input used for a condition property
/// </summary>
public enum ConditionPropertyValueType
{
    /// <summary>
    /// Default or unspecified input type
    /// </summary>
    Default,

    /// <summary>
    /// A combo box input allowing text entry with suggestions
    /// </summary>
    ComboBox,

    /// <summary>
    /// A dropdown list input with predefined options
    /// </summary>
    Dropdown,

    /// <summary>
    /// A numeric text box input accepting only numeric values
    /// </summary>
    NumericTextbox,

    /// <summary>
    /// A standard text box input accepting free-form text
    /// </summary>
    Textbox
}