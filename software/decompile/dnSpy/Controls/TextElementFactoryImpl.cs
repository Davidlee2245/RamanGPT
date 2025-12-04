using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Controls
{
	// Token: 0x020006C8 RID: 1736
	[Export(typeof(ITextElementFactory))]
	internal sealed class TextElementFactoryImpl : ITextElementFactory
	{
		// Token: 0x0600348A RID: 13450 RVA: 0x000D2637 File Offset: 0x000D0837
		public FrameworkElement Create(IClassificationFormatMap classificationFormatMap, string text, IList<TextClassificationTag> tags, TextElementFlags flags)
		{
			return TextElementFactory.Create(classificationFormatMap, text, tags, flags);
		}
	}
}
