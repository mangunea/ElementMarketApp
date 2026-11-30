using ElementMarketApp.Services.SearchServices;
using NUnit.Framework;

namespace ElementMarketApp.Tests
{
    [TestFixture]
    public class FormulaParserTests
    {
        private FormulaParser _parser = null!;

        [SetUp]
        public void SetUp() => _parser = new FormulaParser();

        [Test]
        public void Parse_SingleElementWithoutSubscript_ReturnsOneAtom()
        {
            IReadOnlyDictionary<string, int> counts = _parser.Parse("Fe");

            Assert.That(counts, Is.EqualTo(new Dictionary<string, int> { ["Fe"] = 1 }));
        }

        [Test]
        public void Parse_Water_ReturnsTwoHydrogenOneOxygen()
        {
            IReadOnlyDictionary<string, int> counts = _parser.Parse("H2O");

            Assert.That(counts, Is.EqualTo(new Dictionary<string, int> { ["H"] = 2, ["O"] = 1 }));
        }

        [Test]
        public void Parse_BracketedGroupWithMultiplier_AppliesMultiplierToWholeGroup()
        {
            IReadOnlyDictionary<string, int> counts = _parser.Parse("Ca(OH)2");

            Assert.That(counts, Is.EqualTo(new Dictionary<string, int> { ["Ca"] = 1, ["O"] = 2, ["H"] = 2 }));
        }

        [Test]
        public void Parse_RepeatedElement_AddsTheCountsTogether()
        {
            IReadOnlyDictionary<string, int> counts = _parser.Parse("CH3COOH");

            Assert.That(counts, Is.EqualTo(new Dictionary<string, int> { ["C"] = 2, ["H"] = 4, ["O"] = 2 }));
        }

        [Test]
        public void Parse_NestedGroups_MultipliesEachLevel()
        {
            IReadOnlyDictionary<string, int> counts = _parser.Parse("(H2O)3");

            Assert.That(counts, Is.EqualTo(new Dictionary<string, int> { ["H"] = 6, ["O"] = 3 }));
        }

        [Test]
        public void Parse_EmptyFormula_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => _parser.Parse("   "));
        }

        [Test]
        public void Parse_UnexpectedClosingBracket_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => _parser.Parse("H2O)"));
        }

        [Test]
        public void Parse_MissingClosingBracket_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => _parser.Parse("Ca(OH2"));
        }

        [Test]
        public void Parse_InvalidCharacter_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => _parser.Parse("H2O!"));
        }

        [Test]
        public void Parse_ZeroSubscript_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => _parser.Parse("H0"));
        }

        [Test]
        public void Parse_TotalAboveMaximum_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => _parser.Parse("H1000000H1"));
        }
    }
}
