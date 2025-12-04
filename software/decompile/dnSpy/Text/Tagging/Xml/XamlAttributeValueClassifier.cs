using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x02000057 RID: 87
	internal sealed class XamlAttributeValueClassifier
	{
		// Token: 0x06000302 RID: 770 RVA: 0x0001080D File Offset: 0x0000EA0D
		public XamlAttributeValueClassifier()
		{
			this.buffer = new char[512];
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00010828 File Offset: 0x0000EA28
		public bool Initialize(SnapshotSpan span)
		{
			if (span.Length < 3)
			{
				return false;
			}
			if (span.Start.GetChar() != '{')
			{
				return false;
			}
			if ((span.Start + 1).GetChar() == '}')
			{
				return false;
			}
			this.bufferLen = 0;
			this.bufferPos = 0;
			this.spanStart = span.Start.Position;
			this.spanEnd = span.End.Position;
			this.snapshotPos = this.spanStart + 1;
			this.snapshot = span.Snapshot;
			return true;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x000108C5 File Offset: 0x0000EAC5
		public IEnumerable<XamlSpan> GetTags()
		{
			yield return new XamlSpan(new SnapshotSpan(this.snapshot, this.spanStart, 1), XamlKind.Delimiter);
			bool readingExtensionClass = true;
			for (;;)
			{
				XamlAttributeValueClassifier.CharSpan? cspan = this.GetNextSpan();
				if (cspan != null)
				{
					XamlAttributeValueClassifier.CharSpan charSpan = cspan.Value;
					XamlAttributeValueClassifier.CharSpan3 name;
					switch (charSpan.Kind)
					{
					case XamlAttributeValueClassifier.TokenKind.Name:
					{
						charSpan = cspan.Value;
						name = this.GetNextName(charSpan);
						if (readingExtensionClass)
						{
							ITextSnapshot textSnapshot = this.snapshot;
							charSpan = name.Item1;
							yield return new XamlSpan(new SnapshotSpan(textSnapshot, charSpan.Span), XamlKind.Class);
							if (name.Item2 != null)
							{
								ITextSnapshot textSnapshot2 = this.snapshot;
								charSpan = name.Item2.Value;
								yield return new XamlSpan(new SnapshotSpan(textSnapshot2, charSpan.Span), XamlKind.Delimiter);
							}
							if (name.Item3 != null)
							{
								ITextSnapshot textSnapshot3 = this.snapshot;
								charSpan = name.Item3.Value;
								yield return new XamlSpan(new SnapshotSpan(textSnapshot3, charSpan.Span), XamlKind.Class);
							}
							readingExtensionClass = false;
							goto IL_535;
						}
						ITextSnapshot textSnapshot4 = this.snapshot;
						charSpan = name.Item1;
						yield return new XamlSpan(new SnapshotSpan(textSnapshot4, charSpan.Span), XamlKind.ParameterName);
						if (name.Item2 != null)
						{
							ITextSnapshot textSnapshot5 = this.snapshot;
							charSpan = name.Item2.Value;
							yield return new XamlSpan(new SnapshotSpan(textSnapshot5, charSpan.Span), XamlKind.Delimiter);
						}
						if (name.Item3 != null)
						{
							ITextSnapshot textSnapshot6 = this.snapshot;
							charSpan = name.Item3.Value;
							yield return new XamlSpan(new SnapshotSpan(textSnapshot6, charSpan.Span), XamlKind.ParameterName);
						}
						XamlAttributeValueClassifier.CharSpan? next = this.GetNextSpan();
						if (next == null)
						{
							goto IL_535;
						}
						charSpan = next.Value;
						if (charSpan.Kind != XamlAttributeValueClassifier.TokenKind.EqualsSign)
						{
							charSpan = next.Value;
							this.Undo(charSpan);
							goto IL_535;
						}
						ITextSnapshot textSnapshot7 = this.snapshot;
						charSpan = next.Value;
						yield return new XamlSpan(new SnapshotSpan(textSnapshot7, charSpan.Span), XamlKind.Delimiter);
						for (;;)
						{
							next = this.GetNextSpan();
							if (next == null)
							{
								goto IL_535;
							}
							charSpan = next.Value;
							if (charSpan.Kind == XamlAttributeValueClassifier.TokenKind.Period)
							{
								ITextSnapshot textSnapshot8 = this.snapshot;
								charSpan = next.Value;
								yield return new XamlSpan(new SnapshotSpan(textSnapshot8, charSpan.Span), XamlKind.Delimiter);
							}
							else
							{
								charSpan = next.Value;
								if (charSpan.Kind != XamlAttributeValueClassifier.TokenKind.Name)
								{
									break;
								}
								charSpan = next.Value;
								name = this.GetNextName(charSpan);
								ITextSnapshot textSnapshot9 = this.snapshot;
								charSpan = name.Item1;
								yield return new XamlSpan(new SnapshotSpan(textSnapshot9, charSpan.Span), XamlKind.ParameterValue);
								if (name.Item2 != null)
								{
									ITextSnapshot textSnapshot10 = this.snapshot;
									charSpan = name.Item2.Value;
									yield return new XamlSpan(new SnapshotSpan(textSnapshot10, charSpan.Span), XamlKind.Delimiter);
								}
								if (name.Item3 != null)
								{
									ITextSnapshot textSnapshot11 = this.snapshot;
									charSpan = name.Item3.Value;
									yield return new XamlSpan(new SnapshotSpan(textSnapshot11, charSpan.Span), XamlKind.ParameterValue);
								}
							}
						}
						charSpan = next.Value;
						this.Undo(charSpan);
						goto IL_535;
					}
					case XamlAttributeValueClassifier.TokenKind.Delimiter:
					case XamlAttributeValueClassifier.TokenKind.Colon:
					case XamlAttributeValueClassifier.TokenKind.EqualsSign:
					case XamlAttributeValueClassifier.TokenKind.Period:
						goto IL_D8;
					case XamlAttributeValueClassifier.TokenKind.OpenCurlyBrace:
						readingExtensionClass = true;
						goto IL_D8;
					}
					break;
					IL_535:
					name = default(XamlAttributeValueClassifier.CharSpan3);
					continue;
					IL_D8:
					ITextSnapshot textSnapshot12 = this.snapshot;
					charSpan = cspan.Value;
					yield return new XamlSpan(new SnapshotSpan(textSnapshot12, charSpan.Span), XamlKind.Delimiter);
					goto IL_535;
				}
				goto IL_546;
			}
			throw new InvalidOperationException();
			IL_546:
			this.snapshot = null;
			yield break;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x000108D8 File Offset: 0x0000EAD8
		private XamlAttributeValueClassifier.CharSpan3 GetNextName(in XamlAttributeValueClassifier.CharSpan item1)
		{
			XamlAttributeValueClassifier.CharSpan? item2 = this.GetNextSpan();
			XamlAttributeValueClassifier.CharSpan? charSpan;
			if (item2 != null)
			{
				XamlAttributeValueClassifier.CharSpan value = item2.Value;
				if (value.Span.Length == 1)
				{
					value = item2.Value;
					if (value.Kind == XamlAttributeValueClassifier.TokenKind.Colon)
					{
						XamlAttributeValueClassifier.CharSpan? item3 = this.GetNextSpan();
						if (item3 != null)
						{
							value = item3.Value;
							if (value.Kind == XamlAttributeValueClassifier.TokenKind.Name)
							{
								return new XamlAttributeValueClassifier.CharSpan3(ref item1, ref item2, ref item3);
							}
						}
						if (item3 != null)
						{
							value = item3.Value;
							this.Undo(value);
						}
						charSpan = null;
						return new XamlAttributeValueClassifier.CharSpan3(ref item1, ref item2, ref charSpan);
					}
				}
			}
			if (item2 != null)
			{
				XamlAttributeValueClassifier.CharSpan value = item2.Value;
				this.Undo(value);
			}
			charSpan = null;
			XamlAttributeValueClassifier.CharSpan? charSpan2 = null;
			return new XamlAttributeValueClassifier.CharSpan3(ref item1, ref charSpan, ref charSpan2);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x000109AC File Offset: 0x0000EBAC
		private void Undo(in XamlAttributeValueClassifier.CharSpan charSpan)
		{
			XamlAttributeValueClassifier.CharSpan? charSpan2 = this.nextCharSpan;
			if (charSpan2 != null)
			{
				throw new InvalidOperationException();
			}
			this.nextCharSpan = new XamlAttributeValueClassifier.CharSpan?(charSpan);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000109E0 File Offset: 0x0000EBE0
		private XamlAttributeValueClassifier.CharSpan? GetNextSpan()
		{
			XamlAttributeValueClassifier.CharSpan? charSpan = this.nextCharSpan;
			if (charSpan != null)
			{
				XamlAttributeValueClassifier.CharSpan? result = this.nextCharSpan;
				this.nextCharSpan = null;
				return result;
			}
			this.SkipWhitespace();
			int startPos = this.snapshotPos;
			int c = this.NextChar();
			if (c < 0)
			{
				return null;
			}
			if (this.IsPeriod((char)c))
			{
				return new XamlAttributeValueClassifier.CharSpan?(new XamlAttributeValueClassifier.CharSpan(startPos, this.snapshotPos, XamlAttributeValueClassifier.TokenKind.Period));
			}
			if (this.IsColon((char)c))
			{
				return new XamlAttributeValueClassifier.CharSpan?(new XamlAttributeValueClassifier.CharSpan(startPos, this.snapshotPos, XamlAttributeValueClassifier.TokenKind.Colon));
			}
			if (this.IsEqualsSign((char)c))
			{
				return new XamlAttributeValueClassifier.CharSpan?(new XamlAttributeValueClassifier.CharSpan(startPos, this.snapshotPos, XamlAttributeValueClassifier.TokenKind.EqualsSign));
			}
			if (this.IsOpenCurlyBrace((char)c))
			{
				return new XamlAttributeValueClassifier.CharSpan?(new XamlAttributeValueClassifier.CharSpan(startPos, this.snapshotPos, XamlAttributeValueClassifier.TokenKind.OpenCurlyBrace));
			}
			if (this.IsIdChar((char)c))
			{
				this.SkipId();
				return new XamlAttributeValueClassifier.CharSpan?(new XamlAttributeValueClassifier.CharSpan(startPos, this.snapshotPos, XamlAttributeValueClassifier.TokenKind.Name));
			}
			this.SkipDelimiter();
			return new XamlAttributeValueClassifier.CharSpan?(new XamlAttributeValueClassifier.CharSpan(startPos, this.snapshotPos, XamlAttributeValueClassifier.TokenKind.Delimiter));
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00010AE1 File Offset: 0x0000ECE1
		private bool IsPeriod(char c)
		{
			return c == '.';
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00010AE8 File Offset: 0x0000ECE8
		private bool IsColon(char c)
		{
			return c == ':';
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00010AEF File Offset: 0x0000ECEF
		private bool IsEqualsSign(char c)
		{
			return c == '=';
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00010AF6 File Offset: 0x0000ECF6
		private bool IsOpenCurlyBrace(char c)
		{
			return c == '{';
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00010AFD File Offset: 0x0000ECFD
		private bool IsIdChar(char c)
		{
			return char.IsLetterOrDigit(c) || c == '_';
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00010B0E File Offset: 0x0000ED0E
		private bool IsDelimiter(char c)
		{
			return !char.IsWhiteSpace(c) && !this.IsIdChar(c) && !this.IsPeriod(c) && !this.IsColon(c) && !this.IsEqualsSign(c) && !this.IsOpenCurlyBrace(c);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00010B48 File Offset: 0x0000ED48
		private void SkipDelimiter()
		{
			for (;;)
			{
				int c = this.PeekChar();
				if (c < 0 || !this.IsDelimiter((char)c))
				{
					break;
				}
				this.SkipChar();
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00010B74 File Offset: 0x0000ED74
		private void SkipId()
		{
			for (;;)
			{
				int c = this.PeekChar();
				if (c < 0 || !this.IsIdChar((char)c))
				{
					break;
				}
				this.SkipChar();
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00010BA0 File Offset: 0x0000EDA0
		private void SkipWhitespace()
		{
			for (;;)
			{
				int c = this.PeekChar();
				if (c < 0 || !char.IsWhiteSpace((char)c))
				{
					break;
				}
				this.SkipChar();
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00010BCC File Offset: 0x0000EDCC
		private int NextChar()
		{
			if (this.bufferPos >= this.bufferLen)
			{
				int len = this.spanEnd - this.snapshotPos;
				if (len == 0)
				{
					return -1;
				}
				if (len > this.buffer.Length)
				{
					len = this.buffer.Length;
				}
				this.snapshot.CopyTo(this.snapshotPos, this.buffer, 0, len);
				this.bufferLen = len;
				this.bufferPos = 0;
			}
			this.snapshotPos++;
			char[] array = this.buffer;
			int num = this.bufferPos;
			this.bufferPos = num + 1;
			return array[num];
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00010C5C File Offset: 0x0000EE5C
		private int PeekChar()
		{
			if (this.bufferPos >= this.bufferLen)
			{
				int len = this.spanEnd - this.snapshotPos;
				if (len == 0)
				{
					return -1;
				}
				if (len > this.buffer.Length)
				{
					len = this.buffer.Length;
				}
				this.snapshot.CopyTo(this.snapshotPos, this.buffer, 0, len);
				this.bufferLen = len;
				this.bufferPos = 0;
			}
			return (int)this.buffer[this.bufferPos];
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00010CD2 File Offset: 0x0000EED2
		private void SkipChar()
		{
			this.snapshotPos++;
			this.bufferPos++;
		}

		// Token: 0x04000114 RID: 276
		private const int MIN_STRING_LENGTH = 3;

		// Token: 0x04000115 RID: 277
		private readonly char[] buffer;

		// Token: 0x04000116 RID: 278
		private int bufferLen;

		// Token: 0x04000117 RID: 279
		private int bufferPos;

		// Token: 0x04000118 RID: 280
		private int snapshotPos;

		// Token: 0x04000119 RID: 281
		private ITextSnapshot snapshot;

		// Token: 0x0400011A RID: 282
		private int spanStart;

		// Token: 0x0400011B RID: 283
		private int spanEnd;

		// Token: 0x0400011C RID: 284
		private XamlAttributeValueClassifier.CharSpan? nextCharSpan;

		// Token: 0x0200078B RID: 1931
		private enum TokenKind
		{
			// Token: 0x04001693 RID: 5779
			Name,
			// Token: 0x04001694 RID: 5780
			Delimiter,
			// Token: 0x04001695 RID: 5781
			Colon,
			// Token: 0x04001696 RID: 5782
			EqualsSign,
			// Token: 0x04001697 RID: 5783
			OpenCurlyBrace,
			// Token: 0x04001698 RID: 5784
			Period
		}

		// Token: 0x0200078C RID: 1932
		private readonly struct CharSpan
		{
			// Token: 0x17000FD6 RID: 4054
			// (get) Token: 0x06003A12 RID: 14866 RVA: 0x000E0423 File Offset: 0x000DE623
			public Span Span { get; }

			// Token: 0x17000FD7 RID: 4055
			// (get) Token: 0x06003A13 RID: 14867 RVA: 0x000E042B File Offset: 0x000DE62B
			public XamlAttributeValueClassifier.TokenKind Kind { get; }

			// Token: 0x06003A14 RID: 14868 RVA: 0x000E0433 File Offset: 0x000DE633
			public CharSpan(int start, int end, XamlAttributeValueClassifier.TokenKind kind)
			{
				this.Span = Span.FromBounds(start, end);
				this.Kind = kind;
			}
		}

		// Token: 0x0200078D RID: 1933
		private readonly struct CharSpan3
		{
			// Token: 0x17000FD8 RID: 4056
			// (get) Token: 0x06003A15 RID: 14869 RVA: 0x000E0449 File Offset: 0x000DE649
			public XamlAttributeValueClassifier.CharSpan Item1 { get; }

			// Token: 0x17000FD9 RID: 4057
			// (get) Token: 0x06003A16 RID: 14870 RVA: 0x000E0451 File Offset: 0x000DE651
			public XamlAttributeValueClassifier.CharSpan? Item2 { get; }

			// Token: 0x17000FDA RID: 4058
			// (get) Token: 0x06003A17 RID: 14871 RVA: 0x000E0459 File Offset: 0x000DE659
			public XamlAttributeValueClassifier.CharSpan? Item3 { get; }

			// Token: 0x06003A18 RID: 14872 RVA: 0x000E0461 File Offset: 0x000DE661
			public CharSpan3(in XamlAttributeValueClassifier.CharSpan item1, in XamlAttributeValueClassifier.CharSpan? item2 = null, in XamlAttributeValueClassifier.CharSpan? item3 = null)
			{
				this.Item1 = item1;
				this.Item2 = item2;
				this.Item3 = item3;
			}
		}
	}
}
