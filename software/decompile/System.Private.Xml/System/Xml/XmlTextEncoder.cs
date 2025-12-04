using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace System.Xml
{
	// Token: 0x02000171 RID: 369
	internal class XmlTextEncoder
	{
		// Token: 0x060010FE RID: 4350 RVA: 0x000AFDB2 File Offset: 0x000AE9B2
		internal XmlTextEncoder(TextWriter textWriter)
		{
			this._textWriter = textWriter;
			this._quoteChar = '"';
			this._xmlCharType = XmlCharType.Instance;
		}

		// Token: 0x17000636 RID: 1590
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x000AFDD4 File Offset: 0x000AE9D4
		internal char QuoteChar
		{
			set
			{
				this._quoteChar = value;
			}
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x000AFDDD File Offset: 0x000AE9DD
		internal void StartAttribute(bool cacheAttrValue)
		{
			this._inAttribute = true;
			this._cacheAttrValue = cacheAttrValue;
			if (cacheAttrValue)
			{
				if (this._attrValue == null)
				{
					this._attrValue = new StringBuilder();
					return;
				}
				this._attrValue.Length = 0;
			}
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x000AFE10 File Offset: 0x000AEA10
		internal void EndAttribute()
		{
			if (this._cacheAttrValue)
			{
				this._attrValue.Length = 0;
			}
			this._inAttribute = false;
			this._cacheAttrValue = false;
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x000AFE34 File Offset: 0x000AEA34
		internal string AttributeValue
		{
			get
			{
				if (this._cacheAttrValue)
				{
					return this._attrValue.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x000AFE4F File Offset: 0x000AEA4F
		internal void WriteSurrogateChar(char lowChar, char highChar)
		{
			if (!XmlCharType.IsLowSurrogate((int)lowChar) || !XmlCharType.IsHighSurrogate((int)highChar))
			{
				throw XmlConvert.CreateInvalidSurrogatePairException(lowChar, highChar);
			}
			this._textWriter.Write(highChar);
			this._textWriter.Write(lowChar);
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x000AFE84 File Offset: 0x000AEA84
		internal void Write(char[] array, int offset, int count)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (0 > offset)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (0 > count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count > array.Length - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._cacheAttrValue)
			{
				this._attrValue.Append(array, offset, count);
			}
			int num = offset + count;
			int num2 = offset;
			char c = '\0';
			for (;;)
			{
				int num3 = num2;
				while (num2 < num && this._xmlCharType.IsAttributeValueChar(c = array[num2]))
				{
					num2++;
				}
				if (num3 < num2)
				{
					this._textWriter.Write(array, num3, num2 - num3);
				}
				if (num2 == num)
				{
					return;
				}
				if (c <= '&')
				{
					switch (c)
					{
					case '\t':
						this._textWriter.Write(c);
						break;
					case '\n':
					case '\r':
						if (this._inAttribute)
						{
							this.WriteCharEntityImpl(c);
						}
						else
						{
							this._textWriter.Write(c);
						}
						break;
					case '\v':
					case '\f':
						goto IL_19F;
					default:
						if (c != '"')
						{
							if (c != '&')
							{
								goto IL_19F;
							}
							this.WriteEntityRefImpl("amp");
						}
						else if (this._inAttribute && this._quoteChar == c)
						{
							this.WriteEntityRefImpl("quot");
						}
						else
						{
							this._textWriter.Write('"');
						}
						break;
					}
				}
				else if (c != '\'')
				{
					if (c != '<')
					{
						if (c != '>')
						{
							goto IL_19F;
						}
						this.WriteEntityRefImpl("gt");
					}
					else
					{
						this.WriteEntityRefImpl("lt");
					}
				}
				else if (this._inAttribute && this._quoteChar == c)
				{
					this.WriteEntityRefImpl("apos");
				}
				else
				{
					this._textWriter.Write('\'');
				}
				IL_1DE:
				num2++;
				continue;
				IL_19F:
				if (XmlCharType.IsHighSurrogate((int)c))
				{
					if (num2 + 1 < num)
					{
						this.WriteSurrogateChar(array[++num2], c);
						goto IL_1DE;
					}
					break;
				}
				else
				{
					if (XmlCharType.IsLowSurrogate((int)c))
					{
						goto Block_23;
					}
					this.WriteCharEntityImpl(c);
					goto IL_1DE;
				}
			}
			throw new ArgumentException(SR.Xml_SurrogatePairSplit);
			Block_23:
			throw XmlConvert.CreateInvalidHighSurrogateCharException(c);
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x000B0078 File Offset: 0x000AEC78
		internal void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			if (!XmlCharType.IsLowSurrogate((int)lowChar) || !XmlCharType.IsHighSurrogate((int)highChar))
			{
				throw XmlConvert.CreateInvalidSurrogatePairException(lowChar, highChar);
			}
			int num = XmlCharType.CombineSurrogateChar((int)lowChar, (int)highChar);
			if (this._cacheAttrValue)
			{
				this._attrValue.Append(highChar);
				this._attrValue.Append(lowChar);
			}
			this._textWriter.Write("&#x");
			this._textWriter.Write(num.ToString("X", NumberFormatInfo.InvariantInfo));
			this._textWriter.Write(';');
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x000B0100 File Offset: 0x000AED00
		internal void Write(string text)
		{
			if (text == null)
			{
				return;
			}
			if (this._cacheAttrValue)
			{
				this._attrValue.Append(text);
			}
			int length = text.Length;
			int i = 0;
			int num = 0;
			char c = '\0';
			for (;;)
			{
				if (i >= length || !this._xmlCharType.IsAttributeValueChar(c = text[i]))
				{
					if (i == length)
					{
						break;
					}
					if (this._inAttribute)
					{
						if (c != '\t')
						{
							goto IL_89;
						}
						i++;
					}
					else
					{
						if (c != '\t' && c != '\n' && c != '\r' && c != '"' && c != '\'')
						{
							goto IL_89;
						}
						i++;
					}
				}
				else
				{
					i++;
				}
			}
			this._textWriter.Write(text);
			return;
			IL_89:
			char[] helperBuffer = new char[256];
			for (;;)
			{
				if (num < i)
				{
					this.WriteStringFragment(text, num, i - num, helperBuffer);
				}
				if (i == length)
				{
					return;
				}
				if (c <= '&')
				{
					switch (c)
					{
					case '\t':
						this._textWriter.Write(c);
						break;
					case '\n':
					case '\r':
						if (this._inAttribute)
						{
							this.WriteCharEntityImpl(c);
						}
						else
						{
							this._textWriter.Write(c);
						}
						break;
					case '\v':
					case '\f':
						goto IL_1B8;
					default:
						if (c != '"')
						{
							if (c != '&')
							{
								goto IL_1B8;
							}
							this.WriteEntityRefImpl("amp");
						}
						else if (this._inAttribute && this._quoteChar == c)
						{
							this.WriteEntityRefImpl("quot");
						}
						else
						{
							this._textWriter.Write('"');
						}
						break;
					}
				}
				else if (c != '\'')
				{
					if (c != '<')
					{
						if (c != '>')
						{
							goto IL_1B8;
						}
						this.WriteEntityRefImpl("gt");
					}
					else
					{
						this.WriteEntityRefImpl("lt");
					}
				}
				else if (this._inAttribute && this._quoteChar == c)
				{
					this.WriteEntityRefImpl("apos");
				}
				else
				{
					this._textWriter.Write('\'');
				}
				IL_1FE:
				i++;
				num = i;
				while (i < length)
				{
					if (!this._xmlCharType.IsAttributeValueChar(c = text[i]))
					{
						break;
					}
					i++;
				}
				continue;
				IL_1B8:
				if (XmlCharType.IsHighSurrogate((int)c))
				{
					if (i + 1 < length)
					{
						this.WriteSurrogateChar(text[++i], c);
						goto IL_1FE;
					}
					break;
				}
				else
				{
					if (XmlCharType.IsLowSurrogate((int)c))
					{
						goto Block_27;
					}
					this.WriteCharEntityImpl(c);
					goto IL_1FE;
				}
			}
			throw XmlConvert.CreateInvalidSurrogatePairException(text[i], c);
			Block_27:
			throw XmlConvert.CreateInvalidHighSurrogateCharException(c);
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x000B033C File Offset: 0x000AEF3C
		internal void WriteRawWithSurrogateChecking(string text)
		{
			if (text == null)
			{
				return;
			}
			if (this._cacheAttrValue)
			{
				this._attrValue.Append(text);
			}
			int length = text.Length;
			int num = 0;
			char c = '\0';
			char c2;
			for (;;)
			{
				if (num >= length || (!this._xmlCharType.IsCharData(c = text[num]) && c >= ' '))
				{
					if (num == length)
					{
						goto IL_9B;
					}
					if (XmlCharType.IsHighSurrogate((int)c))
					{
						if (num + 1 >= length)
						{
							goto IL_7B;
						}
						c2 = text[num + 1];
						if (!XmlCharType.IsLowSurrogate((int)c2))
						{
							break;
						}
						num += 2;
					}
					else
					{
						if (XmlCharType.IsLowSurrogate((int)c))
						{
							goto Block_9;
						}
						num++;
					}
				}
				else
				{
					num++;
				}
			}
			throw XmlConvert.CreateInvalidSurrogatePairException(c2, c);
			IL_7B:
			throw new ArgumentException(SR.Xml_InvalidSurrogateMissingLowChar);
			Block_9:
			throw XmlConvert.CreateInvalidHighSurrogateCharException(c);
			IL_9B:
			this._textWriter.Write(text);
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x000B03F0 File Offset: 0x000AEFF0
		internal void WriteRaw(char[] array, int offset, int count)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (0 > count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (0 > offset)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count > array.Length - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._cacheAttrValue)
			{
				this._attrValue.Append(array, offset, count);
			}
			this._textWriter.Write(array, offset, count);
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x000B0464 File Offset: 0x000AF064
		internal void WriteCharEntity(char ch)
		{
			if (XmlCharType.IsSurrogate((int)ch))
			{
				throw new ArgumentException(SR.Xml_InvalidSurrogateMissingLowChar);
			}
			int num = (int)ch;
			string text = num.ToString("X", NumberFormatInfo.InvariantInfo);
			if (this._cacheAttrValue)
			{
				this._attrValue.Append("&#x");
				this._attrValue.Append(text);
				this._attrValue.Append(';');
			}
			this.WriteCharEntityImpl(text);
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x000B04D3 File Offset: 0x000AF0D3
		internal void WriteEntityRef(string name)
		{
			if (this._cacheAttrValue)
			{
				this._attrValue.Append('&');
				this._attrValue.Append(name);
				this._attrValue.Append(';');
			}
			this.WriteEntityRefImpl(name);
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x000B0510 File Offset: 0x000AF110
		private void WriteStringFragment(string str, int offset, int count, char[] helperBuffer)
		{
			int num = helperBuffer.Length;
			while (count > 0)
			{
				int num2 = count;
				if (num2 > num)
				{
					num2 = num;
				}
				str.CopyTo(offset, helperBuffer, 0, num2);
				this._textWriter.Write(helperBuffer, 0, num2);
				offset += num2;
				count -= num2;
			}
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x000B0554 File Offset: 0x000AF154
		private void WriteCharEntityImpl(char ch)
		{
			int num = (int)ch;
			this.WriteCharEntityImpl(num.ToString("X", NumberFormatInfo.InvariantInfo));
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x000B057A File Offset: 0x000AF17A
		private void WriteCharEntityImpl(string strVal)
		{
			this._textWriter.Write("&#x");
			this._textWriter.Write(strVal);
			this._textWriter.Write(';');
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x000B05A5 File Offset: 0x000AF1A5
		private void WriteEntityRefImpl(string name)
		{
			this._textWriter.Write('&');
			this._textWriter.Write(name);
			this._textWriter.Write(';');
		}

		// Token: 0x0400071F RID: 1823
		private readonly TextWriter _textWriter;

		// Token: 0x04000720 RID: 1824
		private bool _inAttribute;

		// Token: 0x04000721 RID: 1825
		private char _quoteChar;

		// Token: 0x04000722 RID: 1826
		private StringBuilder _attrValue;

		// Token: 0x04000723 RID: 1827
		private bool _cacheAttrValue;

		// Token: 0x04000724 RID: 1828
		private XmlCharType _xmlCharType;
	}
}
