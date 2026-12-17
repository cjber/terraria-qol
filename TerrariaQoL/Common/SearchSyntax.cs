using System;
using System.Collections.Generic;
using System.Text;

namespace TerrariaQoL.Common
{
    public enum SearchField
    {
        Any,
        Name,
        Author,
        Description,
        File
    }

    public readonly struct SearchTerm
    {
        public SearchTerm(SearchField field, string text, bool negated)
        {
            Field = field;
            Text = text;
            Negated = negated;
        }

        public SearchField Field { get; }

        public string Text { get; }

        public bool Negated { get; }
    }

    public static class SearchSyntax
    {
        public static List<SearchTerm> Parse(string query)
        {
            List<SearchTerm> terms = new List<SearchTerm>();
            if (string.IsNullOrEmpty(query))
            {
                return terms;
            }

            int index = 0;
            while (index < query.Length)
            {
                while (index < query.Length && IsWhitespace(query[index]))
                {
                    index++;
                }

                if (index >= query.Length)
                {
                    break;
                }

                bool negated = false;
                if (query[index] == '-' && index + 1 < query.Length && !IsWhitespace(query[index + 1]))
                {
                    negated = true;
                    index++;
                }

                SearchField field = SearchField.Any;
                int colon = FindFieldColon(query, index);
                if (colon >= 0 && TryParseField(query, index, colon, out SearchField parsedField))
                {
                    field = parsedField;
                    index = colon + 1;
                }

                string text = ReadValue(query, ref index);
                if (text.Length > 0)
                {
                    terms.Add(new SearchTerm(field, text, negated));
                }
            }

            return terms;
        }

        private static bool IsWhitespace(char value)
        {
            return char.IsWhiteSpace(value);
        }

        private static int FindFieldColon(string query, int start)
        {
            for (int index = start; index < query.Length; index++)
            {
                char character = query[index];
                if (IsWhitespace(character) || character == '"' || character == '\\')
                {
                    return -1;
                }

                if (character == ':')
                {
                    return index;
                }
            }

            return -1;
        }

        private static bool TryParseField(string query, int start, int colon, out SearchField field)
        {
            string name = query.Substring(start, colon - start);
            if (name.Equals("name", StringComparison.OrdinalIgnoreCase))
            {
                field = SearchField.Name;
                return true;
            }

            if (name.Equals("author", StringComparison.OrdinalIgnoreCase))
            {
                field = SearchField.Author;
                return true;
            }

            if (name.Equals("desc", StringComparison.OrdinalIgnoreCase)
                || name.Equals("description", StringComparison.OrdinalIgnoreCase))
            {
                field = SearchField.Description;
                return true;
            }

            if (name.Equals("file", StringComparison.OrdinalIgnoreCase))
            {
                field = SearchField.File;
                return true;
            }

            field = SearchField.Any;
            return false;
        }

        private static string ReadValue(string query, ref int index)
        {
            StringBuilder builder = new StringBuilder();
            bool inQuotes = false;
            while (index < query.Length)
            {
                char character = query[index];
                if (character == '\\' && inQuotes && index + 1 < query.Length)
                {
                    builder.Append(query[index + 1]);
                    index += 2;
                    continue;
                }

                if (character == '"')
                {
                    inQuotes = !inQuotes;
                    index++;
                    continue;
                }

                if (!inQuotes && IsWhitespace(character))
                {
                    break;
                }

                builder.Append(character);
                index++;
            }

            return builder.ToString();
        }
    }
}
