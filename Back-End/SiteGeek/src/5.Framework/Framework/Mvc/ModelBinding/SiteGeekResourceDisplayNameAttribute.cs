using Application.Localization.Interfaces;
using SharedKernel.Infrastructure;
using System.ComponentModel;

namespace Framework.Mvc.ModelBinding;

/// <summary>
/// Represents model property attribute that specifies the display name by passed key of the locale resource
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class SiteGeekResourceDisplayNameAttribute : DisplayNameAttribute, IModelAttribute
{
    #region Fields

    private string _resourceValue = string.Empty;

    #endregion

    #region Ctor

    /// <summary>
    /// Create instance of the attribute
    /// </summary>
    /// <param name="resourceKey">Key of the locale resource</param>
    public SiteGeekResourceDisplayNameAttribute(string resourceKey) : base(resourceKey)
    {
        ResourceKey = resourceKey;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets key of the locale resource 
    /// </summary>
    public string ResourceKey { get; set; }

    /// <summary>
    /// Gets the display name
    /// </summary>
    public override string DisplayName
    {
        get
        {
            //get locale resource value
            _resourceValue = EngineContext.Current.Resolve<ILocalizationService>().GetResourceAsync(ResourceKey).Result;

            return _resourceValue;
        }
    }

    /// <summary>
    /// Gets name of the attribute
    /// </summary>
    public string Name => nameof(SiteGeekResourceDisplayNameAttribute);

    #endregion
}