using System.Text;
using GeneticSearch;
using Xunit;

namespace Lab1.Tests;

public class UnitTests : IDisposable
{
    private readonly MemoryStream _memoryStream = new();
    private readonly StreamWriter _streamWriter;

    public UnitTests()
    {
        _streamWriter = new StreamWriter(_memoryStream, Encoding.UTF8) { AutoFlush = true };
    }

    private GeneticSearch.GeneticSearch CreateSearch(params Protein[] proteins)
    {
        return new GeneticSearch.GeneticSearch(proteins.ToList(), _streamWriter);
    }

    private string ReadOutput()
    {
        _streamWriter.Flush();
        return Encoding.UTF8.GetString(_memoryStream.ToArray());
    }

    private void ClearOutput()
    {
        _streamWriter.Flush();
        _memoryStream.SetLength(0);
        _memoryStream.Position = 0;
    }

    public void Dispose()
    {
        _streamWriter.Dispose();
        _memoryStream.Dispose();
    }

    [Fact]
    public void Rle_Decode_And_Encode_WorkAsExpected()
    {
        var rle = new RLE();

        Assert.Equal("ABBBCCCCD", rle.Decode("A3BC4D"));
        Assert.Equal("AA3B4CDE", rle.Encode("AABBBCCCCDE"));
    }

    [Fact]
    public void Search_FindsMatchingProteins_OrReportsNotFound()
    {
        var search = CreateSearch(
            new Protein("P1", "Human", "MMMKLT"),
            new Protein("P2", "Mouse", "AAAA"));

        search.Search("3MKLT");
        string foundText = ReadOutput();
        Assert.Contains("Human\tP1", foundText);
        Assert.DoesNotContain("Mouse\tP2", foundText);

        ClearOutput();
        search.Search("ZZZZ");
        Assert.Contains("NOT FOUND", ReadOutput());
    }

    [Fact]
    public void Diff_ComputesDifferences_OrReportsMissingProteins()
    {
        var search = CreateSearch(
            new Protein("P1", "Org1", "ACT"),
            new Protein("P2", "Org2", "AGTGG"));

        search.Diff("P1", "P2");
        Assert.Equal("amino-acids difference:  3" + Environment.NewLine, ReadOutput());

        ClearOutput();
        search.Diff("P1", "NOPE");
        Assert.Equal("amino-acids difference:  MISSING: NOPE" + Environment.NewLine, ReadOutput());
    }

    [Fact]
    public void Mode_FindsMostFrequentAcid_OrReportsMissingProtein()
    {
        var search = CreateSearch(
            new Protein("P1", "Org1", "CACATG"));

        search.Mode("P1");
        Assert.Equal("amino-acid occurs:  A 2" + Environment.NewLine, ReadOutput());

        ClearOutput();
        search.Mode("NOPE");
        Assert.Equal("amino-acid occurs:  MISSING: NOPE" + Environment.NewLine, ReadOutput());
    }
}