using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Text.Formatting;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x02000392 RID: 914
	[Export(typeof(FormattedHexSourceFactoryService))]
	internal sealed class FormattedHexSourceFactoryServiceImpl : FormattedHexSourceFactoryService
	{
		// Token: 0x06001F08 RID: 7944 RVA: 0x00078B8F File Offset: 0x00076D8F
		[ImportingConstructor]
		private FormattedHexSourceFactoryServiceImpl(ITextFormatterProvider textFormatterProvider)
		{
			this.textFormatterProvider = textFormatterProvider;
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x00078B9E File Offset: 0x00076D9E
		public override HexFormattedLineSource Create(double baseIndent, bool useDisplayMode, HexClassifier aggregateClassifier, HexAndAdornmentSequencer sequencer, IClassificationFormatMap classificationFormatMap)
		{
			if (aggregateClassifier == null)
			{
				throw new ArgumentNullException("aggregateClassifier");
			}
			if (sequencer == null)
			{
				throw new ArgumentNullException("sequencer");
			}
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			return new HexFormattedLineSourceImpl(this.textFormatterProvider, baseIndent, useDisplayMode, aggregateClassifier, sequencer, classificationFormatMap);
		}

		// Token: 0x04000B59 RID: 2905
		private readonly ITextFormatterProvider textFormatterProvider;
	}
}
