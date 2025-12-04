using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Xml.Serialization
{
	// Token: 0x02000599 RID: 1433
	[NullableContext(1)]
	[Nullable(0)]
	public class CodeIdentifier
	{
		// Token: 0x06003B6E RID: 15214 RVA: 0x000700C8 File Offset: 0x0006ECC8
		[Obsolete("This class should never get constructed as it contains only static methods.")]
		public CodeIdentifier()
		{
		}

		// Token: 0x06003B6F RID: 15215 RVA: 0x00194A74 File Offset: 0x00193674
		public static string MakePascal(string identifier)
		{
			identifier = CodeIdentifier.MakeValid(identifier);
			if (identifier.Length <= 2)
			{
				return identifier.ToUpperInvariant();
			}
			if (char.IsLower(identifier[0]))
			{
				char c = char.ToUpperInvariant(identifier[0]);
				return MemoryMarshal.CreateReadOnlySpan<char>(ref c, 1) + identifier.AsSpan(1);
			}
			return identifier;
		}

		// Token: 0x06003B70 RID: 15216 RVA: 0x00194ACC File Offset: 0x001936CC
		public static string MakeCamel(string identifier)
		{
			identifier = CodeIdentifier.MakeValid(identifier);
			if (identifier.Length <= 2)
			{
				return identifier.ToLowerInvariant();
			}
			if (char.IsUpper(identifier[0]))
			{
				char c = char.ToLowerInvariant(identifier[0]);
				return MemoryMarshal.CreateReadOnlySpan<char>(ref c, 1) + identifier.AsSpan(1);
			}
			return identifier;
		}

		// Token: 0x06003B71 RID: 15217 RVA: 0x00194B24 File Offset: 0x00193724
		public static string MakeValid(string identifier)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			while (num < identifier.Length && stringBuilder.Length < 511)
			{
				char c = identifier[num];
				if (CodeIdentifier.IsValid(c))
				{
					if (stringBuilder.Length == 0 && !CodeIdentifier.IsValidStart(c))
					{
						stringBuilder.Append("Item");
					}
					stringBuilder.Append(c);
				}
				num++;
			}
			if (stringBuilder.Length == 0)
			{
				return "Item";
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003B72 RID: 15218 RVA: 0x00194B9D File Offset: 0x0019379D
		internal static string MakeValidInternal(string identifier)
		{
			if (identifier.Length > 30)
			{
				return "Item";
			}
			return CodeIdentifier.MakeValid(identifier);
		}

		// Token: 0x06003B73 RID: 15219 RVA: 0x00194BB5 File Offset: 0x001937B5
		private static bool IsValidStart(char c)
		{
			return CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.DecimalDigitNumber;
		}

		// Token: 0x06003B74 RID: 15220 RVA: 0x00194BC4 File Offset: 0x001937C4
		private static bool IsValid(char c)
		{
			switch (CharUnicodeInfo.GetUnicodeCategory(c))
			{
			case UnicodeCategory.UppercaseLetter:
			case UnicodeCategory.LowercaseLetter:
			case UnicodeCategory.TitlecaseLetter:
			case UnicodeCategory.ModifierLetter:
			case UnicodeCategory.OtherLetter:
			case UnicodeCategory.NonSpacingMark:
			case UnicodeCategory.SpacingCombiningMark:
			case UnicodeCategory.DecimalDigitNumber:
			case UnicodeCategory.ConnectorPunctuation:
				return true;
			case UnicodeCategory.EnclosingMark:
			case UnicodeCategory.LetterNumber:
			case UnicodeCategory.OtherNumber:
			case UnicodeCategory.SpaceSeparator:
			case UnicodeCategory.LineSeparator:
			case UnicodeCategory.ParagraphSeparator:
			case UnicodeCategory.Control:
			case UnicodeCategory.Format:
			case UnicodeCategory.Surrogate:
			case UnicodeCategory.PrivateUse:
			case UnicodeCategory.DashPunctuation:
			case UnicodeCategory.OpenPunctuation:
			case UnicodeCategory.ClosePunctuation:
			case UnicodeCategory.InitialQuotePunctuation:
			case UnicodeCategory.FinalQuotePunctuation:
			case UnicodeCategory.OtherPunctuation:
			case UnicodeCategory.MathSymbol:
			case UnicodeCategory.CurrencySymbol:
			case UnicodeCategory.ModifierSymbol:
			case UnicodeCategory.OtherSymbol:
			case UnicodeCategory.OtherNotAssigned:
				return false;
			default:
				return false;
			}
		}

		// Token: 0x06003B75 RID: 15221 RVA: 0x00194C5D File Offset: 0x0019385D
		internal static void CheckValidIdentifier([NotNull] string ident)
		{
			if (!CSharpHelpers.IsValidLanguageIndependentIdentifier(ident))
			{
				throw new ArgumentException(SR.Format(SR.XmlInvalidIdentifier, ident), "ident");
			}
		}

		// Token: 0x06003B76 RID: 15222 RVA: 0x00194C7D File Offset: 0x0019387D
		internal static string GetCSharpName(string name)
		{
			return CodeIdentifier.EscapeKeywords(name.Replace('+', '.'));
		}

		// Token: 0x06003B77 RID: 15223 RVA: 0x00194C90 File Offset: 0x00193890
		private static int GetCSharpName(Type t, Type[] parameters, int index, StringBuilder sb)
		{
			if (t.DeclaringType != null && t.DeclaringType != t)
			{
				index = CodeIdentifier.GetCSharpName(t.DeclaringType, parameters, index, sb);
				sb.Append('.');
			}
			string name = t.Name;
			int num = name.IndexOf('`');
			if (num < 0)
			{
				num = name.IndexOf('!');
			}
			if (num > 0)
			{
				CodeIdentifier.EscapeKeywords(name.Substring(0, num), sb);
				sb.Append('<');
				int num2 = int.Parse(name.AsSpan(num + 1), NumberStyles.Integer, CultureInfo.InvariantCulture) + index;
				while (index < num2)
				{
					sb.Append(CodeIdentifier.GetCSharpName(parameters[index]));
					if (index < num2 - 1)
					{
						sb.Append(',');
					}
					index++;
				}
				sb.Append('>');
			}
			else
			{
				CodeIdentifier.EscapeKeywords(name, sb);
			}
			return index;
		}

		// Token: 0x06003B78 RID: 15224 RVA: 0x00194D60 File Offset: 0x00193960
		internal static string GetCSharpName(Type t)
		{
			int num = 0;
			while (t.IsArray)
			{
				t = t.GetElementType();
				num++;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("global::");
			string @namespace = t.Namespace;
			if (@namespace != null && @namespace.Length > 0)
			{
				string[] array = @namespace.Split('.', StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					CodeIdentifier.EscapeKeywords(array[i], stringBuilder);
					stringBuilder.Append('.');
				}
			}
			Type[] parameters = (t.IsGenericType || t.ContainsGenericParameters) ? t.GetGenericArguments() : Array.Empty<Type>();
			CodeIdentifier.GetCSharpName(t, parameters, 0, stringBuilder);
			for (int j = 0; j < num; j++)
			{
				stringBuilder.Append("[]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003B79 RID: 15225 RVA: 0x00194E28 File Offset: 0x00193A28
		private static void EscapeKeywords(string identifier, StringBuilder sb)
		{
			if (identifier == null || identifier.Length == 0)
			{
				return;
			}
			int num = 0;
			while (identifier.EndsWith("[]", StringComparison.Ordinal))
			{
				num++;
				identifier = identifier.Substring(0, identifier.Length - 2);
			}
			if (identifier.Length > 0)
			{
				CodeIdentifier.CheckValidIdentifier(identifier);
				identifier = CSharpHelpers.CreateEscapedIdentifier(identifier);
				sb.Append(identifier);
			}
			for (int i = 0; i < num; i++)
			{
				sb.Append("[]");
			}
		}

		// Token: 0x06003B7A RID: 15226 RVA: 0x00194EA0 File Offset: 0x00193AA0
		[return: NotNullIfNotNull("identifier")]
		private static string EscapeKeywords(string identifier)
		{
			if (identifier == null || identifier.Length == 0)
			{
				return identifier;
			}
			string[] array = identifier.Split(new char[]
			{
				'.',
				',',
				'<',
				'>'
			});
			StringBuilder stringBuilder = new StringBuilder();
			int num = -1;
			for (int i = 0; i < array.Length; i++)
			{
				if (num >= 0)
				{
					stringBuilder.Append(identifier.Substring(num, 1));
				}
				num++;
				num += array[i].Length;
				string identifier2 = array[i].Trim();
				CodeIdentifier.EscapeKeywords(identifier2, stringBuilder);
			}
			if (stringBuilder.Length != identifier.Length)
			{
				return stringBuilder.ToString();
			}
			return identifier;
		}
	}
}
