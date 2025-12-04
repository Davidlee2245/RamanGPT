using System;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000144 RID: 324
	internal sealed class ReplCustomLineNumberMarginOwner : ICustomLineNumberMarginOwner
	{
		// Token: 0x06000AA2 RID: 2722 RVA: 0x00031A9C File Offset: 0x0002FC9C
		public ReplCustomLineNumberMarginOwner(IReplEditor2 replEditor, IThemeClassificationTypeService themeClassificationTypeService)
		{
			if (themeClassificationTypeService == null)
			{
				throw new ArgumentNullException("themeClassificationTypeService");
			}
			if (replEditor == null)
			{
				throw new ArgumentNullException("replEditor");
			}
			this.replEditor = replEditor;
			this.replLineNumberInput1ClassificationType = themeClassificationTypeService.GetClassificationType(TextColor.ReplLineNumberInput1);
			this.replLineNumberInput2ClassificationType = themeClassificationTypeService.GetClassificationType(TextColor.ReplLineNumberInput2);
			this.replLineNumberOutputClassificationType = themeClassificationTypeService.GetClassificationType(TextColor.ReplLineNumberOutput);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00031B06 File Offset: 0x0002FD06
		public TextFormattingRunProperties GetDefaultTextFormattingRunProperties()
		{
			return this.replLineNumberOutputTextFormattingRunProperties;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00031B10 File Offset: 0x0002FD10
		public int? GetLineNumber(ITextViewLine viewLine, ITextSnapshotLine snapshotLine, ref object state)
		{
			if (!viewLine.IsFirstTextViewLineForSnapshotLine)
			{
				return null;
			}
			ReplCustomLineNumberMarginOwner.ReplState replState;
			if (state == null)
			{
				state = (replState = new ReplCustomLineNumberMarginOwner.ReplState());
			}
			else
			{
				replState = (ReplCustomLineNumberMarginOwner.ReplState)state;
			}
			if (replState.BufferInfo.Buffer == null || viewLine.Start.Position < replState.BufferInfo.Buffer.Span.Start || viewLine.Start.Position >= replState.BufferInfo.Buffer.Span.End)
			{
				ReplSubBufferInfo subBufferInfo = this.replEditor.FindBuffer(viewLine.Start.Position);
				ITextSnapshot snapshot = viewLine.Snapshot;
				if (subBufferInfo.Buffer.Span.Start > snapshot.Length)
				{
					return null;
				}
				replState.BufferInfo = subBufferInfo;
				replState.BufferStartLine = snapshot.GetLineFromPosition(subBufferInfo.Buffer.Span.Start);
			}
			int lineNumber = snapshotLine.LineNumber - replState.BufferStartLine.LineNumber;
			if (lineNumber < 0)
			{
				return null;
			}
			return new int?(lineNumber + 1);
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00031C44 File Offset: 0x0002FE44
		public TextFormattingRunProperties GetLineNumberTextFormattingRunProperties(ITextViewLine viewLine, ITextSnapshotLine snapshotLine, int lineNumber, object state)
		{
			ReplCustomLineNumberMarginOwner.ReplState replState = (ReplCustomLineNumberMarginOwner.ReplState)state;
			ReplBufferKind kind = replState.BufferInfo.Buffer.Kind;
			if (kind == ReplBufferKind.Output)
			{
				return this.replLineNumberOutputTextFormattingRunProperties;
			}
			if (kind != ReplBufferKind.Code)
			{
				throw new InvalidOperationException();
			}
			int num = replState.BufferInfo.CodeBufferIndex % 2;
			if (num == 0)
			{
				return this.replLineNumberInput1TextFormattingRunProperties;
			}
			if (num != 1)
			{
				throw new InvalidOperationException();
			}
			return this.replLineNumberInput2TextFormattingRunProperties;
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00031CAC File Offset: 0x0002FEAC
		public int? GetMaxLineNumberDigits()
		{
			return null;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00031CC2 File Offset: 0x0002FEC2
		public void OnTextPropertiesChanged(IClassificationFormatMap classificationFormatMap)
		{
			this.replLineNumberInput1TextFormattingRunProperties = classificationFormatMap.GetTextProperties(this.replLineNumberInput1ClassificationType);
			this.replLineNumberInput2TextFormattingRunProperties = classificationFormatMap.GetTextProperties(this.replLineNumberInput2ClassificationType);
			this.replLineNumberOutputTextFormattingRunProperties = classificationFormatMap.GetTextProperties(this.replLineNumberOutputClassificationType);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00031CFA File Offset: 0x0002FEFA
		public void OnVisible()
		{
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00031CFC File Offset: 0x0002FEFC
		public void OnInvisible()
		{
			this.replLineNumberInput1TextFormattingRunProperties = null;
			this.replLineNumberInput2TextFormattingRunProperties = null;
			this.replLineNumberOutputTextFormattingRunProperties = null;
		}

		// Token: 0x04000393 RID: 915
		private readonly IClassificationType replLineNumberInput1ClassificationType;

		// Token: 0x04000394 RID: 916
		private readonly IClassificationType replLineNumberInput2ClassificationType;

		// Token: 0x04000395 RID: 917
		private readonly IClassificationType replLineNumberOutputClassificationType;

		// Token: 0x04000396 RID: 918
		private TextFormattingRunProperties replLineNumberInput1TextFormattingRunProperties;

		// Token: 0x04000397 RID: 919
		private TextFormattingRunProperties replLineNumberInput2TextFormattingRunProperties;

		// Token: 0x04000398 RID: 920
		private TextFormattingRunProperties replLineNumberOutputTextFormattingRunProperties;

		// Token: 0x04000399 RID: 921
		private readonly IReplEditor2 replEditor;

		// Token: 0x02000801 RID: 2049
		private sealed class ReplState
		{
			// Token: 0x0400190B RID: 6411
			public ReplSubBufferInfo BufferInfo;

			// Token: 0x0400190C RID: 6412
			public ITextSnapshotLine BufferStartLine;
		}
	}
}
