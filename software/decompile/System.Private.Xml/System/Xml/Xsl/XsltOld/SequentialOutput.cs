using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200048F RID: 1167
	internal abstract class SequentialOutput : IRecordOutput
	{
		// Token: 0x06002FC2 RID: 12226 RVA: 0x00165108 File Offset: 0x00163D08
		[MemberNotNull("_output")]
		private void CacheOuptutProps(XsltOutput output)
		{
			this._output = output;
			this._isXmlOutput = (this._output.Method == XsltOutput.OutputMethod.Xml);
			this._isHtmlOutput = (this._output.Method == XsltOutput.OutputMethod.Html);
			this._cdataElements = this._output.CDataElements;
			this._indentOutput = this._output.Indent;
			this._outputDoctype = (this._output.DoctypeSystem != null || (this._isHtmlOutput && this._output.DoctypePublic != null));
			this._outputXmlDecl = (this._isXmlOutput && !this._output.OmitXmlDeclaration && !this._omitXmlDeclCalled);
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x001651BC File Offset: 0x00163DBC
		internal SequentialOutput(Processor processor)
		{
			this._processor = processor;
			this.CacheOuptutProps(processor.Output);
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x001651E9 File Offset: 0x00163DE9
		public void OmitXmlDecl()
		{
			this._omitXmlDeclCalled = true;
			this._outputXmlDecl = false;
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x001651FC File Offset: 0x00163DFC
		private void WriteStartElement(RecordBuilder record)
		{
			BuilderInfo mainNode = record.MainNode;
			HtmlElementProps htmlElementProps = null;
			if (this._isHtmlOutput)
			{
				if (mainNode.Prefix.Length == 0)
				{
					htmlElementProps = mainNode.htmlProps;
					if (htmlElementProps == null && mainNode.search)
					{
						htmlElementProps = HtmlElementProps.GetProps(mainNode.LocalName);
					}
					record.Manager.CurrentElementScope.HtmlElementProps = htmlElementProps;
					mainNode.IsEmptyTag = false;
				}
			}
			else if (this._isXmlOutput && mainNode.Depth == 0)
			{
				if (this._secondRoot && (this._output.DoctypeSystem != null || this._output.Standalone))
				{
					throw XsltException.Create(SR.Xslt_MultipleRoots, Array.Empty<string>());
				}
				this._secondRoot = true;
			}
			if (this._outputDoctype)
			{
				this.WriteDoctype(mainNode);
				this._outputDoctype = false;
			}
			if (this._cdataElements != null && this._cdataElements.Contains(new XmlQualifiedName(mainNode.LocalName, mainNode.NamespaceURI)) && this._isXmlOutput)
			{
				record.Manager.CurrentElementScope.ToCData = true;
			}
			this.Indent(record);
			this.Write('<');
			this.WriteName(mainNode.Prefix, mainNode.LocalName);
			this.WriteAttributes(record.AttributeList, record.AttributeCount, htmlElementProps);
			if (mainNode.IsEmptyTag)
			{
				this.Write(" />");
			}
			else
			{
				this.Write('>');
			}
			if (htmlElementProps != null && htmlElementProps.Head)
			{
				BuilderInfo builderInfo = mainNode;
				int depth = builderInfo.Depth;
				builderInfo.Depth = depth + 1;
				this.Indent(record);
				BuilderInfo builderInfo2 = mainNode;
				depth = builderInfo2.Depth;
				builderInfo2.Depth = depth - 1;
				this.Write("<META http-equiv=\"Content-Type\" content=\"");
				this.Write(this._output.MediaType);
				this.Write("; charset=");
				this.Write(this.encoding.WebName);
				this.Write("\">");
			}
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x001653C8 File Offset: 0x00163FC8
		private void WriteTextNode(RecordBuilder record)
		{
			BuilderInfo mainNode = record.MainNode;
			OutputScope currentElementScope = record.Manager.CurrentElementScope;
			currentElementScope.Mixed = true;
			if (currentElementScope.HtmlElementProps != null && currentElementScope.HtmlElementProps.NoEntities)
			{
				this.Write(mainNode.Value);
				return;
			}
			if (currentElementScope.ToCData)
			{
				this.WriteCDataSection(mainNode.Value);
				return;
			}
			this.WriteTextNode(mainNode);
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x00165430 File Offset: 0x00164030
		private void WriteTextNode(BuilderInfo node)
		{
			for (int i = 0; i < node.TextInfoCount; i++)
			{
				string text = node.TextInfo[i];
				if (text == null)
				{
					i++;
					this.Write(node.TextInfo[i]);
				}
				else
				{
					this.WriteWithReplace(text, SequentialOutput.s_TextValueFind, SequentialOutput.s_TextValueReplace);
				}
			}
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x0016547F File Offset: 0x0016407F
		private void WriteCDataSection(string value)
		{
			this.Write("<![CDATA[");
			this.WriteCData(value);
			this.Write("]]>");
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x001654A0 File Offset: 0x001640A0
		private void WriteDoctype(BuilderInfo mainNode)
		{
			this.Indent(0);
			this.Write("<!DOCTYPE ");
			if (this._isXmlOutput)
			{
				this.WriteName(mainNode.Prefix, mainNode.LocalName);
			}
			else
			{
				this.WriteName(string.Empty, "html");
			}
			this.Write(' ');
			if (this._output.DoctypePublic != null)
			{
				this.Write("PUBLIC ");
				this.Write('"');
				this.Write(this._output.DoctypePublic);
				this.Write("\" ");
			}
			else
			{
				this.Write("SYSTEM ");
			}
			if (this._output.DoctypeSystem != null)
			{
				this.Write('"');
				this.Write(this._output.DoctypeSystem);
				this.Write('"');
			}
			this.Write('>');
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x00165574 File Offset: 0x00164174
		private void WriteXmlDeclaration()
		{
			this._outputXmlDecl = false;
			this.Indent(0);
			this.Write("<?");
			this.WriteName(string.Empty, "xml");
			this.Write(" version=\"1.0\"");
			if (this.encoding != null)
			{
				this.Write(" encoding=\"");
				this.Write(this.encoding.WebName);
				this.Write('"');
			}
			if (this._output.HasStandalone)
			{
				this.Write(" standalone=\"");
				this.Write(this._output.Standalone ? "yes" : "no");
				this.Write('"');
			}
			this.Write("?>");
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x0016562B File Offset: 0x0016422B
		private void WriteProcessingInstruction(RecordBuilder record)
		{
			this.Indent(record);
			this.WriteProcessingInstruction(record.MainNode);
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x00165640 File Offset: 0x00164240
		private void WriteProcessingInstruction(BuilderInfo node)
		{
			this.Write("<?");
			this.WriteName(node.Prefix, node.LocalName);
			this.Write(' ');
			this.Write(node.Value);
			if (this._isHtmlOutput)
			{
				this.Write('>');
				return;
			}
			this.Write("?>");
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x0016569C File Offset: 0x0016429C
		private void WriteEndElement(RecordBuilder record)
		{
			HtmlElementProps htmlElementProps = record.Manager.CurrentElementScope.HtmlElementProps;
			if (htmlElementProps != null && htmlElementProps.Empty)
			{
				return;
			}
			this.Indent(record);
			this.Write("</");
			this.WriteName(record.MainNode.Prefix, record.MainNode.LocalName);
			this.Write('>');
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x001656FC File Offset: 0x001642FC
		public Processor.OutputResult RecordDone(RecordBuilder record)
		{
			if (this._output.Method == XsltOutput.OutputMethod.Unknown)
			{
				if (!this.DecideDefaultOutput(record.MainNode))
				{
					this.CacheRecord(record);
				}
				else
				{
					this.OutputCachedRecords();
					this.OutputRecord(record);
				}
			}
			else
			{
				this.OutputRecord(record);
			}
			record.Reset();
			return Processor.OutputResult.Continue;
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x0016574B File Offset: 0x0016434B
		public void TheEnd()
		{
			this.OutputCachedRecords();
			this.Close();
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x0016575C File Offset: 0x0016435C
		private bool DecideDefaultOutput(BuilderInfo node)
		{
			XsltOutput.OutputMethod defaultOutput = XsltOutput.OutputMethod.Xml;
			XmlNodeType nodeType = node.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType != XmlNodeType.Text && nodeType - XmlNodeType.Whitespace > 1)
				{
					return false;
				}
				if (this._xmlCharType.IsOnlyWhitespace(node.Value))
				{
					return false;
				}
				defaultOutput = XsltOutput.OutputMethod.Xml;
			}
			else if (node.NamespaceURI.Length == 0 && string.Equals("html", node.LocalName, StringComparison.OrdinalIgnoreCase))
			{
				defaultOutput = XsltOutput.OutputMethod.Html;
			}
			if (this._processor.SetDefaultOutput(defaultOutput))
			{
				this.CacheOuptutProps(this._processor.Output);
			}
			return true;
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x001657E2 File Offset: 0x001643E2
		private void CacheRecord(RecordBuilder record)
		{
			if (this._outputCache == null)
			{
				this._outputCache = new ArrayList();
			}
			this._outputCache.Add(record.MainNode.Clone());
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x00165810 File Offset: 0x00164410
		private void OutputCachedRecords()
		{
			if (this._outputCache == null)
			{
				return;
			}
			for (int i = 0; i < this._outputCache.Count; i++)
			{
				BuilderInfo node = (BuilderInfo)this._outputCache[i];
				this.OutputRecord(node);
			}
			this._outputCache = null;
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x0016585C File Offset: 0x0016445C
		private void OutputRecord(RecordBuilder record)
		{
			BuilderInfo mainNode = record.MainNode;
			if (this._outputXmlDecl)
			{
				this.WriteXmlDeclaration();
			}
			switch (mainNode.NodeType)
			{
			case XmlNodeType.Element:
				this.WriteStartElement(record);
				return;
			case XmlNodeType.Attribute:
			case XmlNodeType.CDATA:
			case XmlNodeType.Entity:
			case XmlNodeType.Document:
			case XmlNodeType.DocumentFragment:
			case XmlNodeType.Notation:
				break;
			case XmlNodeType.Text:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				this.WriteTextNode(record);
				return;
			case XmlNodeType.EntityReference:
				this.Write('&');
				this.WriteName(mainNode.Prefix, mainNode.LocalName);
				this.Write(';');
				return;
			case XmlNodeType.ProcessingInstruction:
				this.WriteProcessingInstruction(record);
				return;
			case XmlNodeType.Comment:
				this.Indent(record);
				this.Write("<!--");
				this.Write(mainNode.Value);
				this.Write("-->");
				return;
			case XmlNodeType.DocumentType:
				this.Write(mainNode.Value);
				return;
			case XmlNodeType.EndElement:
				this.WriteEndElement(record);
				break;
			default:
				return;
			}
		}

		// Token: 0x06002FD4 RID: 12244 RVA: 0x00165944 File Offset: 0x00164544
		private void OutputRecord(BuilderInfo node)
		{
			if (this._outputXmlDecl)
			{
				this.WriteXmlDeclaration();
			}
			this.Indent(0);
			switch (node.NodeType)
			{
			case XmlNodeType.Element:
			case XmlNodeType.Attribute:
			case XmlNodeType.CDATA:
			case XmlNodeType.Entity:
			case XmlNodeType.Document:
			case XmlNodeType.DocumentFragment:
			case XmlNodeType.Notation:
			case XmlNodeType.EndElement:
				break;
			case XmlNodeType.Text:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				this.WriteTextNode(node);
				return;
			case XmlNodeType.EntityReference:
				this.Write('&');
				this.WriteName(node.Prefix, node.LocalName);
				this.Write(';');
				return;
			case XmlNodeType.ProcessingInstruction:
				this.WriteProcessingInstruction(node);
				return;
			case XmlNodeType.Comment:
				this.Write("<!--");
				this.Write(node.Value);
				this.Write("-->");
				return;
			case XmlNodeType.DocumentType:
				this.Write(node.Value);
				break;
			default:
				return;
			}
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x00165A14 File Offset: 0x00164614
		private void WriteName(string prefix, string name)
		{
			if (prefix != null && prefix.Length > 0)
			{
				this.Write(prefix);
				if (name == null || name.Length <= 0)
				{
					return;
				}
				this.Write(':');
			}
			this.Write(name);
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x00165A47 File Offset: 0x00164647
		private void WriteXmlAttributeValue(string value)
		{
			this.WriteWithReplace(value, SequentialOutput.s_XmlAttributeValueFind, SequentialOutput.s_XmlAttributeValueReplace);
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x00165A5C File Offset: 0x0016465C
		private void WriteHtmlAttributeValue(string value)
		{
			int length = value.Length;
			int i = 0;
			while (i < length)
			{
				char c = value[i];
				i++;
				if (c != '"')
				{
					if (c == '&')
					{
						if (i != length && value[i] == '{')
						{
							this.Write(c);
						}
						else
						{
							this.Write("&amp;");
						}
					}
					else
					{
						this.Write(c);
					}
				}
				else
				{
					this.Write("&quot;");
				}
			}
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x00165AC8 File Offset: 0x001646C8
		private void WriteHtmlUri(string value)
		{
			int length = value.Length;
			int i = 0;
			while (i < length)
			{
				char c = value[i];
				i++;
				if (c <= '\r')
				{
					if (c == '\n')
					{
						this.Write("&#xA;");
						continue;
					}
					if (c == '\r')
					{
						this.Write("&#xD;");
						continue;
					}
				}
				else
				{
					if (c == '"')
					{
						this.Write("&quot;");
						continue;
					}
					if (c == '&')
					{
						if (i != length && value[i] == '{')
						{
							this.Write(c);
							continue;
						}
						this.Write("&amp;");
						continue;
					}
				}
				if ('\u007f' < c)
				{
					if (this._utf8Encoding == null)
					{
						this._utf8Encoding = Encoding.UTF8;
						this._byteBuffer = new byte[this._utf8Encoding.GetMaxByteCount(1)];
					}
					int bytes = this._utf8Encoding.GetBytes(value, i - 1, 1, this._byteBuffer, 0);
					for (int j = 0; j < bytes; j++)
					{
						this.Write("%");
						uint num = (uint)this._byteBuffer[j];
						this.Write(num.ToString("X2", CultureInfo.InvariantCulture));
					}
				}
				else
				{
					this.Write(c);
				}
			}
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x00165BFC File Offset: 0x001647FC
		private void WriteWithReplace(string value, char[] find, string[] replace)
		{
			int length = value.Length;
			int i;
			for (i = 0; i < length; i++)
			{
				int num = value.IndexOfAny(find, i);
				if (num == -1)
				{
					break;
				}
				while (i < num)
				{
					this.Write(value[i]);
					i++;
				}
				char c = value[i];
				int num2 = find.Length - 1;
				while (0 <= num2)
				{
					if (find[num2] == c)
					{
						this.Write(replace[num2]);
						break;
					}
					num2--;
				}
			}
			if (i == 0)
			{
				this.Write(value);
				return;
			}
			while (i < length)
			{
				this.Write(value[i]);
				i++;
			}
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x00165C8F File Offset: 0x0016488F
		private void WriteCData(string value)
		{
			this.Write(value.Replace("]]>", "]]]]><![CDATA[>"));
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x00165CA8 File Offset: 0x001648A8
		private void WriteAttributes(ArrayList list, int count, HtmlElementProps htmlElementsProps)
		{
			for (int i = 0; i < count; i++)
			{
				BuilderInfo builderInfo = (BuilderInfo)list[i];
				string value = builderInfo.Value;
				bool flag = false;
				bool flag2 = false;
				if (htmlElementsProps != null && builderInfo.Prefix.Length == 0)
				{
					HtmlAttributeProps htmlAttributeProps = builderInfo.htmlAttrProps;
					if (htmlAttributeProps == null && builderInfo.search)
					{
						htmlAttributeProps = HtmlAttributeProps.GetProps(builderInfo.LocalName);
					}
					if (htmlAttributeProps != null)
					{
						flag = (htmlElementsProps.AbrParent && htmlAttributeProps.Abr);
						flag2 = (htmlElementsProps.UriParent && (htmlAttributeProps.Uri || (htmlElementsProps.NameParent && htmlAttributeProps.Name)));
					}
				}
				this.Write(' ');
				this.WriteName(builderInfo.Prefix, builderInfo.LocalName);
				if (!flag || !string.Equals(builderInfo.LocalName, value, StringComparison.OrdinalIgnoreCase))
				{
					this.Write("=\"");
					if (flag2)
					{
						this.WriteHtmlUri(value);
					}
					else if (this._isHtmlOutput)
					{
						this.WriteHtmlAttributeValue(value);
					}
					else
					{
						this.WriteXmlAttributeValue(value);
					}
					this.Write('"');
				}
			}
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x00165DB7 File Offset: 0x001649B7
		private void Indent(RecordBuilder record)
		{
			if (!record.Manager.CurrentElementScope.Mixed)
			{
				this.Indent(record.MainNode.Depth);
			}
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x00165DDC File Offset: 0x001649DC
		private void Indent(int depth)
		{
			if (this._firstLine)
			{
				if (this._indentOutput)
				{
					this._firstLine = false;
				}
				return;
			}
			this.Write("\r\n");
			int num = 2 * depth;
			while (0 < num)
			{
				this.Write(" ");
				num--;
			}
		}

		// Token: 0x06002FDE RID: 12254
		internal abstract void Write(char outputChar);

		// Token: 0x06002FDF RID: 12255
		internal abstract void Write(string outputText);

		// Token: 0x06002FE0 RID: 12256
		internal abstract void Close();

		// Token: 0x04001A80 RID: 6784
		private static readonly char[] s_TextValueFind = new char[]
		{
			'&',
			'>',
			'<'
		};

		// Token: 0x04001A81 RID: 6785
		private static readonly string[] s_TextValueReplace = new string[]
		{
			"&amp;",
			"&gt;",
			"&lt;"
		};

		// Token: 0x04001A82 RID: 6786
		private static readonly char[] s_XmlAttributeValueFind = new char[]
		{
			'&',
			'>',
			'<',
			'"',
			'\n',
			'\r'
		};

		// Token: 0x04001A83 RID: 6787
		private static readonly string[] s_XmlAttributeValueReplace = new string[]
		{
			"&amp;",
			"&gt;",
			"&lt;",
			"&quot;",
			"&#xA;",
			"&#xD;"
		};

		// Token: 0x04001A84 RID: 6788
		private readonly Processor _processor;

		// Token: 0x04001A85 RID: 6789
		protected Encoding encoding;

		// Token: 0x04001A86 RID: 6790
		private ArrayList _outputCache;

		// Token: 0x04001A87 RID: 6791
		private bool _firstLine = true;

		// Token: 0x04001A88 RID: 6792
		private bool _secondRoot;

		// Token: 0x04001A89 RID: 6793
		private XsltOutput _output;

		// Token: 0x04001A8A RID: 6794
		private bool _isHtmlOutput;

		// Token: 0x04001A8B RID: 6795
		private bool _isXmlOutput;

		// Token: 0x04001A8C RID: 6796
		private Hashtable _cdataElements;

		// Token: 0x04001A8D RID: 6797
		private bool _indentOutput;

		// Token: 0x04001A8E RID: 6798
		private bool _outputDoctype;

		// Token: 0x04001A8F RID: 6799
		private bool _outputXmlDecl;

		// Token: 0x04001A90 RID: 6800
		private bool _omitXmlDeclCalled;

		// Token: 0x04001A91 RID: 6801
		private byte[] _byteBuffer;

		// Token: 0x04001A92 RID: 6802
		private Encoding _utf8Encoding;

		// Token: 0x04001A93 RID: 6803
		private XmlCharType _xmlCharType = XmlCharType.Instance;
	}
}
