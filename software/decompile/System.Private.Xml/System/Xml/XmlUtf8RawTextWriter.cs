using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x020000B7 RID: 183
	internal class XmlUtf8RawTextWriter : XmlRawWriter
	{
		// Token: 0x06000A18 RID: 2584 RVA: 0x00091F20 File Offset: 0x00090B20
		protected XmlUtf8RawTextWriter(XmlWriterSettings settings)
		{
			this._useAsync = settings.Async;
			this._newLineHandling = settings.NewLineHandling;
			this._omitXmlDeclaration = settings.OmitXmlDeclaration;
			this._newLineChars = settings.NewLineChars;
			this._checkCharacters = settings.CheckCharacters;
			this._closeOutput = settings.CloseOutput;
			this._standalone = settings.Standalone;
			this._outputMethod = settings.OutputMethod;
			this._mergeCDataSections = settings.MergeCDataSections;
			if (this._checkCharacters && this._newLineHandling == NewLineHandling.Replace)
			{
				this.ValidateContentChars(this._newLineChars, "NewLineChars", false);
			}
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00091FE8 File Offset: 0x00090BE8
		public XmlUtf8RawTextWriter(Stream stream, XmlWriterSettings settings) : this(settings)
		{
			this._stream = stream;
			this._encoding = settings.Encoding;
			if (settings.Async)
			{
				this._bufLen = 65536;
			}
			this._bufBytes = new byte[this._bufLen + 32];
			if (!stream.CanSeek || stream.Position == 0L)
			{
				ReadOnlySpan<byte> preamble = this._encoding.Preamble;
				if (preamble.Length != 0)
				{
					preamble.CopyTo(new Span<byte>(this._bufBytes).Slice(1));
					this._bufPos += preamble.Length;
					this._textPos += preamble.Length;
				}
			}
			if (settings.AutoXmlDeclaration)
			{
				this.WriteXmlDeclaration(this._standalone);
				this._autoXmlDeclaration = true;
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x000920BC File Offset: 0x00090CBC
		public override XmlWriterSettings Settings
		{
			get
			{
				return new XmlWriterSettings
				{
					Encoding = this._encoding,
					OmitXmlDeclaration = this._omitXmlDeclaration,
					NewLineHandling = this._newLineHandling,
					NewLineChars = this._newLineChars,
					CloseOutput = this._closeOutput,
					ConformanceLevel = ConformanceLevel.Auto,
					CheckCharacters = this._checkCharacters,
					AutoXmlDeclaration = this._autoXmlDeclaration,
					Standalone = this._standalone,
					OutputMethod = this._outputMethod,
					ReadOnly = true
				};
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0009214C File Offset: 0x00090D4C
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			if (!this._omitXmlDeclaration && !this._autoXmlDeclaration)
			{
				this.RawText("<?xml version=\"");
				this.RawText("1.0");
				if (this._encoding != null)
				{
					this.RawText("\" encoding=\"");
					this.RawText(this._encoding.WebName);
				}
				if (standalone != XmlStandalone.Omit)
				{
					this.RawText("\" standalone=\"");
					this.RawText((standalone == XmlStandalone.Yes) ? "yes" : "no");
				}
				this.RawText("\"?>");
			}
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x000921D2 File Offset: 0x00090DD2
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			if (!this._omitXmlDeclaration && !this._autoXmlDeclaration)
			{
				this.WriteProcessingInstruction("xml", xmldecl);
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x000921F0 File Offset: 0x00090DF0
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.RawText("<!DOCTYPE ");
			this.RawText(name);
			int bufPos;
			if (pubid != null)
			{
				this.RawText(" PUBLIC \"");
				this.RawText(pubid);
				this.RawText("\" \"");
				if (sysid != null)
				{
					this.RawText(sysid);
				}
				byte[] bufBytes = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 34;
			}
			else if (sysid != null)
			{
				this.RawText(" SYSTEM \"");
				this.RawText(sysid);
				byte[] bufBytes2 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes2[bufPos] = 34;
			}
			else
			{
				byte[] bufBytes3 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes3[bufPos] = 32;
			}
			if (subset != null)
			{
				byte[] bufBytes4 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes4[bufPos] = 91;
				this.RawText(subset);
				byte[] bufBytes5 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes5[bufPos] = 93;
			}
			byte[] bufBytes6 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes6[bufPos] = 62;
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x000922FC File Offset: 0x00090EFC
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 60;
			if (prefix != null && prefix.Length != 0)
			{
				this.RawText(prefix);
				byte[] bufBytes2 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes2[bufPos] = 58;
			}
			this.RawText(localName);
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00092364 File Offset: 0x00090F64
		internal override void StartElementContent()
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 62;
			this._contentPos = this._bufPos;
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00092398 File Offset: 0x00090F98
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			int bufPos;
			if (this._contentPos != this._bufPos)
			{
				byte[] bufBytes = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 60;
				byte[] bufBytes2 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes2[bufPos] = 47;
				if (prefix != null && prefix.Length != 0)
				{
					this.RawText(prefix);
					byte[] bufBytes3 = this._bufBytes;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufBytes3[bufPos] = 58;
				}
				this.RawText(localName);
				byte[] bufBytes4 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes4[bufPos] = 62;
				return;
			}
			this._bufPos--;
			byte[] bufBytes5 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes5[bufPos] = 32;
			byte[] bufBytes6 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes6[bufPos] = 47;
			byte[] bufBytes7 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes7[bufPos] = 62;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00092494 File Offset: 0x00091094
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 60;
			byte[] bufBytes2 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes2[bufPos] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				this.RawText(prefix);
				byte[] bufBytes3 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes3[bufPos] = 58;
			}
			this.RawText(localName);
			byte[] bufBytes4 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes4[bufPos] = 62;
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00092524 File Offset: 0x00091124
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			int bufPos;
			if (this._attrEndPos == this._bufPos)
			{
				byte[] bufBytes = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 32;
			}
			if (prefix != null && prefix.Length > 0)
			{
				this.RawText(prefix);
				byte[] bufBytes2 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes2[bufPos] = 58;
			}
			this.RawText(localName);
			byte[] bufBytes3 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes3[bufPos] = 61;
			byte[] bufBytes4 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes4[bufPos] = 34;
			this._inAttributeValue = true;
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000925C8 File Offset: 0x000911C8
		public override void WriteEndAttribute()
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 34;
			this._inAttributeValue = false;
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x000896D9 File Offset: 0x000882D9
		internal override void WriteNamespaceDeclaration(string prefix, string namespaceName)
		{
			this.WriteStartNamespaceDeclaration(prefix);
			this.WriteString(namespaceName);
			this.WriteEndNamespaceDeclaration();
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00092604 File Offset: 0x00091204
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			if (prefix.Length == 0)
			{
				this.RawText(" xmlns=\"");
			}
			else
			{
				this.RawText(" xmlns:");
				this.RawText(prefix);
				byte[] bufBytes = this._bufBytes;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 61;
				byte[] bufBytes2 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes2[bufPos] = 34;
			}
			this._inAttributeValue = true;
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00092674 File Offset: 0x00091274
		internal override void WriteEndNamespaceDeclaration()
		{
			this._inAttributeValue = false;
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 34;
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x000926B0 File Offset: 0x000912B0
		public override void WriteCData(string text)
		{
			int bufPos;
			if (this._mergeCDataSections && this._bufPos == this._cdataPos)
			{
				this._bufPos -= 3;
			}
			else
			{
				byte[] bufBytes = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 60;
				byte[] bufBytes2 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes2[bufPos] = 33;
				byte[] bufBytes3 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes3[bufPos] = 91;
				byte[] bufBytes4 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes4[bufPos] = 67;
				byte[] bufBytes5 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes5[bufPos] = 68;
				byte[] bufBytes6 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes6[bufPos] = 65;
				byte[] bufBytes7 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes7[bufPos] = 84;
				byte[] bufBytes8 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes8[bufPos] = 65;
				byte[] bufBytes9 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes9[bufPos] = 91;
			}
			this.WriteCDataSection(text);
			byte[] bufBytes10 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes10[bufPos] = 93;
			byte[] bufBytes11 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes11[bufPos] = 93;
			byte[] bufBytes12 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes12[bufPos] = 62;
			this._textPos = this._bufPos;
			this._cdataPos = this._bufPos;
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00092840 File Offset: 0x00091440
		public override void WriteComment(string text)
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 60;
			byte[] bufBytes2 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes2[bufPos] = 33;
			byte[] bufBytes3 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes3[bufPos] = 45;
			byte[] bufBytes4 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes4[bufPos] = 45;
			this.WriteCommentOrPi(text, 45);
			byte[] bufBytes5 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes5[bufPos] = 45;
			byte[] bufBytes6 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes6[bufPos] = 45;
			byte[] bufBytes7 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes7[bufPos] = 62;
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0009290C File Offset: 0x0009150C
		public override void WriteProcessingInstruction(string name, string text)
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 60;
			byte[] bufBytes2 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes2[bufPos] = 63;
			this.RawText(name);
			if (text.Length > 0)
			{
				byte[] bufBytes3 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes3[bufPos] = 32;
				this.WriteCommentOrPi(text, 63);
			}
			byte[] bufBytes4 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes4[bufPos] = 63;
			byte[] bufBytes5 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes5[bufPos] = 62;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x000929B4 File Offset: 0x000915B4
		public override void WriteEntityRef(string name)
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 38;
			this.RawText(name);
			byte[] bufBytes2 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes2[bufPos] = 59;
			if (this._bufPos > this._bufLen)
			{
				this.FlushBuffer();
			}
			this._textPos = this._bufPos;
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00092A1C File Offset: 0x0009161C
		public override void WriteCharEntity(char ch)
		{
			int num = (int)ch;
			string s = num.ToString("X", NumberFormatInfo.InvariantInfo);
			if (this._checkCharacters && !this._xmlCharType.IsCharData(ch))
			{
				throw XmlConvert.CreateInvalidCharException(ch, '\0');
			}
			byte[] bufBytes = this._bufBytes;
			num = this._bufPos;
			this._bufPos = num + 1;
			bufBytes[num] = 38;
			byte[] bufBytes2 = this._bufBytes;
			num = this._bufPos;
			this._bufPos = num + 1;
			bufBytes2[num] = 35;
			byte[] bufBytes3 = this._bufBytes;
			num = this._bufPos;
			this._bufPos = num + 1;
			bufBytes3[num] = 120;
			this.RawText(s);
			byte[] bufBytes4 = this._bufBytes;
			num = this._bufPos;
			this._bufPos = num + 1;
			bufBytes4[num] = 59;
			if (this._bufPos > this._bufLen)
			{
				this.FlushBuffer();
			}
			this._textPos = this._bufPos;
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00092AEC File Offset: 0x000916EC
		public unsafe override void WriteWhitespace(string ws)
		{
			char* ptr;
			if (ws == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = ws.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			char* pSrcEnd = ptr3 + ws.Length;
			if (this._inAttributeValue)
			{
				this.WriteAttributeTextBlock(ptr3, pSrcEnd);
			}
			else
			{
				this.WriteElementTextBlock(ptr3, pSrcEnd);
			}
			char* ptr2 = null;
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00092AEC File Offset: 0x000916EC
		public unsafe override void WriteString(string text)
		{
			char* ptr;
			if (text == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = text.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			char* pSrcEnd = ptr3 + text.Length;
			if (this._inAttributeValue)
			{
				this.WriteAttributeTextBlock(ptr3, pSrcEnd);
			}
			else
			{
				this.WriteElementTextBlock(ptr3, pSrcEnd);
			}
			char* ptr2 = null;
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00092B34 File Offset: 0x00091734
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			int num = XmlCharType.CombineSurrogateChar((int)lowChar, (int)highChar);
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 38;
			byte[] bufBytes2 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes2[bufPos] = 35;
			byte[] bufBytes3 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes3[bufPos] = 120;
			this.RawText(num.ToString("X", NumberFormatInfo.InvariantInfo));
			byte[] bufBytes4 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes4[bufPos] = 59;
			this._textPos = this._bufPos;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00088594 File Offset: 0x00087194
		public unsafe override void WriteChars(char[] buffer, int index, int count)
		{
			fixed (char* ptr = &buffer[index])
			{
				char* ptr2 = ptr;
				if (this._inAttributeValue)
				{
					this.WriteAttributeTextBlock(ptr2, ptr2 + count);
				}
				else
				{
					this.WriteElementTextBlock(ptr2, ptr2 + count);
				}
			}
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00092BD4 File Offset: 0x000917D4
		public unsafe override void WriteRaw(char[] buffer, int index, int count)
		{
			fixed (char* ptr = &buffer[index])
			{
				char* ptr2 = ptr;
				this.WriteRawWithCharChecking(ptr2, ptr2 + count);
			}
			this._textPos = this._bufPos;
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00092C08 File Offset: 0x00091808
		public unsafe override void WriteRaw(string data)
		{
			char* ptr;
			if (data == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = data.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			this.WriteRawWithCharChecking(ptr3, ptr3 + data.Length);
			char* ptr2 = null;
			this._textPos = this._bufPos;
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00092C48 File Offset: 0x00091848
		public override void Close()
		{
			try
			{
				this.FlushBuffer();
				this.FlushEncoder();
			}
			finally
			{
				this._writeToNull = true;
				if (this._stream != null)
				{
					try
					{
						this._stream.Flush();
					}
					finally
					{
						try
						{
							if (this._closeOutput)
							{
								this._stream.Dispose();
							}
						}
						finally
						{
							this._stream = null;
						}
					}
				}
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00092CC8 File Offset: 0x000918C8
		public override void Flush()
		{
			this.FlushBuffer();
			this.FlushEncoder();
			if (this._stream != null)
			{
				this._stream.Flush();
			}
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00092CEC File Offset: 0x000918EC
		protected virtual void FlushBuffer()
		{
			try
			{
				if (!this._writeToNull && this._bufPos - 1 > 0)
				{
					this._stream.Write(this._bufBytes, 1, this._bufPos - 1);
				}
			}
			catch
			{
				this._writeToNull = true;
				throw;
			}
			finally
			{
				this._bufBytes[0] = this._bufBytes[this._bufPos - 1];
				if (XmlUtf8RawTextWriter.IsSurrogateByte(this._bufBytes[0]))
				{
					this._bufBytes[1] = this._bufBytes[this._bufPos];
					this._bufBytes[2] = this._bufBytes[this._bufPos + 1];
					this._bufBytes[3] = this._bufBytes[this._bufPos + 2];
				}
				this._textPos = ((this._textPos == this._bufPos) ? 1 : 0);
				this._attrEndPos = ((this._attrEndPos == this._bufPos) ? 1 : 0);
				this._contentPos = 0;
				this._cdataPos = 0;
				this._bufPos = 1;
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00070D8A File Offset: 0x0006F98A
		private void FlushEncoder()
		{
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00092E00 File Offset: 0x00091A00
		protected unsafe void WriteAttributeTextBlock(char* pSrc, char* pSrcEnd)
		{
			byte[] array;
			byte* ptr;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			byte* ptr2 = ptr + this._bufPos;
			int num = 0;
			for (;;)
			{
				byte* ptr3 = ptr2 + (long)(pSrcEnd - pSrc);
				if (ptr3 != ptr + this._bufLen)
				{
					ptr3 = ptr + this._bufLen;
				}
				while (ptr2 < ptr3 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*pSrc))) && num <= 127)
				{
					*ptr2 = (byte)num;
					ptr2++;
					pSrc++;
				}
				if (pSrc >= pSrcEnd)
				{
					break;
				}
				if (ptr2 >= ptr3)
				{
					this._bufPos = (int)((long)(ptr2 - ptr));
					this.FlushBuffer();
					ptr2 = ptr + 1;
				}
				else
				{
					if (num <= 38)
					{
						switch (num)
						{
						case 9:
							if (this._newLineHandling == NewLineHandling.None)
							{
								*ptr2 = (byte)num;
								ptr2++;
								goto IL_1C6;
							}
							ptr2 = XmlUtf8RawTextWriter.TabEntity(ptr2);
							goto IL_1C6;
						case 10:
							if (this._newLineHandling == NewLineHandling.None)
							{
								*ptr2 = (byte)num;
								ptr2++;
								goto IL_1C6;
							}
							ptr2 = XmlUtf8RawTextWriter.LineFeedEntity(ptr2);
							goto IL_1C6;
						case 11:
						case 12:
							break;
						case 13:
							if (this._newLineHandling == NewLineHandling.None)
							{
								*ptr2 = (byte)num;
								ptr2++;
								goto IL_1C6;
							}
							ptr2 = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr2);
							goto IL_1C6;
						default:
							if (num == 34)
							{
								ptr2 = XmlUtf8RawTextWriter.QuoteEntity(ptr2);
								goto IL_1C6;
							}
							if (num == 38)
							{
								ptr2 = XmlUtf8RawTextWriter.AmpEntity(ptr2);
								goto IL_1C6;
							}
							break;
						}
					}
					else
					{
						if (num == 39)
						{
							*ptr2 = (byte)num;
							ptr2++;
							goto IL_1C6;
						}
						if (num == 60)
						{
							ptr2 = XmlUtf8RawTextWriter.LtEntity(ptr2);
							goto IL_1C6;
						}
						if (num == 62)
						{
							ptr2 = XmlUtf8RawTextWriter.GtEntity(ptr2);
							goto IL_1C6;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr2 = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr2);
						pSrc += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr2 = this.InvalidXmlChar(num, ptr2, true);
						pSrc++;
						continue;
					}
					ptr2 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr2);
					pSrc++;
					continue;
					IL_1C6:
					pSrc++;
				}
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			array = null;
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00092FEC File Offset: 0x00091BEC
		protected unsafe void WriteElementTextBlock(char* pSrc, char* pSrcEnd)
		{
			byte[] array;
			byte* ptr;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			byte* ptr2 = ptr + this._bufPos;
			int num = 0;
			for (;;)
			{
				byte* ptr3 = ptr2 + (long)(pSrcEnd - pSrc);
				if (ptr3 != ptr + this._bufLen)
				{
					ptr3 = ptr + this._bufLen;
				}
				while (ptr2 < ptr3 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*pSrc))) && num <= 127)
				{
					*ptr2 = (byte)num;
					ptr2++;
					pSrc++;
				}
				if (pSrc >= pSrcEnd)
				{
					break;
				}
				if (ptr2 < ptr3)
				{
					if (num <= 38)
					{
						switch (num)
						{
						case 9:
							goto IL_102;
						case 10:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								ptr2 = this.WriteNewLine(ptr2);
								goto IL_1D2;
							}
							*ptr2 = (byte)num;
							ptr2++;
							goto IL_1D2;
						case 11:
						case 12:
							break;
						case 13:
							switch (this._newLineHandling)
							{
							case NewLineHandling.Replace:
								if (pSrc + 1 < pSrcEnd && pSrc[1] == '\n')
								{
									pSrc++;
								}
								ptr2 = this.WriteNewLine(ptr2);
								goto IL_1D2;
							case NewLineHandling.Entitize:
								ptr2 = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr2);
								goto IL_1D2;
							case NewLineHandling.None:
								*ptr2 = (byte)num;
								ptr2++;
								goto IL_1D2;
							default:
								goto IL_1D2;
							}
							break;
						default:
							if (num == 34)
							{
								goto IL_102;
							}
							if (num == 38)
							{
								ptr2 = XmlUtf8RawTextWriter.AmpEntity(ptr2);
								goto IL_1D2;
							}
							break;
						}
					}
					else
					{
						if (num == 39)
						{
							goto IL_102;
						}
						if (num == 60)
						{
							ptr2 = XmlUtf8RawTextWriter.LtEntity(ptr2);
							goto IL_1D2;
						}
						if (num == 62)
						{
							ptr2 = XmlUtf8RawTextWriter.GtEntity(ptr2);
							goto IL_1D2;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr2 = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr2);
						pSrc += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr2 = this.InvalidXmlChar(num, ptr2, true);
						pSrc++;
						continue;
					}
					ptr2 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr2);
					pSrc++;
					continue;
					IL_1D2:
					pSrc++;
					continue;
					IL_102:
					*ptr2 = (byte)num;
					ptr2++;
					goto IL_1D2;
				}
				this._bufPos = (int)((long)(ptr2 - ptr));
				this.FlushBuffer();
				ptr2 = ptr + 1;
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			this._textPos = this._bufPos;
			this._contentPos = 0;
			array = null;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x000931F8 File Offset: 0x00091DF8
		protected unsafe void RawText(string s)
		{
			char* ptr;
			if (s == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = s.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			this.RawText(ptr3, ptr3 + s.Length);
			char* ptr2 = null;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0009322C File Offset: 0x00091E2C
		protected unsafe void RawText(char* pSrcBegin, char* pSrcEnd)
		{
			byte[] array;
			byte* ptr;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			byte* ptr2 = ptr + this._bufPos;
			char* ptr3 = pSrcBegin;
			int num = 0;
			for (;;)
			{
				byte* ptr4 = ptr2 + (long)(pSrcEnd - ptr3);
				if (ptr4 != ptr + this._bufLen)
				{
					ptr4 = ptr + this._bufLen;
				}
				while (ptr2 < ptr4 && (num = (int)(*ptr3)) <= 127)
				{
					ptr3++;
					*ptr2 = (byte)num;
					ptr2++;
				}
				if (ptr3 >= pSrcEnd)
				{
					break;
				}
				if (ptr2 >= ptr4)
				{
					this._bufPos = (int)((long)(ptr2 - ptr));
					this.FlushBuffer();
					ptr2 = ptr + 1;
				}
				else if (XmlCharType.IsSurrogate(num))
				{
					ptr2 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr3, pSrcEnd, ptr2);
					ptr3 += 2;
				}
				else if (num <= 127 || num >= 65534)
				{
					ptr2 = this.InvalidXmlChar(num, ptr2, false);
					ptr3++;
				}
				else
				{
					ptr2 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr2);
					ptr3++;
				}
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			array = null;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00093324 File Offset: 0x00091F24
		protected unsafe void WriteRawWithCharChecking(char* pSrcBegin, char* pSrcEnd)
		{
			byte[] array;
			byte* ptr;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			char* ptr2 = pSrcBegin;
			byte* ptr3 = ptr + this._bufPos;
			int num = 0;
			for (;;)
			{
				byte* ptr4 = ptr3 + (long)(pSrcEnd - ptr2);
				if (ptr4 != ptr + this._bufLen)
				{
					ptr4 = ptr + this._bufLen;
				}
				while (ptr3 < ptr4 && this._xmlCharType.IsTextChar((char)(num = (int)(*ptr2))) && num <= 127)
				{
					*ptr3 = (byte)num;
					ptr3++;
					ptr2++;
				}
				if (ptr2 >= pSrcEnd)
				{
					break;
				}
				if (ptr3 < ptr4)
				{
					if (num <= 38)
					{
						switch (num)
						{
						case 9:
							goto IL_D6;
						case 10:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								ptr3 = this.WriteNewLine(ptr3);
								goto IL_183;
							}
							*ptr3 = (byte)num;
							ptr3++;
							goto IL_183;
						case 11:
						case 12:
							break;
						case 13:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								if (ptr2 + 1 < pSrcEnd && ptr2[1] == '\n')
								{
									ptr2++;
								}
								ptr3 = this.WriteNewLine(ptr3);
								goto IL_183;
							}
							*ptr3 = (byte)num;
							ptr3++;
							goto IL_183;
						default:
							if (num == 38)
							{
								goto IL_D6;
							}
							break;
						}
					}
					else if (num == 60 || num == 93)
					{
						goto IL_D6;
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr3 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr2, pSrcEnd, ptr3);
						ptr2 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr3 = this.InvalidXmlChar(num, ptr3, false);
						ptr2++;
						continue;
					}
					ptr3 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr3);
					ptr2++;
					continue;
					IL_183:
					ptr2++;
					continue;
					IL_D6:
					*ptr3 = (byte)num;
					ptr3++;
					goto IL_183;
				}
				this._bufPos = (int)((long)(ptr3 - ptr));
				this.FlushBuffer();
				ptr3 = ptr + 1;
			}
			this._bufPos = (int)((long)(ptr3 - ptr));
			array = null;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x000934CC File Offset: 0x000920CC
		protected unsafe void WriteCommentOrPi(string text, int stopChar)
		{
			if (text.Length == 0)
			{
				if (this._bufPos >= this._bufLen)
				{
					this.FlushBuffer();
				}
				return;
			}
			char* ptr;
			if (text == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = text.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			byte[] array;
			byte* ptr4;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr4 = null;
			}
			else
			{
				ptr4 = &array[0];
			}
			char* ptr5 = ptr3;
			char* ptr6 = ptr3 + text.Length;
			byte* ptr7 = ptr4 + this._bufPos;
			int num = 0;
			for (;;)
			{
				byte* ptr8 = ptr7 + (long)(ptr6 - ptr5);
				if (ptr8 != ptr4 + this._bufLen)
				{
					ptr8 = ptr4 + this._bufLen;
				}
				while (ptr7 < ptr8 && this._xmlCharType.IsTextChar((char)(num = (int)(*ptr5))) && num != stopChar && num <= 127)
				{
					*ptr7 = (byte)num;
					ptr7++;
					ptr5++;
				}
				if (ptr5 >= ptr6)
				{
					break;
				}
				if (ptr7 < ptr8)
				{
					if (num <= 45)
					{
						switch (num)
						{
						case 9:
							goto IL_226;
						case 10:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								ptr7 = this.WriteNewLine(ptr7);
								goto IL_295;
							}
							*ptr7 = (byte)num;
							ptr7++;
							goto IL_295;
						case 11:
						case 12:
							break;
						case 13:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								if (ptr5 + 1 < ptr6 && ptr5[1] == '\n')
								{
									ptr5++;
								}
								ptr7 = this.WriteNewLine(ptr7);
								goto IL_295;
							}
							*ptr7 = (byte)num;
							ptr7++;
							goto IL_295;
						default:
							if (num == 38)
							{
								goto IL_226;
							}
							if (num == 45)
							{
								*ptr7 = 45;
								ptr7++;
								if (num == stopChar && (ptr5 + 1 == ptr6 || ptr5[1] == '-'))
								{
									*ptr7 = 32;
									ptr7++;
									goto IL_295;
								}
								goto IL_295;
							}
							break;
						}
					}
					else
					{
						if (num == 60)
						{
							goto IL_226;
						}
						if (num != 63)
						{
							if (num == 93)
							{
								*ptr7 = 93;
								ptr7++;
								goto IL_295;
							}
						}
						else
						{
							*ptr7 = 63;
							ptr7++;
							if (num == stopChar && ptr5 + 1 < ptr6 && ptr5[1] == '>')
							{
								*ptr7 = 32;
								ptr7++;
								goto IL_295;
							}
							goto IL_295;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr7 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr5, ptr6, ptr7);
						ptr5 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr7 = this.InvalidXmlChar(num, ptr7, false);
						ptr5++;
						continue;
					}
					ptr7 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr7);
					ptr5++;
					continue;
					IL_295:
					ptr5++;
					continue;
					IL_226:
					*ptr7 = (byte)num;
					ptr7++;
					goto IL_295;
				}
				this._bufPos = (int)((long)(ptr7 - ptr4));
				this.FlushBuffer();
				ptr7 = ptr4 + 1;
			}
			this._bufPos = (int)((long)(ptr7 - ptr4));
			array = null;
			char* ptr2 = null;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0009378C File Offset: 0x0009238C
		protected unsafe void WriteCDataSection(string text)
		{
			if (text.Length == 0)
			{
				if (this._bufPos >= this._bufLen)
				{
					this.FlushBuffer();
				}
				return;
			}
			char* ptr;
			if (text == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = text.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			byte[] array;
			byte* ptr4;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr4 = null;
			}
			else
			{
				ptr4 = &array[0];
			}
			char* ptr5 = ptr3;
			char* ptr6 = ptr3 + text.Length;
			byte* ptr7 = ptr4 + this._bufPos;
			int num = 0;
			for (;;)
			{
				byte* ptr8 = ptr7 + (long)(ptr6 - ptr5);
				if (ptr8 != ptr4 + this._bufLen)
				{
					ptr8 = ptr4 + this._bufLen;
				}
				while (ptr7 < ptr8 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*ptr5))) && num != 93 && num <= 127)
				{
					*ptr7 = (byte)num;
					ptr7++;
					ptr5++;
				}
				if (ptr5 >= ptr6)
				{
					break;
				}
				if (ptr7 < ptr8)
				{
					if (num <= 39)
					{
						switch (num)
						{
						case 9:
							goto IL_207;
						case 10:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								ptr7 = this.WriteNewLine(ptr7);
								goto IL_276;
							}
							*ptr7 = (byte)num;
							ptr7++;
							goto IL_276;
						case 11:
						case 12:
							break;
						case 13:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								if (ptr5 + 1 < ptr6 && ptr5[1] == '\n')
								{
									ptr5++;
								}
								ptr7 = this.WriteNewLine(ptr7);
								goto IL_276;
							}
							*ptr7 = (byte)num;
							ptr7++;
							goto IL_276;
						default:
							if (num == 34 || num - 38 <= 1)
							{
								goto IL_207;
							}
							break;
						}
					}
					else
					{
						if (num == 60)
						{
							goto IL_207;
						}
						if (num == 62)
						{
							if (this._hadDoubleBracket && ptr7[-1] == 93)
							{
								ptr7 = XmlUtf8RawTextWriter.RawEndCData(ptr7);
								ptr7 = XmlUtf8RawTextWriter.RawStartCData(ptr7);
							}
							*ptr7 = 62;
							ptr7++;
							goto IL_276;
						}
						if (num == 93)
						{
							if (ptr7[-1] == 93)
							{
								this._hadDoubleBracket = true;
							}
							else
							{
								this._hadDoubleBracket = false;
							}
							*ptr7 = 93;
							ptr7++;
							goto IL_276;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr7 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr5, ptr6, ptr7);
						ptr5 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr7 = this.InvalidXmlChar(num, ptr7, false);
						ptr5++;
						continue;
					}
					ptr7 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr7);
					ptr5++;
					continue;
					IL_276:
					ptr5++;
					continue;
					IL_207:
					*ptr7 = (byte)num;
					ptr7++;
					goto IL_276;
				}
				this._bufPos = (int)((long)(ptr7 - ptr4));
				this.FlushBuffer();
				ptr7 = ptr4 + 1;
			}
			this._bufPos = (int)((long)(ptr7 - ptr4));
			array = null;
			char* ptr2 = null;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00093A2D File Offset: 0x0009262D
		private static bool IsSurrogateByte(byte b)
		{
			return (b & 248) == 240;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00093A40 File Offset: 0x00092640
		private unsafe static byte* EncodeSurrogate(char* pSrc, char* pSrcEnd, byte* pDst)
		{
			int num = (int)(*pSrc);
			if (num > 56319)
			{
				throw XmlConvert.CreateInvalidHighSurrogateCharException((char)num);
			}
			if (pSrc + 1 >= pSrcEnd)
			{
				throw new ArgumentException(SR.Xml_InvalidSurrogateMissingLowChar);
			}
			int num2 = (int)pSrc[1];
			if (num2 >= 56320 && (LocalAppContextSwitches.DontThrowOnInvalidSurrogatePairs || num2 <= 57343))
			{
				num = XmlCharType.CombineSurrogateChar(num2, num);
				*pDst = (byte)(240 | num >> 18);
				pDst[1] = (byte)(128 | (num >> 12 & 63));
				pDst[2] = (byte)(128 | (num >> 6 & 63));
				pDst[3] = (byte)(128 | (num & 63));
				pDst += 4;
				return pDst;
			}
			throw XmlConvert.CreateInvalidSurrogatePairException((char)num2, (char)num);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00093AE7 File Offset: 0x000926E7
		private unsafe byte* InvalidXmlChar(int ch, byte* pDst, bool entitize)
		{
			if (this._checkCharacters)
			{
				throw XmlConvert.CreateInvalidCharException((char)ch, '\0');
			}
			if (entitize)
			{
				return XmlUtf8RawTextWriter.CharEntity(pDst, (char)ch);
			}
			if (ch < 128)
			{
				*pDst = (byte)ch;
				pDst++;
			}
			else
			{
				pDst = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(ch, pDst);
			}
			return pDst;
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00093B24 File Offset: 0x00092724
		internal unsafe void EncodeChar(ref char* pSrc, char* pSrcEnd, ref byte* pDst)
		{
			int num = (int)(*pSrc);
			if (XmlCharType.IsSurrogate(num))
			{
				pDst = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, pDst);
				pSrc += (IntPtr)2 * 2;
				return;
			}
			if (num <= 127 || num >= 65534)
			{
				pDst = this.InvalidXmlChar(num, pDst, false);
				pSrc += 2;
				return;
			}
			pDst = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, pDst);
			pSrc += 2;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00093B84 File Offset: 0x00092784
		internal unsafe static byte* EncodeMultibyteUTF8(int ch, byte* pDst)
		{
			if (ch < 2048)
			{
				*pDst = (byte)(-64 | ch >> 6);
			}
			else
			{
				*pDst = (byte)(-32 | ch >> 12);
				pDst++;
				*pDst = (byte)(-128 | (ch >> 6 & 63));
			}
			pDst++;
			*pDst = (byte)(128 | (ch & 63));
			return pDst + 1;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00093BD4 File Offset: 0x000927D4
		internal unsafe static void CharToUTF8(ref char* pSrc, char* pSrcEnd, ref byte* pDst)
		{
			int num = (int)(*pSrc);
			if (num <= 127)
			{
				*pDst = (byte)num;
				pDst++;
				pSrc += 2;
				return;
			}
			if (XmlCharType.IsSurrogate(num))
			{
				pDst = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, pDst);
				pSrc += (IntPtr)2 * 2;
				return;
			}
			pDst = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, pDst);
			pSrc += 2;
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00093C2C File Offset: 0x0009282C
		protected unsafe byte* WriteNewLine(byte* pDst)
		{
			byte[] bufBytes;
			byte* ptr;
			if ((bufBytes = this._bufBytes) == null || bufBytes.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &bufBytes[0];
			}
			this._bufPos = (int)((long)(pDst - ptr));
			this.RawText(this._newLineChars);
			return ptr + this._bufPos;
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00093C77 File Offset: 0x00092877
		protected unsafe static byte* LtEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 108;
			pDst[2] = 116;
			pDst[3] = 59;
			return pDst + 4;
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00093C92 File Offset: 0x00092892
		protected unsafe static byte* GtEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 103;
			pDst[2] = 116;
			pDst[3] = 59;
			return pDst + 4;
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00093CAD File Offset: 0x000928AD
		protected unsafe static byte* AmpEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 97;
			pDst[2] = 109;
			pDst[3] = 112;
			pDst[4] = 59;
			return pDst + 5;
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00093CCE File Offset: 0x000928CE
		protected unsafe static byte* QuoteEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 113;
			pDst[2] = 117;
			pDst[3] = 111;
			pDst[4] = 116;
			pDst[5] = 59;
			return pDst + 6;
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00093CF5 File Offset: 0x000928F5
		protected unsafe static byte* TabEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 35;
			pDst[2] = 120;
			pDst[3] = 57;
			pDst[4] = 59;
			return pDst + 5;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00093D16 File Offset: 0x00092916
		protected unsafe static byte* LineFeedEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 35;
			pDst[2] = 120;
			pDst[3] = 65;
			pDst[4] = 59;
			return pDst + 5;
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00093D37 File Offset: 0x00092937
		protected unsafe static byte* CarriageReturnEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 35;
			pDst[2] = 120;
			pDst[3] = 68;
			pDst[4] = 59;
			return pDst + 5;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00093D58 File Offset: 0x00092958
		private unsafe static byte* CharEntity(byte* pDst, char ch)
		{
			int num = (int)ch;
			string text = num.ToString("X", NumberFormatInfo.InvariantInfo);
			*pDst = 38;
			pDst[1] = 35;
			pDst[2] = 120;
			pDst += 3;
			char* ptr;
			if (text == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = text.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			char* ptr4 = ptr3;
			while ((*(pDst++) = (byte)(*(ptr4++))) != 0)
			{
			}
			char* ptr2 = null;
			pDst[-1] = 59;
			return pDst;
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00093DC3 File Offset: 0x000929C3
		protected unsafe static byte* RawStartCData(byte* pDst)
		{
			*pDst = 60;
			pDst[1] = 33;
			pDst[2] = 91;
			pDst[3] = 67;
			pDst[4] = 68;
			pDst[5] = 65;
			pDst[6] = 84;
			pDst[7] = 65;
			pDst[8] = 91;
			return pDst + 9;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00093DFD File Offset: 0x000929FD
		protected unsafe static byte* RawEndCData(byte* pDst)
		{
			*pDst = 93;
			pDst[1] = 93;
			pDst[2] = 62;
			return pDst + 3;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00093E14 File Offset: 0x00092A14
		protected void ValidateContentChars(string chars, string propertyName, bool allowOnlyWhitespace)
		{
			if (!allowOnlyWhitespace)
			{
				for (int i = 0; i < chars.Length; i++)
				{
					if (!this._xmlCharType.IsTextChar(chars[i]))
					{
						char c = chars[i];
						if (c <= '&')
						{
							switch (c)
							{
							case '\t':
							case '\n':
							case '\r':
								goto IL_102;
							case '\v':
							case '\f':
								goto IL_96;
							default:
								if (c != '&')
								{
									goto IL_96;
								}
								break;
							}
						}
						else if (c != '<' && c != ']')
						{
							goto IL_96;
						}
						string xml_InvalidCharacter = SR.Xml_InvalidCharacter;
						object[] args = XmlException.BuildCharExceptionArgs(chars, i);
						string text = SR.Format(xml_InvalidCharacter, args);
						goto IL_113;
						IL_96:
						if (XmlCharType.IsHighSurrogate((int)chars[i]))
						{
							if (i + 1 < chars.Length && XmlCharType.IsLowSurrogate((int)chars[i + 1]))
							{
								i++;
								goto IL_102;
							}
							text = SR.Xml_InvalidSurrogateMissingLowChar;
						}
						else
						{
							if (!XmlCharType.IsLowSurrogate((int)chars[i]))
							{
								goto IL_102;
							}
							text = SR.Format(SR.Xml_InvalidSurrogateHighChar, ((uint)chars[i]).ToString("X", CultureInfo.InvariantCulture));
						}
						IL_113:
						string xml_InvalidCharsInIndent = SR.Xml_InvalidCharsInIndent;
						args = new string[]
						{
							propertyName,
							text
						};
						throw new ArgumentException(SR.Format(xml_InvalidCharsInIndent, args));
					}
					IL_102:;
				}
				return;
			}
			if (!this._xmlCharType.IsOnlyWhitespace(chars))
			{
				throw new ArgumentException(SR.Format(SR.Xml_IndentCharsNotWhitespace, propertyName));
			}
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00093F54 File Offset: 0x00092B54
		protected void CheckAsyncCall()
		{
			if (!this._useAsync)
			{
				throw new InvalidOperationException(SR.Xml_WriterAsyncNotSetException);
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00093F6C File Offset: 0x00092B6C
		internal override Task WriteXmlDeclarationAsync(XmlStandalone standalone)
		{
			XmlUtf8RawTextWriter.<WriteXmlDeclarationAsync>d__85 <WriteXmlDeclarationAsync>d__;
			<WriteXmlDeclarationAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteXmlDeclarationAsync>d__.<>4__this = this;
			<WriteXmlDeclarationAsync>d__.standalone = standalone;
			<WriteXmlDeclarationAsync>d__.<>1__state = -1;
			<WriteXmlDeclarationAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteXmlDeclarationAsync>d__85>(ref <WriteXmlDeclarationAsync>d__);
			return <WriteXmlDeclarationAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00093FB7 File Offset: 0x00092BB7
		internal override Task WriteXmlDeclarationAsync(string xmldecl)
		{
			this.CheckAsyncCall();
			if (!this._omitXmlDeclaration && !this._autoXmlDeclaration)
			{
				return this.WriteProcessingInstructionAsync("xml", xmldecl);
			}
			return Task.CompletedTask;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x00093FE4 File Offset: 0x00092BE4
		protected override ValueTask DisposeAsyncCore()
		{
			XmlUtf8RawTextWriter.<DisposeAsyncCore>d__87 <DisposeAsyncCore>d__;
			<DisposeAsyncCore>d__.<>t__builder = AsyncValueTaskMethodBuilder.Create();
			<DisposeAsyncCore>d__.<>4__this = this;
			<DisposeAsyncCore>d__.<>1__state = -1;
			<DisposeAsyncCore>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<DisposeAsyncCore>d__87>(ref <DisposeAsyncCore>d__);
			return <DisposeAsyncCore>d__.<>t__builder.Task;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00094028 File Offset: 0x00092C28
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			XmlUtf8RawTextWriter.<WriteDocTypeAsync>d__88 <WriteDocTypeAsync>d__;
			<WriteDocTypeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteDocTypeAsync>d__.<>4__this = this;
			<WriteDocTypeAsync>d__.name = name;
			<WriteDocTypeAsync>d__.pubid = pubid;
			<WriteDocTypeAsync>d__.sysid = sysid;
			<WriteDocTypeAsync>d__.subset = subset;
			<WriteDocTypeAsync>d__.<>1__state = -1;
			<WriteDocTypeAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteDocTypeAsync>d__88>(ref <WriteDocTypeAsync>d__);
			return <WriteDocTypeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0009408C File Offset: 0x00092C8C
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 60;
			Task task;
			if (prefix != null && prefix.Length != 0)
			{
				task = this.RawTextAsync(prefix, ":", localName, null);
			}
			else
			{
				task = this.RawTextAsync(localName);
			}
			return task.CallVoidFuncWhenFinishAsync(delegate(XmlUtf8RawTextWriter thisRef)
			{
				thisRef.WriteStartElementAsync_SetAttEndPos();
			}, this);
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00094103 File Offset: 0x00092D03
		private void WriteStartElementAsync_SetAttEndPos()
		{
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00094114 File Offset: 0x00092D14
		internal override Task WriteEndElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			int bufPos;
			if (this._contentPos == this._bufPos)
			{
				this._bufPos--;
				byte[] bufBytes = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 32;
				byte[] bufBytes2 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes2[bufPos] = 47;
				byte[] bufBytes3 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes3[bufPos] = 62;
				return Task.CompletedTask;
			}
			byte[] bufBytes4 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes4[bufPos] = 60;
			byte[] bufBytes5 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes5[bufPos] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				return this.RawTextAsync(prefix, ":", localName, ">");
			}
			return this.RawTextAsync(localName, ">", null, null);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x000941F8 File Offset: 0x00092DF8
		internal override Task WriteFullEndElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 60;
			byte[] bufBytes2 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes2[bufPos] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				return this.RawTextAsync(prefix, ":", localName, ">");
			}
			return this.RawTextAsync(localName, ">", null, null);
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0009426C File Offset: 0x00092E6C
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			if (this._attrEndPos == this._bufPos)
			{
				byte[] bufBytes = this._bufBytes;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 32;
			}
			Task task;
			if (prefix != null && prefix.Length > 0)
			{
				task = this.RawTextAsync(prefix, ":", localName, null);
			}
			else
			{
				task = this.RawTextAsync(localName);
			}
			return task.CallVoidFuncWhenFinishAsync(delegate(XmlUtf8RawTextWriter thisRef)
			{
				thisRef.WriteStartAttribute_SetInAttribute();
			}, this);
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x000942F4 File Offset: 0x00092EF4
		private void WriteStartAttribute_SetInAttribute()
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 61;
			byte[] bufBytes2 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes2[bufPos] = 34;
			this._inAttributeValue = true;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0009433C File Offset: 0x00092F3C
		protected internal override Task WriteEndAttributeAsync()
		{
			this.CheckAsyncCall();
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 34;
			this._inAttributeValue = false;
			this._attrEndPos = this._bufPos;
			return Task.CompletedTask;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00094384 File Offset: 0x00092F84
		internal override Task WriteNamespaceDeclarationAsync(string prefix, string namespaceName)
		{
			XmlUtf8RawTextWriter.<WriteNamespaceDeclarationAsync>d__96 <WriteNamespaceDeclarationAsync>d__;
			<WriteNamespaceDeclarationAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteNamespaceDeclarationAsync>d__.<>4__this = this;
			<WriteNamespaceDeclarationAsync>d__.prefix = prefix;
			<WriteNamespaceDeclarationAsync>d__.namespaceName = namespaceName;
			<WriteNamespaceDeclarationAsync>d__.<>1__state = -1;
			<WriteNamespaceDeclarationAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteNamespaceDeclarationAsync>d__96>(ref <WriteNamespaceDeclarationAsync>d__);
			return <WriteNamespaceDeclarationAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x000943D8 File Offset: 0x00092FD8
		internal override Task WriteStartNamespaceDeclarationAsync(string prefix)
		{
			XmlUtf8RawTextWriter.<WriteStartNamespaceDeclarationAsync>d__97 <WriteStartNamespaceDeclarationAsync>d__;
			<WriteStartNamespaceDeclarationAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStartNamespaceDeclarationAsync>d__.<>4__this = this;
			<WriteStartNamespaceDeclarationAsync>d__.prefix = prefix;
			<WriteStartNamespaceDeclarationAsync>d__.<>1__state = -1;
			<WriteStartNamespaceDeclarationAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteStartNamespaceDeclarationAsync>d__97>(ref <WriteStartNamespaceDeclarationAsync>d__);
			return <WriteStartNamespaceDeclarationAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00094424 File Offset: 0x00093024
		internal override Task WriteEndNamespaceDeclarationAsync()
		{
			this.CheckAsyncCall();
			this._inAttributeValue = false;
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 34;
			this._attrEndPos = this._bufPos;
			return Task.CompletedTask;
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0009446C File Offset: 0x0009306C
		public override Task WriteCDataAsync(string text)
		{
			XmlUtf8RawTextWriter.<WriteCDataAsync>d__99 <WriteCDataAsync>d__;
			<WriteCDataAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCDataAsync>d__.<>4__this = this;
			<WriteCDataAsync>d__.text = text;
			<WriteCDataAsync>d__.<>1__state = -1;
			<WriteCDataAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteCDataAsync>d__99>(ref <WriteCDataAsync>d__);
			return <WriteCDataAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x000944B8 File Offset: 0x000930B8
		public override Task WriteCommentAsync(string text)
		{
			XmlUtf8RawTextWriter.<WriteCommentAsync>d__100 <WriteCommentAsync>d__;
			<WriteCommentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCommentAsync>d__.<>4__this = this;
			<WriteCommentAsync>d__.text = text;
			<WriteCommentAsync>d__.<>1__state = -1;
			<WriteCommentAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteCommentAsync>d__100>(ref <WriteCommentAsync>d__);
			return <WriteCommentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00094504 File Offset: 0x00093104
		public override Task WriteProcessingInstructionAsync(string name, string text)
		{
			XmlUtf8RawTextWriter.<WriteProcessingInstructionAsync>d__101 <WriteProcessingInstructionAsync>d__;
			<WriteProcessingInstructionAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteProcessingInstructionAsync>d__.<>4__this = this;
			<WriteProcessingInstructionAsync>d__.name = name;
			<WriteProcessingInstructionAsync>d__.text = text;
			<WriteProcessingInstructionAsync>d__.<>1__state = -1;
			<WriteProcessingInstructionAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteProcessingInstructionAsync>d__101>(ref <WriteProcessingInstructionAsync>d__);
			return <WriteProcessingInstructionAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00094558 File Offset: 0x00093158
		public override Task WriteEntityRefAsync(string name)
		{
			XmlUtf8RawTextWriter.<WriteEntityRefAsync>d__102 <WriteEntityRefAsync>d__;
			<WriteEntityRefAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteEntityRefAsync>d__.<>4__this = this;
			<WriteEntityRefAsync>d__.name = name;
			<WriteEntityRefAsync>d__.<>1__state = -1;
			<WriteEntityRefAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteEntityRefAsync>d__102>(ref <WriteEntityRefAsync>d__);
			return <WriteEntityRefAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x000945A4 File Offset: 0x000931A4
		public override Task WriteCharEntityAsync(char ch)
		{
			XmlUtf8RawTextWriter.<WriteCharEntityAsync>d__103 <WriteCharEntityAsync>d__;
			<WriteCharEntityAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCharEntityAsync>d__.<>4__this = this;
			<WriteCharEntityAsync>d__.ch = ch;
			<WriteCharEntityAsync>d__.<>1__state = -1;
			<WriteCharEntityAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteCharEntityAsync>d__103>(ref <WriteCharEntityAsync>d__);
			return <WriteCharEntityAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x000945EF File Offset: 0x000931EF
		public override Task WriteWhitespaceAsync(string ws)
		{
			this.CheckAsyncCall();
			if (this._inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(ws);
			}
			return this.WriteElementTextBlockAsync(ws);
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x000945EF File Offset: 0x000931EF
		public override Task WriteStringAsync(string text)
		{
			this.CheckAsyncCall();
			if (this._inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(text);
			}
			return this.WriteElementTextBlockAsync(text);
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00094610 File Offset: 0x00093210
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			XmlUtf8RawTextWriter.<WriteSurrogateCharEntityAsync>d__106 <WriteSurrogateCharEntityAsync>d__;
			<WriteSurrogateCharEntityAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteSurrogateCharEntityAsync>d__.<>4__this = this;
			<WriteSurrogateCharEntityAsync>d__.lowChar = lowChar;
			<WriteSurrogateCharEntityAsync>d__.highChar = highChar;
			<WriteSurrogateCharEntityAsync>d__.<>1__state = -1;
			<WriteSurrogateCharEntityAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteSurrogateCharEntityAsync>d__106>(ref <WriteSurrogateCharEntityAsync>d__);
			return <WriteSurrogateCharEntityAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00094663 File Offset: 0x00093263
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			this.CheckAsyncCall();
			if (this._inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(buffer, index, count);
			}
			return this.WriteElementTextBlockAsync(buffer, index, count);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00094688 File Offset: 0x00093288
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			XmlUtf8RawTextWriter.<WriteRawAsync>d__108 <WriteRawAsync>d__;
			<WriteRawAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteRawAsync>d__.<>4__this = this;
			<WriteRawAsync>d__.buffer = buffer;
			<WriteRawAsync>d__.index = index;
			<WriteRawAsync>d__.count = count;
			<WriteRawAsync>d__.<>1__state = -1;
			<WriteRawAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteRawAsync>d__108>(ref <WriteRawAsync>d__);
			return <WriteRawAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x000946E4 File Offset: 0x000932E4
		public override Task WriteRawAsync(string data)
		{
			XmlUtf8RawTextWriter.<WriteRawAsync>d__109 <WriteRawAsync>d__;
			<WriteRawAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteRawAsync>d__.<>4__this = this;
			<WriteRawAsync>d__.data = data;
			<WriteRawAsync>d__.<>1__state = -1;
			<WriteRawAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteRawAsync>d__109>(ref <WriteRawAsync>d__);
			return <WriteRawAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00094730 File Offset: 0x00093330
		public override Task FlushAsync()
		{
			XmlUtf8RawTextWriter.<FlushAsync>d__110 <FlushAsync>d__;
			<FlushAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FlushAsync>d__.<>4__this = this;
			<FlushAsync>d__.<>1__state = -1;
			<FlushAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<FlushAsync>d__110>(ref <FlushAsync>d__);
			return <FlushAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00094774 File Offset: 0x00093374
		protected virtual Task FlushBufferAsync()
		{
			XmlUtf8RawTextWriter.<FlushBufferAsync>d__111 <FlushBufferAsync>d__;
			<FlushBufferAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FlushBufferAsync>d__.<>4__this = this;
			<FlushBufferAsync>d__.<>1__state = -1;
			<FlushBufferAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<FlushBufferAsync>d__111>(ref <FlushBufferAsync>d__);
			return <FlushBufferAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x000947B8 File Offset: 0x000933B8
		protected unsafe int WriteAttributeTextBlockNoFlush(char* pSrc, char* pSrcEnd)
		{
			char* ptr = pSrc;
			byte[] array;
			byte* ptr2;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr2 = null;
			}
			else
			{
				ptr2 = &array[0];
			}
			byte* ptr3 = ptr2 + this._bufPos;
			int num = 0;
			for (;;)
			{
				byte* ptr4 = ptr3 + (long)(pSrcEnd - pSrc);
				if (ptr4 != ptr2 + this._bufLen)
				{
					ptr4 = ptr2 + this._bufLen;
				}
				while (ptr3 < ptr4 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*pSrc))) && num <= 127)
				{
					*ptr3 = (byte)num;
					ptr3++;
					pSrc++;
				}
				if (pSrc >= pSrcEnd)
				{
					goto IL_1E2;
				}
				if (ptr3 >= ptr4)
				{
					break;
				}
				if (num <= 38)
				{
					switch (num)
					{
					case 9:
						if (this._newLineHandling == NewLineHandling.None)
						{
							*ptr3 = (byte)num;
							ptr3++;
							goto IL_1D8;
						}
						ptr3 = XmlUtf8RawTextWriter.TabEntity(ptr3);
						goto IL_1D8;
					case 10:
						if (this._newLineHandling == NewLineHandling.None)
						{
							*ptr3 = (byte)num;
							ptr3++;
							goto IL_1D8;
						}
						ptr3 = XmlUtf8RawTextWriter.LineFeedEntity(ptr3);
						goto IL_1D8;
					case 11:
					case 12:
						break;
					case 13:
						if (this._newLineHandling == NewLineHandling.None)
						{
							*ptr3 = (byte)num;
							ptr3++;
							goto IL_1D8;
						}
						ptr3 = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr3);
						goto IL_1D8;
					default:
						if (num == 34)
						{
							ptr3 = XmlUtf8RawTextWriter.QuoteEntity(ptr3);
							goto IL_1D8;
						}
						if (num == 38)
						{
							ptr3 = XmlUtf8RawTextWriter.AmpEntity(ptr3);
							goto IL_1D8;
						}
						break;
					}
				}
				else
				{
					if (num == 39)
					{
						*ptr3 = (byte)num;
						ptr3++;
						goto IL_1D8;
					}
					if (num == 60)
					{
						ptr3 = XmlUtf8RawTextWriter.LtEntity(ptr3);
						goto IL_1D8;
					}
					if (num == 62)
					{
						ptr3 = XmlUtf8RawTextWriter.GtEntity(ptr3);
						goto IL_1D8;
					}
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr3 = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr3);
					pSrc += 2;
					continue;
				}
				if (num <= 127 || num >= 65534)
				{
					ptr3 = this.InvalidXmlChar(num, ptr3, true);
					pSrc++;
					continue;
				}
				ptr3 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr3);
				pSrc++;
				continue;
				IL_1D8:
				pSrc++;
			}
			this._bufPos = (int)((long)(ptr3 - ptr2));
			return (int)((long)(pSrc - ptr));
			IL_1E2:
			this._bufPos = (int)((long)(ptr3 - ptr2));
			array = null;
			return -1;
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x000949B8 File Offset: 0x000935B8
		protected unsafe int WriteAttributeTextBlockNoFlush(char[] chars, int index, int count)
		{
			if (count == 0)
			{
				return -1;
			}
			fixed (char* ptr = &chars[index])
			{
				char* ptr2 = ptr;
				char* ptr3 = ptr2;
				char* pSrcEnd = ptr3 + count;
				return this.WriteAttributeTextBlockNoFlush(ptr3, pSrcEnd);
			}
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x000949E8 File Offset: 0x000935E8
		protected unsafe int WriteAttributeTextBlockNoFlush(string text, int index, int count)
		{
			if (count == 0)
			{
				return -1;
			}
			char* ptr;
			if (text == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* pinnableReference = text.GetPinnableReference())
				{
					ptr = pinnableReference;
				}
			}
			char* ptr2 = ptr;
			char* ptr3 = ptr2 + index;
			char* pSrcEnd = ptr3 + count;
			return this.WriteAttributeTextBlockNoFlush(ptr3, pSrcEnd);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00094A24 File Offset: 0x00093624
		protected Task WriteAttributeTextBlockAsync(char[] chars, int index, int count)
		{
			XmlUtf8RawTextWriter.<WriteAttributeTextBlockAsync>d__115 <WriteAttributeTextBlockAsync>d__;
			<WriteAttributeTextBlockAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteAttributeTextBlockAsync>d__.<>4__this = this;
			<WriteAttributeTextBlockAsync>d__.chars = chars;
			<WriteAttributeTextBlockAsync>d__.index = index;
			<WriteAttributeTextBlockAsync>d__.count = count;
			<WriteAttributeTextBlockAsync>d__.<>1__state = -1;
			<WriteAttributeTextBlockAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteAttributeTextBlockAsync>d__115>(ref <WriteAttributeTextBlockAsync>d__);
			return <WriteAttributeTextBlockAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00094A80 File Offset: 0x00093680
		protected Task WriteAttributeTextBlockAsync(string text)
		{
			int num = 0;
			int num2 = text.Length;
			int num3 = this.WriteAttributeTextBlockNoFlush(text, num, num2);
			num += num3;
			num2 -= num3;
			if (num3 >= 0)
			{
				return this._WriteAttributeTextBlockAsync(text, num, num2);
			}
			return Task.CompletedTask;
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00094AC0 File Offset: 0x000936C0
		private Task _WriteAttributeTextBlockAsync(string text, int curIndex, int leftCount)
		{
			XmlUtf8RawTextWriter.<_WriteAttributeTextBlockAsync>d__117 <_WriteAttributeTextBlockAsync>d__;
			<_WriteAttributeTextBlockAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_WriteAttributeTextBlockAsync>d__.<>4__this = this;
			<_WriteAttributeTextBlockAsync>d__.text = text;
			<_WriteAttributeTextBlockAsync>d__.curIndex = curIndex;
			<_WriteAttributeTextBlockAsync>d__.leftCount = leftCount;
			<_WriteAttributeTextBlockAsync>d__.<>1__state = -1;
			<_WriteAttributeTextBlockAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<_WriteAttributeTextBlockAsync>d__117>(ref <_WriteAttributeTextBlockAsync>d__);
			return <_WriteAttributeTextBlockAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00094B1C File Offset: 0x0009371C
		protected unsafe int WriteElementTextBlockNoFlush(char* pSrc, char* pSrcEnd, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			char* ptr = pSrc;
			byte[] array;
			byte* ptr2;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr2 = null;
			}
			else
			{
				ptr2 = &array[0];
			}
			byte* ptr3 = ptr2 + this._bufPos;
			int num = 0;
			for (;;)
			{
				byte* ptr4 = ptr3 + (long)(pSrcEnd - pSrc);
				if (ptr4 != ptr2 + this._bufLen)
				{
					ptr4 = ptr2 + this._bufLen;
				}
				while (ptr3 < ptr4 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*pSrc))) && num <= 127)
				{
					*ptr3 = (byte)num;
					ptr3++;
					pSrc++;
				}
				if (pSrc >= pSrcEnd)
				{
					goto IL_209;
				}
				if (ptr3 >= ptr4)
				{
					break;
				}
				if (num <= 38)
				{
					switch (num)
					{
					case 9:
						goto IL_10E;
					case 10:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_14;
						}
						*ptr3 = (byte)num;
						ptr3++;
						goto IL_1FF;
					case 11:
					case 12:
						break;
					case 13:
						switch (this._newLineHandling)
						{
						case NewLineHandling.Replace:
							goto IL_16A;
						case NewLineHandling.Entitize:
							ptr3 = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr3);
							goto IL_1FF;
						case NewLineHandling.None:
							*ptr3 = (byte)num;
							ptr3++;
							goto IL_1FF;
						default:
							goto IL_1FF;
						}
						break;
					default:
						if (num == 34)
						{
							goto IL_10E;
						}
						if (num == 38)
						{
							ptr3 = XmlUtf8RawTextWriter.AmpEntity(ptr3);
							goto IL_1FF;
						}
						break;
					}
				}
				else
				{
					if (num == 39)
					{
						goto IL_10E;
					}
					if (num == 60)
					{
						ptr3 = XmlUtf8RawTextWriter.LtEntity(ptr3);
						goto IL_1FF;
					}
					if (num == 62)
					{
						ptr3 = XmlUtf8RawTextWriter.GtEntity(ptr3);
						goto IL_1FF;
					}
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr3 = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr3);
					pSrc += 2;
					continue;
				}
				if (num <= 127 || num >= 65534)
				{
					ptr3 = this.InvalidXmlChar(num, ptr3, true);
					pSrc++;
					continue;
				}
				ptr3 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr3);
				pSrc++;
				continue;
				IL_1FF:
				pSrc++;
				continue;
				IL_10E:
				*ptr3 = (byte)num;
				ptr3++;
				goto IL_1FF;
			}
			this._bufPos = (int)((long)(ptr3 - ptr2));
			return (int)((long)(pSrc - ptr));
			Block_14:
			this._bufPos = (int)((long)(ptr3 - ptr2));
			needWriteNewLine = true;
			return (int)((long)(pSrc - ptr));
			IL_16A:
			if (pSrc + 1 < pSrcEnd && pSrc[1] == '\n')
			{
				pSrc++;
			}
			this._bufPos = (int)((long)(ptr3 - ptr2));
			needWriteNewLine = true;
			return (int)((long)(pSrc - ptr));
			IL_209:
			this._bufPos = (int)((long)(ptr3 - ptr2));
			this._textPos = this._bufPos;
			this._contentPos = 0;
			array = null;
			return -1;
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00094D58 File Offset: 0x00093958
		protected unsafe int WriteElementTextBlockNoFlush(char[] chars, int index, int count, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				this._contentPos = 0;
				return -1;
			}
			fixed (char* ptr = &chars[index])
			{
				char* ptr2 = ptr;
				char* ptr3 = ptr2;
				char* pSrcEnd = ptr3 + count;
				return this.WriteElementTextBlockNoFlush(ptr3, pSrcEnd, out needWriteNewLine);
			}
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00094D94 File Offset: 0x00093994
		protected unsafe int WriteElementTextBlockNoFlush(string text, int index, int count, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				this._contentPos = 0;
				return -1;
			}
			char* ptr;
			if (text == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* pinnableReference = text.GetPinnableReference())
				{
					ptr = pinnableReference;
				}
			}
			char* ptr2 = ptr;
			char* ptr3 = ptr2 + index;
			char* pSrcEnd = ptr3 + count;
			return this.WriteElementTextBlockNoFlush(ptr3, pSrcEnd, out needWriteNewLine);
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00094DDC File Offset: 0x000939DC
		protected Task WriteElementTextBlockAsync(char[] chars, int index, int count)
		{
			XmlUtf8RawTextWriter.<WriteElementTextBlockAsync>d__121 <WriteElementTextBlockAsync>d__;
			<WriteElementTextBlockAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteElementTextBlockAsync>d__.<>4__this = this;
			<WriteElementTextBlockAsync>d__.chars = chars;
			<WriteElementTextBlockAsync>d__.index = index;
			<WriteElementTextBlockAsync>d__.count = count;
			<WriteElementTextBlockAsync>d__.<>1__state = -1;
			<WriteElementTextBlockAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteElementTextBlockAsync>d__121>(ref <WriteElementTextBlockAsync>d__);
			return <WriteElementTextBlockAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00094E38 File Offset: 0x00093A38
		protected Task WriteElementTextBlockAsync(string text)
		{
			int num = 0;
			int num2 = text.Length;
			bool flag = false;
			int num3 = this.WriteElementTextBlockNoFlush(text, num, num2, out flag);
			num += num3;
			num2 -= num3;
			if (flag)
			{
				return this._WriteElementTextBlockAsync(true, text, num, num2);
			}
			if (num3 >= 0)
			{
				return this._WriteElementTextBlockAsync(false, text, num, num2);
			}
			return Task.CompletedTask;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00094E88 File Offset: 0x00093A88
		private Task _WriteElementTextBlockAsync(bool newLine, string text, int curIndex, int leftCount)
		{
			XmlUtf8RawTextWriter.<_WriteElementTextBlockAsync>d__123 <_WriteElementTextBlockAsync>d__;
			<_WriteElementTextBlockAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_WriteElementTextBlockAsync>d__.<>4__this = this;
			<_WriteElementTextBlockAsync>d__.newLine = newLine;
			<_WriteElementTextBlockAsync>d__.text = text;
			<_WriteElementTextBlockAsync>d__.curIndex = curIndex;
			<_WriteElementTextBlockAsync>d__.leftCount = leftCount;
			<_WriteElementTextBlockAsync>d__.<>1__state = -1;
			<_WriteElementTextBlockAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<_WriteElementTextBlockAsync>d__123>(ref <_WriteElementTextBlockAsync>d__);
			return <_WriteElementTextBlockAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00094EEC File Offset: 0x00093AEC
		protected unsafe int RawTextNoFlush(char* pSrcBegin, char* pSrcEnd)
		{
			byte[] array;
			byte* ptr;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			byte* ptr2 = ptr + this._bufPos;
			char* ptr3 = pSrcBegin;
			int num = 0;
			for (;;)
			{
				byte* ptr4 = ptr2 + (long)(pSrcEnd - ptr3);
				if (ptr4 != ptr + this._bufLen)
				{
					ptr4 = ptr + this._bufLen;
				}
				while (ptr2 < ptr4 && (num = (int)(*ptr3)) <= 127)
				{
					ptr3++;
					*ptr2 = (byte)num;
					ptr2++;
				}
				if (ptr3 >= pSrcEnd)
				{
					goto IL_E7;
				}
				if (ptr2 >= ptr4)
				{
					break;
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr2 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr3, pSrcEnd, ptr2);
					ptr3 += 2;
				}
				else if (num <= 127 || num >= 65534)
				{
					ptr2 = this.InvalidXmlChar(num, ptr2, false);
					ptr3++;
				}
				else
				{
					ptr2 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr2);
					ptr3++;
				}
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			return (int)((long)(ptr3 - pSrcBegin));
			IL_E7:
			this._bufPos = (int)((long)(ptr2 - ptr));
			array = null;
			return -1;
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x00094FF0 File Offset: 0x00093BF0
		protected unsafe int RawTextNoFlush(string text, int index, int count)
		{
			if (count == 0)
			{
				return -1;
			}
			char* ptr;
			if (text == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* pinnableReference = text.GetPinnableReference())
				{
					ptr = pinnableReference;
				}
			}
			char* ptr2 = ptr;
			char* ptr3 = ptr2 + index;
			char* pSrcEnd = ptr3 + count;
			return this.RawTextNoFlush(ptr3, pSrcEnd);
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0009502C File Offset: 0x00093C2C
		protected Task RawTextAsync(string text)
		{
			int num = this.RawTextNoFlush(text, 0, text.Length);
			if (num < 0)
			{
				return Task.CompletedTask;
			}
			return this._RawTextAsync(text, num, text.Length - num, null, null, null);
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00095068 File Offset: 0x00093C68
		protected Task RawTextAsync(string text1, string text2 = null, string text3 = null, string text4 = null)
		{
			int num = this.RawTextNoFlush(text1, 0, text1.Length);
			if (num >= 0)
			{
				return this._RawTextAsync(text1, num, text1.Length - num, text2, text3, text4);
			}
			if (text2 != null)
			{
				num = this.RawTextNoFlush(text2, 0, text2.Length);
				if (num >= 0)
				{
					return this._RawTextAsync(text2, num, text2.Length - num, text3, text4, null);
				}
			}
			if (text3 != null)
			{
				num = this.RawTextNoFlush(text3, 0, text3.Length);
				if (num >= 0)
				{
					return this._RawTextAsync(text3, num, text3.Length - num, text4, null, null);
				}
			}
			if (text4 != null)
			{
				num = this.RawTextNoFlush(text4, 0, text4.Length);
				if (num >= 0)
				{
					return this._RawTextAsync(text4, num, text4.Length - num, null, null, null);
				}
			}
			return Task.CompletedTask;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00095128 File Offset: 0x00093D28
		private Task _RawTextAsync(string text1, int curIndex1, int leftCount1, string text2 = null, string text3 = null, string text4 = null)
		{
			XmlUtf8RawTextWriter.<_RawTextAsync>d__128 <_RawTextAsync>d__;
			<_RawTextAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_RawTextAsync>d__.<>4__this = this;
			<_RawTextAsync>d__.text1 = text1;
			<_RawTextAsync>d__.curIndex1 = curIndex1;
			<_RawTextAsync>d__.leftCount1 = leftCount1;
			<_RawTextAsync>d__.text2 = text2;
			<_RawTextAsync>d__.text3 = text3;
			<_RawTextAsync>d__.text4 = text4;
			<_RawTextAsync>d__.<>1__state = -1;
			<_RawTextAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<_RawTextAsync>d__128>(ref <_RawTextAsync>d__);
			return <_RawTextAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x000951A0 File Offset: 0x00093DA0
		protected unsafe int WriteRawWithCharCheckingNoFlush(char* pSrcBegin, char* pSrcEnd, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			byte[] array;
			byte* ptr;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			char* ptr2 = pSrcBegin;
			byte* ptr3 = ptr + this._bufPos;
			int num = 0;
			for (;;)
			{
				byte* ptr4 = ptr3 + (long)(pSrcEnd - ptr2);
				if (ptr4 != ptr + this._bufLen)
				{
					ptr4 = ptr + this._bufLen;
				}
				while (ptr3 < ptr4 && this._xmlCharType.IsTextChar((char)(num = (int)(*ptr2))) && num <= 127)
				{
					*ptr3 = (byte)num;
					ptr3++;
					ptr2++;
				}
				if (ptr2 >= pSrcEnd)
				{
					goto IL_1CB;
				}
				if (ptr3 >= ptr4)
				{
					break;
				}
				if (num <= 38)
				{
					switch (num)
					{
					case 9:
						goto IL_E5;
					case 10:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_14;
						}
						*ptr3 = (byte)num;
						ptr3++;
						goto IL_1C2;
					case 11:
					case 12:
						break;
					case 13:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_11;
						}
						*ptr3 = (byte)num;
						ptr3++;
						goto IL_1C2;
					default:
						if (num == 38)
						{
							goto IL_E5;
						}
						break;
					}
				}
				else if (num == 60 || num == 93)
				{
					goto IL_E5;
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr3 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr2, pSrcEnd, ptr3);
					ptr2 += 2;
					continue;
				}
				if (num <= 127 || num >= 65534)
				{
					ptr3 = this.InvalidXmlChar(num, ptr3, false);
					ptr2++;
					continue;
				}
				ptr3 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr3);
				ptr2++;
				continue;
				IL_1C2:
				ptr2++;
				continue;
				IL_E5:
				*ptr3 = (byte)num;
				ptr3++;
				goto IL_1C2;
			}
			this._bufPos = (int)((long)(ptr3 - ptr));
			return (int)((long)(ptr2 - pSrcBegin));
			Block_11:
			if (ptr2 + 1 < pSrcEnd && ptr2[1] == '\n')
			{
				ptr2++;
			}
			this._bufPos = (int)((long)(ptr3 - ptr));
			needWriteNewLine = true;
			return (int)((long)(ptr2 - pSrcBegin));
			Block_14:
			this._bufPos = (int)((long)(ptr3 - ptr));
			needWriteNewLine = true;
			return (int)((long)(ptr2 - pSrcBegin));
			IL_1CB:
			this._bufPos = (int)((long)(ptr3 - ptr));
			array = null;
			return -1;
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0009538C File Offset: 0x00093F8C
		protected unsafe int WriteRawWithCharCheckingNoFlush(char[] chars, int index, int count, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				return -1;
			}
			fixed (char* ptr = &chars[index])
			{
				char* ptr2 = ptr;
				char* ptr3 = ptr2;
				char* pSrcEnd = ptr3 + count;
				return this.WriteRawWithCharCheckingNoFlush(ptr3, pSrcEnd, out needWriteNewLine);
			}
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x000953C0 File Offset: 0x00093FC0
		protected unsafe int WriteRawWithCharCheckingNoFlush(string text, int index, int count, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				return -1;
			}
			char* ptr;
			if (text == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* pinnableReference = text.GetPinnableReference())
				{
					ptr = pinnableReference;
				}
			}
			char* ptr2 = ptr;
			char* ptr3 = ptr2 + index;
			char* pSrcEnd = ptr3 + count;
			return this.WriteRawWithCharCheckingNoFlush(ptr3, pSrcEnd, out needWriteNewLine);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00095400 File Offset: 0x00094000
		protected Task WriteRawWithCharCheckingAsync(char[] chars, int index, int count)
		{
			XmlUtf8RawTextWriter.<WriteRawWithCharCheckingAsync>d__132 <WriteRawWithCharCheckingAsync>d__;
			<WriteRawWithCharCheckingAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteRawWithCharCheckingAsync>d__.<>4__this = this;
			<WriteRawWithCharCheckingAsync>d__.chars = chars;
			<WriteRawWithCharCheckingAsync>d__.index = index;
			<WriteRawWithCharCheckingAsync>d__.count = count;
			<WriteRawWithCharCheckingAsync>d__.<>1__state = -1;
			<WriteRawWithCharCheckingAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteRawWithCharCheckingAsync>d__132>(ref <WriteRawWithCharCheckingAsync>d__);
			return <WriteRawWithCharCheckingAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0009545C File Offset: 0x0009405C
		protected Task WriteRawWithCharCheckingAsync(string text)
		{
			XmlUtf8RawTextWriter.<WriteRawWithCharCheckingAsync>d__133 <WriteRawWithCharCheckingAsync>d__;
			<WriteRawWithCharCheckingAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteRawWithCharCheckingAsync>d__.<>4__this = this;
			<WriteRawWithCharCheckingAsync>d__.text = text;
			<WriteRawWithCharCheckingAsync>d__.<>1__state = -1;
			<WriteRawWithCharCheckingAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteRawWithCharCheckingAsync>d__133>(ref <WriteRawWithCharCheckingAsync>d__);
			return <WriteRawWithCharCheckingAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x000954A8 File Offset: 0x000940A8
		protected unsafe int WriteCommentOrPiNoFlush(string text, int index, int count, int stopChar, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				return -1;
			}
			char* ptr;
			if (text == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* pinnableReference = text.GetPinnableReference())
				{
					ptr = pinnableReference;
				}
			}
			char* ptr2 = ptr;
			char* ptr3 = ptr2 + index;
			byte[] array;
			byte* ptr4;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr4 = null;
			}
			else
			{
				ptr4 = &array[0];
			}
			char* ptr5 = ptr3;
			char* ptr6 = ptr5;
			char* ptr7 = ptr3 + count;
			byte* ptr8 = ptr4 + this._bufPos;
			int num = 0;
			for (;;)
			{
				byte* ptr9 = ptr8 + (long)(ptr7 - ptr5);
				if (ptr9 != ptr4 + this._bufLen)
				{
					ptr9 = ptr4 + this._bufLen;
				}
				while (ptr8 < ptr9 && this._xmlCharType.IsTextChar((char)(num = (int)(*ptr5))) && num != stopChar && num <= 127)
				{
					*ptr8 = (byte)num;
					ptr8++;
					ptr5++;
				}
				if (ptr5 >= ptr7)
				{
					goto IL_2AF;
				}
				if (ptr8 >= ptr9)
				{
					break;
				}
				if (num <= 45)
				{
					switch (num)
					{
					case 9:
						goto IL_235;
					case 10:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_25;
						}
						*ptr8 = (byte)num;
						ptr8++;
						goto IL_2A4;
					case 11:
					case 12:
						break;
					case 13:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_22;
						}
						*ptr8 = (byte)num;
						ptr8++;
						goto IL_2A4;
					default:
						if (num == 38)
						{
							goto IL_235;
						}
						if (num == 45)
						{
							*ptr8 = 45;
							ptr8++;
							if (num == stopChar && (ptr5 + 1 == ptr7 || ptr5[1] == '-'))
							{
								*ptr8 = 32;
								ptr8++;
								goto IL_2A4;
							}
							goto IL_2A4;
						}
						break;
					}
				}
				else
				{
					if (num == 60)
					{
						goto IL_235;
					}
					if (num != 63)
					{
						if (num == 93)
						{
							*ptr8 = 93;
							ptr8++;
							goto IL_2A4;
						}
					}
					else
					{
						*ptr8 = 63;
						ptr8++;
						if (num == stopChar && ptr5 + 1 < ptr7 && ptr5[1] == '>')
						{
							*ptr8 = 32;
							ptr8++;
							goto IL_2A4;
						}
						goto IL_2A4;
					}
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr8 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr5, ptr7, ptr8);
					ptr5 += 2;
					continue;
				}
				if (num <= 127 || num >= 65534)
				{
					ptr8 = this.InvalidXmlChar(num, ptr8, false);
					ptr5++;
					continue;
				}
				ptr8 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr8);
				ptr5++;
				continue;
				IL_2A4:
				ptr5++;
				continue;
				IL_235:
				*ptr8 = (byte)num;
				ptr8++;
				goto IL_2A4;
			}
			this._bufPos = (int)((long)(ptr8 - ptr4));
			return (int)((long)(ptr5 - ptr6));
			Block_22:
			if (ptr5 + 1 < ptr7 && ptr5[1] == '\n')
			{
				ptr5++;
			}
			this._bufPos = (int)((long)(ptr8 - ptr4));
			needWriteNewLine = true;
			return (int)((long)(ptr5 - ptr6));
			Block_25:
			this._bufPos = (int)((long)(ptr8 - ptr4));
			needWriteNewLine = true;
			return (int)((long)(ptr5 - ptr6));
			IL_2AF:
			this._bufPos = (int)((long)(ptr8 - ptr4));
			array = null;
			return -1;
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00095778 File Offset: 0x00094378
		protected Task WriteCommentOrPiAsync(string text, int stopChar)
		{
			XmlUtf8RawTextWriter.<WriteCommentOrPiAsync>d__135 <WriteCommentOrPiAsync>d__;
			<WriteCommentOrPiAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCommentOrPiAsync>d__.<>4__this = this;
			<WriteCommentOrPiAsync>d__.text = text;
			<WriteCommentOrPiAsync>d__.stopChar = stopChar;
			<WriteCommentOrPiAsync>d__.<>1__state = -1;
			<WriteCommentOrPiAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteCommentOrPiAsync>d__135>(ref <WriteCommentOrPiAsync>d__);
			return <WriteCommentOrPiAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x000957CC File Offset: 0x000943CC
		protected unsafe int WriteCDataSectionNoFlush(string text, int index, int count, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				return -1;
			}
			char* ptr;
			if (text == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* pinnableReference = text.GetPinnableReference())
				{
					ptr = pinnableReference;
				}
			}
			char* ptr2 = ptr;
			char* ptr3 = ptr2 + index;
			byte[] array;
			byte* ptr4;
			if ((array = this._bufBytes) == null || array.Length == 0)
			{
				ptr4 = null;
			}
			else
			{
				ptr4 = &array[0];
			}
			char* ptr5 = ptr3;
			char* ptr6 = ptr3 + count;
			char* ptr7 = ptr5;
			byte* ptr8 = ptr4 + this._bufPos;
			int num = 0;
			for (;;)
			{
				byte* ptr9 = ptr8 + (long)(ptr6 - ptr5);
				if (ptr9 != ptr4 + this._bufLen)
				{
					ptr9 = ptr4 + this._bufLen;
				}
				while (ptr8 < ptr9 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*ptr5))) && num != 93 && num <= 127)
				{
					*ptr8 = (byte)num;
					ptr8++;
					ptr5++;
				}
				if (ptr5 >= ptr6)
				{
					goto IL_28D;
				}
				if (ptr8 >= ptr9)
				{
					break;
				}
				if (num <= 39)
				{
					switch (num)
					{
					case 9:
						goto IL_213;
					case 10:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_23;
						}
						*ptr8 = (byte)num;
						ptr8++;
						goto IL_282;
					case 11:
					case 12:
						break;
					case 13:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_20;
						}
						*ptr8 = (byte)num;
						ptr8++;
						goto IL_282;
					default:
						if (num == 34 || num - 38 <= 1)
						{
							goto IL_213;
						}
						break;
					}
				}
				else
				{
					if (num == 60)
					{
						goto IL_213;
					}
					if (num == 62)
					{
						if (this._hadDoubleBracket && ptr8[-1] == 93)
						{
							ptr8 = XmlUtf8RawTextWriter.RawEndCData(ptr8);
							ptr8 = XmlUtf8RawTextWriter.RawStartCData(ptr8);
						}
						*ptr8 = 62;
						ptr8++;
						goto IL_282;
					}
					if (num == 93)
					{
						if (ptr8[-1] == 93)
						{
							this._hadDoubleBracket = true;
						}
						else
						{
							this._hadDoubleBracket = false;
						}
						*ptr8 = 93;
						ptr8++;
						goto IL_282;
					}
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr8 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr5, ptr6, ptr8);
					ptr5 += 2;
					continue;
				}
				if (num <= 127 || num >= 65534)
				{
					ptr8 = this.InvalidXmlChar(num, ptr8, false);
					ptr5++;
					continue;
				}
				ptr8 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr8);
				ptr5++;
				continue;
				IL_282:
				ptr5++;
				continue;
				IL_213:
				*ptr8 = (byte)num;
				ptr8++;
				goto IL_282;
			}
			this._bufPos = (int)((long)(ptr8 - ptr4));
			return (int)((long)(ptr5 - ptr7));
			Block_20:
			if (ptr5 + 1 < ptr6 && ptr5[1] == '\n')
			{
				ptr5++;
			}
			this._bufPos = (int)((long)(ptr8 - ptr4));
			needWriteNewLine = true;
			return (int)((long)(ptr5 - ptr7));
			Block_23:
			this._bufPos = (int)((long)(ptr8 - ptr4));
			needWriteNewLine = true;
			return (int)((long)(ptr5 - ptr7));
			IL_28D:
			this._bufPos = (int)((long)(ptr8 - ptr4));
			array = null;
			return -1;
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00095A78 File Offset: 0x00094678
		protected Task WriteCDataSectionAsync(string text)
		{
			XmlUtf8RawTextWriter.<WriteCDataSectionAsync>d__137 <WriteCDataSectionAsync>d__;
			<WriteCDataSectionAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCDataSectionAsync>d__.<>4__this = this;
			<WriteCDataSectionAsync>d__.text = text;
			<WriteCDataSectionAsync>d__.<>1__state = -1;
			<WriteCDataSectionAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriter.<WriteCDataSectionAsync>d__137>(ref <WriteCDataSectionAsync>d__);
			return <WriteCDataSectionAsync>d__.<>t__builder.Task;
		}

		// Token: 0x040003A0 RID: 928
		private readonly bool _useAsync;

		// Token: 0x040003A1 RID: 929
		protected byte[] _bufBytes;

		// Token: 0x040003A2 RID: 930
		protected Stream _stream;

		// Token: 0x040003A3 RID: 931
		protected Encoding _encoding;

		// Token: 0x040003A4 RID: 932
		protected XmlCharType _xmlCharType = XmlCharType.Instance;

		// Token: 0x040003A5 RID: 933
		protected int _bufPos = 1;

		// Token: 0x040003A6 RID: 934
		protected int _textPos = 1;

		// Token: 0x040003A7 RID: 935
		protected int _contentPos;

		// Token: 0x040003A8 RID: 936
		protected int _cdataPos;

		// Token: 0x040003A9 RID: 937
		protected int _attrEndPos;

		// Token: 0x040003AA RID: 938
		protected int _bufLen = 6144;

		// Token: 0x040003AB RID: 939
		protected bool _writeToNull;

		// Token: 0x040003AC RID: 940
		protected bool _hadDoubleBracket;

		// Token: 0x040003AD RID: 941
		protected bool _inAttributeValue;

		// Token: 0x040003AE RID: 942
		protected NewLineHandling _newLineHandling;

		// Token: 0x040003AF RID: 943
		protected bool _closeOutput;

		// Token: 0x040003B0 RID: 944
		protected bool _omitXmlDeclaration;

		// Token: 0x040003B1 RID: 945
		protected string _newLineChars;

		// Token: 0x040003B2 RID: 946
		protected bool _checkCharacters;

		// Token: 0x040003B3 RID: 947
		protected XmlStandalone _standalone;

		// Token: 0x040003B4 RID: 948
		protected XmlOutputMethod _outputMethod;

		// Token: 0x040003B5 RID: 949
		protected bool _autoXmlDeclaration;

		// Token: 0x040003B6 RID: 950
		protected bool _mergeCDataSections;
	}
}
