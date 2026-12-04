using System.Text;
using System.Xml;
using GeoShift.Core.Services;

namespace GeoShift.Tests;

/// <summary>
/// Regression coverage for the owner-requested size-limit guidance on draft
/// PR #5. Do not relax XML security checks or allow silent conversion.
/// </summary>
public sealed class ArcherXmlCharacterLimitTests
{
    [Fact]
    public void ConvertWithSummary_XmlOverCharacterLimit_ExplainsLimitAndNextSteps()
    {
        // The file is valid KML 2.2 XML; only the document character budget
        // makes it invalid for CSV conversion. One large ASCII text value
        // avoids thousands of XML elements and keeps test runtime bounded.
        const string opening =
            "<kml xmlns=\"http://www.opengis.net/kml/2.2\"><Document><name>";
        const string ending = "</name></Document></kml>";
        var xml = opening + new string('x', 20_000_001) + ending;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

        var error = Assert.Throws<XmlException>(
            () => new KmlCsvConverter().ConvertWithSummary(stream));

        Assert.Contains("20,000,000 characters", error.Message);
        Assert.Contains("separate from compressed upload", error.Message);
        Assert.Contains("split the KML", error.Message);
        Assert.IsType<XmlException>(error.InnerException);
    }

    [Fact]
    public void ConvertWithSummary_MalformedXml_RetainsOriginalParserError()
    {
        const string xml =
            "<kml xmlns=\"http://www.opengis.net/kml/2.2\">" +
            "<Document><Placemark></Document></kml>";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

        var error = Assert.Throws<XmlException>(
            () => new KmlCsvConverter().ConvertWithSummary(stream));

        Assert.DoesNotContain("CSV conversion supports KML XML", error.Message);
        Assert.Null(error.InnerException);
        Assert.True(error.LineNumber > 0);
    }

    [Fact]
    public void ConvertWithSummary_Dtd_RemainsProhibited()
    {
        const string xml =
            "<!DOCTYPE kml [<!ENTITY injected SYSTEM \"file:///nonexistent-geoshift-secret\">]>" +
            "<kml xmlns=\"http://www.opengis.net/kml/2.2\"><name>&injected;</name></kml>";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

        var error = Assert.Throws<XmlException>(
            () => new KmlCsvConverter().ConvertWithSummary(stream));

        Assert.DoesNotContain("CSV conversion supports KML XML", error.Message);
        Assert.Null(error.InnerException);
    }
}
