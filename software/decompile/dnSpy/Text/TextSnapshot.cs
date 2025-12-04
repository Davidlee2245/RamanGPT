using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using dnSpy.Text.AvalonEdit;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x02000046 RID: 70
	internal sealed class TextSnapshot : ITextSnapshot2, ITextSnapshot
	{
		// Token: 0x170000BB RID: 187
		public char this[int position]
		{
			get
			{
				return this.textImage[position];
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000F59A File Offset: 0x0000D79A
		public IContentType ContentType { get; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000F5A2 File Offset: 0x0000D7A2
		public int Length
		{
			get
			{
				return this.textImage.Length;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000F5AF File Offset: 0x0000D7AF
		public int LineCount
		{
			get
			{
				return this.textImage.LineCount;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000F5BC File Offset: 0x0000D7BC
		ITextBuffer ITextSnapshot.TextBuffer
		{
			get
			{
				return this.TextBuffer;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000F5C4 File Offset: 0x0000D7C4
		public ITextVersion Version { get; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000F5CC File Offset: 0x0000D7CC
		public ITextImage TextImage
		{
			get
			{
				return this.textImage;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000F5D4 File Offset: 0x0000D7D4
		private TextBuffer TextBuffer { get; }

		// Token: 0x0600026E RID: 622 RVA: 0x0000F5DC File Offset: 0x0000D7DC
		public TextSnapshot(TextImage textImage, IContentType contentType, TextBuffer textBuffer, ITextVersion textVersion)
		{
			if (textImage == null)
			{
				throw new ArgumentNullException("textImage");
			}
			this.textImage = textImage;
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this.ContentType = contentType;
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.TextBuffer = textBuffer;
			if (textVersion == null)
			{
				throw new ArgumentNullException("textVersion");
			}
			this.Version = textVersion;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000F648 File Offset: 0x0000D848
		public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
		{
			this.textImage.CopyTo(sourceIndex, destination, destinationIndex, count);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000F65A File Offset: 0x0000D85A
		public string GetText()
		{
			return this.textImage.GetText();
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000F667 File Offset: 0x0000D867
		public string GetText(Span span)
		{
			return this.textImage.GetText(span);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000F675 File Offset: 0x0000D875
		public string GetText(int startIndex, int length)
		{
			return this.textImage.GetText(startIndex, length);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000F684 File Offset: 0x0000D884
		public char[] ToCharArray(int startIndex, int length)
		{
			return this.textImage.ToCharArray(startIndex, length);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000F693 File Offset: 0x0000D893
		public void Write(TextWriter writer)
		{
			this.textImage.Write(writer);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000F6A1 File Offset: 0x0000D8A1
		public void Write(TextWriter writer, Span span)
		{
			this.textImage.Write(writer, span);
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000F6B0 File Offset: 0x0000D8B0
		public IEnumerable<ITextSnapshotLine> Lines
		{
			get
			{
				int num;
				uint[] lineOffsets;
				if (this.TextBuffer.IsSafeToAccessDocumentFromSnapshot(this.textImage))
				{
					int lineNo = 0;
					foreach (DocumentLine docLine in this.TextBuffer.Document.Lines)
					{
						yield return new TextSnapshotLine(this, lineNo, docLine.Offset, docLine.Length, docLine.DelimiterLength);
						num = lineNo;
						lineNo = num + 1;
						if (!this.TextBuffer.IsSafeToAccessDocumentFromSnapshot(this.textImage))
						{
							lineOffsets = this.textImage.GetOrCreateLineOffsets();
							while (lineNo < lineOffsets.Length)
							{
								yield return this.GetLineFromLineNumber(lineNo);
								num = lineNo;
								lineNo = num + 1;
							}
							yield break;
						}
					}
					IEnumerator<DocumentLine> enumerator = null;
					yield break;
				}
				lineOffsets = this.textImage.GetOrCreateLineOffsets();
				for (int lineNo = 0; lineNo < lineOffsets.Length; lineNo = num + 1)
				{
					yield return this.GetLineFromLineNumber(lineNo);
					num = lineNo;
				}
				yield break;
				yield break;
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000F6C0 File Offset: 0x0000D8C0
		public ITextSnapshotLine GetLineFromLineNumber(int lineNumber)
		{
			TextImageLine line = this.textImage.GetLineFromLineNumber(lineNumber);
			return new TextSnapshotLine(this, line.LineNumber, line.Start, line.Length, line.LineBreakLength);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000F6FC File Offset: 0x0000D8FC
		public ITextSnapshotLine GetLineFromPosition(int position)
		{
			TextImageLine line = this.textImage.GetLineFromPosition(position);
			return new TextSnapshotLine(this, line.LineNumber, line.Start, line.Length, line.LineBreakLength);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000F736 File Offset: 0x0000D936
		public int GetLineNumberFromPosition(int position)
		{
			return this.textImage.GetLineNumberFromPosition(position);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000F744 File Offset: 0x0000D944
		public ITrackingPoint CreateTrackingPoint(int position, PointTrackingMode trackingMode)
		{
			return this.Version.CreateTrackingPoint(position, trackingMode);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000F753 File Offset: 0x0000D953
		public ITrackingPoint CreateTrackingPoint(int position, PointTrackingMode trackingMode, TrackingFidelityMode trackingFidelity)
		{
			return this.Version.CreateTrackingPoint(position, trackingMode, trackingFidelity);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000F763 File Offset: 0x0000D963
		public ITrackingSpan CreateTrackingSpan(Span span, SpanTrackingMode trackingMode)
		{
			return this.Version.CreateTrackingSpan(span, trackingMode);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000F772 File Offset: 0x0000D972
		public ITrackingSpan CreateTrackingSpan(Span span, SpanTrackingMode trackingMode, TrackingFidelityMode trackingFidelity)
		{
			return this.Version.CreateTrackingSpan(span, trackingMode, trackingFidelity);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000F782 File Offset: 0x0000D982
		public ITrackingSpan CreateTrackingSpan(int start, int length, SpanTrackingMode trackingMode)
		{
			return this.Version.CreateTrackingSpan(start, length, trackingMode);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000F792 File Offset: 0x0000D992
		public ITrackingSpan CreateTrackingSpan(int start, int length, SpanTrackingMode trackingMode, TrackingFidelityMode trackingFidelity)
		{
			return this.Version.CreateTrackingSpan(start, length, trackingMode, trackingFidelity);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000F7A4 File Offset: 0x0000D9A4
		public void SaveToFile(string filePath, bool replaceFile, Encoding encoding)
		{
			if (replaceFile && File.Exists(filePath))
			{
				File.Delete(filePath);
			}
			File.WriteAllText(filePath, this.GetText());
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000F7C3 File Offset: 0x0000D9C3
		public override string ToString()
		{
			return this.GetText();
		}

		// Token: 0x040000DE RID: 222
		private TextImage textImage;
	}
}
