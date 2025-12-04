using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x02000460 RID: 1120
	public sealed class TextDecorationCollectionConverter : TypeConverter
	{
		// Token: 0x06002F83 RID: 12163 RVA: 0x0012A80B File Offset: 0x00128E0B
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor);
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x0012A824 File Offset: 0x00128E24
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object input)
		{
			if (input == null)
			{
				throw base.GetConvertFromException(input);
			}
			string text = input as string;
			if (text == null)
			{
				throw new ArgumentException(SR.Get("General_BadType", new object[]
				{
					"ConvertFrom"
				}), "input");
			}
			return TextDecorationCollectionConverter.ConvertFromString(text);
		}

		// Token: 0x06002F86 RID: 12166 RVA: 0x0012A870 File Offset: 0x00128E70
		public static TextDecorationCollection ConvertFromString(string text)
		{
			if (text == null)
			{
				return null;
			}
			TextDecorationCollection textDecorationCollection = new TextDecorationCollection();
			byte b = 0;
			int num = TextDecorationCollectionConverter.AdvanceToNextNonWhiteSpace(text, 0);
			while (num >= 0 && num < text.Length)
			{
				if (TextDecorationCollectionConverter.Match("NONE", text, num))
				{
					num = TextDecorationCollectionConverter.AdvanceToNextNonWhiteSpace(text, num + "NONE".Length);
					if (textDecorationCollection.Count > 0 || num < text.Length)
					{
						num = -1;
					}
				}
				else
				{
					int num2 = 0;
					while (num2 < TextDecorationCollectionConverter.TextDecorationNames.Length && !TextDecorationCollectionConverter.Match(TextDecorationCollectionConverter.TextDecorationNames[num2], text, num))
					{
						num2++;
					}
					if (num2 < TextDecorationCollectionConverter.TextDecorationNames.Length)
					{
						if (((int)b & 1 << num2) > 0)
						{
							num = -1;
						}
						else
						{
							textDecorationCollection.Add(TextDecorationCollectionConverter.PredefinedTextDecorations[num2]);
							b |= (byte)(1 << num2);
							num = TextDecorationCollectionConverter.AdvanceToNextNameStart(text, num + TextDecorationCollectionConverter.TextDecorationNames[num2].Length);
						}
					}
					else
					{
						num = -1;
					}
				}
			}
			if (num < 0)
			{
				throw new ArgumentException(SR.Get("InvalidTextDecorationCollectionString", new object[]
				{
					text
				}));
			}
			return textDecorationCollection;
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x0012A96C File Offset: 0x00128F6C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor) && value is IEnumerable<TextDecoration>)
			{
				return new InstanceDescriptor(typeof(TextDecorationCollection).GetConstructor(new Type[]
				{
					typeof(IEnumerable<TextDecoration>)
				}), new object[]
				{
					value
				});
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x0012A9D4 File Offset: 0x00128FD4
		private static bool Match(string pattern, string input, int index)
		{
			int num = 0;
			while (num < pattern.Length && index + num < input.Length && pattern[num] == char.ToUpperInvariant(input[index + num]))
			{
				num++;
			}
			return num == pattern.Length;
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x0012AA20 File Offset: 0x00129020
		private static int AdvanceToNextNameStart(string input, int index)
		{
			int num = TextDecorationCollectionConverter.AdvanceToNextNonWhiteSpace(input, index);
			int num2;
			if (num >= input.Length)
			{
				num2 = input.Length;
			}
			else if (input[num] == ',')
			{
				num2 = TextDecorationCollectionConverter.AdvanceToNextNonWhiteSpace(input, num + 1);
				if (num2 >= input.Length)
				{
					num2 = -1;
				}
			}
			else
			{
				num2 = -1;
			}
			return num2;
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x0012AA6C File Offset: 0x0012906C
		private static int AdvanceToNextNonWhiteSpace(string input, int index)
		{
			while (index < input.Length && char.IsWhiteSpace(input[index]))
			{
				index++;
			}
			if (index <= input.Length)
			{
				return index;
			}
			return input.Length;
		}

		// Token: 0x04001F18 RID: 7960
		private const string None = "NONE";

		// Token: 0x04001F19 RID: 7961
		private const char Separator = ',';

		// Token: 0x04001F1A RID: 7962
		private static readonly string[] TextDecorationNames = new string[]
		{
			"OVERLINE",
			"BASELINE",
			"UNDERLINE",
			"STRIKETHROUGH"
		};

		// Token: 0x04001F1B RID: 7963
		private static readonly TextDecorationCollection[] PredefinedTextDecorations = new TextDecorationCollection[]
		{
			TextDecorations.OverLine,
			TextDecorations.Baseline,
			TextDecorations.Underline,
			TextDecorations.Strikethrough
		};
	}
}
