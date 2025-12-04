using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x0200008D RID: 141
	internal class HtmlEncodedRawTextWriter : XmlEncodedRawTextWriter
	{
		// Token: 0x060008BF RID: 2239 RVA: 0x000871A8 File Offset: 0x00085DA8
		public HtmlEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings) : base(writer, settings)
		{
			this.Init(settings);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x000871B9 File Offset: 0x00085DB9
		public HtmlEncodedRawTextWriter(Stream stream, XmlWriterSettings settings) : base(stream, settings)
		{
			this.Init(settings);
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x000871CC File Offset: 0x00085DCC
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				base.ChangeTextContentMark(false);
			}
			base.RawText("<!DOCTYPE ");
			if (name == "HTML")
			{
				base.RawText("HTML");
			}
			else
			{
				base.RawText("html");
			}
			int bufPos;
			if (pubid != null)
			{
				base.RawText(" PUBLIC \"");
				base.RawText(pubid);
				if (sysid != null)
				{
					base.RawText("\" \"");
					base.RawText(sysid);
				}
				char[] bufChars = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 34;
			}
			else if (sysid != null)
			{
				base.RawText(" SYSTEM \"");
				base.RawText(sysid);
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
				base.RawText(subset);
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

		// Token: 0x060008C4 RID: 2244 RVA: 0x0008730C File Offset: 0x00085F0C
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this._elementScope.Push((byte)this._currentElementProperties);
			if (ns.Length == 0)
			{
				if (this._trackTextContent && this._inTextContent)
				{
					base.ChangeTextContentMark(false);
				}
				this._currentElementProperties = (ElementProperties)HtmlEncodedRawTextWriter._elementPropertySearch.FindCaseInsensitiveString(localName);
				char[] bufChars = this._bufChars;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 60;
				base.RawText(localName);
				this._attrEndPos = this._bufPos;
				return;
			}
			this._currentElementProperties = ElementProperties.HAS_NS;
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x000873A0 File Offset: 0x00085FA0
		internal override void StartElementContent()
		{
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 62;
			this._contentPos = this._bufPos;
			if ((this._currentElementProperties & ElementProperties.HEAD) != ElementProperties.DEFAULT)
			{
				this.WriteMetaElement();
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x000873E4 File Offset: 0x00085FE4
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				if (this._trackTextContent && this._inTextContent)
				{
					base.ChangeTextContentMark(false);
				}
				if ((this._currentElementProperties & ElementProperties.EMPTY) == ElementProperties.DEFAULT)
				{
					char[] bufChars = this._bufChars;
					int bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufChars[bufPos] = 60;
					char[] bufChars2 = this._bufChars;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufChars2[bufPos] = 47;
					base.RawText(localName);
					char[] bufChars3 = this._bufChars;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufChars3[bufPos] = 62;
				}
			}
			else
			{
				base.WriteEndElement(prefix, localName, ns);
			}
			this._currentElementProperties = (ElementProperties)this._elementScope.Pop();
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0008748C File Offset: 0x0008608C
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				if (this._trackTextContent && this._inTextContent)
				{
					base.ChangeTextContentMark(false);
				}
				if ((this._currentElementProperties & ElementProperties.EMPTY) == ElementProperties.DEFAULT)
				{
					char[] bufChars = this._bufChars;
					int bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufChars[bufPos] = 60;
					char[] bufChars2 = this._bufChars;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufChars2[bufPos] = 47;
					base.RawText(localName);
					char[] bufChars3 = this._bufChars;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufChars3[bufPos] = 62;
				}
			}
			else
			{
				base.WriteFullEndElement(prefix, localName, ns);
			}
			this._currentElementProperties = (ElementProperties)this._elementScope.Pop();
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00087534 File Offset: 0x00086134
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				if (this._trackTextContent && this._inTextContent)
				{
					base.ChangeTextContentMark(false);
				}
				int bufPos;
				if (this._attrEndPos == this._bufPos)
				{
					char[] bufChars = this._bufChars;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufChars[bufPos] = 32;
				}
				base.RawText(localName);
				if ((this._currentElementProperties & (ElementProperties)7U) != ElementProperties.DEFAULT)
				{
					this._currentAttributeProperties = (AttributeProperties)((ElementProperties)HtmlEncodedRawTextWriter._attributePropertySearch.FindCaseInsensitiveString(localName) & this._currentElementProperties);
					if ((this._currentAttributeProperties & AttributeProperties.BOOLEAN) != AttributeProperties.DEFAULT)
					{
						this._inAttributeValue = true;
						return;
					}
				}
				else
				{
					this._currentAttributeProperties = AttributeProperties.DEFAULT;
				}
				char[] bufChars2 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars2[bufPos] = 61;
				char[] bufChars3 = this._bufChars;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars3[bufPos] = 34;
			}
			else
			{
				base.WriteStartAttribute(prefix, localName, ns);
				this._currentAttributeProperties = AttributeProperties.DEFAULT;
			}
			this._inAttributeValue = true;
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0008761C File Offset: 0x0008621C
		public override void WriteEndAttribute()
		{
			if ((this._currentAttributeProperties & AttributeProperties.BOOLEAN) != AttributeProperties.DEFAULT)
			{
				this._attrEndPos = this._bufPos;
			}
			else
			{
				if (this._endsWithAmpersand)
				{
					this.OutputRestAmps();
					this._endsWithAmpersand = false;
				}
				if (this._trackTextContent && this._inTextContent)
				{
					base.ChangeTextContentMark(false);
				}
				char[] bufChars = this._bufChars;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 34;
			}
			this._inAttributeValue = false;
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0008769C File Offset: 0x0008629C
		public override void WriteProcessingInstruction(string target, string text)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				base.ChangeTextContentMark(false);
			}
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 60;
			char[] bufChars2 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars2[bufPos] = 63;
			base.RawText(target);
			char[] bufChars3 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars3[bufPos] = 32;
			base.WriteCommentOrPi(text, 63);
			char[] bufChars4 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars4[bufPos] = 62;
			if (this._bufPos > this._bufLen)
			{
				this.FlushBuffer();
			}
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0008774C File Offset: 0x0008634C
		public unsafe override void WriteString(string text)
		{
			if (this._trackTextContent && !this._inTextContent)
			{
				base.ChangeTextContentMark(true);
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
				this.WriteHtmlAttributeTextBlock(ptr3, pSrcEnd);
			}
			else
			{
				this.WriteHtmlElementTextBlock(ptr3, pSrcEnd);
			}
			char* ptr2 = null;
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteEntityRef(string name)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteCharEntity(char ch)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x000877B8 File Offset: 0x000863B8
		public unsafe override void WriteChars(char[] buffer, int index, int count)
		{
			if (this._trackTextContent && !this._inTextContent)
			{
				base.ChangeTextContentMark(true);
			}
			fixed (char* ptr = &buffer[index])
			{
				char* ptr2 = ptr;
				if (this._inAttributeValue)
				{
					base.WriteAttributeTextBlock(ptr2, ptr2 + count);
				}
				else
				{
					base.WriteElementTextBlock(ptr2, ptr2 + count);
				}
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00087810 File Offset: 0x00086410
		private void Init(XmlWriterSettings settings)
		{
			if (HtmlEncodedRawTextWriter._elementPropertySearch == null)
			{
				HtmlEncodedRawTextWriter._attributePropertySearch = new TernaryTreeReadOnly(HtmlTernaryTree.htmlAttributes);
				HtmlEncodedRawTextWriter._elementPropertySearch = new TernaryTreeReadOnly(HtmlTernaryTree.htmlElements);
			}
			this._elementScope = new ByteStack(10);
			this._uriEscapingBuffer = new byte[5];
			this._currentElementProperties = ElementProperties.DEFAULT;
			this._mediaType = settings.MediaType;
			this._doNotEscapeUriAttributes = settings.DoNotEscapeUriAttributes;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0008787C File Offset: 0x0008647C
		protected void WriteMetaElement()
		{
			base.RawText("<META http-equiv=\"Content-Type\"");
			if (this._mediaType == null)
			{
				this._mediaType = "text/html";
			}
			base.RawText(" content=\"");
			base.RawText(this._mediaType);
			base.RawText("; charset=");
			base.RawText(this._encoding.WebName);
			base.RawText("\">");
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x000878E5 File Offset: 0x000864E5
		protected unsafe void WriteHtmlElementTextBlock(char* pSrc, char* pSrcEnd)
		{
			if ((this._currentElementProperties & ElementProperties.NO_ENTITIES) != ElementProperties.DEFAULT)
			{
				base.RawText(pSrc, pSrcEnd);
				return;
			}
			base.WriteElementTextBlock(pSrc, pSrcEnd);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00087904 File Offset: 0x00086504
		protected unsafe void WriteHtmlAttributeTextBlock(char* pSrc, char* pSrcEnd)
		{
			if ((this._currentAttributeProperties & (AttributeProperties)7U) != AttributeProperties.DEFAULT)
			{
				if ((this._currentAttributeProperties & AttributeProperties.BOOLEAN) != AttributeProperties.DEFAULT)
				{
					return;
				}
				if ((this._currentAttributeProperties & (AttributeProperties)5U) != AttributeProperties.DEFAULT && !this._doNotEscapeUriAttributes)
				{
					this.WriteUriAttributeText(pSrc, pSrcEnd);
					return;
				}
				this.WriteHtmlAttributeText(pSrc, pSrcEnd);
				return;
			}
			else
			{
				if ((this._currentElementProperties & ElementProperties.HAS_NS) != ElementProperties.DEFAULT)
				{
					base.WriteAttributeTextBlock(pSrc, pSrcEnd);
					return;
				}
				this.WriteHtmlAttributeText(pSrc, pSrcEnd);
				return;
			}
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0008796C File Offset: 0x0008656C
		private unsafe void WriteHtmlAttributeText(char* pSrc, char* pSrcEnd)
		{
			if (this._endsWithAmpersand)
			{
				if ((long)(pSrcEnd - pSrc) > 0L && *pSrc != '{')
				{
					this.OutputRestAmps();
				}
				this._endsWithAmpersand = false;
			}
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
			char c = '\0';
			for (;;)
			{
				char* ptr3 = ptr2 + (long)(pSrcEnd - pSrc) * 2L / 2L;
				if (ptr3 != ptr + this._bufLen)
				{
					ptr3 = ptr + this._bufLen;
				}
				while (ptr2 < ptr3 && this._xmlCharType.IsAttributeValueChar(c = *pSrc))
				{
					*(ptr2++) = c;
					pSrc++;
				}
				if (pSrc >= pSrcEnd)
				{
					break;
				}
				if (ptr2 < ptr3)
				{
					if (c <= '&')
					{
						switch (c)
						{
						case '\t':
							goto IL_134;
						case '\n':
							ptr2 = XmlEncodedRawTextWriter.LineFeedEntity(ptr2);
							goto IL_15F;
						case '\v':
						case '\f':
							break;
						case '\r':
							ptr2 = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr2);
							goto IL_15F;
						default:
							if (c == '"')
							{
								ptr2 = XmlEncodedRawTextWriter.QuoteEntity(ptr2);
								goto IL_15F;
							}
							if (c == '&')
							{
								if (pSrc + 1 == pSrcEnd)
								{
									this._endsWithAmpersand = true;
								}
								else if (pSrc[1] != '{')
								{
									ptr2 = XmlEncodedRawTextWriter.AmpEntity(ptr2);
									goto IL_15F;
								}
								*(ptr2++) = c;
								goto IL_15F;
							}
							break;
						}
					}
					else if (c == '\'' || c == '<' || c == '>')
					{
						goto IL_134;
					}
					base.EncodeChar(ref pSrc, pSrcEnd, ref ptr2);
					continue;
					IL_15F:
					pSrc++;
					continue;
					IL_134:
					*(ptr2++) = c;
					goto IL_15F;
				}
				this._bufPos = (int)((long)(ptr2 - ptr));
				this.FlushBuffer();
				ptr2 = ptr + 1;
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			array = null;
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00087AF4 File Offset: 0x000866F4
		private unsafe void WriteUriAttributeText(char* pSrc, char* pSrcEnd)
		{
			if (this._endsWithAmpersand)
			{
				if ((long)(pSrcEnd - pSrc) > 0L && *pSrc != '{')
				{
					this.OutputRestAmps();
				}
				this._endsWithAmpersand = false;
			}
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
			char c = '\0';
			for (;;)
			{
				char* ptr3 = ptr2 + (long)(pSrcEnd - pSrc) * 2L / 2L;
				if (ptr3 != ptr + this._bufLen)
				{
					ptr3 = ptr + this._bufLen;
				}
				while (ptr2 < ptr3 && this._xmlCharType.IsAttributeValueChar(c = *pSrc) && c < '\u0080')
				{
					*(ptr2++) = c;
					pSrc++;
				}
				if (pSrc >= pSrcEnd)
				{
					break;
				}
				if (ptr2 < ptr3)
				{
					if (c <= '&')
					{
						switch (c)
						{
						case '\t':
							goto IL_145;
						case '\n':
							ptr2 = XmlEncodedRawTextWriter.LineFeedEntity(ptr2);
							goto IL_1D3;
						case '\v':
						case '\f':
							break;
						case '\r':
							ptr2 = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr2);
							goto IL_1D3;
						default:
							if (c == '"')
							{
								ptr2 = XmlEncodedRawTextWriter.QuoteEntity(ptr2);
								goto IL_1D3;
							}
							if (c == '&')
							{
								if (pSrc + 1 == pSrcEnd)
								{
									this._endsWithAmpersand = true;
								}
								else if (pSrc[1] != '{')
								{
									ptr2 = XmlEncodedRawTextWriter.AmpEntity(ptr2);
									goto IL_1D3;
								}
								*(ptr2++) = c;
								goto IL_1D3;
							}
							break;
						}
					}
					else if (c == '\'' || c == '<' || c == '>')
					{
						goto IL_145;
					}
					byte[] array2;
					byte* ptr4;
					if ((array2 = this._uriEscapingBuffer) == null || array2.Length == 0)
					{
						ptr4 = null;
					}
					else
					{
						ptr4 = &array2[0];
					}
					byte* ptr5 = ptr4;
					byte* ptr6 = ptr5;
					XmlUtf8RawTextWriter.CharToUTF8(ref pSrc, pSrcEnd, ref ptr6);
					while (ptr5 < ptr6)
					{
						*(ptr2++) = '%';
						*(ptr2++) = HexConverter.ToCharUpper(*ptr5 >> 4);
						*(ptr2++) = HexConverter.ToCharUpper((int)(*ptr5));
						ptr5++;
					}
					array2 = null;
					continue;
					IL_1D3:
					pSrc++;
					continue;
					IL_145:
					*(ptr2++) = c;
					goto IL_1D3;
				}
				this._bufPos = (int)((long)(ptr2 - ptr));
				this.FlushBuffer();
				ptr2 = ptr + 1;
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			array = null;
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00087CF0 File Offset: 0x000868F0
		private void OutputRestAmps()
		{
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 97;
			char[] bufChars2 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars2[bufPos] = 109;
			char[] bufChars3 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars3[bufPos] = 112;
			char[] bufChars4 = this._bufChars;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars4[bufPos] = 59;
		}

		// Token: 0x04000274 RID: 628
		protected ByteStack _elementScope;

		// Token: 0x04000275 RID: 629
		protected ElementProperties _currentElementProperties;

		// Token: 0x04000276 RID: 630
		private AttributeProperties _currentAttributeProperties;

		// Token: 0x04000277 RID: 631
		private bool _endsWithAmpersand;

		// Token: 0x04000278 RID: 632
		private byte[] _uriEscapingBuffer;

		// Token: 0x04000279 RID: 633
		private string _mediaType;

		// Token: 0x0400027A RID: 634
		private bool _doNotEscapeUriAttributes;

		// Token: 0x0400027B RID: 635
		protected static TernaryTreeReadOnly _elementPropertySearch;

		// Token: 0x0400027C RID: 636
		protected static TernaryTreeReadOnly _attributePropertySearch;
	}
}
