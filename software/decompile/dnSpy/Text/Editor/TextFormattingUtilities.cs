using System;
using System.Windows;
using System.Windows.Media;
using dnSpy.Text.Formatting;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000158 RID: 344
	internal static class TextFormattingUtilities
	{
		// Token: 0x06000B78 RID: 2936 RVA: 0x0003515C File Offset: 0x0003335C
		public static void UpdateForceClearTypeIfNeeded(DependencyObject target, bool forceClearTypeIfNeeded, IClassificationFormatMap classificationFormatMap)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			string fontName = classificationFormatMap.DefaultTextProperties.GetFontName();
			if (forceClearTypeIfNeeded && TextFormattingUtilities.IsForceClearTypeFontName(fontName))
			{
				target.SetValue(TextOptions.TextRenderingModeProperty, TextRenderingMode.ClearType);
				return;
			}
			target.SetValue(TextOptions.TextRenderingModeProperty, TextRenderingMode.Auto);
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x000351C2 File Offset: 0x000333C2
		private static bool IsForceClearTypeFontName(string name)
		{
			return StringComparer.OrdinalIgnoreCase.Equals("Consolas", name);
		}
	}
}
