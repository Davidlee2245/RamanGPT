using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Xml
{
	// Token: 0x020001CF RID: 463
	[Nullable(0)]
	[NullableContext(1)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class XmlTextWriter : XmlWriter
	{
		// Token: 0x06001404 RID: 5124 RVA: 0x000CCDBC File Offset: 0x000CB9BC
		private static char[] CreateDefaultIndentChars()
		{
			char[] array = new char[64];
			array.AsSpan<char>().Fill(' ');
			return array;
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x000CCDE4 File Offset: 0x000CB9E4
		private XmlTextWriter()
		{
			this._namespaces = true;
			this._formatting = Formatting.None;
			this._indentation = 2;
			this._indentChars = XmlTextWriter.s_defaultIndentChars;
			this._nsStack = new XmlTextWriter.Namespace[8];
			this._nsTop = -1;
			this._stack = new XmlTextWriter.TagInfo[10];
			this._top = 0;
			this._stack[this._top].Init(-1);
			this._quoteChar = '"';
			this._stateTable = XmlTextWriter.s_stateTableDefault;
			this._currentState = XmlTextWriter.State.Start;
			this._lastToken = XmlTextWriter.Token.Empty;
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x000CCE84 File Offset: 0x000CBA84
		public XmlTextWriter(Stream w, [Nullable(2)] Encoding encoding) : this()
		{
			this._encoding = encoding;
			if (encoding != null)
			{
				this._textWriter = new StreamWriter(w, encoding);
			}
			else
			{
				this._textWriter = new StreamWriter(w);
			}
			this._xmlEncoder = new XmlTextEncoder(this._textWriter);
			this._xmlEncoder.QuoteChar = this._quoteChar;
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x000CCEDE File Offset: 0x000CBADE
		public XmlTextWriter(string filename, [Nullable(2)] Encoding encoding) : this(new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.Read), encoding)
		{
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x000CCEF0 File Offset: 0x000CBAF0
		public XmlTextWriter(TextWriter w) : this()
		{
			this._textWriter = w;
			this._encoding = w.Encoding;
			this._xmlEncoder = new XmlTextEncoder(w);
			this._xmlEncoder.QuoteChar = this._quoteChar;
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001409 RID: 5129 RVA: 0x000CCF28 File Offset: 0x000CBB28
		[Nullable(2)]
		public Stream BaseStream
		{
			[NullableContext(2)]
			get
			{
				StreamWriter streamWriter = this._textWriter as StreamWriter;
				if (streamWriter != null)
				{
					return streamWriter.BaseStream;
				}
				return null;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x000CCF4C File Offset: 0x000CBB4C
		// (set) Token: 0x0600140B RID: 5131 RVA: 0x000CCF54 File Offset: 0x000CBB54
		public bool Namespaces
		{
			get
			{
				return this._namespaces;
			}
			set
			{
				if (this._currentState != XmlTextWriter.State.Start)
				{
					throw new InvalidOperationException(SR.Xml_NotInWriteState);
				}
				this._namespaces = value;
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x000CCF70 File Offset: 0x000CBB70
		// (set) Token: 0x0600140D RID: 5133 RVA: 0x000CCF78 File Offset: 0x000CBB78
		public Formatting Formatting
		{
			get
			{
				return this._formatting;
			}
			set
			{
				this._formatting = value;
				this._indented = (value == Formatting.Indented);
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x000CCF8B File Offset: 0x000CBB8B
		// (set) Token: 0x0600140F RID: 5135 RVA: 0x000CCF93 File Offset: 0x000CBB93
		public int Indentation
		{
			get
			{
				return this._indentation;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SR.Xml_InvalidIndentation);
				}
				this._indentation = value;
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x000CCFAB File Offset: 0x000CBBAB
		// (set) Token: 0x06001411 RID: 5137 RVA: 0x000CCFB8 File Offset: 0x000CBBB8
		public char IndentChar
		{
			get
			{
				return this._indentChars[0];
			}
			set
			{
				if (value == ' ')
				{
					this._indentChars = XmlTextWriter.s_defaultIndentChars;
					return;
				}
				if (this._indentChars == XmlTextWriter.s_defaultIndentChars)
				{
					this._indentChars = new char[64];
				}
				for (int i = 0; i < 64; i++)
				{
					this._indentChars[i] = value;
				}
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x000CD006 File Offset: 0x000CBC06
		// (set) Token: 0x06001413 RID: 5139 RVA: 0x000CD00E File Offset: 0x000CBC0E
		public char QuoteChar
		{
			get
			{
				return this._quoteChar;
			}
			set
			{
				if (value != '"' && value != '\'')
				{
					throw new ArgumentException(SR.Xml_InvalidQuote);
				}
				this._quoteChar = value;
				this._xmlEncoder.QuoteChar = value;
			}
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x000CD038 File Offset: 0x000CBC38
		public override void WriteStartDocument()
		{
			this.StartDocument(-1);
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x000CD041 File Offset: 0x000CBC41
		public override void WriteStartDocument(bool standalone)
		{
			this.StartDocument(standalone ? 1 : 0);
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x000CD050 File Offset: 0x000CBC50
		public override void WriteEndDocument()
		{
			try
			{
				this.AutoCompleteAll();
				if (this._currentState != XmlTextWriter.State.Epilog)
				{
					if (this._currentState == XmlTextWriter.State.Closed)
					{
						throw new ArgumentException(SR.Xml_ClosedOrError);
					}
					throw new ArgumentException(SR.Xml_NoRoot);
				}
				else
				{
					this._stateTable = XmlTextWriter.s_stateTableDefault;
					this._currentState = XmlTextWriter.State.Start;
					this._lastToken = XmlTextWriter.Token.Empty;
				}
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x000CD0C4 File Offset: 0x000CBCC4
		[NullableContext(2)]
		public override void WriteDocType([Nullable(1)] string name, string pubid, string sysid, string subset)
		{
			try
			{
				this.ValidateName(name, false);
				this.AutoComplete(XmlTextWriter.Token.Doctype);
				this._textWriter.Write("<!DOCTYPE ");
				this._textWriter.Write(name);
				if (pubid != null)
				{
					this._textWriter.Write(" PUBLIC " + this._quoteChar.ToString());
					this._textWriter.Write(pubid);
					this._textWriter.Write(this._quoteChar.ToString() + " " + this._quoteChar.ToString());
					this._textWriter.Write(sysid);
					this._textWriter.Write(this._quoteChar);
				}
				else if (sysid != null)
				{
					this._textWriter.Write(" SYSTEM " + this._quoteChar.ToString());
					this._textWriter.Write(sysid);
					this._textWriter.Write(this._quoteChar);
				}
				if (subset != null)
				{
					this._textWriter.Write("[");
					this._textWriter.Write(subset);
					this._textWriter.Write("]");
				}
				this._textWriter.Write('>');
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x000CD21C File Offset: 0x000CBE1C
		[NullableContext(2)]
		public override void WriteStartElement(string prefix, [Nullable(1)] string localName, string ns)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.StartElement);
				this.PushStack();
				this._textWriter.Write('<');
				if (this._namespaces)
				{
					this._stack[this._top].defaultNs = this._stack[this._top - 1].defaultNs;
					if (this._stack[this._top - 1].defaultNsState != XmlTextWriter.NamespaceState.Uninitialized)
					{
						this._stack[this._top].defaultNsState = XmlTextWriter.NamespaceState.NotDeclaredButInScope;
					}
					this._stack[this._top].mixed = this._stack[this._top - 1].mixed;
					if (ns == null)
					{
						if (prefix != null && prefix.Length != 0 && this.LookupNamespace(prefix) == -1)
						{
							throw new ArgumentException(SR.Xml_UndefPrefix);
						}
					}
					else if (prefix == null)
					{
						string text = this.FindPrefix(ns);
						if (text != null)
						{
							prefix = text;
						}
						else
						{
							this.PushNamespace(null, ns, false);
						}
					}
					else if (prefix.Length == 0)
					{
						this.PushNamespace(null, ns, false);
					}
					else
					{
						if (ns.Length == 0)
						{
							prefix = null;
						}
						this.VerifyPrefixXml(prefix, ns);
						this.PushNamespace(prefix, ns, false);
					}
					this._stack[this._top].prefix = null;
					if (prefix != null && prefix.Length != 0)
					{
						this._stack[this._top].prefix = prefix;
						this._textWriter.Write(prefix);
						this._textWriter.Write(':');
					}
				}
				else if ((ns != null && ns.Length != 0) || (prefix != null && prefix.Length != 0))
				{
					throw new ArgumentException(SR.Xml_NoNamespaces);
				}
				this._stack[this._top].name = localName;
				this._textWriter.Write(localName);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x000CD40C File Offset: 0x000CC00C
		public override void WriteEndElement()
		{
			this.InternalWriteEndElement(false);
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x000CD415 File Offset: 0x000CC015
		public override void WriteFullEndElement()
		{
			this.InternalWriteEndElement(true);
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x000CD420 File Offset: 0x000CC020
		[NullableContext(2)]
		public override void WriteStartAttribute(string prefix, [Nullable(1)] string localName, string ns)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.StartAttribute);
				this._specialAttr = XmlTextWriter.SpecialAttr.None;
				if (this._namespaces)
				{
					if (prefix != null && prefix.Length == 0)
					{
						prefix = null;
					}
					if (ns == "http://www.w3.org/2000/xmlns/" && prefix == null && localName != "xmlns")
					{
						prefix = "xmlns";
					}
					if (prefix == "xml")
					{
						if (localName == "lang")
						{
							this._specialAttr = XmlTextWriter.SpecialAttr.XmlLang;
						}
						else if (localName == "space")
						{
							this._specialAttr = XmlTextWriter.SpecialAttr.XmlSpace;
						}
					}
					else if (prefix == "xmlns")
					{
						if ("http://www.w3.org/2000/xmlns/" != ns && ns != null)
						{
							throw new ArgumentException(SR.Xml_XmlnsBelongsToReservedNs);
						}
						if (localName == null || localName.Length == 0)
						{
							localName = prefix;
							prefix = null;
							this._prefixForXmlNs = null;
						}
						else
						{
							this._prefixForXmlNs = localName;
						}
						this._specialAttr = XmlTextWriter.SpecialAttr.XmlNs;
					}
					else if (prefix == null && localName == "xmlns")
					{
						if ("http://www.w3.org/2000/xmlns/" != ns && ns != null)
						{
							throw new ArgumentException(SR.Xml_XmlnsBelongsToReservedNs);
						}
						this._specialAttr = XmlTextWriter.SpecialAttr.XmlNs;
						this._prefixForXmlNs = null;
					}
					else if (ns == null)
					{
						if (prefix != null && this.LookupNamespace(prefix) == -1)
						{
							throw new ArgumentException(SR.Xml_UndefPrefix);
						}
					}
					else if (ns.Length == 0)
					{
						prefix = string.Empty;
					}
					else
					{
						this.VerifyPrefixXml(prefix, ns);
						if (prefix != null && this.LookupNamespaceInCurrentScope(prefix) != -1)
						{
							prefix = null;
						}
						string text = this.FindPrefix(ns);
						if (text != null && (prefix == null || prefix == text))
						{
							prefix = text;
						}
						else
						{
							if (prefix == null)
							{
								prefix = this.GeneratePrefix();
							}
							this.PushNamespace(prefix, ns, false);
						}
					}
					if (prefix != null && prefix.Length != 0)
					{
						this._textWriter.Write(prefix);
						this._textWriter.Write(':');
					}
				}
				else
				{
					if ((ns != null && ns.Length != 0) || (prefix != null && prefix.Length != 0))
					{
						throw new ArgumentException(SR.Xml_NoNamespaces);
					}
					if (localName == "xml:lang")
					{
						this._specialAttr = XmlTextWriter.SpecialAttr.XmlLang;
					}
					else if (localName == "xml:space")
					{
						this._specialAttr = XmlTextWriter.SpecialAttr.XmlSpace;
					}
				}
				this._xmlEncoder.StartAttribute(this._specialAttr > XmlTextWriter.SpecialAttr.None);
				this._textWriter.Write(localName);
				this._textWriter.Write('=');
				if (this._curQuoteChar != this._quoteChar)
				{
					this._curQuoteChar = this._quoteChar;
					this._xmlEncoder.QuoteChar = this._quoteChar;
				}
				this._textWriter.Write(this._curQuoteChar);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x000CD6C0 File Offset: 0x000CC2C0
		public override void WriteEndAttribute()
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.EndAttribute);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x000CD6F0 File Offset: 0x000CC2F0
		[NullableContext(2)]
		public override void WriteCData(string text)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.CData);
				if (text != null && text.Contains("]]>"))
				{
					throw new ArgumentException(SR.Xml_InvalidCDataChars);
				}
				this._textWriter.Write("<![CDATA[");
				if (text != null)
				{
					this._xmlEncoder.WriteRawWithSurrogateChecking(text);
				}
				this._textWriter.Write("]]>");
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x000CD76C File Offset: 0x000CC36C
		[NullableContext(2)]
		public override void WriteComment(string text)
		{
			try
			{
				if (text != null && (text.Contains("--") || (text.Length != 0 && text[text.Length - 1] == '-')))
				{
					throw new ArgumentException(SR.Xml_InvalidCommentChars);
				}
				this.AutoComplete(XmlTextWriter.Token.Comment);
				this._textWriter.Write("<!--");
				if (text != null)
				{
					this._xmlEncoder.WriteRawWithSurrogateChecking(text);
				}
				this._textWriter.Write("-->");
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x000CD800 File Offset: 0x000CC400
		public override void WriteProcessingInstruction(string name, [Nullable(2)] string text)
		{
			try
			{
				if (text != null && text.Contains("?>"))
				{
					throw new ArgumentException(SR.Xml_InvalidPiChars);
				}
				if (string.Compare(name, "xml", StringComparison.OrdinalIgnoreCase) == 0 && this._stateTable == XmlTextWriter.s_stateTableDocument)
				{
					throw new ArgumentException(SR.Xml_DupXmlDecl);
				}
				this.AutoComplete(XmlTextWriter.Token.PI);
				this.InternalWriteProcessingInstruction(name, text);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x000CD87C File Offset: 0x000CC47C
		public override void WriteEntityRef(string name)
		{
			try
			{
				this.ValidateName(name, false);
				this.AutoComplete(XmlTextWriter.Token.Content);
				this._xmlEncoder.WriteEntityRef(name);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x000CD8C4 File Offset: 0x000CC4C4
		public override void WriteCharEntity(char ch)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.Content);
				this._xmlEncoder.WriteCharEntity(ch);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x000CD904 File Offset: 0x000CC504
		[NullableContext(2)]
		public override void WriteWhitespace(string ws)
		{
			try
			{
				if (ws == null)
				{
					ws = string.Empty;
				}
				if (!this._xmlCharType.IsOnlyWhitespace(ws))
				{
					throw new ArgumentException(SR.Xml_NonWhitespace);
				}
				this.AutoComplete(XmlTextWriter.Token.Whitespace);
				this._xmlEncoder.Write(ws);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x000CD964 File Offset: 0x000CC564
		[NullableContext(2)]
		public override void WriteString(string text)
		{
			try
			{
				if (text != null && text.Length != 0)
				{
					this.AutoComplete(XmlTextWriter.Token.Content);
					this._xmlEncoder.Write(text);
				}
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x000CD9AC File Offset: 0x000CC5AC
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.Content);
				this._xmlEncoder.WriteSurrogateCharEntity(lowChar, highChar);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x000CD9EC File Offset: 0x000CC5EC
		public override void WriteChars(char[] buffer, int index, int count)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.Content);
				this._xmlEncoder.Write(buffer, index, count);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x000CDA2C File Offset: 0x000CC62C
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.RawData);
				this._xmlEncoder.WriteRaw(buffer, index, count);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x000CDA6C File Offset: 0x000CC66C
		public override void WriteRaw(string data)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.RawData);
				this._xmlEncoder.WriteRawWithSurrogateChecking(data);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x000CDAAC File Offset: 0x000CC6AC
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			try
			{
				if (!this._flush)
				{
					this.AutoComplete(XmlTextWriter.Token.Base64);
				}
				this._flush = true;
				if (this._base64Encoder == null)
				{
					this._base64Encoder = new XmlTextWriterBase64Encoder(this._xmlEncoder);
				}
				this._base64Encoder.Encode(buffer, index, count);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x000CDB14 File Offset: 0x000CC714
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.Content);
				BinHexEncoder.Encode(buffer, index, count, this);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x0600142A RID: 5162 RVA: 0x000CDB50 File Offset: 0x000CC750
		public override WriteState WriteState
		{
			get
			{
				switch (this._currentState)
				{
				case XmlTextWriter.State.Start:
					return WriteState.Start;
				case XmlTextWriter.State.Prolog:
				case XmlTextWriter.State.PostDTD:
					return WriteState.Prolog;
				case XmlTextWriter.State.Element:
					return WriteState.Element;
				case XmlTextWriter.State.Attribute:
				case XmlTextWriter.State.AttrOnly:
					return WriteState.Attribute;
				case XmlTextWriter.State.Content:
				case XmlTextWriter.State.Epilog:
					return WriteState.Content;
				case XmlTextWriter.State.Error:
					return WriteState.Error;
				case XmlTextWriter.State.Closed:
					return WriteState.Closed;
				default:
					return WriteState.Error;
				}
			}
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x000CDBA4 File Offset: 0x000CC7A4
		public override void Close()
		{
			try
			{
				this.AutoCompleteAll();
			}
			catch
			{
			}
			finally
			{
				this._currentState = XmlTextWriter.State.Closed;
				this._textWriter.Dispose();
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x000CDBEC File Offset: 0x000CC7EC
		public override void Flush()
		{
			this._textWriter.Flush();
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x000CDBFC File Offset: 0x000CC7FC
		public override void WriteName(string name)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.Content);
				this.InternalWriteName(name, false);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x000CDC38 File Offset: 0x000CC838
		public override void WriteQualifiedName(string localName, [Nullable(2)] string ns)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.Content);
				if (this._namespaces)
				{
					if (ns != null && ns.Length != 0 && ns != this._stack[this._top].defaultNs)
					{
						string text = this.FindPrefix(ns);
						if (text == null)
						{
							if (this._currentState != XmlTextWriter.State.Attribute)
							{
								throw new ArgumentException(SR.Format(SR.Xml_UndefNamespace, ns));
							}
							text = this.GeneratePrefix();
							this.PushNamespace(text, ns, false);
						}
						if (text.Length != 0)
						{
							this.InternalWriteName(text, true);
							this._textWriter.Write(':');
						}
					}
				}
				else if (ns != null && ns.Length != 0)
				{
					throw new ArgumentException(SR.Xml_NoNamespaces);
				}
				this.InternalWriteName(localName, true);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x000CDD18 File Offset: 0x000CC918
		[return: Nullable(2)]
		public override string LookupPrefix(string ns)
		{
			if (ns == null || ns.Length == 0)
			{
				throw new ArgumentException(SR.Xml_EmptyName);
			}
			string text = this.FindPrefix(ns);
			if (text == null && ns == this._stack[this._top].defaultNs)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06001430 RID: 5168 RVA: 0x000CDD6C File Offset: 0x000CC96C
		public override XmlSpace XmlSpace
		{
			get
			{
				for (int i = this._top; i > 0; i--)
				{
					XmlSpace xmlSpace = this._stack[i].xmlSpace;
					if (xmlSpace != XmlSpace.None)
					{
						return xmlSpace;
					}
				}
				return XmlSpace.None;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001431 RID: 5169 RVA: 0x000CDDA4 File Offset: 0x000CC9A4
		[Nullable(2)]
		public override string XmlLang
		{
			[NullableContext(2)]
			get
			{
				for (int i = this._top; i > 0; i--)
				{
					string xmlLang = this._stack[i].xmlLang;
					if (xmlLang != null)
					{
						return xmlLang;
					}
				}
				return null;
			}
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x000CDDDC File Offset: 0x000CC9DC
		public override void WriteNmToken(string name)
		{
			try
			{
				this.AutoComplete(XmlTextWriter.Token.Content);
				if (name == null || name.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyName);
				}
				if (!ValidateNames.IsNmtokenNoNamespaces(name))
				{
					throw new ArgumentException(SR.Format(SR.Xml_InvalidNameChars, name));
				}
				this._textWriter.Write(name);
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x000CDE48 File Offset: 0x000CCA48
		private void StartDocument(int standalone)
		{
			try
			{
				if (this._currentState != XmlTextWriter.State.Start)
				{
					throw new InvalidOperationException(SR.Xml_NotTheFirst);
				}
				this._stateTable = XmlTextWriter.s_stateTableDocument;
				this._currentState = XmlTextWriter.State.Prolog;
				StringBuilder stringBuilder = new StringBuilder(128);
				stringBuilder.Append("version=" + this._quoteChar.ToString() + "1.0" + this._quoteChar.ToString());
				if (this._encoding != null)
				{
					stringBuilder.Append(" encoding=");
					stringBuilder.Append(this._quoteChar);
					stringBuilder.Append(this._encoding.WebName);
					stringBuilder.Append(this._quoteChar);
				}
				if (standalone >= 0)
				{
					stringBuilder.Append(" standalone=");
					stringBuilder.Append(this._quoteChar);
					stringBuilder.Append((standalone == 0) ? "no" : "yes");
					stringBuilder.Append(this._quoteChar);
				}
				this.InternalWriteProcessingInstruction("xml", stringBuilder.ToString());
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x000CDF60 File Offset: 0x000CCB60
		private void AutoComplete(XmlTextWriter.Token token)
		{
			if (this._currentState == XmlTextWriter.State.Closed)
			{
				throw new InvalidOperationException(SR.Xml_Closed);
			}
			if (this._currentState == XmlTextWriter.State.Error)
			{
				throw new InvalidOperationException(SR.Format(SR.Xml_WrongToken, XmlTextWriter.s_tokenName[(int)token], XmlTextWriter.s_stateName[8]));
			}
			XmlTextWriter.State state = this._stateTable[(int)(token * XmlTextWriter.Token.EndAttribute + (int)this._currentState)];
			if (state == XmlTextWriter.State.Error)
			{
				throw new InvalidOperationException(SR.Format(SR.Xml_WrongToken, XmlTextWriter.s_tokenName[(int)token], XmlTextWriter.s_stateName[(int)this._currentState]));
			}
			switch (token)
			{
			case XmlTextWriter.Token.PI:
			case XmlTextWriter.Token.Comment:
			case XmlTextWriter.Token.CData:
			case XmlTextWriter.Token.StartElement:
				if (this._currentState == XmlTextWriter.State.Attribute)
				{
					this.WriteEndAttributeQuote();
					this.WriteEndStartTag(false);
				}
				else if (this._currentState == XmlTextWriter.State.Element)
				{
					this.WriteEndStartTag(false);
				}
				if (token == XmlTextWriter.Token.CData)
				{
					this._stack[this._top].mixed = true;
				}
				else if (this._indented && this._currentState != XmlTextWriter.State.Start)
				{
					this.Indent(false);
				}
				break;
			case XmlTextWriter.Token.Doctype:
				if (this._indented && this._currentState != XmlTextWriter.State.Start)
				{
					this.Indent(false);
				}
				break;
			case XmlTextWriter.Token.EndElement:
			case XmlTextWriter.Token.LongEndElement:
				if (this._flush)
				{
					this.FlushEncoders();
				}
				if (this._currentState == XmlTextWriter.State.Attribute)
				{
					this.WriteEndAttributeQuote();
				}
				if (this._currentState == XmlTextWriter.State.Content)
				{
					token = XmlTextWriter.Token.LongEndElement;
				}
				else
				{
					this.WriteEndStartTag(token == XmlTextWriter.Token.EndElement);
				}
				if (XmlTextWriter.s_stateTableDocument == this._stateTable && this._top == 1)
				{
					state = XmlTextWriter.State.Epilog;
				}
				break;
			case XmlTextWriter.Token.StartAttribute:
				if (this._flush)
				{
					this.FlushEncoders();
				}
				if (this._currentState == XmlTextWriter.State.Attribute)
				{
					this.WriteEndAttributeQuote();
					this._textWriter.Write(' ');
				}
				else if (this._currentState == XmlTextWriter.State.Element)
				{
					this._textWriter.Write(' ');
				}
				break;
			case XmlTextWriter.Token.EndAttribute:
				if (this._flush)
				{
					this.FlushEncoders();
				}
				this.WriteEndAttributeQuote();
				break;
			case XmlTextWriter.Token.Content:
			case XmlTextWriter.Token.Base64:
			case XmlTextWriter.Token.RawData:
			case XmlTextWriter.Token.Whitespace:
				if (token != XmlTextWriter.Token.Base64 && this._flush)
				{
					this.FlushEncoders();
				}
				if (this._currentState == XmlTextWriter.State.Element && this._lastToken != XmlTextWriter.Token.Content)
				{
					this.WriteEndStartTag(false);
				}
				if (state == XmlTextWriter.State.Content)
				{
					this._stack[this._top].mixed = true;
				}
				break;
			default:
				throw new InvalidOperationException(SR.Xml_InvalidOperation);
			}
			this._currentState = state;
			this._lastToken = token;
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x000CE1C5 File Offset: 0x000CCDC5
		private void AutoCompleteAll()
		{
			if (this._flush)
			{
				this.FlushEncoders();
			}
			while (this._top > 0)
			{
				this.WriteEndElement();
			}
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x000CE1E8 File Offset: 0x000CCDE8
		private void InternalWriteEndElement(bool longFormat)
		{
			try
			{
				if (this._top <= 0)
				{
					throw new InvalidOperationException(SR.Xml_NoStartTag);
				}
				this.AutoComplete(longFormat ? XmlTextWriter.Token.LongEndElement : XmlTextWriter.Token.EndElement);
				if (this._lastToken == XmlTextWriter.Token.LongEndElement)
				{
					if (this._indented)
					{
						this.Indent(true);
					}
					this._textWriter.Write(XmlTextWriter.s_selfClosingTagOpen);
					if (this._namespaces && this._stack[this._top].prefix != null)
					{
						this._textWriter.Write(this._stack[this._top].prefix);
						this._textWriter.Write(':');
					}
					this._textWriter.Write(this._stack[this._top].name);
					this._textWriter.Write('>');
				}
				int prevNsTop = this._stack[this._top].prevNsTop;
				if (this._useNsHashtable && prevNsTop < this._nsTop)
				{
					this.PopNamespaces(prevNsTop + 1, this._nsTop);
				}
				this._nsTop = prevNsTop;
				this._top--;
			}
			catch
			{
				this._currentState = XmlTextWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x000CE334 File Offset: 0x000CCF34
		private void WriteEndStartTag(bool empty)
		{
			this._xmlEncoder.StartAttribute(false);
			for (int i = this._nsTop; i > this._stack[this._top].prevNsTop; i--)
			{
				if (!this._nsStack[i].declared)
				{
					this._textWriter.Write(" xmlns:");
					this._textWriter.Write(this._nsStack[i].prefix);
					this._textWriter.Write('=');
					this._textWriter.Write(this._quoteChar);
					this._xmlEncoder.Write(this._nsStack[i].ns);
					this._textWriter.Write(this._quoteChar);
				}
			}
			if (this._stack[this._top].defaultNs != this._stack[this._top - 1].defaultNs && this._stack[this._top].defaultNsState == XmlTextWriter.NamespaceState.DeclaredButNotWrittenOut)
			{
				this._textWriter.Write(" xmlns=");
				this._textWriter.Write(this._quoteChar);
				this._xmlEncoder.Write(this._stack[this._top].defaultNs);
				this._textWriter.Write(this._quoteChar);
				this._stack[this._top].defaultNsState = XmlTextWriter.NamespaceState.DeclaredAndWrittenOut;
			}
			this._xmlEncoder.EndAttribute();
			if (empty)
			{
				this._textWriter.Write(XmlTextWriter.s_closeTagEnd);
				return;
			}
			this._textWriter.Write('>');
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x000CE4EA File Offset: 0x000CD0EA
		private void WriteEndAttributeQuote()
		{
			if (this._specialAttr != XmlTextWriter.SpecialAttr.None)
			{
				this.HandleSpecialAttribute();
			}
			this._xmlEncoder.EndAttribute();
			this._textWriter.Write(this._curQuoteChar);
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x000CE518 File Offset: 0x000CD118
		private void Indent(bool beforeEndElement)
		{
			if (this._top == 0)
			{
				this._textWriter.WriteLine();
				return;
			}
			if (!this._stack[this._top].mixed)
			{
				this._textWriter.WriteLine();
				int i = (beforeEndElement ? (this._top - 1) : this._top) * this._indentation;
				if (i <= this._indentChars.Length)
				{
					this._textWriter.Write(this._indentChars, 0, i);
					return;
				}
				while (i > 0)
				{
					this._textWriter.Write(this._indentChars, 0, Math.Min(i, this._indentChars.Length));
					i -= this._indentChars.Length;
				}
			}
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x000CE5C8 File Offset: 0x000CD1C8
		private void PushNamespace(string prefix, string ns, bool declared)
		{
			if ("http://www.w3.org/2000/xmlns/" == ns)
			{
				throw new ArgumentException(SR.Xml_CanNotBindToReservedNamespace);
			}
			if (prefix == null)
			{
				XmlTextWriter.NamespaceState defaultNsState = this._stack[this._top].defaultNsState;
				if (defaultNsState > XmlTextWriter.NamespaceState.NotDeclaredButInScope)
				{
					if (defaultNsState != XmlTextWriter.NamespaceState.DeclaredButNotWrittenOut)
					{
						return;
					}
				}
				else
				{
					this._stack[this._top].defaultNs = ns;
				}
				this._stack[this._top].defaultNsState = (declared ? XmlTextWriter.NamespaceState.DeclaredAndWrittenOut : XmlTextWriter.NamespaceState.DeclaredButNotWrittenOut);
				return;
			}
			if (prefix.Length != 0 && ns.Length == 0)
			{
				throw new ArgumentException(SR.Xml_PrefixForEmptyNs);
			}
			int num = this.LookupNamespace(prefix);
			if (num != -1 && this._nsStack[num].ns == ns)
			{
				if (declared)
				{
					this._nsStack[num].declared = true;
					return;
				}
			}
			else
			{
				if (declared && num != -1 && num > this._stack[this._top].prevNsTop)
				{
					this._nsStack[num].declared = true;
				}
				this.AddNamespace(prefix, ns, declared);
			}
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x000CE6D8 File Offset: 0x000CD2D8
		private void AddNamespace(string prefix, string ns, bool declared)
		{
			int num = this._nsTop + 1;
			this._nsTop = num;
			int num2 = num;
			if (num2 == this._nsStack.Length)
			{
				XmlTextWriter.Namespace[] array = new XmlTextWriter.Namespace[num2 * 2];
				Array.Copy(this._nsStack, array, num2);
				this._nsStack = array;
			}
			this._nsStack[num2].Set(prefix, ns, declared);
			if (this._useNsHashtable)
			{
				this.AddToNamespaceHashtable(num2);
				return;
			}
			if (num2 == 16)
			{
				this._nsHashtable = new Dictionary<string, int>();
				this._useNsHashtable = true;
				for (int i = 0; i <= num2; i++)
				{
					this.AddToNamespaceHashtable(i);
				}
			}
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x000CE770 File Offset: 0x000CD370
		private void AddToNamespaceHashtable(int namespaceIndex)
		{
			string prefix = this._nsStack[namespaceIndex].prefix;
			int prevNsIndex;
			if (this._nsHashtable.TryGetValue(prefix, out prevNsIndex))
			{
				this._nsStack[namespaceIndex].prevNsIndex = prevNsIndex;
			}
			this._nsHashtable[prefix] = namespaceIndex;
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x000CE7C0 File Offset: 0x000CD3C0
		private void PopNamespaces(int indexFrom, int indexTo)
		{
			for (int i = indexTo; i >= indexFrom; i--)
			{
				if (this._nsStack[i].prevNsIndex == -1)
				{
					this._nsHashtable.Remove(this._nsStack[i].prefix);
				}
				else
				{
					this._nsHashtable[this._nsStack[i].prefix] = this._nsStack[i].prevNsIndex;
				}
			}
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x000CE83C File Offset: 0x000CD43C
		private string GeneratePrefix()
		{
			XmlTextWriter.TagInfo[] stack = this._stack;
			int top = this._top;
			int prefixCount = stack[top].prefixCount;
			stack[top].prefixCount = prefixCount + 1;
			int num = prefixCount + 1;
			return "d" + this._top.ToString("d", CultureInfo.InvariantCulture) + "p" + num.ToString("d", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x000CE8A0 File Offset: 0x000CD4A0
		private void InternalWriteProcessingInstruction(string name, string text)
		{
			this._textWriter.Write("<?");
			this.ValidateName(name, false);
			this._textWriter.Write(name);
			this._textWriter.Write(' ');
			if (text != null)
			{
				this._xmlEncoder.WriteRawWithSurrogateChecking(text);
			}
			this._textWriter.Write("?>");
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x000CE900 File Offset: 0x000CD500
		private int LookupNamespace(string prefix)
		{
			if (this._useNsHashtable)
			{
				int result;
				if (this._nsHashtable.TryGetValue(prefix, out result))
				{
					return result;
				}
			}
			else
			{
				for (int i = this._nsTop; i >= 0; i--)
				{
					if (this._nsStack[i].prefix == prefix)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x000CE954 File Offset: 0x000CD554
		private int LookupNamespaceInCurrentScope(string prefix)
		{
			if (this._useNsHashtable)
			{
				int num;
				if (this._nsHashtable.TryGetValue(prefix, out num) && num > this._stack[this._top].prevNsTop)
				{
					return num;
				}
			}
			else
			{
				for (int i = this._nsTop; i > this._stack[this._top].prevNsTop; i--)
				{
					if (this._nsStack[i].prefix == prefix)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x000CE9D8 File Offset: 0x000CD5D8
		private string FindPrefix(string ns)
		{
			for (int i = this._nsTop; i >= 0; i--)
			{
				if (this._nsStack[i].ns == ns && this.LookupNamespace(this._nsStack[i].prefix) == i)
				{
					return this._nsStack[i].prefix;
				}
			}
			return null;
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x000CEA3C File Offset: 0x000CD63C
		private void InternalWriteName(string name, bool isNCName)
		{
			this.ValidateName(name, isNCName);
			this._textWriter.Write(name);
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x000CEA54 File Offset: 0x000CD654
		private void ValidateName(string name, bool isNCName)
		{
			if (name == null || name.Length == 0)
			{
				throw new ArgumentException(SR.Xml_EmptyName);
			}
			int length = name.Length;
			if (this._namespaces)
			{
				int num = -1;
				for (int num2 = ValidateNames.ParseNCName(name); num2 != length; num2 += ValidateNames.ParseNmtoken(name, num2))
				{
					if (name[num2] != ':' || isNCName || num != -1 || num2 <= 0 || num2 + 1 >= length)
					{
						goto IL_6A;
					}
					num = num2;
					num2++;
				}
				return;
			}
			if (ValidateNames.IsNameNoNamespaces(name))
			{
				return;
			}
			IL_6A:
			throw new ArgumentException(SR.Format(SR.Xml_InvalidNameChars, name));
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x000CEADC File Offset: 0x000CD6DC
		private void HandleSpecialAttribute()
		{
			string text = this._xmlEncoder.AttributeValue;
			switch (this._specialAttr)
			{
			case XmlTextWriter.SpecialAttr.XmlSpace:
				text = XmlConvert.TrimString(text);
				if (text == "default")
				{
					this._stack[this._top].xmlSpace = XmlSpace.Default;
					return;
				}
				if (text == "preserve")
				{
					this._stack[this._top].xmlSpace = XmlSpace.Preserve;
					return;
				}
				throw new ArgumentException(SR.Format(SR.Xml_InvalidXmlSpace, text));
			case XmlTextWriter.SpecialAttr.XmlLang:
				this._stack[this._top].xmlLang = text;
				return;
			case XmlTextWriter.SpecialAttr.XmlNs:
				this.VerifyPrefixXml(this._prefixForXmlNs, text);
				this.PushNamespace(this._prefixForXmlNs, text, true);
				return;
			default:
				return;
			}
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x000CEBA8 File Offset: 0x000CD7A8
		private void VerifyPrefixXml(string prefix, string ns)
		{
			if (prefix != null && prefix.Length == 3 && (prefix[0] == 'x' || prefix[0] == 'X') && (prefix[1] == 'm' || prefix[1] == 'M') && (prefix[2] == 'l' || prefix[2] == 'L') && "http://www.w3.org/XML/1998/namespace" != ns)
			{
				throw new ArgumentException(SR.Xml_InvalidPrefix);
			}
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x000CEC1C File Offset: 0x000CD81C
		private void PushStack()
		{
			if (this._top == this._stack.Length - 1)
			{
				XmlTextWriter.TagInfo[] array = new XmlTextWriter.TagInfo[this._stack.Length + 10];
				if (this._top > 0)
				{
					Array.Copy(this._stack, array, this._top + 1);
				}
				this._stack = array;
			}
			this._top++;
			this._stack[this._top].Init(this._nsTop);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x000CEC9A File Offset: 0x000CD89A
		private void FlushEncoders()
		{
			if (this._base64Encoder != null)
			{
				this._base64Encoder.Flush();
			}
			this._flush = false;
		}

		// Token: 0x040009F3 RID: 2547
		private readonly TextWriter _textWriter;

		// Token: 0x040009F4 RID: 2548
		private readonly XmlTextEncoder _xmlEncoder;

		// Token: 0x040009F5 RID: 2549
		private readonly Encoding _encoding;

		// Token: 0x040009F6 RID: 2550
		private Formatting _formatting;

		// Token: 0x040009F7 RID: 2551
		private bool _indented;

		// Token: 0x040009F8 RID: 2552
		private int _indentation;

		// Token: 0x040009F9 RID: 2553
		private char[] _indentChars;

		// Token: 0x040009FA RID: 2554
		private static readonly char[] s_defaultIndentChars = XmlTextWriter.CreateDefaultIndentChars();

		// Token: 0x040009FB RID: 2555
		private XmlTextWriter.TagInfo[] _stack;

		// Token: 0x040009FC RID: 2556
		private int _top;

		// Token: 0x040009FD RID: 2557
		private XmlTextWriter.State[] _stateTable;

		// Token: 0x040009FE RID: 2558
		private XmlTextWriter.State _currentState;

		// Token: 0x040009FF RID: 2559
		private XmlTextWriter.Token _lastToken;

		// Token: 0x04000A00 RID: 2560
		private XmlTextWriterBase64Encoder _base64Encoder;

		// Token: 0x04000A01 RID: 2561
		private char _quoteChar;

		// Token: 0x04000A02 RID: 2562
		private char _curQuoteChar;

		// Token: 0x04000A03 RID: 2563
		private bool _namespaces;

		// Token: 0x04000A04 RID: 2564
		private XmlTextWriter.SpecialAttr _specialAttr;

		// Token: 0x04000A05 RID: 2565
		private string _prefixForXmlNs;

		// Token: 0x04000A06 RID: 2566
		private bool _flush;

		// Token: 0x04000A07 RID: 2567
		private XmlTextWriter.Namespace[] _nsStack;

		// Token: 0x04000A08 RID: 2568
		private int _nsTop;

		// Token: 0x04000A09 RID: 2569
		private Dictionary<string, int> _nsHashtable;

		// Token: 0x04000A0A RID: 2570
		private bool _useNsHashtable;

		// Token: 0x04000A0B RID: 2571
		private XmlCharType _xmlCharType = XmlCharType.Instance;

		// Token: 0x04000A0C RID: 2572
		private static readonly string[] s_stateName = new string[]
		{
			"Start",
			"Prolog",
			"PostDTD",
			"Element",
			"Attribute",
			"Content",
			"AttrOnly",
			"Epilog",
			"Error",
			"Closed"
		};

		// Token: 0x04000A0D RID: 2573
		private static readonly string[] s_tokenName = new string[]
		{
			"PI",
			"Doctype",
			"Comment",
			"CData",
			"StartElement",
			"EndElement",
			"LongEndElement",
			"StartAttribute",
			"EndAttribute",
			"Content",
			"Base64",
			"RawData",
			"Whitespace",
			"Empty"
		};

		// Token: 0x04000A0E RID: 2574
		private static readonly XmlTextWriter.State[] s_stateTableDefault = new XmlTextWriter.State[]
		{
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Epilog,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Epilog,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Epilog,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.AttrOnly,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Epilog,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Epilog,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Epilog,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Epilog,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Epilog
		};

		// Token: 0x04000A0F RID: 2575
		private static readonly XmlTextWriter.State[] s_stateTableDocument = new XmlTextWriter.State[]
		{
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Epilog,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Epilog,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Element,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Epilog,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Prolog,
			XmlTextWriter.State.PostDTD,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Attribute,
			XmlTextWriter.State.Content,
			XmlTextWriter.State.Error,
			XmlTextWriter.State.Epilog
		};

		// Token: 0x04000A10 RID: 2576
		private static readonly char[] s_selfClosingTagOpen = new char[]
		{
			'<',
			'/'
		};

		// Token: 0x04000A11 RID: 2577
		private static readonly char[] s_closeTagEnd = new char[]
		{
			' ',
			'/',
			'>'
		};

		// Token: 0x020001D0 RID: 464
		private enum NamespaceState
		{
			// Token: 0x04000A13 RID: 2579
			Uninitialized,
			// Token: 0x04000A14 RID: 2580
			NotDeclaredButInScope,
			// Token: 0x04000A15 RID: 2581
			DeclaredButNotWrittenOut,
			// Token: 0x04000A16 RID: 2582
			DeclaredAndWrittenOut
		}

		// Token: 0x020001D1 RID: 465
		private struct TagInfo
		{
			// Token: 0x0600144A RID: 5194 RVA: 0x000CEE06 File Offset: 0x000CDA06
			internal void Init(int nsTop)
			{
				this.name = null;
				this.defaultNs = string.Empty;
				this.defaultNsState = XmlTextWriter.NamespaceState.Uninitialized;
				this.xmlSpace = XmlSpace.None;
				this.xmlLang = null;
				this.prevNsTop = nsTop;
				this.prefixCount = 0;
				this.mixed = false;
			}

			// Token: 0x04000A17 RID: 2583
			internal string name;

			// Token: 0x04000A18 RID: 2584
			internal string prefix;

			// Token: 0x04000A19 RID: 2585
			internal string defaultNs;

			// Token: 0x04000A1A RID: 2586
			internal XmlTextWriter.NamespaceState defaultNsState;

			// Token: 0x04000A1B RID: 2587
			internal XmlSpace xmlSpace;

			// Token: 0x04000A1C RID: 2588
			internal string xmlLang;

			// Token: 0x04000A1D RID: 2589
			internal int prevNsTop;

			// Token: 0x04000A1E RID: 2590
			internal int prefixCount;

			// Token: 0x04000A1F RID: 2591
			internal bool mixed;
		}

		// Token: 0x020001D2 RID: 466
		private struct Namespace
		{
			// Token: 0x0600144B RID: 5195 RVA: 0x000CEE44 File Offset: 0x000CDA44
			internal void Set(string prefix, string ns, bool declared)
			{
				this.prefix = prefix;
				this.ns = ns;
				this.declared = declared;
				this.prevNsIndex = -1;
			}

			// Token: 0x04000A20 RID: 2592
			internal string prefix;

			// Token: 0x04000A21 RID: 2593
			internal string ns;

			// Token: 0x04000A22 RID: 2594
			internal bool declared;

			// Token: 0x04000A23 RID: 2595
			internal int prevNsIndex;
		}

		// Token: 0x020001D3 RID: 467
		private enum SpecialAttr
		{
			// Token: 0x04000A25 RID: 2597
			None,
			// Token: 0x04000A26 RID: 2598
			XmlSpace,
			// Token: 0x04000A27 RID: 2599
			XmlLang,
			// Token: 0x04000A28 RID: 2600
			XmlNs
		}

		// Token: 0x020001D4 RID: 468
		private enum State
		{
			// Token: 0x04000A2A RID: 2602
			Start,
			// Token: 0x04000A2B RID: 2603
			Prolog,
			// Token: 0x04000A2C RID: 2604
			PostDTD,
			// Token: 0x04000A2D RID: 2605
			Element,
			// Token: 0x04000A2E RID: 2606
			Attribute,
			// Token: 0x04000A2F RID: 2607
			Content,
			// Token: 0x04000A30 RID: 2608
			AttrOnly,
			// Token: 0x04000A31 RID: 2609
			Epilog,
			// Token: 0x04000A32 RID: 2610
			Error,
			// Token: 0x04000A33 RID: 2611
			Closed
		}

		// Token: 0x020001D5 RID: 469
		private enum Token
		{
			// Token: 0x04000A35 RID: 2613
			PI,
			// Token: 0x04000A36 RID: 2614
			Doctype,
			// Token: 0x04000A37 RID: 2615
			Comment,
			// Token: 0x04000A38 RID: 2616
			CData,
			// Token: 0x04000A39 RID: 2617
			StartElement,
			// Token: 0x04000A3A RID: 2618
			EndElement,
			// Token: 0x04000A3B RID: 2619
			LongEndElement,
			// Token: 0x04000A3C RID: 2620
			StartAttribute,
			// Token: 0x04000A3D RID: 2621
			EndAttribute,
			// Token: 0x04000A3E RID: 2622
			Content,
			// Token: 0x04000A3F RID: 2623
			Base64,
			// Token: 0x04000A40 RID: 2624
			RawData,
			// Token: 0x04000A41 RID: 2625
			Whitespace,
			// Token: 0x04000A42 RID: 2626
			Empty
		}
	}
}
