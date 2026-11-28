/*
Author: Alessandra Mangune
Description: reads the formula the user inputs
 */

namespace ElementMarketApp.Services.SearchServices
{
    /// <summary>reads the chemical forumla</summary>
    public interface IFormulaParser
    {
        /// <summary>parses a formula into symbol -> count</summary>
        IReadOnlyDictionary<string, int> Parse(string formula);
    }

    public class FormulaParser : IFormulaParser
    {
        /// <summary>largest count allowed for any single element</summary>
        private const int _maxCount = 1_000_000;
        public IReadOnlyDictionary<string, int> Parse(string formula)
        {
            if (string.IsNullOrWhiteSpace(formula))
            {
                throw new FormatException("Enter a chemical formula. ex: H2O");
            }
            int index = 0;
            return ParseGroup(formula.Trim(), ref index, false);
        }

        /// <summary>parses symbols and bracketed groups until the end or a closing bracket</summary>
        private static Dictionary<string, int> ParseGroup(string formula, ref int index, bool isNested)
        {
            var counts = new Dictionary<string, int>();
            while (index < formula.Length)
            {
                char current = formula[index];

                if (current == '(')
                {
                    index++;
                    Dictionary<string, int> inner = ParseGroup(formula, ref index, true);
                    int multiplier = ReadNumber(formula, ref index);
                    foreach (var pair in inner)
                    {
                        Add(counts, pair.Key, (long)pair.Value * multiplier);
                    }
                }
                else if (current == ')')
                {
                    if (!isNested)
                    {
                        throw new FormatException("Unexpected ')' in formula.");
                    }
                    index++;
                    return counts;
                }
                else if (char.IsUpper(current))
                {
                    int start = index++;
                    while (index < formula.Length && char.IsLower(formula[index]))
                    {
                        index++;
                    }
                    string symbol = formula[start..index];
                    Add(counts, symbol, ReadNumber(formula, ref index));
                }
                else
                {
                    throw new FormatException($"Invalid character '{current}' at position {index + 1}.");
                }
            }

            if (isNested)
            {
                throw new FormatException("Missing closing ')' in formula.");
            }
            return counts;
        }

        /// <summary>reads an optional subscript number, returns 1 when there is none</summary>
        private static int ReadNumber(string formula, ref int index)
        {
            int start = index;
            while (index < formula.Length && char.IsDigit(formula[index]))
            {
                index++;
            }
            if (start == index)
            {
                return 1;
            }
            if (!int.TryParse(formula.AsSpan(start, index - start), out int number) || number < 1 || number > _maxCount)
            {
                throw new FormatException($"Subscripts must be between 1 and {_maxCount}.");
            }
            return number;
        }

        /// <summary>adds to a symbol's count, guarding against huge totals.</summary>
        private static void Add(Dictionary<string, int> counts, string symbol, long amount)
        {
            counts.TryGetValue(symbol, out int existing);
            long total = existing + amount;
            if (total > _maxCount)
            {
                throw new FormatException($"Too many {symbol} atoms (maximum {_maxCount}).");
            }
            counts[symbol] = (int)total;
        }
    }
}
