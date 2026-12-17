using System.Globalization;
using System.Text;

namespace TerrariaQoL.Common
{
    public static class TextNormalizer
    {
        public static string Fold(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            string decomposed = value.Normalize(NormalizationForm.FormD);
            StringBuilder builder = new StringBuilder(decomposed.Length);
            foreach (char character in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                switch (character)
                {
                    case 'ß':
                        builder.Append("ss");
                        break;
                    case 'ẞ':
                        builder.Append("SS");
                        break;
                    case 'æ':
                        builder.Append("ae");
                        break;
                    case 'Æ':
                        builder.Append("AE");
                        break;
                    case 'œ':
                        builder.Append("oe");
                        break;
                    case 'Œ':
                        builder.Append("OE");
                        break;
                    case 'ø':
                        builder.Append('o');
                        break;
                    case 'Ø':
                        builder.Append('O');
                        break;
                    case 'đ':
                        builder.Append('d');
                        break;
                    case 'Đ':
                        builder.Append('D');
                        break;
                    case 'ł':
                        builder.Append('l');
                        break;
                    case 'Ł':
                        builder.Append('L');
                        break;
                    default:
                        builder.Append(character);
                        break;
                }
            }

            return builder.ToString();
        }
    }
}
