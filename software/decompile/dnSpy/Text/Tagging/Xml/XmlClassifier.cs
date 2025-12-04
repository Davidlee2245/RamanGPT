using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x0200005D RID: 93
	internal sealed class XmlClassifier
	{
		// Token: 0x06000321 RID: 801 RVA: 0x00010F4C File Offset: 0x0000F14C
		public XmlClassifier(ITextSnapshot snapshot)
		{
			if (snapshot == null)
			{
				throw new ArgumentNullException("snapshot");
			}
			this.snapshot = snapshot;
			this.snapshotLength = snapshot.Length;
			this.buffer = new char[Math.Min(4096, snapshot.Length)];
			this.state = XmlClassifier.State.Element;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00010FA4 File Offset: 0x0000F1A4
		public XmlSpanKind? GetNext()
		{
			XmlKind? kind = this.GetNextCore();
			if (kind != null && this.spanStart != this.snapshotPos)
			{
				return new XmlSpanKind?(new XmlSpanKind(Span.FromBounds(this.spanStart, this.snapshotPos), kind.Value));
			}
			return null;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00010FFC File Offset: 0x0000F1FC
		private XmlKind? GetNextCore()
		{
			this.spanStart = this.snapshotPos;
			int c;
			switch (this.state)
			{
			case XmlClassifier.State.Element:
				break;
			case XmlClassifier.State.ElementName:
				c = this.PeekChar();
				if (c < 0)
				{
					return null;
				}
				if (char.IsWhiteSpace((char)c))
				{
					this.ReadElementWhitespace();
					return new XmlKind?(XmlKind.ElementWhitespace);
				}
				if (c == 58)
				{
					this.NextChar();
					return new XmlKind?(XmlKind.Delimiter);
				}
				if (c == 60 || c == 62)
				{
					this.state = XmlClassifier.State.Element;
				}
				else
				{
					int num = this.snapshotPos;
					this.ReadName();
					if (num == this.snapshotPos)
					{
						this.NextChar();
						return new XmlKind?(XmlKind.Delimiter);
					}
					if (this.PeekChar() != 58)
					{
						this.state = XmlClassifier.State.Attribute;
					}
					return new XmlKind?(XmlKind.ElementName);
				}
				break;
			case XmlClassifier.State.Attribute:
				goto IL_19C;
			case XmlClassifier.State.AttributeEquals:
				c = this.PeekChar();
				if (c < 0)
				{
					return null;
				}
				if (char.IsWhiteSpace((char)c))
				{
					this.ReadElementWhitespace();
					return new XmlKind?(XmlKind.ElementWhitespace);
				}
				if (c != 61)
				{
					this.state = XmlClassifier.State.Attribute;
					goto IL_19C;
				}
				this.SkipChar();
				this.state = XmlClassifier.State.AttributeQuoteStart;
				return new XmlKind?(XmlKind.Delimiter);
			case XmlClassifier.State.AttributeQuoteStart:
				c = this.PeekChar();
				if (c < 0)
				{
					return null;
				}
				if (char.IsWhiteSpace((char)c))
				{
					this.ReadElementWhitespace();
					return new XmlKind?(XmlKind.ElementWhitespace);
				}
				if (c != 39 && c != 34)
				{
					this.state = XmlClassifier.State.Attribute;
					goto IL_19C;
				}
				this.isDoubleQuote = (c == 34);
				this.SkipChar();
				this.state = XmlClassifier.State.AttributeValue;
				return new XmlKind?(XmlKind.AttributeQuote);
			case XmlClassifier.State.AttributeValue:
			{
				c = this.PeekChar();
				if (c == (this.isDoubleQuote ? 34 : 39))
				{
					this.state = XmlClassifier.State.AttributeQuoteEnd;
					goto IL_362;
				}
				int num2 = (int)this.ReadString(this.isDoubleQuote);
				this.state = XmlClassifier.State.AttributeQuoteEnd;
				return new XmlKind?((num2 == 123) ? XmlKind.AttributeValueXaml : XmlKind.AttributeValue);
			}
			case XmlClassifier.State.AttributeQuoteEnd:
				goto IL_362;
			default:
				throw new InvalidOperationException();
			}
			IL_3A:
			c = this.NextChar();
			if (c < 0)
			{
				return null;
			}
			char c2 = (char)c;
			if (c2 == '&')
			{
				this.ReadEntityReference();
				return new XmlKind?(XmlKind.EntityReference);
			}
			if (c2 != '<')
			{
				return new XmlKind?(this.ReadWhitespaceOrText(c));
			}
			c = this.PeekChar();
			if (c < 0)
			{
				return new XmlKind?(XmlKind.Delimiter);
			}
			if (c == 47 || c == 63)
			{
				this.SkipChar();
				this.state = XmlClassifier.State.ElementName;
				return new XmlKind?(XmlKind.Delimiter);
			}
			if (c != 33)
			{
				this.state = XmlClassifier.State.ElementName;
				return new XmlKind?(XmlKind.Delimiter);
			}
			this.SkipChar();
			if (this.PeekChar() != 45)
			{
				this.state = XmlClassifier.State.ElementName;
				return new XmlKind?(XmlKind.Delimiter);
			}
			this.SkipChar();
			if (this.PeekChar() != 45)
			{
				this.state = XmlClassifier.State.ElementName;
				return new XmlKind?(XmlKind.Delimiter);
			}
			this.SkipChar();
			this.ReadComment();
			return new XmlKind?(XmlKind.Comment);
			IL_19C:
			c = this.PeekChar();
			if (c < 0)
			{
				return null;
			}
			if (char.IsWhiteSpace((char)c))
			{
				this.ReadElementWhitespace();
				return new XmlKind?(XmlKind.ElementWhitespace);
			}
			if (c == 58)
			{
				this.NextChar();
				return new XmlKind?(XmlKind.Delimiter);
			}
			if (c == 47)
			{
				this.SkipChar();
				if (this.PeekChar() == 62)
				{
					this.SkipChar();
					this.state = XmlClassifier.State.Element;
					return new XmlKind?(XmlKind.Delimiter);
				}
				return new XmlKind?(XmlKind.Delimiter);
			}
			else
			{
				if (c == 62)
				{
					this.SkipChar();
					this.state = XmlClassifier.State.Element;
					return new XmlKind?(XmlKind.Delimiter);
				}
				if (c == 60)
				{
					this.state = XmlClassifier.State.Element;
					goto IL_3A;
				}
				int num3 = this.snapshotPos;
				this.ReadName();
				if (num3 == this.snapshotPos)
				{
					this.NextChar();
					return new XmlKind?(XmlKind.Delimiter);
				}
				if (this.PeekChar() != 58)
				{
					this.state = XmlClassifier.State.AttributeEquals;
				}
				return new XmlKind?(XmlKind.AttributeName);
			}
			IL_362:
			c = this.NextChar();
			if (c < 0)
			{
				return null;
			}
			this.state = XmlClassifier.State.Attribute;
			return new XmlKind?(XmlKind.AttributeQuote);
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00011394 File Offset: 0x0000F594
		private char ReadString(bool isDoubleQuote)
		{
			char quoteChar = isDoubleQuote ? '"' : '\'';
			char firstChar = '\0';
			bool firstCharInitd = false;
			for (;;)
			{
				int c = this.PeekChar();
				if (c < 0 || c == (int)quoteChar)
				{
					break;
				}
				this.SkipChar();
				if (!firstCharInitd)
				{
					firstCharInitd = true;
					firstChar = (char)c;
				}
			}
			return firstChar;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000113D0 File Offset: 0x0000F5D0
		private void ReadName()
		{
			int c = this.PeekChar();
			if (c < 0)
			{
				return;
			}
			if (!this.IsNameStartChar((char)c))
			{
				return;
			}
			this.SkipChar();
			for (;;)
			{
				c = this.PeekChar();
				if (c < 0 || !this.IsNameChar((char)c))
				{
					break;
				}
				this.SkipChar();
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00011418 File Offset: 0x0000F618
		private bool IsNameStartChar(char c)
		{
			return ('A' <= c && c <= 'Z') || c == '_' || ('a' <= c && c <= 'z') || ('À' <= c && c <= 'Ö') || ('Ø' <= c && c <= 'ö') || ('ø' <= c && c <= '˿') || ('Ͱ' <= c && c <= 'ͽ') || ('Ϳ' <= c && c <= '῿') || ('‌' <= c && c <= '‍') || ('⁰' <= c && c <= '↏') || ('Ⰰ' <= c && c <= '⿯') || ('、' <= c && c <= '퟿') || ('豈' <= c && c <= '﷏') || ('ﷰ' <= c && c <= '�');
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00011508 File Offset: 0x0000F708
		private bool IsNameChar(char c)
		{
			return this.IsNameStartChar(c) || c == '-' || c == '.' || ('0' <= c && c <= '9') || c == '·' || ('̀' <= c && c <= 'ͯ') || ('‿' <= c && c <= '⁀');
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00011564 File Offset: 0x0000F764
		private void ReadElementWhitespace()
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

		// Token: 0x06000329 RID: 809 RVA: 0x00011590 File Offset: 0x0000F790
		private void ReadComment()
		{
			for (;;)
			{
				int c = this.NextChar();
				if (c < 0)
				{
					break;
				}
				if (c == 45)
				{
					c = this.NextChar();
					if (c < 0)
					{
						break;
					}
					if (c == 45)
					{
						c = this.NextChar();
						if (c < 0 || c == 62)
						{
							break;
						}
					}
				}
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x000115D0 File Offset: 0x0000F7D0
		private XmlKind ReadWhitespaceOrText(int c)
		{
			bool isText = !char.IsWhiteSpace((char)c);
			while ((c = this.PeekChar()) >= 0)
			{
				if (!char.IsWhiteSpace((char)c))
				{
					if (c == 38 || c == 60)
					{
						break;
					}
					isText = true;
				}
				this.SkipChar();
			}
			if (!isText)
			{
				return XmlKind.TextWhitespace;
			}
			return XmlKind.Text;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00011618 File Offset: 0x0000F818
		private void ReadEntityReference()
		{
			for (;;)
			{
				int c = this.PeekChar();
				if (c < 0)
				{
					return;
				}
				if (c == 59)
				{
					break;
				}
				if (!char.IsLetterOrDigit((char)c))
				{
					return;
				}
				this.SkipChar();
			}
			this.SkipChar();
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00011650 File Offset: 0x0000F850
		private int NextChar()
		{
			if (this.bufferPos >= this.bufferLen)
			{
				int len = this.snapshotLength - this.snapshotPos;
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

		// Token: 0x0600032D RID: 813 RVA: 0x000116E0 File Offset: 0x0000F8E0
		private int PeekChar()
		{
			if (this.bufferPos >= this.bufferLen)
			{
				int len = this.snapshotLength - this.snapshotPos;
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

		// Token: 0x0600032E RID: 814 RVA: 0x00011756 File Offset: 0x0000F956
		private void SkipChar()
		{
			this.snapshotPos++;
			this.bufferPos++;
		}

		// Token: 0x04000131 RID: 305
		private readonly ITextSnapshot snapshot;

		// Token: 0x04000132 RID: 306
		private readonly int snapshotLength;

		// Token: 0x04000133 RID: 307
		private readonly char[] buffer;

		// Token: 0x04000134 RID: 308
		private int bufferLen;

		// Token: 0x04000135 RID: 309
		private int bufferPos;

		// Token: 0x04000136 RID: 310
		private int snapshotPos;

		// Token: 0x04000137 RID: 311
		private XmlClassifier.State state;

		// Token: 0x04000138 RID: 312
		private int spanStart;

		// Token: 0x04000139 RID: 313
		private const int BUFFER_SIZE = 4096;

		// Token: 0x0400013A RID: 314
		private bool isDoubleQuote;

		// Token: 0x02000790 RID: 1936
		private enum State
		{
			// Token: 0x040016AA RID: 5802
			Element,
			// Token: 0x040016AB RID: 5803
			ElementName,
			// Token: 0x040016AC RID: 5804
			Attribute,
			// Token: 0x040016AD RID: 5805
			AttributeEquals,
			// Token: 0x040016AE RID: 5806
			AttributeQuoteStart,
			// Token: 0x040016AF RID: 5807
			AttributeValue,
			// Token: 0x040016B0 RID: 5808
			AttributeQuoteEnd
		}
	}
}
