using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x0200008F RID: 143
	internal class HtmlUtf8RawTextWriter : XmlUtf8RawTextWriter
	{
		// Token: 0x060008E1 RID: 2273 RVA: 0x0008805E File Offset: 0x00086C5E
		public HtmlUtf8RawTextWriter(Stream stream, XmlWriterSettings settings) : base(stream, settings)
		{
			this.Init(settings);
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00088070 File Offset: 0x00086C70
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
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
				byte[] bufBytes = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 34;
			}
			else if (sysid != null)
			{
				base.RawText(" SYSTEM \"");
				base.RawText(sysid);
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
				base.RawText(subset);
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

		// Token: 0x060008E5 RID: 2277 RVA: 0x00088198 File Offset: 0x00086D98
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this._elementScope.Push((byte)this._currentElementProperties);
			if (ns.Length == 0)
			{
				this._currentElementProperties = (ElementProperties)HtmlUtf8RawTextWriter._elementPropertySearch.FindCaseInsensitiveString(localName);
				byte[] bufBytes = this._bufBytes;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 60;
				base.RawText(localName);
				this._attrEndPos = this._bufPos;
				return;
			}
			this._currentElementProperties = ElementProperties.HAS_NS;
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00088214 File Offset: 0x00086E14
		internal override void StartElementContent()
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 62;
			this._contentPos = this._bufPos;
			if ((this._currentElementProperties & ElementProperties.HEAD) != ElementProperties.DEFAULT)
			{
				this.WriteMetaElement();
			}
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00088258 File Offset: 0x00086E58
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				if ((this._currentElementProperties & ElementProperties.EMPTY) == ElementProperties.DEFAULT)
				{
					byte[] bufBytes = this._bufBytes;
					int bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufBytes[bufPos] = 60;
					byte[] bufBytes2 = this._bufBytes;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufBytes2[bufPos] = 47;
					base.RawText(localName);
					byte[] bufBytes3 = this._bufBytes;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufBytes3[bufPos] = 62;
				}
			}
			else
			{
				base.WriteEndElement(prefix, localName, ns);
			}
			this._currentElementProperties = (ElementProperties)this._elementScope.Pop();
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x000882E8 File Offset: 0x00086EE8
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				if ((this._currentElementProperties & ElementProperties.EMPTY) == ElementProperties.DEFAULT)
				{
					byte[] bufBytes = this._bufBytes;
					int bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufBytes[bufPos] = 60;
					byte[] bufBytes2 = this._bufBytes;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufBytes2[bufPos] = 47;
					base.RawText(localName);
					byte[] bufBytes3 = this._bufBytes;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufBytes3[bufPos] = 62;
				}
			}
			else
			{
				base.WriteFullEndElement(prefix, localName, ns);
			}
			this._currentElementProperties = (ElementProperties)this._elementScope.Pop();
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00088378 File Offset: 0x00086F78
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				int bufPos;
				if (this._attrEndPos == this._bufPos)
				{
					byte[] bufBytes = this._bufBytes;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufBytes[bufPos] = 32;
				}
				base.RawText(localName);
				if ((this._currentElementProperties & (ElementProperties)7U) != ElementProperties.DEFAULT)
				{
					this._currentAttributeProperties = (AttributeProperties)((ElementProperties)HtmlUtf8RawTextWriter._attributePropertySearch.FindCaseInsensitiveString(localName) & this._currentElementProperties);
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
				byte[] bufBytes2 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes2[bufPos] = 61;
				byte[] bufBytes3 = this._bufBytes;
				bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes3[bufPos] = 34;
			}
			else
			{
				base.WriteStartAttribute(prefix, localName, ns);
				this._currentAttributeProperties = AttributeProperties.DEFAULT;
			}
			this._inAttributeValue = true;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00088448 File Offset: 0x00087048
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
				byte[] bufBytes = this._bufBytes;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 34;
			}
			this._inAttributeValue = false;
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x000884B0 File Offset: 0x000870B0
		public override void WriteProcessingInstruction(string target, string text)
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 60;
			byte[] bufBytes2 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes2[bufPos] = 63;
			base.RawText(target);
			byte[] bufBytes3 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes3[bufPos] = 32;
			base.WriteCommentOrPi(text, 63);
			byte[] bufBytes4 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes4[bufPos] = 62;
			if (this._bufPos > this._bufLen)
			{
				this.FlushBuffer();
			}
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0008854C File Offset: 0x0008714C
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
				this.WriteHtmlAttributeTextBlock(ptr3, pSrcEnd);
			}
			else
			{
				this.WriteHtmlElementTextBlock(ptr3, pSrcEnd);
			}
			char* ptr2 = null;
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteEntityRef(string name)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteCharEntity(char ch)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00088594 File Offset: 0x00087194
		public unsafe override void WriteChars(char[] buffer, int index, int count)
		{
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

		// Token: 0x060008F1 RID: 2289 RVA: 0x000885D4 File Offset: 0x000871D4
		private void Init(XmlWriterSettings settings)
		{
			if (HtmlUtf8RawTextWriter._elementPropertySearch == null)
			{
				HtmlUtf8RawTextWriter._attributePropertySearch = new TernaryTreeReadOnly(HtmlTernaryTree.htmlAttributes);
				HtmlUtf8RawTextWriter._elementPropertySearch = new TernaryTreeReadOnly(HtmlTernaryTree.htmlElements);
			}
			this._elementScope = new ByteStack(10);
			this._uriEscapingBuffer = new byte[5];
			this._currentElementProperties = ElementProperties.DEFAULT;
			this._mediaType = settings.MediaType;
			this._doNotEscapeUriAttributes = settings.DoNotEscapeUriAttributes;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00088640 File Offset: 0x00087240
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

		// Token: 0x060008F3 RID: 2291 RVA: 0x000886A9 File Offset: 0x000872A9
		protected unsafe void WriteHtmlElementTextBlock(char* pSrc, char* pSrcEnd)
		{
			if ((this._currentElementProperties & ElementProperties.NO_ENTITIES) != ElementProperties.DEFAULT)
			{
				base.RawText(pSrc, pSrcEnd);
				return;
			}
			base.WriteElementTextBlock(pSrc, pSrcEnd);
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x000886C8 File Offset: 0x000872C8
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

		// Token: 0x060008F5 RID: 2293 RVA: 0x00088730 File Offset: 0x00087330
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
			char c = '\0';
			for (;;)
			{
				byte* ptr3 = ptr2 + (long)(pSrcEnd - pSrc);
				if (ptr3 != ptr + this._bufLen)
				{
					ptr3 = ptr + this._bufLen;
				}
				while (ptr2 < ptr3 && this._xmlCharType.IsAttributeValueChar(c = *pSrc) && c <= '\u007f')
				{
					*(ptr2++) = (byte)c;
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
							goto IL_12F;
						case '\n':
							ptr2 = XmlUtf8RawTextWriter.LineFeedEntity(ptr2);
							goto IL_15B;
						case '\v':
						case '\f':
							break;
						case '\r':
							ptr2 = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr2);
							goto IL_15B;
						default:
							if (c == '"')
							{
								ptr2 = XmlUtf8RawTextWriter.QuoteEntity(ptr2);
								goto IL_15B;
							}
							if (c == '&')
							{
								if (pSrc + 1 == pSrcEnd)
								{
									this._endsWithAmpersand = true;
								}
								else if (pSrc[1] != '{')
								{
									ptr2 = XmlUtf8RawTextWriter.AmpEntity(ptr2);
									goto IL_15B;
								}
								*(ptr2++) = (byte)c;
								goto IL_15B;
							}
							break;
						}
					}
					else if (c == '\'' || c == '<' || c == '>')
					{
						goto IL_12F;
					}
					base.EncodeChar(ref pSrc, pSrcEnd, ref ptr2);
					continue;
					IL_15B:
					pSrc++;
					continue;
					IL_12F:
					*(ptr2++) = (byte)c;
					goto IL_15B;
				}
				this._bufPos = (int)((long)(ptr2 - ptr));
				this.FlushBuffer();
				ptr2 = ptr + 1;
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			array = null;
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x000888B4 File Offset: 0x000874B4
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
			char c = '\0';
			for (;;)
			{
				byte* ptr3 = ptr2 + (long)(pSrcEnd - pSrc);
				if (ptr3 != ptr + this._bufLen)
				{
					ptr3 = ptr + this._bufLen;
				}
				while (ptr2 < ptr3 && this._xmlCharType.IsAttributeValueChar(c = *pSrc) && c < '\u0080')
				{
					*(ptr2++) = (byte)c;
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
							goto IL_13B;
						case '\n':
							ptr2 = XmlUtf8RawTextWriter.LineFeedEntity(ptr2);
							goto IL_1CC;
						case '\v':
						case '\f':
							break;
						case '\r':
							ptr2 = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr2);
							goto IL_1CC;
						default:
							if (c == '"')
							{
								ptr2 = XmlUtf8RawTextWriter.QuoteEntity(ptr2);
								goto IL_1CC;
							}
							if (c == '&')
							{
								if (pSrc + 1 == pSrcEnd)
								{
									this._endsWithAmpersand = true;
								}
								else if (pSrc[1] != '{')
								{
									ptr2 = XmlUtf8RawTextWriter.AmpEntity(ptr2);
									goto IL_1CC;
								}
								*(ptr2++) = (byte)c;
								goto IL_1CC;
							}
							break;
						}
					}
					else if (c == '\'' || c == '<' || c == '>')
					{
						goto IL_13B;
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
						*(ptr2++) = 37;
						*(ptr2++) = (byte)HexConverter.ToCharUpper(*ptr5 >> 4);
						*(ptr2++) = (byte)HexConverter.ToCharUpper((int)(*ptr5));
						ptr5++;
					}
					array2 = null;
					continue;
					IL_1CC:
					pSrc++;
					continue;
					IL_13B:
					*(ptr2++) = (byte)c;
					goto IL_1CC;
				}
				this._bufPos = (int)((long)(ptr2 - ptr));
				this.FlushBuffer();
				ptr2 = ptr + 1;
			}
			this._bufPos = (int)((long)(ptr2 - ptr));
			array = null;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00088AA8 File Offset: 0x000876A8
		private void OutputRestAmps()
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 97;
			byte[] bufBytes2 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes2[bufPos] = 109;
			byte[] bufBytes3 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes3[bufPos] = 112;
			byte[] bufBytes4 = this._bufBytes;
			bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes4[bufPos] = 59;
		}

		// Token: 0x04000281 RID: 641
		protected ByteStack _elementScope;

		// Token: 0x04000282 RID: 642
		protected ElementProperties _currentElementProperties;

		// Token: 0x04000283 RID: 643
		private AttributeProperties _currentAttributeProperties;

		// Token: 0x04000284 RID: 644
		private bool _endsWithAmpersand;

		// Token: 0x04000285 RID: 645
		private byte[] _uriEscapingBuffer;

		// Token: 0x04000286 RID: 646
		private string _mediaType;

		// Token: 0x04000287 RID: 647
		private bool _doNotEscapeUriAttributes;

		// Token: 0x04000288 RID: 648
		protected static TernaryTreeReadOnly _elementPropertySearch;

		// Token: 0x04000289 RID: 649
		protected static TernaryTreeReadOnly _attributePropertySearch;
	}
}
