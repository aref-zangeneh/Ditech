using Application.Localization.Interfaces;
using Application.Seo;
using Application.Themes;
using Application.Topics;
using Domain;
using Framework.Extensions;
using Framework.Models.Common;
using Framework.Themes;
using Framework.UI.Paging;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using SharedKernel.Infrastructure;
using System.Globalization;
using System.Text;

namespace Presentation.Extensions;

public static class HtmlExtensions
{
    /// <summary>
    /// Prepare a common pager
    /// </summary>
    /// <typeparam name="TModel">Model type</typeparam>
    /// <param name="html">HTML helper</param>
    /// <param name="model">Pager model</param>
    /// <returns>Pager</returns>
    /// <remarks>We have two pagers: The first one can have custom routes. The second one just adds query string parameter</remarks>
    /// <returns>A task that represents the asynchronous operation</returns>
    public static async Task<IHtmlContent> PagerAsync<TModel>(this IHtmlHelper<TModel> html, PagerModel model)
    {
        if (model.TotalRecords == 0)
            return new HtmlString(string.Empty);

        var localizationService = EngineContext.Current.Resolve<ILocalizationService>();

        var links = new StringBuilder();
        if (model.ShowTotalSummary && (model.TotalPages > 0))
        {
            links.Append("<li class=\"total-summary\">");
            links.Append(string.Format(await model.GetCurrentPageTextAsync(), model.PageIndex + 1, model.TotalPages, model.TotalRecords));
            links.Append("</li>");
        }

        if (model.ShowPagerItems && (model.TotalPages > 1))
        {
            //if (model.ShowFirst)
            //{
            //    //first page
            //    if ((model.PageIndex >= 3) && (model.TotalPages > model.IndividualPagesDisplayedCount))
            //    {
            //        model.RouteValues.pageNumber = 1;

            //        links.Append("<li class=\"first-page\">");
            //        if (model.UseRouteLinks)
            //        {
            //            var link = html.RouteLink(await model.GetFirstButtonTextAsync(),
            //                model.RouteActionName,
            //                model.RouteValues,
            //                new { title = await localizationService.GetResourceAsync("Pager.FirstPageTitle") });
            //            links.Append(await link.RenderHtmlContentAsync());
            //        }
            //        else
            //        {
            //            var link = html.ActionLink(await model.GetFirstButtonTextAsync(),
            //                model.RouteActionName,
            //                model.RouteValues,
            //                new { title = await localizationService.GetResourceAsync("Pager.FirstPageTitle") });
            //            links.Append(await link.RenderHtmlContentAsync());
            //        }
            //        links.Append("</li>");
            //    }
            //}

            if (model.ShowPrevious)
            {
                //previous page
                if (model.PageIndex > 0)
                {
                    model.RouteValues.pageNumber = model.PageIndex;

                    links.Append("<li class=\"previous-page\">");
                    if (model.UseRouteLinks)
                    {
                        var link = html.RouteLink(await model.GetPreviousButtonTextAsync(),
                            model.RouteActionName,
                            model.RouteValues,
                            new { title = await localizationService.GetResourceAsync("Pager.PreviousPageTitle") });
                        links.Append(await link.RenderHtmlContentAsync());
                    }
                    else
                    {
                        var link = html.ActionLink(await model.GetPreviousButtonTextAsync(),
                            model.RouteActionName,
                            model.RouteValues,
                            new { title = await localizationService.GetResourceAsync("Pager.PreviousPageTitle") });
                        links.Append(await link.RenderHtmlContentAsync());
                    }
                    links.Append("</li>");
                }
            }

            if (model.ShowIndividualPages)
            {
                //individual pages
                var firstIndividualPageIndex = model.GetFirstIndividualPageIndex();
                var lastIndividualPageIndex = model.GetLastIndividualPageIndex();
                for (var i = firstIndividualPageIndex; i <= lastIndividualPageIndex; i++)
                {
                    if (model.PageIndex == i)
                        links.AppendFormat("<li class=\"current-page\"><span>{0}</span></li>", i + 1);
                    else
                    {
                        model.RouteValues.pageNumber = i + 1;

                        links.Append("<li class=\"individual-page\">");
                        if (model.UseRouteLinks)
                        {
                            var link = html.RouteLink((i + 1).ToString(),
                                model.RouteActionName,
                                model.RouteValues,
                                new { title = string.Format(await localizationService.GetResourceAsync("Pager.PageLinkTitle"), i + 1) });
                            links.Append(await link.RenderHtmlContentAsync());
                        }
                        else
                        {
                            var link = html.ActionLink((i + 1).ToString(),
                                model.RouteActionName,
                                model.RouteValues,
                                new { title = string.Format(await localizationService.GetResourceAsync("Pager.PageLinkTitle"), i + 1) });
                            links.Append(await link.RenderHtmlContentAsync());
                        }
                        links.Append("</li>");
                    }
                }
            }

            if (model.ShowNext)
            {
                //next page
                if ((model.PageIndex + 1) < model.TotalPages)
                {
                    model.RouteValues.pageNumber = (model.PageIndex + 2);

                    links.Append("<li class=\"next-page\">");
                    if (model.UseRouteLinks)
                    {
                        var link = html.RouteLink(await model.GetNextButtonTextAsync(),
                            model.RouteActionName,
                            model.RouteValues,
                            new { title = await localizationService.GetResourceAsync("Pager.NextPageTitle") });
                        links.Append(await link.RenderHtmlContentAsync());
                    }
                    else
                    {
                        var link = html.ActionLink(await model.GetNextButtonTextAsync(),
                            model.RouteActionName,
                            model.RouteValues,
                            new { title = await localizationService.GetResourceAsync("Pager.NextPageTitle") });
                        links.Append(await link.RenderHtmlContentAsync());
                    }
                    links.Append("</li>");
                }
            }

            //if (model.ShowLast)
            //{
            //    //last page
            //    if (((model.PageIndex + 3) < model.TotalPages) && (model.TotalPages > model.IndividualPagesDisplayedCount))
            //    {
            //        model.RouteValues.pageNumber = model.TotalPages;

            //        links.Append("<li class=\"last-page\">");
            //        if (model.UseRouteLinks)
            //        {
            //            var link = html.RouteLink(await model.GetLastButtonTextAsync(),
            //                model.RouteActionName,
            //                model.RouteValues,
            //                new { title = await localizationService.GetResourceAsync("Pager.LastPageTitle") });
            //            links.Append(await link.RenderHtmlContentAsync());
            //        }
            //        else
            //        {
            //            var link = html.ActionLink(await model.GetLastButtonTextAsync(),
            //                model.RouteActionName,
            //                model.RouteValues,
            //                new { title = await localizationService.GetResourceAsync("Pager.LastPageTitle") });
            //            links.Append(await link.RenderHtmlContentAsync());
            //        }
            //        links.Append("</li>");
            //    }
            //}
        }

        var result = links.ToString();
        if (!string.IsNullOrEmpty(result))
            result = "<ul>" + result + "</ul>";

        return new HtmlString(result);
    }

    /// <summary>
    /// Get a value of the text flow uses for the current UI culture
    /// </summary>
    /// <param name="html">HTML helper</param>
    /// <param name="ignoreRtl">A value indicating whether to we should ignore RTL language property for admin area. False by default</param>
    /// <returns>"rtl" if text flows from right to left; otherwise, "ltr".</returns>
    public static string GetUIDirection(this IHtmlHelper html, bool ignoreRtl = false)
    {
        if (ignoreRtl)
            return "ltr";

        return CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? "rtl" : "ltr";
    }
    /// <summary>
    /// Prepare a common pager
    /// </summary>
    /// <param name="helper">HTML helper</param>
    /// <param name="model">Pager model</param>
    /// <returns>Pager</returns>
    /// <remarks>We have two pagers: The first one can have custom routes. The second one just adds query string parameter</remarks>
    public static Pager Pager(this IHtmlHelper helper, IPageableModel model)
    {
        return new Pager(model, helper.ViewContext);
    }


    /// <summary>
    /// Get topic SEO name by system name
    /// </summary>
    /// <typeparam name="TModel">Model type</typeparam>
    /// <param name="html">HTML helper</param>
    /// <param name="systemName">System name</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the opic SEO Name
    /// </returns>
    public static async Task<string> GetTopicSeNameAsync<TModel>(this IHtmlHelper<TModel> html, string systemName)
    {
        var storeContext = EngineContext.Current.Resolve<IStoreContext>();
        var store = await storeContext.GetCurrentStoreAsync();
        var topicService = EngineContext.Current.Resolve<ITopicService>();
        var topic = await topicService.GetTopicBySystemNameAsync(systemName, store.Id);

        if (topic == null)
            return string.Empty;

        var urlRecordService = EngineContext.Current.Resolve<IUrlRecordService>();

        return await urlRecordService.GetSeNameAsync(topic);
    }

    public static string ToPersianDateString(this DateTime date)
    {
        string[] Days = { "یک شنبه", "دو شنبه", "سه شنبه", "چهار شنبه", "پنج شنبه", "جمعه", "شنبه" };
        string[] Months = { "فروردین", "اریبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند" };
        PersianCalendar pc = new PersianCalendar();
        //return ($"{Days[pc.GetDayOfWeek(date).GetHashCode()]} {pc.GetDayOfMonth(date)} {Months[pc.GetMonth(date) - 1]} {pc.GetYear(date)}");
        return ($"{pc.GetDayOfMonth(date)} {Months[pc.GetMonth(date) - 1]} {pc.GetYear(date)}");
    }

    /// <summary>
    /// Return a value indicating whether the working language and theme support RTL (right-to-left)
    /// </summary>
    /// <param name="html">HTML helper</param>
    /// <param name="themeName">Theme name</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the value
    /// </returns>
    public static async Task<bool> ShouldUseRtlThemeAsync(this IHtmlHelper html, string themeName = null)
    {
        if (!CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
            return false;

        //ensure that the active theme also supports it
        themeName ??= await EngineContext.Current.Resolve<IThemeContext>().GetWorkingThemeNameAsync();
        var theme = await EngineContext.Current.Resolve<IThemeProvider>().GetThemeBySystemNameAsync(themeName);

        return theme?.SupportRtl ?? false;
    }

}