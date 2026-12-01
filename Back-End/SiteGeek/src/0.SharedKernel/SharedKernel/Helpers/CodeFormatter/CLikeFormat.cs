namespace SharedKernel.Helpers.CodeFormatter;

/// <summary>
/// Provides a base class for formatting languages similar to C.
/// </summary>
public abstract partial class CLikeFormat : CodeFormat
{
    /// <summary>
    /// Regular expression string to match single line and multi-line 
    /// comments (// and /* */). 
    /// </summary>
    protected override string CommentRegex => @"/\*.*?\*/|//.*?(?=\r|\n)";

    /// <summary>
    /// Regular expression string to match string and character literals. 
    /// </summary>
    protected override string StringRegex => @"@?""""|@?"".*?(?!\\).""|''|'.*?(?!\\).'";
}

