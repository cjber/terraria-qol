using System;
using System.Collections.Generic;

namespace TerrariaQoL.Common
{
    public readonly struct SearchOptions
    {
        public SearchOptions(bool accentInsensitive)
        {
            AccentInsensitive = accentInsensitive;
        }

        public static SearchOptions Default => new SearchOptions(true);

        public bool AccentInsensitive { get; }
    }

    public static class SearchFilter
    {
        public static bool Matches(string query, string name, string author, string description, string fileName)
        {
            return Matches(query, name, author, description, fileName, SearchOptions.Default);
        }

        public static bool Matches(
            string query,
            string name,
            string author,
            string description,
            string fileName,
            SearchOptions options)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return true;
            }

            List<SearchTerm> terms = SearchSyntax.Parse(query);
            if (terms.Count == 0)
            {
                return true;
            }

            string foldedName = Normalize(name, options);
            string foldedAuthor = Normalize(author, options);
            string foldedDescription = Normalize(description, options);
            string foldedFileName = Normalize(fileName, options);

            foreach (SearchTerm term in terms)
            {
                string value = options.AccentInsensitive ? TextNormalizer.Fold(term.Text) : term.Text;
                bool matched = MatchesTerm(term.Field, value, foldedName, foldedAuthor, foldedDescription, foldedFileName);
                if (term.Negated ? matched : !matched)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool HasTerms(string query)
        {
            return SearchSyntax.Parse(query).Count > 0;
        }

        private static string Normalize(string value, SearchOptions options)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return options.AccentInsensitive ? TextNormalizer.Fold(value) : value;
        }

        private static bool MatchesTerm(
            SearchField field,
            string value,
            string name,
            string author,
            string description,
            string fileName)
        {
            switch (field)
            {
                case SearchField.Name:
                    return Contains(name, value);
                case SearchField.Author:
                    return Contains(author, value);
                case SearchField.Description:
                    return Contains(description, value);
                case SearchField.File:
                    return Contains(fileName, value);
                default:
                    return Contains(name, value)
                        || Contains(author, value)
                        || Contains(description, value)
                        || Contains(fileName, value);
            }
        }

        private static bool Contains(string field, string token)
        {
            return !string.IsNullOrEmpty(field)
                && !string.IsNullOrEmpty(token)
                && field.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
