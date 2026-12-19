using System.IO.Compression;
using System.Text;
using GeoShift.Core.Services;

namespace GeoShift.Tests;

public sealed class ArcherPointExportAcceptanceTests
{
    private const string Start = "<kml xmlns=\"http://www.opengis.net/kml/2.2\"><Document>";
    private const string End = "</Document></kml>";
    private static MemoryStream Kml(string content) => new(Encoding.UTF8.GetBytes(Start + content + End));

    [Theory]
    [InlineData("")]
    [InlineData("<Placemark><LineString><coordinates>1,2 3,4</coordinates></LineString></Placemark>")]
    [InlineData("<Placemark><Point><coordinates>not,valid</coordinates></Point></Placemark>")]
    public void HeaderWithoutValidPoints_IsNotAnExport(string content)
    {
        using var input = Kml(content);
        var result = new KmlCsvConverter().ConvertWithSummary(input);
        Assert.Equal(0, result.ExportedPointCount);
        Assert.False(result.HasExportablePoints);
        Assert.Single(result.CsvContent.Split('\n', StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void PointAndExcludedGeometry_KeepCoordinatesAndCustomFields()
    {
        using var input = Kml("""
            <Folder><name>Survey</name><Placemark><name>Site A</name>
              <ExtendedData><Data name="Asset"><value>SN001</value></Data></ExtendedData>
              <MultiGeometry><Point><coordinates>-95.25,29.75,10</coordinates></Point>
                <Point><coordinates>invalid</coordinates></Point>
                <LineString><coordinates>1,2 3,4</coordinates></LineString>
              </MultiGeometry>
            </Placemark></Folder>
            """);
        var result = new KmlCsvConverter().ConvertWithSummary(input);
        Assert.True(result.HasExportablePoints);
        Assert.Equal(1, result.ExportedPointCount);
        Assert.Equal(1, result.SkippedPointCount);
        Assert.Equal(1, result.ExcludedLineStringCount);
        Assert.Equal(1, result.CustomColumnCount);
        Assert.Contains("\"Site A\",\"Survey\",\"29.75\",\"-95.25\",\"10\",\"\",\"SN001\"", result.CsvContent);
    }

    [Fact]
    public void KmzPrefersRootDocumentAndUsesSamePointExportGate()
    {
        using var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            using (var writer = new StreamWriter(zip.CreateEntry("nested/points.kml").Open()))
                writer.Write(Start + "<Placemark><Point><coordinates>1,2</coordinates></Point></Placemark>" + End);
            using (var writer = new StreamWriter(zip.CreateEntry("doc.kml").Open()))
                writer.Write(Start + End);
        }
        stream.Position = 0;
        var result = new KmzAnalyzer().ConvertToCsvWithSummary(stream);
        Assert.False(result.HasExportablePoints);
        Assert.Equal(0, result.ExportedPointCount);
    }
}
