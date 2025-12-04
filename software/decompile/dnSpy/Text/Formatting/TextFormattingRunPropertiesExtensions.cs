using System;
using System.Windows.Markup;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000B7 RID: 183
	internal static class TextFormattingRunPropertiesExtensions
	{
		// Token: 0x06000695 RID: 1685 RVA: 0x0001DF9C File Offset: 0x0001C19C
		public static string GetFontName(this TextFormattingRunProperties props)
		{
			if (props.TypefaceEmpty)
			{
				return string.Empty;
			}
			string name;
			if (!props.Typeface.FontFamily.FamilyNames.TryGetValue(TextFormattingRunPropertiesExtensions.language, out name))
			{
				name = null;
			}
			return name ?? string.Empty;
		}

		// Token: 0x04000219 RID: 537
		private static readonly XmlLanguage language = XmlLanguage.GetLanguage("en-US");
	}
}
