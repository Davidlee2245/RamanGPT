using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000093 RID: 147
	internal class XmlEncodedRawTextWriter : XmlRawWriter
	{
		// Token: 0x06000930 RID: 2352 RVA: 0x00088E8C File Offset: 0x00087A8C
		protected XmlEncodedRawTextWriter(XmlWriterSettings settings)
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

		// Token: 0x06000931 RID: 2353 RVA: 0x00088F54 File Offset: 0x00087B54
		public XmlEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings) : this(settings)
		{
			this._writer = writer;
			this._encoding = writer.Encoding;
			if (settings.Async)
			{
				this._bufLen = 65536;
			}
			this._bufChars = new char[this._bufLen + 32];
			if (settings.AutoXmlDeclaration)
			{
				this.WriteXmlDeclaration(this._standalone);
				this._autoXmlDeclaration = true;
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x00088FC0 File Offset: 0x00087BC0
		public XmlEncodedRawTextWriter(Stream stream, XmlWriterSettings settings) : this(settings)
		{
			this._stream = stream;
			this._encoding = settings.Encoding;
			if (settings.Async)
			{
				this._bufLen = 65536;
			}
			this._bufChars = new char[this._bufLen + 32];
			this._bufBytes = new byte[this._bufChars.Length];
			this._bufBytesUsed = 0;
			this._trackTextContent = true;
			this._inTextContent = false;
			this._lastMarkPos = 0;
			this._textContentMarks = new int[64];
			this._textContentMarks[0] = 1;
			this._charEntityFallback = new CharEntityEncoderFallback();
			ReadOnlySpan<byte> preamble = this._encoding.Preamble;
			this._encoding = Encoding.GetEncoding(settings.Encoding.CodePage, this._charEntityFallback, settings.Encoding.DecoderFallback);
			this._encoder = this._encoding.GetEncoder();
			if ((!stream.CanSeek || stream.Position == 0L) && preamble.Length != 0)
			{
				this._stream.Write(preamble);
			}
			if (settings.AutoXmlDeclaration)
			{
				this.WriteXmlDeclaration(this._standalone);
				this._autoXmlDeclaration = true;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x000890E4 File Offset: 0x00087CE4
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

		// Token: 0x06000934 RID: 2356 RVA: 0x00089174 File Offset: 0x00087D74
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			if (!this._omitXmlDeclaration && !this._autoXmlDeclaration)
			{
				if (this._trackTextContent && this._inTextContent)
				{
					this.ChangeTextContentMark(false);
				}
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

		// Token: 0x06000935 RID: 2357 RVA: 0x00089217 File Offset: 0x00087E17
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			if (!this._omitXmlDeclaration && !this._autoXmlDeclaration)
			{
				this.WriteProcessingInstruction("xml", xmldecl);
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00089238 File Offset: 0x00087E38
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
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
				char[] bufChars = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 34;
			}
			else if (sysid != null)
			{
				this.RawText(" SYSTEM \"");
				this.RawText(sysid);
				char[] bufChars2 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars2[bufPos] = 34;
			}
			else
			{
				char[] bufChars3 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars3[bufPos] = 32;
			}
			if (subset != null)
			{
				char[] bufChars4 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars4[bufPos] = 91;
				this.RawText(subset);
				char[] bufChars5 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars5[bufPos] = 93;
			}
			char[] bufChars6 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars6[bufPos] = 62;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0008935C File Offset: 0x00087F5C
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 60;
			if (prefix != null && prefix.Length != 0)
			{
				this.RawText(prefix);
				char[] bufChars2 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars2[bufPos] = 58;
			}
			this.RawText(localName);
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x000893DC File Offset: 0x00087FDC
		internal override void StartElementContent()
		{
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 62;
			this._contentPos = this._bufPos;
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00089410 File Offset: 0x00088010
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int bufPos;
			if (this._contentPos != this._bufPos)
			{
				char[] bufChars = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 60;
				char[] bufChars2 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars2[bufPos] = 47;
				if (prefix != null && prefix.Length != 0)
				{
					this.RawText(prefix);
					char[] bufChars3 = this._bufChars;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufChars3[bufPos] = 58;
				}
				this.RawText(localName);
				char[] bufChars4 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars4[bufPos] = 62;
				return;
			}
			this._bufPos--;
			char[] bufChars5 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars5[bufPos] = 32;
			char[] bufChars6 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars6[bufPos] = 47;
			char[] bufChars7 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars7[bufPos] = 62;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00089524 File Offset: 0x00088124
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 60;
			char[] bufChars2 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars2[bufPos] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				this.RawText(prefix);
				char[] bufChars3 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars3[bufPos] = 58;
			}
			this.RawText(localName);
			char[] bufChars4 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars4[bufPos] = 62;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x000895CC File Offset: 0x000881CC
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int bufPos;
			if (this._attrEndPos == this._bufPos)
			{
				char[] bufChars = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 32;
			}
			if (prefix != null && prefix.Length > 0)
			{
				this.RawText(prefix);
				char[] bufChars2 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars2[bufPos] = 58;
			}
			this.RawText(localName);
			char[] bufChars3 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars3[bufPos] = 61;
			char[] bufChars4 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars4[bufPos] = 34;
			this._inAttributeValue = true;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00089688 File Offset: 0x00088288
		public override void WriteEndAttribute()
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 34;
			this._inAttributeValue = false;
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x000896D9 File Offset: 0x000882D9
		internal override void WriteNamespaceDeclaration(string prefix, string namespaceName)
		{
			this.WriteStartNamespaceDeclaration(prefix);
			this.WriteString(namespaceName);
			this.WriteEndNamespaceDeclaration();
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x000896F0 File Offset: 0x000882F0
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			if (prefix.Length == 0)
			{
				this.RawText(" xmlns=\"");
			}
			else
			{
				this.RawText(" xmlns:");
				this.RawText(prefix);
				char[] bufChars = this._bufChars;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 61;
				char[] bufChars2 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars2[bufPos] = 34;
			}
			this._inAttributeValue = true;
			if (this._trackTextContent && !this._inTextContent)
			{
				this.ChangeTextContentMark(true);
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00089790 File Offset: 0x00088390
		internal override void WriteEndNamespaceDeclaration()
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			this._inAttributeValue = false;
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 34;
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x000897E4 File Offset: 0x000883E4
		public override void WriteCData(string text)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int bufPos;
			if (this._mergeCDataSections && this._bufPos == this._cdataPos)
			{
				this._bufPos -= 3;
			}
			else
			{
				char[] bufChars = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 60;
				char[] bufChars2 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars2[bufPos] = 33;
				char[] bufChars3 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars3[bufPos] = 91;
				char[] bufChars4 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars4[bufPos] = 67;
				char[] bufChars5 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars5[bufPos] = 68;
				char[] bufChars6 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars6[bufPos] = 65;
				char[] bufChars7 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars7[bufPos] = 84;
				char[] bufChars8 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars8[bufPos] = 65;
				char[] bufChars9 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars9[bufPos] = 91;
			}
			this.WriteCDataSection(text);
			char[] bufChars10 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars10[bufPos] = 93;
			char[] bufChars11 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars11[bufPos] = 93;
			char[] bufChars12 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars12[bufPos] = 62;
			this._textPos = this._bufPos;
			this._cdataPos = this._bufPos;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00089988 File Offset: 0x00088588
		public override void WriteComment(string text)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 60;
			char[] bufChars2 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars2[bufPos] = 33;
			char[] bufChars3 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars3[bufPos] = 45;
			char[] bufChars4 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars4[bufPos] = 45;
			this.WriteCommentOrPi(text, 45);
			char[] bufChars5 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars5[bufPos] = 45;
			char[] bufChars6 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars6[bufPos] = 45;
			char[] bufChars7 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars7[bufPos] = 62;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00089A6C File Offset: 0x0008866C
		public override void WriteProcessingInstruction(string name, string text)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 60;
			char[] bufChars2 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars2[bufPos] = 63;
			this.RawText(name);
			if (text.Length > 0)
			{
				char[] bufChars3 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars3[bufPos] = 32;
				this.WriteCommentOrPi(text, 63);
			}
			char[] bufChars4 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars4[bufPos] = 63;
			char[] bufChars5 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars5[bufPos] = 62;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00089B2C File Offset: 0x0008872C
		public override void WriteEntityRef(string name)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 38;
			this.RawText(name);
			char[] bufChars2 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars2[bufPos] = 59;
			if (this._bufPos > this._bufLen)
			{
				this.FlushBuffer();
			}
			this._textPos = this._bufPos;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00089BAC File Offset: 0x000887AC
		public override void WriteCharEntity(char ch)
		{
			int num = (int)ch;
			string s = num.ToString("X", NumberFormatInfo.InvariantInfo);
			if (this._checkCharacters && !this._xmlCharType.IsCharData(ch))
			{
				throw XmlConvert.CreateInvalidCharException(ch, '\0');
			}
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			num = this._bufPos;
			this._bufPos = num + 1;
			bufChars[num] = 38;
			char[] bufChars2 = this._bufChars;
			num = this._bufPos;
			this._bufPos = num + 1;
			bufChars2[num] = 35;
			char[] bufChars3 = this._bufChars;
			num = this._bufPos;
			this._bufPos = num + 1;
			bufChars3[num] = 120;
			this.RawText(s);
			char[] bufChars4 = this._bufChars;
			num = this._bufPos;
			this._bufPos = num + 1;
			bufChars4[num] = 59;
			if (this._bufPos > this._bufLen)
			{
				this.FlushBuffer();
			}
			this._textPos = this._bufPos;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x00089C94 File Offset: 0x00088894
		public unsafe override void WriteWhitespace(string ws)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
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

		// Token: 0x06000947 RID: 2375 RVA: 0x00089CF4 File Offset: 0x000888F4
		public unsafe override void WriteString(string text)
		{
			if (this._trackTextContent && !this._inTextContent)
			{
				this.ChangeTextContentMark(true);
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

		// Token: 0x06000948 RID: 2376 RVA: 0x00089D54 File Offset: 0x00088954
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int num = XmlCharType.CombineSurrogateChar((int)lowChar, (int)highChar);
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 38;
			char[] bufChars2 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars2[bufPos] = 35;
			char[] bufChars3 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars3[bufPos] = 120;
			this.RawText(num.ToString("X", NumberFormatInfo.InvariantInfo));
			char[] bufChars4 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars4[bufPos] = 59;
			this._textPos = this._bufPos;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x000877B8 File Offset: 0x000863B8
		public unsafe override void WriteChars(char[] buffer, int index, int count)
		{
			if (this._trackTextContent && !this._inTextContent)
			{
				this.ChangeTextContentMark(true);
			}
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

		// Token: 0x0600094A RID: 2378 RVA: 0x00089E0C File Offset: 0x00088A0C
		public unsafe override void WriteRaw(char[] buffer, int index, int count)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			fixed (char* ptr = &buffer[index])
			{
				char* ptr2 = ptr;
				this.WriteRawWithCharChecking(ptr2, ptr2 + count);
			}
			this._textPos = this._bufPos;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00089E58 File Offset: 0x00088A58
		public unsafe override void WriteRaw(string data)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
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

		// Token: 0x0600094C RID: 2380 RVA: 0x00089EB0 File Offset: 0x00088AB0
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
						goto IL_7D;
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
				if (this._writer != null)
				{
					try
					{
						this._writer.Flush();
					}
					finally
					{
						try
						{
							if (this._closeOutput)
							{
								this._writer.Dispose();
							}
						}
						finally
						{
							this._writer = null;
						}
					}
				}
				IL_7D:;
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00089F7C File Offset: 0x00088B7C
		public override void Flush()
		{
			this.FlushBuffer();
			this.FlushEncoder();
			if (this._stream != null)
			{
				this._stream.Flush();
				return;
			}
			if (this._writer != null)
			{
				this._writer.Flush();
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00089FB4 File Offset: 0x00088BB4
		protected virtual void FlushBuffer()
		{
			try
			{
				if (!this._writeToNull)
				{
					if (this._stream != null)
					{
						if (this._trackTextContent)
						{
							this._charEntityFallback.Reset(this._textContentMarks, this._lastMarkPos);
							if ((this._lastMarkPos & 1) != 0)
							{
								this._textContentMarks[1] = 1;
								this._lastMarkPos = 1;
							}
							else
							{
								this._lastMarkPos = 0;
							}
						}
						this.EncodeChars(1, this._bufPos, true);
					}
					else if (this._bufPos - 1 > 0)
					{
						this._writer.Write(this._bufChars, 1, this._bufPos - 1);
					}
				}
			}
			catch
			{
				this._writeToNull = true;
				throw;
			}
			finally
			{
				this._bufChars[0] = this._bufChars[this._bufPos - 1];
				this._textPos = ((this._textPos == this._bufPos) ? 1 : 0);
				this._attrEndPos = ((this._attrEndPos == this._bufPos) ? 1 : 0);
				this._contentPos = 0;
				this._cdataPos = 0;
				this._bufPos = 1;
			}
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0008A0D0 File Offset: 0x00088CD0
		private void EncodeChars(int startOffset, int endOffset, bool writeAllToStream)
		{
			while (startOffset < endOffset)
			{
				if (this._charEntityFallback != null)
				{
					this._charEntityFallback.StartOffset = startOffset;
				}
				int num;
				int num2;
				bool flag;
				this._encoder.Convert(this._bufChars, startOffset, endOffset - startOffset, this._bufBytes, this._bufBytesUsed, this._bufBytes.Length - this._bufBytesUsed, false, out num, out num2, out flag);
				startOffset += num;
				this._bufBytesUsed += num2;
				if (this._bufBytesUsed >= this._bufBytes.Length - 16)
				{
					this._stream.Write(this._bufBytes, 0, this._bufBytesUsed);
					this._bufBytesUsed = 0;
				}
			}
			if (writeAllToStream && this._bufBytesUsed > 0)
			{
				this._stream.Write(this._bufBytes, 0, this._bufBytesUsed);
				this._bufBytesUsed = 0;
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0008A1A4 File Offset: 0x00088DA4
		private void FlushEncoder()
		{
			if (this._stream != null)
			{
				int num;
				int num2;
				bool flag;
				this._encoder.Convert(this._bufChars, 1, 0, this._bufBytes, 0, this._bufBytes.Length, true, out num, out num2, out flag);
				if (num2 != 0)
				{
					this._stream.Write(this._bufBytes, 0, num2);
				}
			}
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0008A1F8 File Offset: 0x00088DF8
		protected unsafe void WriteAttributeTextBlock(char* pSrc, char* pSrcEnd)
		{
			char[] array;
			char* ptr;
			if ((array = this._bufChars) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			char* ptr2 = ptr + this._bufPos;
			int num = 0;
			for (;;)
			{
				char* ptr3 = ptr2 + (long)(pSrcEnd - pSrc) * 2L / 2L;
				if (ptr3 != ptr + this._bufLen)
				{
					ptr3 = ptr + this._bufLen;
				}
				while (ptr2 < ptr3 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*pSrc))))
				{
					*ptr2 = (char)num;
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
								*ptr2 = (char)num;
								ptr2++;
								goto IL_1CD;
							}
							ptr2 = XmlEncodedRawTextWriter.TabEntity(ptr2);
							goto IL_1CD;
						case 10:
							if (this._newLineHandling == NewLineHandling.None)
							{
								*ptr2 = (char)num;
								ptr2++;
								goto IL_1CD;
							}
							ptr2 = XmlEncodedRawTextWriter.LineFeedEntity(ptr2);
							goto IL_1CD;
						case 11:
						case 12:
							break;
						case 13:
							if (this._newLineHandling == NewLineHandling.None)
							{
								*ptr2 = (char)num;
								ptr2++;
								goto IL_1CD;
							}
							ptr2 = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr2);
							goto IL_1CD;
						default:
							if (num == 34)
							{
								ptr2 = XmlEncodedRawTextWriter.QuoteEntity(ptr2);
								goto IL_1CD;
							}
							if (num == 38)
							{
								ptr2 = XmlEncodedRawTextWriter.AmpEntity(ptr2);
								goto IL_1CD;
							}
							break;
						}
					}
					else
					{
						if (num == 39)
						{
							*ptr2 = (char)num;
							ptr2++;
							goto IL_1CD;
						}
						if (num == 60)
						{
							ptr2 = XmlEncodedRawTextWriter.LtEntity(ptr2);
							goto IL_1CD;
						}
						if (num == 62)
						{
							ptr2 = XmlEncodedRawTextWriter.GtEntity(ptr2);
							goto IL_1CD;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr2 = XmlEncodedRawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr2);
						pSrc += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr2 = this.InvalidXmlChar(num, ptr2, true);
						pSrc++;
						continue;
					}
					*ptr2 = (char)num;
					ptr2++;
					pSrc++;
					continue;
					IL_1CD:
					pSrc++;
				}
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			array = null;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0008A3EC File Offset: 0x00088FEC
		protected unsafe void WriteElementTextBlock(char* pSrc, char* pSrcEnd)
		{
			char[] array;
			char* ptr;
			if ((array = this._bufChars) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			char* ptr2 = ptr + this._bufPos;
			int num = 0;
			for (;;)
			{
				char* ptr3 = ptr2 + (long)(pSrcEnd - pSrc) * 2L / 2L;
				if (ptr3 != ptr + this._bufLen)
				{
					ptr3 = ptr + this._bufLen;
				}
				while (ptr2 < ptr3 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*pSrc))))
				{
					*ptr2 = (char)num;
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
							goto IL_109;
						case 10:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								ptr2 = this.WriteNewLine(ptr2);
								goto IL_1D9;
							}
							*ptr2 = (char)num;
							ptr2++;
							goto IL_1D9;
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
								goto IL_1D9;
							case NewLineHandling.Entitize:
								ptr2 = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr2);
								goto IL_1D9;
							case NewLineHandling.None:
								*ptr2 = (char)num;
								ptr2++;
								goto IL_1D9;
							default:
								goto IL_1D9;
							}
							break;
						default:
							if (num == 34)
							{
								goto IL_109;
							}
							if (num == 38)
							{
								ptr2 = XmlEncodedRawTextWriter.AmpEntity(ptr2);
								goto IL_1D9;
							}
							break;
						}
					}
					else
					{
						if (num == 39)
						{
							goto IL_109;
						}
						if (num == 60)
						{
							ptr2 = XmlEncodedRawTextWriter.LtEntity(ptr2);
							goto IL_1D9;
						}
						if (num == 62)
						{
							ptr2 = XmlEncodedRawTextWriter.GtEntity(ptr2);
							goto IL_1D9;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr2 = XmlEncodedRawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr2);
						pSrc += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr2 = this.InvalidXmlChar(num, ptr2, true);
						pSrc++;
						continue;
					}
					*ptr2 = (char)num;
					ptr2++;
					pSrc++;
					continue;
					IL_1D9:
					pSrc++;
					continue;
					IL_109:
					*ptr2 = (char)num;
					ptr2++;
					goto IL_1D9;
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

		// Token: 0x06000953 RID: 2387 RVA: 0x0008A600 File Offset: 0x00089200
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

		// Token: 0x06000954 RID: 2388 RVA: 0x0008A634 File Offset: 0x00089234
		protected unsafe void RawText(char* pSrcBegin, char* pSrcEnd)
		{
			char[] array;
			char* ptr;
			if ((array = this._bufChars) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			char* ptr2 = ptr + this._bufPos;
			char* ptr3 = pSrcBegin;
			int num = 0;
			for (;;)
			{
				char* ptr4 = ptr2 + (long)(pSrcEnd - ptr3) * 2L / 2L;
				if (ptr4 != ptr + this._bufLen)
				{
					ptr4 = ptr + this._bufLen;
				}
				while (ptr2 < ptr4 && (num = (int)(*ptr3)) < 55296)
				{
					ptr3++;
					*ptr2 = (char)num;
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
					ptr2 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr3, pSrcEnd, ptr2);
					ptr3 += 2;
				}
				else if (num <= 127 || num >= 65534)
				{
					ptr2 = this.InvalidXmlChar(num, ptr2, false);
					ptr3++;
				}
				else
				{
					*ptr2 = (char)num;
					ptr2++;
					ptr3++;
				}
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			array = null;
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0008A740 File Offset: 0x00089340
		protected unsafe void WriteRawWithCharChecking(char* pSrcBegin, char* pSrcEnd)
		{
			char[] array;
			char* ptr;
			if ((array = this._bufChars) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			char* ptr2 = pSrcBegin;
			char* ptr3 = ptr + this._bufPos;
			int num = 0;
			for (;;)
			{
				char* ptr4 = ptr3 + (long)(pSrcEnd - ptr2) * 2L / 2L;
				if (ptr4 != ptr + this._bufLen)
				{
					ptr4 = ptr + this._bufLen;
				}
				while (ptr3 < ptr4 && this._xmlCharType.IsTextChar((char)(num = (int)(*ptr2))))
				{
					*ptr3 = (char)num;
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
							goto IL_DC;
						case 10:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								ptr3 = this.WriteNewLine(ptr3);
								goto IL_189;
							}
							*ptr3 = (char)num;
							ptr3++;
							goto IL_189;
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
								goto IL_189;
							}
							*ptr3 = (char)num;
							ptr3++;
							goto IL_189;
						default:
							if (num == 38)
							{
								goto IL_DC;
							}
							break;
						}
					}
					else if (num == 60 || num == 93)
					{
						goto IL_DC;
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr3 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr2, pSrcEnd, ptr3);
						ptr2 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr3 = this.InvalidXmlChar(num, ptr3, false);
						ptr2++;
						continue;
					}
					*ptr3 = (char)num;
					ptr3++;
					ptr2++;
					continue;
					IL_189:
					ptr2++;
					continue;
					IL_DC:
					*ptr3 = (char)num;
					ptr3++;
					goto IL_189;
				}
				this._bufPos = (int)((long)(ptr3 - ptr));
				this.FlushBuffer();
				ptr3 = ptr + 1;
			}
			this._bufPos = (int)((long)(ptr3 - ptr));
			array = null;
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0008A8F0 File Offset: 0x000894F0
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
			char[] array;
			char* ptr4;
			if ((array = this._bufChars) == null || array.Length == 0)
			{
				ptr4 = null;
			}
			else
			{
				ptr4 = &array[0];
			}
			char* ptr5 = ptr3;
			char* ptr6 = ptr3 + text.Length;
			char* ptr7 = ptr4 + this._bufPos;
			int num = 0;
			for (;;)
			{
				char* ptr8 = ptr7 + (long)(ptr6 - ptr5) * 2L / 2L;
				if (ptr8 != ptr4 + this._bufLen)
				{
					ptr8 = ptr4 + this._bufLen;
				}
				while (ptr7 < ptr8 && this._xmlCharType.IsTextChar((char)(num = (int)(*ptr5))) && num != stopChar)
				{
					*ptr7 = (char)num;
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
							goto IL_22C;
						case 10:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								ptr7 = this.WriteNewLine(ptr7);
								goto IL_29C;
							}
							*ptr7 = (char)num;
							ptr7++;
							goto IL_29C;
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
								goto IL_29C;
							}
							*ptr7 = (char)num;
							ptr7++;
							goto IL_29C;
						default:
							if (num == 38)
							{
								goto IL_22C;
							}
							if (num == 45)
							{
								*ptr7 = '-';
								ptr7++;
								if (num == stopChar && (ptr5 + 1 == ptr6 || ptr5[1] == '-'))
								{
									*ptr7 = ' ';
									ptr7++;
									goto IL_29C;
								}
								goto IL_29C;
							}
							break;
						}
					}
					else
					{
						if (num == 60)
						{
							goto IL_22C;
						}
						if (num != 63)
						{
							if (num == 93)
							{
								*ptr7 = ']';
								ptr7++;
								goto IL_29C;
							}
						}
						else
						{
							*ptr7 = '?';
							ptr7++;
							if (num == stopChar && ptr5 + 1 < ptr6 && ptr5[1] == '>')
							{
								*ptr7 = ' ';
								ptr7++;
								goto IL_29C;
							}
							goto IL_29C;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr7 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr5, ptr6, ptr7);
						ptr5 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr7 = this.InvalidXmlChar(num, ptr7, false);
						ptr5++;
						continue;
					}
					*ptr7 = (char)num;
					ptr7++;
					ptr5++;
					continue;
					IL_29C:
					ptr5++;
					continue;
					IL_22C:
					*ptr7 = (char)num;
					ptr7++;
					goto IL_29C;
				}
				this._bufPos = (int)((long)(ptr7 - ptr4));
				this.FlushBuffer();
				ptr7 = ptr4 + 1;
			}
			this._bufPos = (int)((long)(ptr7 - ptr4));
			array = null;
			char* ptr2 = null;
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0008ABB8 File Offset: 0x000897B8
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
			char[] array;
			char* ptr4;
			if ((array = this._bufChars) == null || array.Length == 0)
			{
				ptr4 = null;
			}
			else
			{
				ptr4 = &array[0];
			}
			char* ptr5 = ptr3;
			char* ptr6 = ptr3 + text.Length;
			char* ptr7 = ptr4 + this._bufPos;
			int num = 0;
			for (;;)
			{
				char* ptr8 = ptr7 + (long)(ptr6 - ptr5) * 2L / 2L;
				if (ptr8 != ptr4 + this._bufLen)
				{
					ptr8 = ptr4 + this._bufLen;
				}
				while (ptr7 < ptr8 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*ptr5))) && num != 93)
				{
					*ptr7 = (char)num;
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
							goto IL_213;
						case 10:
							if (this._newLineHandling == NewLineHandling.Replace)
							{
								ptr7 = this.WriteNewLine(ptr7);
								goto IL_283;
							}
							*ptr7 = (char)num;
							ptr7++;
							goto IL_283;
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
								goto IL_283;
							}
							*ptr7 = (char)num;
							ptr7++;
							goto IL_283;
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
							if (this._hadDoubleBracket && ptr7[-1] == ']')
							{
								ptr7 = XmlEncodedRawTextWriter.RawEndCData(ptr7);
								ptr7 = XmlEncodedRawTextWriter.RawStartCData(ptr7);
							}
							*ptr7 = '>';
							ptr7++;
							goto IL_283;
						}
						if (num == 93)
						{
							if (ptr7[-1] == ']')
							{
								this._hadDoubleBracket = true;
							}
							else
							{
								this._hadDoubleBracket = false;
							}
							*ptr7 = ']';
							ptr7++;
							goto IL_283;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr7 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr5, ptr6, ptr7);
						ptr5 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr7 = this.InvalidXmlChar(num, ptr7, false);
						ptr5++;
						continue;
					}
					*ptr7 = (char)num;
					ptr7++;
					ptr5++;
					continue;
					IL_283:
					ptr5++;
					continue;
					IL_213:
					*ptr7 = (char)num;
					ptr7++;
					goto IL_283;
				}
				this._bufPos = (int)((long)(ptr7 - ptr4));
				this.FlushBuffer();
				ptr7 = ptr4 + 1;
			}
			this._bufPos = (int)((long)(ptr7 - ptr4));
			array = null;
			char* ptr2 = null;
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0008AE68 File Offset: 0x00089A68
		private unsafe static char* EncodeSurrogate(char* pSrc, char* pSrcEnd, char* pDst)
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
				*pDst = (char)num;
				pDst[1] = (char)num2;
				pDst += 2;
				return pDst;
			}
			throw XmlConvert.CreateInvalidSurrogatePairException((char)num2, (char)num);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0008AED2 File Offset: 0x00089AD2
		private unsafe char* InvalidXmlChar(int ch, char* pDst, bool entitize)
		{
			if (this._checkCharacters)
			{
				throw XmlConvert.CreateInvalidCharException((char)ch, '\0');
			}
			if (entitize)
			{
				return XmlEncodedRawTextWriter.CharEntity(pDst, (char)ch);
			}
			*pDst = (char)ch;
			pDst++;
			return pDst;
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0008AEFC File Offset: 0x00089AFC
		internal unsafe void EncodeChar(ref char* pSrc, char* pSrcEnd, ref char* pDst)
		{
			int num = (int)(*pSrc);
			if (XmlCharType.IsSurrogate(num))
			{
				pDst = XmlEncodedRawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, pDst);
				pSrc += (IntPtr)2 * 2;
				return;
			}
			if (num <= 127 || num >= 65534)
			{
				pDst = this.InvalidXmlChar(num, pDst, false);
				pSrc += 2;
				return;
			}
			*pDst = (short)((ushort)num);
			pDst += 2;
			pSrc += 2;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0008AF5C File Offset: 0x00089B5C
		protected void ChangeTextContentMark(bool value)
		{
			this._inTextContent = value;
			if (this._lastMarkPos + 1 == this._textContentMarks.Length)
			{
				this.GrowTextContentMarks();
			}
			int[] textContentMarks = this._textContentMarks;
			int num = this._lastMarkPos + 1;
			this._lastMarkPos = num;
			textContentMarks[num] = this._bufPos;
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0008AFA8 File Offset: 0x00089BA8
		private void GrowTextContentMarks()
		{
			int[] array = new int[this._textContentMarks.Length * 2];
			Array.Copy(this._textContentMarks, array, this._textContentMarks.Length);
			this._textContentMarks = array;
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0008AFE0 File Offset: 0x00089BE0
		protected unsafe char* WriteNewLine(char* pDst)
		{
			char[] bufChars;
			char* ptr;
			if ((bufChars = this._bufChars) == null || bufChars.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &bufChars[0];
			}
			this._bufPos = (int)((long)(pDst - ptr));
			this.RawText(this._newLineChars);
			return ptr + this._bufPos;
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0008B02E File Offset: 0x00089C2E
		protected unsafe static char* LtEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = 'l';
			pDst[2] = 't';
			pDst[3] = ';';
			return pDst + 4;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0008B052 File Offset: 0x00089C52
		protected unsafe static char* GtEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = 'g';
			pDst[2] = 't';
			pDst[3] = ';';
			return pDst + 4;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0008B076 File Offset: 0x00089C76
		protected unsafe static char* AmpEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = 'a';
			pDst[2] = 'm';
			pDst[3] = 'p';
			pDst[4] = ';';
			return pDst + 5;
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0008B0A3 File Offset: 0x00089CA3
		protected unsafe static char* QuoteEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = 'q';
			pDst[2] = 'u';
			pDst[3] = 'o';
			pDst[4] = 't';
			pDst[5] = ';';
			return pDst + 6;
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0008B0D9 File Offset: 0x00089CD9
		protected unsafe static char* TabEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = '#';
			pDst[2] = 'x';
			pDst[3] = '9';
			pDst[4] = ';';
			return pDst + 5;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0008B106 File Offset: 0x00089D06
		protected unsafe static char* LineFeedEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = '#';
			pDst[2] = 'x';
			pDst[3] = 'A';
			pDst[4] = ';';
			return pDst + 5;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0008B133 File Offset: 0x00089D33
		protected unsafe static char* CarriageReturnEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = '#';
			pDst[2] = 'x';
			pDst[3] = 'D';
			pDst[4] = ';';
			return pDst + 5;
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0008B160 File Offset: 0x00089D60
		private unsafe static char* CharEntity(char* pDst, char ch)
		{
			int num = (int)ch;
			string text = num.ToString("X", NumberFormatInfo.InvariantInfo);
			*pDst = '&';
			pDst[1] = '#';
			pDst[2] = 'x';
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
			while ((*(pDst++) = *(ptr4++)) != '\0')
			{
			}
			char* ptr2 = null;
			pDst[-1] = ';';
			return pDst;
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0008B1D4 File Offset: 0x00089DD4
		protected unsafe static char* RawStartCData(char* pDst)
		{
			*pDst = '<';
			pDst[1] = '!';
			pDst[2] = '[';
			pDst[3] = 'C';
			pDst[4] = 'D';
			pDst[5] = 'A';
			pDst[6] = 'T';
			pDst[7] = 'A';
			pDst[8] = '[';
			return pDst + 9;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0008B231 File Offset: 0x00089E31
		protected unsafe static char* RawEndCData(char* pDst)
		{
			*pDst = ']';
			pDst[1] = ']';
			pDst[2] = '>';
			return pDst + 3;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0008B24C File Offset: 0x00089E4C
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

		// Token: 0x06000969 RID: 2409 RVA: 0x0008B38C File Offset: 0x00089F8C
		protected void CheckAsyncCall()
		{
			if (!this._useAsync)
			{
				throw new InvalidOperationException(SR.Xml_WriterAsyncNotSetException);
			}
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0008B3A4 File Offset: 0x00089FA4
		internal override Task WriteXmlDeclarationAsync(XmlStandalone standalone)
		{
			XmlEncodedRawTextWriter.<WriteXmlDeclarationAsync>d__96 <WriteXmlDeclarationAsync>d__;
			<WriteXmlDeclarationAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteXmlDeclarationAsync>d__.<>4__this = this;
			<WriteXmlDeclarationAsync>d__.standalone = standalone;
			<WriteXmlDeclarationAsync>d__.<>1__state = -1;
			<WriteXmlDeclarationAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteXmlDeclarationAsync>d__96>(ref <WriteXmlDeclarationAsync>d__);
			return <WriteXmlDeclarationAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0008B3EF File Offset: 0x00089FEF
		internal override Task WriteXmlDeclarationAsync(string xmldecl)
		{
			this.CheckAsyncCall();
			if (!this._omitXmlDeclaration && !this._autoXmlDeclaration)
			{
				return this.WriteProcessingInstructionAsync("xml", xmldecl);
			}
			return Task.CompletedTask;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0008B41C File Offset: 0x0008A01C
		protected override ValueTask DisposeAsyncCore()
		{
			XmlEncodedRawTextWriter.<DisposeAsyncCore>d__98 <DisposeAsyncCore>d__;
			<DisposeAsyncCore>d__.<>t__builder = AsyncValueTaskMethodBuilder.Create();
			<DisposeAsyncCore>d__.<>4__this = this;
			<DisposeAsyncCore>d__.<>1__state = -1;
			<DisposeAsyncCore>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<DisposeAsyncCore>d__98>(ref <DisposeAsyncCore>d__);
			return <DisposeAsyncCore>d__.<>t__builder.Task;
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0008B460 File Offset: 0x0008A060
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			XmlEncodedRawTextWriter.<WriteDocTypeAsync>d__99 <WriteDocTypeAsync>d__;
			<WriteDocTypeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteDocTypeAsync>d__.<>4__this = this;
			<WriteDocTypeAsync>d__.name = name;
			<WriteDocTypeAsync>d__.pubid = pubid;
			<WriteDocTypeAsync>d__.sysid = sysid;
			<WriteDocTypeAsync>d__.subset = subset;
			<WriteDocTypeAsync>d__.<>1__state = -1;
			<WriteDocTypeAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteDocTypeAsync>d__99>(ref <WriteDocTypeAsync>d__);
			return <WriteDocTypeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0008B4C4 File Offset: 0x0008A0C4
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 60;
			Task task;
			if (prefix != null && prefix.Length != 0)
			{
				task = this.RawTextAsync(prefix, ":", localName, null);
			}
			else
			{
				task = this.RawTextAsync(localName);
			}
			return task.CallVoidFuncWhenFinishAsync(delegate(XmlEncodedRawTextWriter thisRef)
			{
				thisRef.WriteStartElementAsync_SetAttEndPos();
			}, this);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0008B552 File Offset: 0x0008A152
		private void WriteStartElementAsync_SetAttEndPos()
		{
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0008B560 File Offset: 0x0008A160
		internal override Task WriteEndElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int bufPos;
			if (this._contentPos == this._bufPos)
			{
				this._bufPos--;
				char[] bufChars = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 32;
				char[] bufChars2 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars2[bufPos] = 47;
				char[] bufChars3 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars3[bufPos] = 62;
				return Task.CompletedTask;
			}
			char[] bufChars4 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars4[bufPos] = 60;
			char[] bufChars5 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars5[bufPos] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				return this.RawTextAsync(prefix, ":", localName, ">");
			}
			return this.RawTextAsync(localName, ">", null, null);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0008B65C File Offset: 0x0008A25C
		internal override Task WriteFullEndElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 60;
			char[] bufChars2 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars2[bufPos] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				return this.RawTextAsync(prefix, ":", localName, ">");
			}
			return this.RawTextAsync(localName, ">", null, null);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0008B6E8 File Offset: 0x0008A2E8
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			if (this._attrEndPos == this._bufPos)
			{
				char[] bufChars = this._bufChars;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 32;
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
			return task.CallVoidFuncWhenFinishAsync(delegate(XmlEncodedRawTextWriter thisRef)
			{
				thisRef.WriteStartAttribute_SetInAttribute();
			}, this);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0008B788 File Offset: 0x0008A388
		private void WriteStartAttribute_SetInAttribute()
		{
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 61;
			char[] bufChars2 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars2[bufPos] = 34;
			this._inAttributeValue = true;
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0008B7D0 File Offset: 0x0008A3D0
		protected internal override Task WriteEndAttributeAsync()
		{
			this.CheckAsyncCall();
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 34;
			this._inAttributeValue = false;
			this._attrEndPos = this._bufPos;
			return Task.CompletedTask;
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0008B82C File Offset: 0x0008A42C
		internal override Task WriteNamespaceDeclarationAsync(string prefix, string namespaceName)
		{
			XmlEncodedRawTextWriter.<WriteNamespaceDeclarationAsync>d__107 <WriteNamespaceDeclarationAsync>d__;
			<WriteNamespaceDeclarationAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteNamespaceDeclarationAsync>d__.<>4__this = this;
			<WriteNamespaceDeclarationAsync>d__.prefix = prefix;
			<WriteNamespaceDeclarationAsync>d__.namespaceName = namespaceName;
			<WriteNamespaceDeclarationAsync>d__.<>1__state = -1;
			<WriteNamespaceDeclarationAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteNamespaceDeclarationAsync>d__107>(ref <WriteNamespaceDeclarationAsync>d__);
			return <WriteNamespaceDeclarationAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0008B880 File Offset: 0x0008A480
		internal override Task WriteStartNamespaceDeclarationAsync(string prefix)
		{
			XmlEncodedRawTextWriter.<WriteStartNamespaceDeclarationAsync>d__108 <WriteStartNamespaceDeclarationAsync>d__;
			<WriteStartNamespaceDeclarationAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStartNamespaceDeclarationAsync>d__.<>4__this = this;
			<WriteStartNamespaceDeclarationAsync>d__.prefix = prefix;
			<WriteStartNamespaceDeclarationAsync>d__.<>1__state = -1;
			<WriteStartNamespaceDeclarationAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteStartNamespaceDeclarationAsync>d__108>(ref <WriteStartNamespaceDeclarationAsync>d__);
			return <WriteStartNamespaceDeclarationAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0008B8CC File Offset: 0x0008A4CC
		internal override Task WriteEndNamespaceDeclarationAsync()
		{
			this.CheckAsyncCall();
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			this._inAttributeValue = false;
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 34;
			this._attrEndPos = this._bufPos;
			return Task.CompletedTask;
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0008B928 File Offset: 0x0008A528
		public override Task WriteCDataAsync(string text)
		{
			XmlEncodedRawTextWriter.<WriteCDataAsync>d__110 <WriteCDataAsync>d__;
			<WriteCDataAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCDataAsync>d__.<>4__this = this;
			<WriteCDataAsync>d__.text = text;
			<WriteCDataAsync>d__.<>1__state = -1;
			<WriteCDataAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteCDataAsync>d__110>(ref <WriteCDataAsync>d__);
			return <WriteCDataAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0008B974 File Offset: 0x0008A574
		public override Task WriteCommentAsync(string text)
		{
			XmlEncodedRawTextWriter.<WriteCommentAsync>d__111 <WriteCommentAsync>d__;
			<WriteCommentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCommentAsync>d__.<>4__this = this;
			<WriteCommentAsync>d__.text = text;
			<WriteCommentAsync>d__.<>1__state = -1;
			<WriteCommentAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteCommentAsync>d__111>(ref <WriteCommentAsync>d__);
			return <WriteCommentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0008B9C0 File Offset: 0x0008A5C0
		public override Task WriteProcessingInstructionAsync(string name, string text)
		{
			XmlEncodedRawTextWriter.<WriteProcessingInstructionAsync>d__112 <WriteProcessingInstructionAsync>d__;
			<WriteProcessingInstructionAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteProcessingInstructionAsync>d__.<>4__this = this;
			<WriteProcessingInstructionAsync>d__.name = name;
			<WriteProcessingInstructionAsync>d__.text = text;
			<WriteProcessingInstructionAsync>d__.<>1__state = -1;
			<WriteProcessingInstructionAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteProcessingInstructionAsync>d__112>(ref <WriteProcessingInstructionAsync>d__);
			return <WriteProcessingInstructionAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0008BA14 File Offset: 0x0008A614
		public override Task WriteEntityRefAsync(string name)
		{
			XmlEncodedRawTextWriter.<WriteEntityRefAsync>d__113 <WriteEntityRefAsync>d__;
			<WriteEntityRefAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteEntityRefAsync>d__.<>4__this = this;
			<WriteEntityRefAsync>d__.name = name;
			<WriteEntityRefAsync>d__.<>1__state = -1;
			<WriteEntityRefAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteEntityRefAsync>d__113>(ref <WriteEntityRefAsync>d__);
			return <WriteEntityRefAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0008BA60 File Offset: 0x0008A660
		public override Task WriteCharEntityAsync(char ch)
		{
			XmlEncodedRawTextWriter.<WriteCharEntityAsync>d__114 <WriteCharEntityAsync>d__;
			<WriteCharEntityAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCharEntityAsync>d__.<>4__this = this;
			<WriteCharEntityAsync>d__.ch = ch;
			<WriteCharEntityAsync>d__.<>1__state = -1;
			<WriteCharEntityAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteCharEntityAsync>d__114>(ref <WriteCharEntityAsync>d__);
			return <WriteCharEntityAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0008BAAB File Offset: 0x0008A6AB
		public override Task WriteWhitespaceAsync(string ws)
		{
			this.CheckAsyncCall();
			if (this._trackTextContent && this._inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			if (this._inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(ws);
			}
			return this.WriteElementTextBlockAsync(ws);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0008BAE1 File Offset: 0x0008A6E1
		public override Task WriteStringAsync(string text)
		{
			this.CheckAsyncCall();
			if (this._trackTextContent && !this._inTextContent)
			{
				this.ChangeTextContentMark(true);
			}
			if (this._inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(text);
			}
			return this.WriteElementTextBlockAsync(text);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0008BB18 File Offset: 0x0008A718
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			XmlEncodedRawTextWriter.<WriteSurrogateCharEntityAsync>d__117 <WriteSurrogateCharEntityAsync>d__;
			<WriteSurrogateCharEntityAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteSurrogateCharEntityAsync>d__.<>4__this = this;
			<WriteSurrogateCharEntityAsync>d__.lowChar = lowChar;
			<WriteSurrogateCharEntityAsync>d__.highChar = highChar;
			<WriteSurrogateCharEntityAsync>d__.<>1__state = -1;
			<WriteSurrogateCharEntityAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteSurrogateCharEntityAsync>d__117>(ref <WriteSurrogateCharEntityAsync>d__);
			return <WriteSurrogateCharEntityAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0008BB6B File Offset: 0x0008A76B
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			this.CheckAsyncCall();
			if (this._trackTextContent && !this._inTextContent)
			{
				this.ChangeTextContentMark(true);
			}
			if (this._inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(buffer, index, count);
			}
			return this.WriteElementTextBlockAsync(buffer, index, count);
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0008BBA8 File Offset: 0x0008A7A8
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			XmlEncodedRawTextWriter.<WriteRawAsync>d__119 <WriteRawAsync>d__;
			<WriteRawAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteRawAsync>d__.<>4__this = this;
			<WriteRawAsync>d__.buffer = buffer;
			<WriteRawAsync>d__.index = index;
			<WriteRawAsync>d__.count = count;
			<WriteRawAsync>d__.<>1__state = -1;
			<WriteRawAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteRawAsync>d__119>(ref <WriteRawAsync>d__);
			return <WriteRawAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0008BC04 File Offset: 0x0008A804
		public override Task WriteRawAsync(string data)
		{
			XmlEncodedRawTextWriter.<WriteRawAsync>d__120 <WriteRawAsync>d__;
			<WriteRawAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteRawAsync>d__.<>4__this = this;
			<WriteRawAsync>d__.data = data;
			<WriteRawAsync>d__.<>1__state = -1;
			<WriteRawAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteRawAsync>d__120>(ref <WriteRawAsync>d__);
			return <WriteRawAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0008BC50 File Offset: 0x0008A850
		public override Task FlushAsync()
		{
			XmlEncodedRawTextWriter.<FlushAsync>d__121 <FlushAsync>d__;
			<FlushAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FlushAsync>d__.<>4__this = this;
			<FlushAsync>d__.<>1__state = -1;
			<FlushAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<FlushAsync>d__121>(ref <FlushAsync>d__);
			return <FlushAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0008BC94 File Offset: 0x0008A894
		protected virtual Task FlushBufferAsync()
		{
			XmlEncodedRawTextWriter.<FlushBufferAsync>d__122 <FlushBufferAsync>d__;
			<FlushBufferAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FlushBufferAsync>d__.<>4__this = this;
			<FlushBufferAsync>d__.<>1__state = -1;
			<FlushBufferAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<FlushBufferAsync>d__122>(ref <FlushBufferAsync>d__);
			return <FlushBufferAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0008BCD8 File Offset: 0x0008A8D8
		private Task EncodeCharsAsync(int startOffset, int endOffset, bool writeAllToStream)
		{
			XmlEncodedRawTextWriter.<EncodeCharsAsync>d__123 <EncodeCharsAsync>d__;
			<EncodeCharsAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<EncodeCharsAsync>d__.<>4__this = this;
			<EncodeCharsAsync>d__.startOffset = startOffset;
			<EncodeCharsAsync>d__.endOffset = endOffset;
			<EncodeCharsAsync>d__.writeAllToStream = writeAllToStream;
			<EncodeCharsAsync>d__.<>1__state = -1;
			<EncodeCharsAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<EncodeCharsAsync>d__123>(ref <EncodeCharsAsync>d__);
			return <EncodeCharsAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0008BD34 File Offset: 0x0008A934
		private Task FlushEncoderAsync()
		{
			if (this._stream != null)
			{
				int num;
				int num2;
				bool flag;
				this._encoder.Convert(this._bufChars, 1, 0, this._bufBytes, 0, this._bufBytes.Length, true, out num, out num2, out flag);
				if (num2 != 0)
				{
					return this._stream.WriteAsync(this._bufBytes, 0, num2);
				}
			}
			return Task.CompletedTask;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0008BD90 File Offset: 0x0008A990
		protected unsafe int WriteAttributeTextBlockNoFlush(char* pSrc, char* pSrcEnd)
		{
			char* ptr = pSrc;
			char[] array;
			char* ptr2;
			if ((array = this._bufChars) == null || array.Length == 0)
			{
				ptr2 = null;
			}
			else
			{
				ptr2 = &array[0];
			}
			char* ptr3 = ptr2 + this._bufPos;
			int num = 0;
			for (;;)
			{
				char* ptr4 = ptr3 + (long)(pSrcEnd - pSrc) * 2L / 2L;
				if (ptr4 != ptr2 + this._bufLen)
				{
					ptr4 = ptr2 + this._bufLen;
				}
				while (ptr3 < ptr4 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*pSrc))))
				{
					*ptr3 = (char)num;
					ptr3++;
					pSrc++;
				}
				if (pSrc >= pSrcEnd)
				{
					goto IL_1E8;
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
							*ptr3 = (char)num;
							ptr3++;
							goto IL_1DE;
						}
						ptr3 = XmlEncodedRawTextWriter.TabEntity(ptr3);
						goto IL_1DE;
					case 10:
						if (this._newLineHandling == NewLineHandling.None)
						{
							*ptr3 = (char)num;
							ptr3++;
							goto IL_1DE;
						}
						ptr3 = XmlEncodedRawTextWriter.LineFeedEntity(ptr3);
						goto IL_1DE;
					case 11:
					case 12:
						break;
					case 13:
						if (this._newLineHandling == NewLineHandling.None)
						{
							*ptr3 = (char)num;
							ptr3++;
							goto IL_1DE;
						}
						ptr3 = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr3);
						goto IL_1DE;
					default:
						if (num == 34)
						{
							ptr3 = XmlEncodedRawTextWriter.QuoteEntity(ptr3);
							goto IL_1DE;
						}
						if (num == 38)
						{
							ptr3 = XmlEncodedRawTextWriter.AmpEntity(ptr3);
							goto IL_1DE;
						}
						break;
					}
				}
				else
				{
					if (num == 39)
					{
						*ptr3 = (char)num;
						ptr3++;
						goto IL_1DE;
					}
					if (num == 60)
					{
						ptr3 = XmlEncodedRawTextWriter.LtEntity(ptr3);
						goto IL_1DE;
					}
					if (num == 62)
					{
						ptr3 = XmlEncodedRawTextWriter.GtEntity(ptr3);
						goto IL_1DE;
					}
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr3 = XmlEncodedRawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr3);
					pSrc += 2;
					continue;
				}
				if (num <= 127 || num >= 65534)
				{
					ptr3 = this.InvalidXmlChar(num, ptr3, true);
					pSrc++;
					continue;
				}
				*ptr3 = (char)num;
				ptr3++;
				pSrc++;
				continue;
				IL_1DE:
				pSrc++;
			}
			this._bufPos = (int)((long)(ptr3 - ptr2));
			return (int)((long)(pSrc - ptr));
			IL_1E8:
			this._bufPos = (int)((long)(ptr3 - ptr2));
			array = null;
			return -1;
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0008BF98 File Offset: 0x0008AB98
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

		// Token: 0x06000989 RID: 2441 RVA: 0x0008BFC8 File Offset: 0x0008ABC8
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

		// Token: 0x0600098A RID: 2442 RVA: 0x0008C004 File Offset: 0x0008AC04
		protected Task WriteAttributeTextBlockAsync(char[] chars, int index, int count)
		{
			XmlEncodedRawTextWriter.<WriteAttributeTextBlockAsync>d__128 <WriteAttributeTextBlockAsync>d__;
			<WriteAttributeTextBlockAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteAttributeTextBlockAsync>d__.<>4__this = this;
			<WriteAttributeTextBlockAsync>d__.chars = chars;
			<WriteAttributeTextBlockAsync>d__.index = index;
			<WriteAttributeTextBlockAsync>d__.count = count;
			<WriteAttributeTextBlockAsync>d__.<>1__state = -1;
			<WriteAttributeTextBlockAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteAttributeTextBlockAsync>d__128>(ref <WriteAttributeTextBlockAsync>d__);
			return <WriteAttributeTextBlockAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0008C060 File Offset: 0x0008AC60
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

		// Token: 0x0600098C RID: 2444 RVA: 0x0008C0A0 File Offset: 0x0008ACA0
		private Task _WriteAttributeTextBlockAsync(string text, int curIndex, int leftCount)
		{
			XmlEncodedRawTextWriter.<_WriteAttributeTextBlockAsync>d__130 <_WriteAttributeTextBlockAsync>d__;
			<_WriteAttributeTextBlockAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_WriteAttributeTextBlockAsync>d__.<>4__this = this;
			<_WriteAttributeTextBlockAsync>d__.text = text;
			<_WriteAttributeTextBlockAsync>d__.curIndex = curIndex;
			<_WriteAttributeTextBlockAsync>d__.leftCount = leftCount;
			<_WriteAttributeTextBlockAsync>d__.<>1__state = -1;
			<_WriteAttributeTextBlockAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<_WriteAttributeTextBlockAsync>d__130>(ref <_WriteAttributeTextBlockAsync>d__);
			return <_WriteAttributeTextBlockAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0008C0FC File Offset: 0x0008ACFC
		protected unsafe int WriteElementTextBlockNoFlush(char* pSrc, char* pSrcEnd, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			char* ptr = pSrc;
			char[] array;
			char* ptr2;
			if ((array = this._bufChars) == null || array.Length == 0)
			{
				ptr2 = null;
			}
			else
			{
				ptr2 = &array[0];
			}
			char* ptr3 = ptr2 + this._bufPos;
			int num = 0;
			for (;;)
			{
				char* ptr4 = ptr3 + (long)(pSrcEnd - pSrc) * 2L / 2L;
				if (ptr4 != ptr2 + this._bufLen)
				{
					ptr4 = ptr2 + this._bufLen;
				}
				while (ptr3 < ptr4 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*pSrc))))
				{
					*ptr3 = (char)num;
					ptr3++;
					pSrc++;
				}
				if (pSrc >= pSrcEnd)
				{
					goto IL_20F;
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
						goto IL_114;
					case 10:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_13;
						}
						*ptr3 = (char)num;
						ptr3++;
						goto IL_205;
					case 11:
					case 12:
						break;
					case 13:
						switch (this._newLineHandling)
						{
						case NewLineHandling.Replace:
							goto IL_170;
						case NewLineHandling.Entitize:
							ptr3 = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr3);
							goto IL_205;
						case NewLineHandling.None:
							*ptr3 = (char)num;
							ptr3++;
							goto IL_205;
						default:
							goto IL_205;
						}
						break;
					default:
						if (num == 34)
						{
							goto IL_114;
						}
						if (num == 38)
						{
							ptr3 = XmlEncodedRawTextWriter.AmpEntity(ptr3);
							goto IL_205;
						}
						break;
					}
				}
				else
				{
					if (num == 39)
					{
						goto IL_114;
					}
					if (num == 60)
					{
						ptr3 = XmlEncodedRawTextWriter.LtEntity(ptr3);
						goto IL_205;
					}
					if (num == 62)
					{
						ptr3 = XmlEncodedRawTextWriter.GtEntity(ptr3);
						goto IL_205;
					}
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr3 = XmlEncodedRawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr3);
					pSrc += 2;
					continue;
				}
				if (num <= 127 || num >= 65534)
				{
					ptr3 = this.InvalidXmlChar(num, ptr3, true);
					pSrc++;
					continue;
				}
				*ptr3 = (char)num;
				ptr3++;
				pSrc++;
				continue;
				IL_205:
				pSrc++;
				continue;
				IL_114:
				*ptr3 = (char)num;
				ptr3++;
				goto IL_205;
			}
			this._bufPos = (int)((long)(ptr3 - ptr2));
			return (int)((long)(pSrc - ptr));
			Block_13:
			this._bufPos = (int)((long)(ptr3 - ptr2));
			needWriteNewLine = true;
			return (int)((long)(pSrc - ptr));
			IL_170:
			if (pSrc + 1 < pSrcEnd && pSrc[1] == '\n')
			{
				pSrc++;
			}
			this._bufPos = (int)((long)(ptr3 - ptr2));
			needWriteNewLine = true;
			return (int)((long)(pSrc - ptr));
			IL_20F:
			this._bufPos = (int)((long)(ptr3 - ptr2));
			this._textPos = this._bufPos;
			this._contentPos = 0;
			array = null;
			return -1;
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0008C33C File Offset: 0x0008AF3C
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

		// Token: 0x0600098F RID: 2447 RVA: 0x0008C378 File Offset: 0x0008AF78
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

		// Token: 0x06000990 RID: 2448 RVA: 0x0008C3C0 File Offset: 0x0008AFC0
		protected Task WriteElementTextBlockAsync(char[] chars, int index, int count)
		{
			XmlEncodedRawTextWriter.<WriteElementTextBlockAsync>d__134 <WriteElementTextBlockAsync>d__;
			<WriteElementTextBlockAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteElementTextBlockAsync>d__.<>4__this = this;
			<WriteElementTextBlockAsync>d__.chars = chars;
			<WriteElementTextBlockAsync>d__.index = index;
			<WriteElementTextBlockAsync>d__.count = count;
			<WriteElementTextBlockAsync>d__.<>1__state = -1;
			<WriteElementTextBlockAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteElementTextBlockAsync>d__134>(ref <WriteElementTextBlockAsync>d__);
			return <WriteElementTextBlockAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0008C41C File Offset: 0x0008B01C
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

		// Token: 0x06000992 RID: 2450 RVA: 0x0008C46C File Offset: 0x0008B06C
		private Task _WriteElementTextBlockAsync(bool newLine, string text, int curIndex, int leftCount)
		{
			XmlEncodedRawTextWriter.<_WriteElementTextBlockAsync>d__136 <_WriteElementTextBlockAsync>d__;
			<_WriteElementTextBlockAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_WriteElementTextBlockAsync>d__.<>4__this = this;
			<_WriteElementTextBlockAsync>d__.newLine = newLine;
			<_WriteElementTextBlockAsync>d__.text = text;
			<_WriteElementTextBlockAsync>d__.curIndex = curIndex;
			<_WriteElementTextBlockAsync>d__.leftCount = leftCount;
			<_WriteElementTextBlockAsync>d__.<>1__state = -1;
			<_WriteElementTextBlockAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<_WriteElementTextBlockAsync>d__136>(ref <_WriteElementTextBlockAsync>d__);
			return <_WriteElementTextBlockAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0008C4D0 File Offset: 0x0008B0D0
		protected unsafe int RawTextNoFlush(char* pSrcBegin, char* pSrcEnd)
		{
			char[] array;
			char* ptr;
			if ((array = this._bufChars) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			char* ptr2 = ptr + this._bufPos;
			char* ptr3 = pSrcBegin;
			int num = 0;
			for (;;)
			{
				char* ptr4 = ptr2 + (long)(pSrcEnd - ptr3) * 2L / 2L;
				if (ptr4 != ptr + this._bufLen)
				{
					ptr4 = ptr + this._bufLen;
				}
				while (ptr2 < ptr4 && (num = (int)(*ptr3)) < 55296)
				{
					ptr3++;
					*ptr2 = (char)num;
					ptr2++;
				}
				if (ptr3 >= pSrcEnd)
				{
					goto IL_F9;
				}
				if (ptr2 >= ptr4)
				{
					break;
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr2 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr3, pSrcEnd, ptr2);
					ptr3 += 2;
				}
				else if (num <= 127 || num >= 65534)
				{
					ptr2 = this.InvalidXmlChar(num, ptr2, false);
					ptr3++;
				}
				else
				{
					*ptr2 = (char)num;
					ptr2++;
					ptr3++;
				}
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			return (int)((long)(ptr3 - pSrcBegin));
			IL_F9:
			this._bufPos = (int)((long)(ptr2 - ptr));
			array = null;
			return -1;
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0008C5E8 File Offset: 0x0008B1E8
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

		// Token: 0x06000995 RID: 2453 RVA: 0x0008C624 File Offset: 0x0008B224
		protected Task RawTextAsync(string text)
		{
			int num = this.RawTextNoFlush(text, 0, text.Length);
			if (num < 0)
			{
				return Task.CompletedTask;
			}
			return this._RawTextAsync(text, num, text.Length - num, null, null, null);
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0008C660 File Offset: 0x0008B260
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

		// Token: 0x06000997 RID: 2455 RVA: 0x0008C720 File Offset: 0x0008B320
		private Task _RawTextAsync(string text1, int curIndex1, int leftCount1, string text2 = null, string text3 = null, string text4 = null)
		{
			XmlEncodedRawTextWriter.<_RawTextAsync>d__141 <_RawTextAsync>d__;
			<_RawTextAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_RawTextAsync>d__.<>4__this = this;
			<_RawTextAsync>d__.text1 = text1;
			<_RawTextAsync>d__.curIndex1 = curIndex1;
			<_RawTextAsync>d__.leftCount1 = leftCount1;
			<_RawTextAsync>d__.text2 = text2;
			<_RawTextAsync>d__.text3 = text3;
			<_RawTextAsync>d__.text4 = text4;
			<_RawTextAsync>d__.<>1__state = -1;
			<_RawTextAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<_RawTextAsync>d__141>(ref <_RawTextAsync>d__);
			return <_RawTextAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0008C798 File Offset: 0x0008B398
		protected unsafe int WriteRawWithCharCheckingNoFlush(char* pSrcBegin, char* pSrcEnd, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			char[] array;
			char* ptr;
			if ((array = this._bufChars) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			char* ptr2 = pSrcBegin;
			char* ptr3 = ptr + this._bufPos;
			int num = 0;
			for (;;)
			{
				char* ptr4 = ptr3 + (long)(pSrcEnd - ptr2) * 2L / 2L;
				if (ptr4 != ptr + this._bufLen)
				{
					ptr4 = ptr + this._bufLen;
				}
				while (ptr3 < ptr4 && this._xmlCharType.IsTextChar((char)(num = (int)(*ptr2))))
				{
					*ptr3 = (char)num;
					ptr3++;
					ptr2++;
				}
				if (ptr2 >= pSrcEnd)
				{
					goto IL_1D2;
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
						goto IL_EB;
					case 10:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_13;
						}
						*ptr3 = (char)num;
						ptr3++;
						goto IL_1C9;
					case 11:
					case 12:
						break;
					case 13:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_10;
						}
						*ptr3 = (char)num;
						ptr3++;
						goto IL_1C9;
					default:
						if (num == 38)
						{
							goto IL_EB;
						}
						break;
					}
				}
				else if (num == 60 || num == 93)
				{
					goto IL_EB;
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr3 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr2, pSrcEnd, ptr3);
					ptr2 += 2;
					continue;
				}
				if (num <= 127 || num >= 65534)
				{
					ptr3 = this.InvalidXmlChar(num, ptr3, false);
					ptr2++;
					continue;
				}
				*ptr3 = (char)num;
				ptr3++;
				ptr2++;
				continue;
				IL_1C9:
				ptr2++;
				continue;
				IL_EB:
				*ptr3 = (char)num;
				ptr3++;
				goto IL_1C9;
			}
			this._bufPos = (int)((long)(ptr3 - ptr));
			return (int)((long)(ptr2 - pSrcBegin));
			Block_10:
			if (ptr2 + 1 < pSrcEnd && ptr2[1] == '\n')
			{
				ptr2++;
			}
			this._bufPos = (int)((long)(ptr3 - ptr));
			needWriteNewLine = true;
			return (int)((long)(ptr2 - pSrcBegin));
			Block_13:
			this._bufPos = (int)((long)(ptr3 - ptr));
			needWriteNewLine = true;
			return (int)((long)(ptr2 - pSrcBegin));
			IL_1D2:
			this._bufPos = (int)((long)(ptr3 - ptr));
			array = null;
			return -1;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0008C988 File Offset: 0x0008B588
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

		// Token: 0x0600099A RID: 2458 RVA: 0x0008C9BC File Offset: 0x0008B5BC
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

		// Token: 0x0600099B RID: 2459 RVA: 0x0008C9FC File Offset: 0x0008B5FC
		protected Task WriteRawWithCharCheckingAsync(char[] chars, int index, int count)
		{
			XmlEncodedRawTextWriter.<WriteRawWithCharCheckingAsync>d__145 <WriteRawWithCharCheckingAsync>d__;
			<WriteRawWithCharCheckingAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteRawWithCharCheckingAsync>d__.<>4__this = this;
			<WriteRawWithCharCheckingAsync>d__.chars = chars;
			<WriteRawWithCharCheckingAsync>d__.index = index;
			<WriteRawWithCharCheckingAsync>d__.count = count;
			<WriteRawWithCharCheckingAsync>d__.<>1__state = -1;
			<WriteRawWithCharCheckingAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteRawWithCharCheckingAsync>d__145>(ref <WriteRawWithCharCheckingAsync>d__);
			return <WriteRawWithCharCheckingAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0008CA58 File Offset: 0x0008B658
		protected Task WriteRawWithCharCheckingAsync(string text)
		{
			XmlEncodedRawTextWriter.<WriteRawWithCharCheckingAsync>d__146 <WriteRawWithCharCheckingAsync>d__;
			<WriteRawWithCharCheckingAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteRawWithCharCheckingAsync>d__.<>4__this = this;
			<WriteRawWithCharCheckingAsync>d__.text = text;
			<WriteRawWithCharCheckingAsync>d__.<>1__state = -1;
			<WriteRawWithCharCheckingAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteRawWithCharCheckingAsync>d__146>(ref <WriteRawWithCharCheckingAsync>d__);
			return <WriteRawWithCharCheckingAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0008CAA4 File Offset: 0x0008B6A4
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
			char[] array;
			char* ptr4;
			if ((array = this._bufChars) == null || array.Length == 0)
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
			char* ptr8 = ptr4 + this._bufPos;
			int num = 0;
			for (;;)
			{
				char* ptr9 = ptr8 + (long)(ptr7 - ptr5) * 2L / 2L;
				if (ptr9 != ptr4 + this._bufLen)
				{
					ptr9 = ptr4 + this._bufLen;
				}
				while (ptr8 < ptr9 && this._xmlCharType.IsTextChar((char)(num = (int)(*ptr5))) && num != stopChar)
				{
					*ptr8 = (char)num;
					ptr8++;
					ptr5++;
				}
				if (ptr5 >= ptr7)
				{
					goto IL_2B6;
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
						goto IL_23B;
					case 10:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_24;
						}
						*ptr8 = (char)num;
						ptr8++;
						goto IL_2AB;
					case 11:
					case 12:
						break;
					case 13:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_21;
						}
						*ptr8 = (char)num;
						ptr8++;
						goto IL_2AB;
					default:
						if (num == 38)
						{
							goto IL_23B;
						}
						if (num == 45)
						{
							*ptr8 = '-';
							ptr8++;
							if (num == stopChar && (ptr5 + 1 == ptr7 || ptr5[1] == '-'))
							{
								*ptr8 = ' ';
								ptr8++;
								goto IL_2AB;
							}
							goto IL_2AB;
						}
						break;
					}
				}
				else
				{
					if (num == 60)
					{
						goto IL_23B;
					}
					if (num != 63)
					{
						if (num == 93)
						{
							*ptr8 = ']';
							ptr8++;
							goto IL_2AB;
						}
					}
					else
					{
						*ptr8 = '?';
						ptr8++;
						if (num == stopChar && ptr5 + 1 < ptr7 && ptr5[1] == '>')
						{
							*ptr8 = ' ';
							ptr8++;
							goto IL_2AB;
						}
						goto IL_2AB;
					}
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr8 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr5, ptr7, ptr8);
					ptr5 += 2;
					continue;
				}
				if (num <= 127 || num >= 65534)
				{
					ptr8 = this.InvalidXmlChar(num, ptr8, false);
					ptr5++;
					continue;
				}
				*ptr8 = (char)num;
				ptr8++;
				ptr5++;
				continue;
				IL_2AB:
				ptr5++;
				continue;
				IL_23B:
				*ptr8 = (char)num;
				ptr8++;
				goto IL_2AB;
			}
			this._bufPos = (int)((long)(ptr8 - ptr4));
			return (int)((long)(ptr5 - ptr6));
			Block_21:
			if (ptr5 + 1 < ptr7 && ptr5[1] == '\n')
			{
				ptr5++;
			}
			this._bufPos = (int)((long)(ptr8 - ptr4));
			needWriteNewLine = true;
			return (int)((long)(ptr5 - ptr6));
			Block_24:
			this._bufPos = (int)((long)(ptr8 - ptr4));
			needWriteNewLine = true;
			return (int)((long)(ptr5 - ptr6));
			IL_2B6:
			this._bufPos = (int)((long)(ptr8 - ptr4));
			array = null;
			return -1;
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0008CD7C File Offset: 0x0008B97C
		protected Task WriteCommentOrPiAsync(string text, int stopChar)
		{
			XmlEncodedRawTextWriter.<WriteCommentOrPiAsync>d__148 <WriteCommentOrPiAsync>d__;
			<WriteCommentOrPiAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCommentOrPiAsync>d__.<>4__this = this;
			<WriteCommentOrPiAsync>d__.text = text;
			<WriteCommentOrPiAsync>d__.stopChar = stopChar;
			<WriteCommentOrPiAsync>d__.<>1__state = -1;
			<WriteCommentOrPiAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteCommentOrPiAsync>d__148>(ref <WriteCommentOrPiAsync>d__);
			return <WriteCommentOrPiAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0008CDD0 File Offset: 0x0008B9D0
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
			char[] array;
			char* ptr4;
			if ((array = this._bufChars) == null || array.Length == 0)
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
			char* ptr8 = ptr4 + this._bufPos;
			int num = 0;
			for (;;)
			{
				char* ptr9 = ptr8 + (long)(ptr6 - ptr5) * 2L / 2L;
				if (ptr9 != ptr4 + this._bufLen)
				{
					ptr9 = ptr4 + this._bufLen;
				}
				while (ptr8 < ptr9 && this._xmlCharType.IsAttributeValueChar((char)(num = (int)(*ptr5))) && num != 93)
				{
					*ptr8 = (char)num;
					ptr8++;
					ptr5++;
				}
				if (ptr5 >= ptr6)
				{
					goto IL_29A;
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
						goto IL_21F;
					case 10:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_22;
						}
						*ptr8 = (char)num;
						ptr8++;
						goto IL_28F;
					case 11:
					case 12:
						break;
					case 13:
						if (this._newLineHandling == NewLineHandling.Replace)
						{
							goto Block_19;
						}
						*ptr8 = (char)num;
						ptr8++;
						goto IL_28F;
					default:
						if (num == 34 || num - 38 <= 1)
						{
							goto IL_21F;
						}
						break;
					}
				}
				else
				{
					if (num == 60)
					{
						goto IL_21F;
					}
					if (num == 62)
					{
						if (this._hadDoubleBracket && ptr8[-1] == ']')
						{
							ptr8 = XmlEncodedRawTextWriter.RawEndCData(ptr8);
							ptr8 = XmlEncodedRawTextWriter.RawStartCData(ptr8);
						}
						*ptr8 = '>';
						ptr8++;
						goto IL_28F;
					}
					if (num == 93)
					{
						if (ptr8[-1] == ']')
						{
							this._hadDoubleBracket = true;
						}
						else
						{
							this._hadDoubleBracket = false;
						}
						*ptr8 = ']';
						ptr8++;
						goto IL_28F;
					}
				}
				if (XmlCharType.IsSurrogate(num))
				{
					ptr8 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr5, ptr6, ptr8);
					ptr5 += 2;
					continue;
				}
				if (num <= 127 || num >= 65534)
				{
					ptr8 = this.InvalidXmlChar(num, ptr8, false);
					ptr5++;
					continue;
				}
				*ptr8 = (char)num;
				ptr8++;
				ptr5++;
				continue;
				IL_28F:
				ptr5++;
				continue;
				IL_21F:
				*ptr8 = (char)num;
				ptr8++;
				goto IL_28F;
			}
			this._bufPos = (int)((long)(ptr8 - ptr4));
			return (int)((long)(ptr5 - ptr7));
			Block_19:
			if (ptr5 + 1 < ptr6 && ptr5[1] == '\n')
			{
				ptr5++;
			}
			this._bufPos = (int)((long)(ptr8 - ptr4));
			needWriteNewLine = true;
			return (int)((long)(ptr5 - ptr7));
			Block_22:
			this._bufPos = (int)((long)(ptr8 - ptr4));
			needWriteNewLine = true;
			return (int)((long)(ptr5 - ptr7));
			IL_29A:
			this._bufPos = (int)((long)(ptr8 - ptr4));
			array = null;
			return -1;
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x0008D08C File Offset: 0x0008BC8C
		protected Task WriteCDataSectionAsync(string text)
		{
			XmlEncodedRawTextWriter.<WriteCDataSectionAsync>d__150 <WriteCDataSectionAsync>d__;
			<WriteCDataSectionAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCDataSectionAsync>d__.<>4__this = this;
			<WriteCDataSectionAsync>d__.text = text;
			<WriteCDataSectionAsync>d__.<>1__state = -1;
			<WriteCDataSectionAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriter.<WriteCDataSectionAsync>d__150>(ref <WriteCDataSectionAsync>d__);
			return <WriteCDataSectionAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0400028E RID: 654
		private readonly bool _useAsync;

		// Token: 0x0400028F RID: 655
		protected byte[] _bufBytes;

		// Token: 0x04000290 RID: 656
		protected Stream _stream;

		// Token: 0x04000291 RID: 657
		protected Encoding _encoding;

		// Token: 0x04000292 RID: 658
		protected XmlCharType _xmlCharType = XmlCharType.Instance;

		// Token: 0x04000293 RID: 659
		protected int _bufPos = 1;

		// Token: 0x04000294 RID: 660
		protected int _textPos = 1;

		// Token: 0x04000295 RID: 661
		protected int _contentPos;

		// Token: 0x04000296 RID: 662
		protected int _cdataPos;

		// Token: 0x04000297 RID: 663
		protected int _attrEndPos;

		// Token: 0x04000298 RID: 664
		protected int _bufLen = 6144;

		// Token: 0x04000299 RID: 665
		protected bool _writeToNull;

		// Token: 0x0400029A RID: 666
		protected bool _hadDoubleBracket;

		// Token: 0x0400029B RID: 667
		protected bool _inAttributeValue;

		// Token: 0x0400029C RID: 668
		protected int _bufBytesUsed;

		// Token: 0x0400029D RID: 669
		protected char[] _bufChars;

		// Token: 0x0400029E RID: 670
		protected Encoder _encoder;

		// Token: 0x0400029F RID: 671
		protected TextWriter _writer;

		// Token: 0x040002A0 RID: 672
		protected bool _trackTextContent;

		// Token: 0x040002A1 RID: 673
		protected bool _inTextContent;

		// Token: 0x040002A2 RID: 674
		private int _lastMarkPos;

		// Token: 0x040002A3 RID: 675
		private int[] _textContentMarks;

		// Token: 0x040002A4 RID: 676
		private readonly CharEntityEncoderFallback _charEntityFallback;

		// Token: 0x040002A5 RID: 677
		protected NewLineHandling _newLineHandling;

		// Token: 0x040002A6 RID: 678
		protected bool _closeOutput;

		// Token: 0x040002A7 RID: 679
		protected bool _omitXmlDeclaration;

		// Token: 0x040002A8 RID: 680
		protected string _newLineChars;

		// Token: 0x040002A9 RID: 681
		protected bool _checkCharacters;

		// Token: 0x040002AA RID: 682
		protected XmlStandalone _standalone;

		// Token: 0x040002AB RID: 683
		protected XmlOutputMethod _outputMethod;

		// Token: 0x040002AC RID: 684
		protected bool _autoXmlDeclaration;

		// Token: 0x040002AD RID: 685
		protected bool _mergeCDataSections;
	}
}
