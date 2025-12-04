using System;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Text.Formatting;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000123 RID: 291
	internal sealed class LineNumberMargin : LineNumberMarginBase
	{
		// Token: 0x06000951 RID: 2385 RVA: 0x0002A692 File Offset: 0x00028892
		public LineNumberMargin(IWpfTextViewHost wpfTextViewHost, IClassificationFormatMapService classificationFormatMapService, IThemeClassificationTypeService themeClassificationTypeService, ITextFormatterProvider textFormatterProvider) : base("LineNumber", wpfTextViewHost, classificationFormatMapService, textFormatterProvider)
		{
			this.lineNumberClassificationType = themeClassificationTypeService.GetClassificationType(TextColor.LineNumber);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0002A6B4 File Offset: 0x000288B4
		protected override int? GetLineNumber(ITextViewLine viewLine, ref LineNumberMarginBase.LineNumberState state)
		{
			if (!viewLine.IsFirstTextViewLineForSnapshotLine)
			{
				return null;
			}
			if (state == null)
			{
				state = new LineNumberMarginBase.LineNumberState();
			}
			if (state.SnapshotLine == null || state.SnapshotLine.EndIncludingLineBreak != viewLine.Start)
			{
				state.SnapshotLine = viewLine.Start.GetContainingLine();
			}
			else
			{
				state.SnapshotLine = state.SnapshotLine.Snapshot.GetLineFromLineNumber(state.SnapshotLine.LineNumber + 1);
			}
			return new int?(state.SnapshotLine.LineNumber + 1);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0002A750 File Offset: 0x00028950
		protected override TextFormattingRunProperties GetLineNumberTextFormattingRunProperties(ITextViewLine viewLine, LineNumberMarginBase.LineNumberState state, int lineNumber)
		{
			return this.lineNumberTextFormattingRunProperties;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0002A758 File Offset: 0x00028958
		protected override TextFormattingRunProperties GetDefaultTextFormattingRunProperties()
		{
			return this.lineNumberTextFormattingRunProperties;
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0002A760 File Offset: 0x00028960
		protected override void OnTextPropertiesChangedCore()
		{
			this.lineNumberTextFormattingRunProperties = this.classificationFormatMap.GetTextProperties(this.lineNumberClassificationType);
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0002A779 File Offset: 0x00028979
		protected override void UnregisterEventsCore()
		{
			this.lineNumberTextFormattingRunProperties = null;
		}

		// Token: 0x04000315 RID: 789
		private readonly IClassificationType lineNumberClassificationType;

		// Token: 0x04000316 RID: 790
		private TextFormattingRunProperties lineNumberTextFormattingRunProperties;
	}
}
