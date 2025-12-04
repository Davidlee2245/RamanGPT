using System;
using System.ComponentModel.Composition;
using dnSpy.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000A6 RID: 166
	[Export(typeof(IFormattedTextSourceFactoryService))]
	internal sealed class FormattedTextSourceFactoryService : IFormattedTextSourceFactoryService
	{
		// Token: 0x06000641 RID: 1601 RVA: 0x0001C445 File Offset: 0x0001A645
		[ImportingConstructor]
		private FormattedTextSourceFactoryService(ITextFormatterProvider textFormatterProvider, ITextParagraphPropertiesFactoryServiceSelector textParagraphPropertiesFactoryServiceSelector)
		{
			this.textFormatterProvider = textFormatterProvider;
			this.textParagraphPropertiesFactoryServiceSelector = textParagraphPropertiesFactoryServiceSelector;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0001C45C File Offset: 0x0001A65C
		public IFormattedLineSource Create(ITextSnapshot sourceTextSnapshot, ITextSnapshot visualBufferSnapshot, int tabSize, double baseIndent, double wordWrapWidth, double maxAutoIndent, bool useDisplayMode, ITextAndAdornmentSequencer sequencer, IClassificationFormatMap classificationFormatMap)
		{
			return this.Create(sourceTextSnapshot, visualBufferSnapshot, tabSize, baseIndent, wordWrapWidth, maxAutoIndent, useDisplayMode, NullClassifier.Instance, sequencer, classificationFormatMap, false);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001C484 File Offset: 0x0001A684
		public IFormattedLineSource Create(ITextSnapshot sourceTextSnapshot, ITextSnapshot visualBufferSnapshot, int tabSize, double baseIndent, double wordWrapWidth, double maxAutoIndent, bool useDisplayMode, IClassifier aggregateClassifier, ITextAndAdornmentSequencer sequencer, IClassificationFormatMap classificationFormatMap)
		{
			return this.Create(sourceTextSnapshot, visualBufferSnapshot, tabSize, baseIndent, wordWrapWidth, maxAutoIndent, useDisplayMode, aggregateClassifier, sequencer, classificationFormatMap, false);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001C4AC File Offset: 0x0001A6AC
		public IFormattedLineSource Create(ITextSnapshot sourceTextSnapshot, ITextSnapshot visualBufferSnapshot, int tabSize, double baseIndent, double wordWrapWidth, double maxAutoIndent, bool useDisplayMode, IClassifier aggregateClassifier, ITextAndAdornmentSequencer sequencer, IClassificationFormatMap classificationFormatMap, bool isViewWrapEnabled)
		{
			if (sourceTextSnapshot == null)
			{
				throw new ArgumentNullException("sourceTextSnapshot");
			}
			if (visualBufferSnapshot == null)
			{
				throw new ArgumentNullException("visualBufferSnapshot");
			}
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
			if (tabSize <= 0)
			{
				throw new ArgumentOutOfRangeException("tabSize");
			}
			ITextParagraphPropertiesFactoryService textParagraphPropertiesFactoryService = this.textParagraphPropertiesFactoryServiceSelector.Select(sourceTextSnapshot.TextBuffer.ContentType);
			return new FormattedLineSource(this.textFormatterProvider, textParagraphPropertiesFactoryService, sourceTextSnapshot, visualBufferSnapshot, tabSize, baseIndent, wordWrapWidth, maxAutoIndent, useDisplayMode, aggregateClassifier, sequencer, classificationFormatMap, isViewWrapEnabled);
		}

		// Token: 0x040001EF RID: 495
		private readonly ITextFormatterProvider textFormatterProvider;

		// Token: 0x040001F0 RID: 496
		private readonly ITextParagraphPropertiesFactoryServiceSelector textParagraphPropertiesFactoryServiceSelector;
	}
}
