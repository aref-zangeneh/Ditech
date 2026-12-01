using Domain.Entities.Catalog;
using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Globalization;
using System.Xml;

namespace Domain.Extensions.Catalog;

public static class ProductAttributeParserExtensions
{
    /// <summary>
    /// Gets selected product attribute values
    /// </summary>
    /// <param name="attributesXml">Attributes in XML format</param>
    /// <param name="productAttributeMappingId">Product attribute mapping identifier</param>
    /// <returns>Product attribute values</returns>
    public static IList<string> ParseValues(string attributesXml, int productAttributeMappingId)
    {
        var selectedValues = new List<string>();
        if (string.IsNullOrEmpty(attributesXml))
            return selectedValues;

        try
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(attributesXml);

            var nodeList1 = xmlDoc.SelectNodes(@"//Attributes/ProductAttribute");
            foreach (XmlNode node1 in nodeList1)
            {
                if (node1.Attributes?["ID"] == null)
                    continue;

                var str1 = node1.Attributes["ID"].InnerText.Trim();
                if (!int.TryParse(str1, out var id))
                    continue;

                if (id != productAttributeMappingId)
                    continue;

                var nodeList2 = node1.SelectNodes(@"ProductAttributeValue/Value");
                foreach (XmlNode node2 in nodeList2)
                {
                    var value = node2.InnerText.Trim();
                    selectedValues.Add(value);
                }
            }
        }
        catch (Exception exc)
        {
            Debug.Write(exc.ToString());
        }

        return selectedValues;
    }

    /// <summary>
    /// Parses and retrieves the selected GA ID from the provided product attributes in XML format.
    /// </summary>
    /// <param name="attributesXml">The XML string containing product attributes.</param>
    /// <returns>The parsed GA ID as a nullable integer, or null if no valid GA ID is found or parsing fails.</returns>
    /// <remarks>
    /// This method processes the input XML to extract the GA ID from the attributes. It navigates the XML structure, 
    /// specifically targeting the "Attributes/GA" nodes, and attempts to parse the "ID" attribute as an integer. 
    /// If the XML is invalid, empty, or no valid GA ID is found, the method returns null. Any exceptions during parsing 
    /// are logged to the debug output, and the method gracefully returns null.
    /// </remarks>
    public static int? ParseGa(string attributesXml)
    {
        if (string.IsNullOrEmpty(attributesXml))
        {
            return null;
        }

        try
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(attributesXml);

            var gaNodes = xmlDoc.SelectNodes("//Attributes/GA");
            if (gaNodes != null)
            {
                foreach (XmlNode node in gaNodes)
                {
                    var idAttribute = node.Attributes?["ID"];
                    if (idAttribute != null && int.TryParse(idAttribute.InnerText.Trim(), out var id))
                    {
                        return id;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error parsing GA attributes: {ex}");
        }

        return null;
    }

    /// <summary>
    /// Adds or updates a product attribute in the provided XML attributes string.
    /// </summary>
    /// <param name="attributesXml">The XML string containing existing product attributes, or an empty string if none exist.</param>
    /// <param name="productAttributeMapping">The product attribute mapping containing the attribute ID.</param>
    /// <param name="value">The value of the product attribute to add or update.</param>
    /// <param name="quantity">Optional quantity for attributes associated with a product (used with AttributeValueType.AssociatedToProduct).</param>
    /// <returns>The updated XML string containing the new or modified product attribute, or an empty string if an error occurs.</returns>
    /// <remarks>
    /// This method processes the input XML to add or update a product attribute. If no attributes exist, a new XML structure is created.
    /// The method locates an existing attribute by ID, or creates a new one if not found, and appends the specified value and optional quantity.
    /// Any errors during XML processing are logged to the debug output, and an empty string is returned.
    /// </remarks>
    public static string AddProductAttribute(string attributesXml, ProductAttributeMapping productAttributeMapping, string value, int? quantity = null)
    {
        try
        {
            var xmlDoc = new XmlDocument();
            XmlElement rootElement;

            if (string.IsNullOrEmpty(attributesXml))
            {
                rootElement = xmlDoc.CreateElement("Attributes");
                xmlDoc.AppendChild(rootElement);
            }
            else
            {
                xmlDoc.LoadXml(attributesXml);
                rootElement = xmlDoc.SelectSingleNode("//Attributes") as XmlElement
                    ?? throw new XmlException("Root 'Attributes' element not found.");
            }

            XmlElement attributeElement = null;
            var attributeNodes = xmlDoc.SelectNodes("//Attributes/ProductAttribute");
            if (attributeNodes != null)
            {
                foreach (XmlNode node in attributeNodes)
                {
                    var idAttribute = node.Attributes?["ID"];
                    if (idAttribute != null && int.TryParse(idAttribute.InnerText.Trim(), out var id) && id == productAttributeMapping.Id)
                    {
                        attributeElement = node as XmlElement;
                        break;
                    }
                }
            }

            if (attributeElement == null)
            {
                attributeElement = xmlDoc.CreateElement("ProductAttribute");
                attributeElement.SetAttribute("ID", productAttributeMapping.Id.ToString());
                rootElement.AppendChild(attributeElement);
            }

            var attributeValueElement = xmlDoc.CreateElement("ProductAttributeValue");
            attributeElement.AppendChild(attributeValueElement);

            var valueElement = xmlDoc.CreateElement("Value");
            valueElement.InnerText = value ?? string.Empty;
            attributeValueElement.AppendChild(valueElement);

            if (quantity.HasValue)
            {
                var quantityElement = xmlDoc.CreateElement("Quantity");
                quantityElement.InnerText = quantity.Value.ToString();
                attributeValueElement.AppendChild(quantityElement);
            }

            return xmlDoc.OuterXml;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error adding product attribute: {ex}");
            return string.Empty;
        }
    }

    /// TODO: may need a revision
    /// <summary>
    /// Adds a product attribute combination by ga id
    /// </summary>
    /// <param name="attributesXml">Attributes in XML format</param>
    /// <param name="gaId"></param>
    /// <returns>Updated result (XML format)</returns>
    public static string AddCombinationGaId(string attributesXml, int? gaId)
    {
        if (string.IsNullOrEmpty(attributesXml) || !gaId.HasValue)
        {
            return attributesXml ?? string.Empty;
        }

        try
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(attributesXml);
            var rootElement = xmlDoc.SelectSingleNode("//Attributes") as XmlElement
                              ?? throw new XmlException("Root 'Attributes' element not found.");

            XmlElement gaElement = null;
            var gaNodes = xmlDoc.SelectNodes("//Attributes/GA");
            if (gaNodes != null)
            {
                foreach (XmlNode node in gaNodes)
                {
                    var idAttribute = node.Attributes?["ID"];
                    if (idAttribute != null && int.TryParse(idAttribute.InnerText.Trim(), out var id) && id == gaId.Value)
                    {
                        gaElement = node as XmlElement;
                        break;
                    }
                }
            }

            if (gaElement == null)
            {
                gaElement = xmlDoc.CreateElement("GA");
                gaElement.SetAttribute("ID", gaId.Value.ToString());
                rootElement.AppendChild(gaElement);
            }

            return xmlDoc.OuterXml;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error adding GA combination: {ex}");
            return string.Empty;
        }
    }

    /// <summary>
    /// Remove an attribute
    /// </summary>
    /// <param name="attributesXml">Attributes in XML format</param>
    /// <param name="productAttributeMapping">Product attribute mapping</param>
    /// <returns>Updated result (XML format)</returns>
    public static string RemoveProductAttribute(string attributesXml, ProductAttributeMapping productAttributeMapping)
    {
        var result = string.Empty;
        try
        {
            var xmlDoc = new XmlDocument();
            if (string.IsNullOrEmpty(attributesXml))
            {
                var element1 = xmlDoc.CreateElement("Attributes");
                xmlDoc.AppendChild(element1);
            }
            else
            {
                xmlDoc.LoadXml(attributesXml);
            }

            var rootElement = (XmlElement)xmlDoc.SelectSingleNode(@"//Attributes");

            XmlElement attributeElement = null;
            //find existing
            var nodeList1 = xmlDoc.SelectNodes(@"//Attributes/ProductAttribute");
            foreach (XmlNode node1 in nodeList1)
            {
                if (node1.Attributes?["ID"] == null)
                    continue;

                var str1 = node1.Attributes["ID"].InnerText.Trim();
                if (!int.TryParse(str1, out var id))
                    continue;

                if (id != productAttributeMapping.Id)
                    continue;

                attributeElement = (XmlElement)node1;
                break;
            }

            //found
            if (attributeElement != null)
            {
                rootElement.RemoveChild(attributeElement);
            }

            result = xmlDoc.OuterXml;
        }
        catch (Exception exc)
        {
            Debug.Write(exc.ToString());
        }

        return result;
    }

    /// <summary>
    /// Parse an entered quantity of the product
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="form">Form</param>
    /// <returns>Customer entered price of the product</returns>
    public static int ParseEnteredQuantity(Product product, IFormCollection form)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));
        if (form == null)
            throw new ArgumentNullException(nameof(form));

        var quantity = 1;
        foreach (var formKey in form.Keys)
            if (formKey.Equals($"addtocart_{product.Id}.EnteredQuantity", StringComparison.InvariantCultureIgnoreCase))
            {
                int.TryParse(form[formKey], out quantity);
                break;
            }

        return quantity;
    }

    /// <summary>
    /// Parses rental start and end dates from a form collection for a specified rental product.
    /// </summary>
    /// <param name="product">The product to evaluate for rental properties. Must not be null.</param>
    /// <param name="form">The form collection containing the rental date input fields. Must not be null.</param>
    /// <param name="startDate">Output parameter for the parsed rental start date, or null if parsing fails or the product is not a rental.</param>
    /// <param name="endDate">Output parameter for the parsed rental end date, or null if parsing fails or the product is not a rental.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="product"/> or <paramref name="form"/> is null.</exception>
    /// <remarks>
    /// This method verifies if the product is marked as a rental product. If true, it retrieves the start and end dates from the form collection
    /// using control IDs in the format <c>rental_start_date_{product.Id}</c> and <c>rental_end_date_{product.Id}</c>. The dates are expected to be
    /// in the short date format ("d", e.g., "M/d/yyyy") as defined in the associated view. If the product is not a rental, or if date parsing fails,
    /// the output parameters are set to null. Parsing exceptions are caught and ignored to ensure graceful handling.
    /// </remarks>
    public static void ParseRentalDates(Product product, IFormCollection form, out DateTime? startDate, out DateTime? endDate)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));
        if (form == null)
            throw new ArgumentNullException(nameof(form));

        startDate = null;
        endDate = null;

        if (!product.IsRental)
            return;

        var startControlId = $"rental_start_date_{product.Id}";
        var endControlId = $"rental_end_date_{product.Id}";
        var ctrlStartDate = form[startControlId];
        var ctrlEndDate = form[endControlId];

        if (string.IsNullOrEmpty(ctrlStartDate) || string.IsNullOrEmpty(ctrlEndDate))
            return;

        try
        {
            const string datePickerFormat = "d";
            startDate = DateTime.ParseExact(ctrlStartDate, datePickerFormat, CultureInfo.InvariantCulture);
            endDate = DateTime.ParseExact(ctrlEndDate, datePickerFormat, CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error parsing rental dates: {ex.Message}");
        }
    }

}
