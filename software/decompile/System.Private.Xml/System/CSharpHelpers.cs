using System;
using System.Collections.Generic;
using System.Globalization;

namespace System
{
	// Token: 0x0200006D RID: 109
	internal abstract class CSharpHelpers
	{
		// Token: 0x0600035C RID: 860 RVA: 0x0007AC50 File Offset: 0x00079850
		public static string CreateEscapedIdentifier(string name)
		{
			if (CSharpHelpers.IsKeyword(name) || CSharpHelpers.IsPrefixTwoUnderscore(name))
			{
				return "@" + name;
			}
			return name;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0007AC6F File Offset: 0x0007986F
		public static bool IsValidLanguageIndependentIdentifier(string value)
		{
			return CSharpHelpers.IsValidTypeNameOrIdentifier(value, false);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0007AC78 File Offset: 0x00079878
		internal static bool IsKeyword(string value)
		{
			return CSharpHelpers.s_fixedStringLookup.Contains(value);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0007AC85 File Offset: 0x00079885
		internal static bool IsPrefixTwoUnderscore(string value)
		{
			return value.Length >= 3 && (value[0] == '_' && value[1] == '_') && value[2] != '_';
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0007ACB8 File Offset: 0x000798B8
		internal static bool IsValidTypeNameOrIdentifier(string value, bool isTypeName)
		{
			bool flag = true;
			if (string.IsNullOrEmpty(value))
			{
				return false;
			}
			int i = 0;
			while (i < value.Length)
			{
				char c = value[i];
				switch (CharUnicodeInfo.GetUnicodeCategory(c))
				{
				case UnicodeCategory.UppercaseLetter:
				case UnicodeCategory.LowercaseLetter:
				case UnicodeCategory.TitlecaseLetter:
				case UnicodeCategory.ModifierLetter:
				case UnicodeCategory.OtherLetter:
				case UnicodeCategory.LetterNumber:
					flag = false;
					break;
				case UnicodeCategory.NonSpacingMark:
				case UnicodeCategory.SpacingCombiningMark:
				case UnicodeCategory.DecimalDigitNumber:
				case UnicodeCategory.ConnectorPunctuation:
					if (flag && c != '_')
					{
						return false;
					}
					flag = false;
					break;
				case UnicodeCategory.EnclosingMark:
				case UnicodeCategory.OtherNumber:
				case UnicodeCategory.SpaceSeparator:
				case UnicodeCategory.LineSeparator:
				case UnicodeCategory.ParagraphSeparator:
				case UnicodeCategory.Control:
				case UnicodeCategory.Format:
				case UnicodeCategory.Surrogate:
				case UnicodeCategory.PrivateUse:
					goto IL_88;
				default:
					goto IL_88;
				}
				IL_97:
				i++;
				continue;
				IL_88:
				if (!isTypeName || !CSharpHelpers.IsSpecialTypeChar(c, ref flag))
				{
					return false;
				}
				goto IL_97;
			}
			return true;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0007AD70 File Offset: 0x00079970
		internal static bool IsSpecialTypeChar(char ch, ref bool nextMustBeStartChar)
		{
			if (ch <= '>')
			{
				switch (ch)
				{
				case '$':
				case '&':
				case '*':
				case '+':
				case ',':
				case '-':
				case '.':
					break;
				case '%':
				case '\'':
				case '(':
				case ')':
					return false;
				default:
					switch (ch)
					{
					case ':':
					case '<':
					case '>':
						break;
					case ';':
					case '=':
						return false;
					default:
						return false;
					}
					break;
				}
			}
			else if (ch != '[' && ch != ']')
			{
				if (ch != '`')
				{
					return false;
				}
				return true;
			}
			nextMustBeStartChar = true;
			return true;
		}

		// Token: 0x0400017D RID: 381
		private static readonly HashSet<string> s_fixedStringLookup = new HashSet<string>
		{
			"as",
			"do",
			"if",
			"in",
			"is",
			"for",
			"int",
			"new",
			"out",
			"ref",
			"try",
			"base",
			"bool",
			"byte",
			"case",
			"char",
			"else",
			"enum",
			"goto",
			"lock",
			"long",
			"null",
			"this",
			"true",
			"uint",
			"void",
			"break",
			"catch",
			"class",
			"const",
			"event",
			"false",
			"fixed",
			"float",
			"sbyte",
			"short",
			"throw",
			"ulong",
			"using",
			"where",
			"while",
			"yield",
			"double",
			"extern",
			"object",
			"params",
			"public",
			"return",
			"sealed",
			"sizeof",
			"static",
			"string",
			"struct",
			"switch",
			"typeof",
			"unsafe",
			"ushort",
			"checked",
			"decimal",
			"default",
			"finally",
			"foreach",
			"partial",
			"private",
			"virtual",
			"abstract",
			"continue",
			"delegate",
			"explicit",
			"implicit",
			"internal",
			"operator",
			"override",
			"readonly",
			"volatile",
			"__arglist",
			"__makeref",
			"__reftype",
			"interface",
			"namespace",
			"protected",
			"unchecked",
			"__refvalue",
			"stackalloc"
		};
	}
}
