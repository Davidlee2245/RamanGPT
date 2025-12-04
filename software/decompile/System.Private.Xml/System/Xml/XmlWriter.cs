using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000210 RID: 528
	[Nullable(0)]
	[NullableContext(1)]
	public abstract class XmlWriter : IDisposable, IAsyncDisposable
	{
		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06001647 RID: 5703 RVA: 0x0007140A File Offset: 0x0007000A
		[Nullable(2)]
		public virtual XmlWriterSettings Settings
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		// Token: 0x06001648 RID: 5704
		public abstract void WriteStartDocument();

		// Token: 0x06001649 RID: 5705
		public abstract void WriteStartDocument(bool standalone);

		// Token: 0x0600164A RID: 5706
		public abstract void WriteEndDocument();

		// Token: 0x0600164B RID: 5707
		[NullableContext(2)]
		public abstract void WriteDocType([Nullable(1)] string name, string pubid, string sysid, string subset);

		// Token: 0x0600164C RID: 5708 RVA: 0x000D9FA2 File Offset: 0x000D8BA2
		public void WriteStartElement(string localName, [Nullable(2)] string ns)
		{
			this.WriteStartElement(null, localName, ns);
		}

		// Token: 0x0600164D RID: 5709
		[NullableContext(2)]
		public abstract void WriteStartElement(string prefix, [Nullable(1)] string localName, string ns);

		// Token: 0x0600164E RID: 5710 RVA: 0x000D9FAD File Offset: 0x000D8BAD
		public void WriteStartElement(string localName)
		{
			this.WriteStartElement(null, localName, null);
		}

		// Token: 0x0600164F RID: 5711
		public abstract void WriteEndElement();

		// Token: 0x06001650 RID: 5712
		public abstract void WriteFullEndElement();

		// Token: 0x06001651 RID: 5713 RVA: 0x000D9FB8 File Offset: 0x000D8BB8
		[NullableContext(2)]
		public void WriteAttributeString([Nullable(1)] string localName, string ns, string value)
		{
			this.WriteStartAttribute(null, localName, ns);
			this.WriteString(value);
			this.WriteEndAttribute();
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x000D9FD0 File Offset: 0x000D8BD0
		public void WriteAttributeString(string localName, [Nullable(2)] string value)
		{
			this.WriteStartAttribute(null, localName, null);
			this.WriteString(value);
			this.WriteEndAttribute();
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x000D9FE8 File Offset: 0x000D8BE8
		[NullableContext(2)]
		public void WriteAttributeString(string prefix, [Nullable(1)] string localName, string ns, string value)
		{
			this.WriteStartAttribute(prefix, localName, ns);
			this.WriteString(value);
			this.WriteEndAttribute();
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x000DA001 File Offset: 0x000D8C01
		public void WriteStartAttribute(string localName, [Nullable(2)] string ns)
		{
			this.WriteStartAttribute(null, localName, ns);
		}

		// Token: 0x06001655 RID: 5717
		[NullableContext(2)]
		public abstract void WriteStartAttribute(string prefix, [Nullable(1)] string localName, string ns);

		// Token: 0x06001656 RID: 5718 RVA: 0x000DA00C File Offset: 0x000D8C0C
		public void WriteStartAttribute(string localName)
		{
			this.WriteStartAttribute(null, localName, null);
		}

		// Token: 0x06001657 RID: 5719
		public abstract void WriteEndAttribute();

		// Token: 0x06001658 RID: 5720
		[NullableContext(2)]
		public abstract void WriteCData(string text);

		// Token: 0x06001659 RID: 5721
		[NullableContext(2)]
		public abstract void WriteComment(string text);

		// Token: 0x0600165A RID: 5722
		public abstract void WriteProcessingInstruction(string name, [Nullable(2)] string text);

		// Token: 0x0600165B RID: 5723
		public abstract void WriteEntityRef(string name);

		// Token: 0x0600165C RID: 5724
		public abstract void WriteCharEntity(char ch);

		// Token: 0x0600165D RID: 5725
		[NullableContext(2)]
		public abstract void WriteWhitespace(string ws);

		// Token: 0x0600165E RID: 5726
		[NullableContext(2)]
		public abstract void WriteString(string text);

		// Token: 0x0600165F RID: 5727
		public abstract void WriteSurrogateCharEntity(char lowChar, char highChar);

		// Token: 0x06001660 RID: 5728
		public abstract void WriteChars(char[] buffer, int index, int count);

		// Token: 0x06001661 RID: 5729
		public abstract void WriteRaw(char[] buffer, int index, int count);

		// Token: 0x06001662 RID: 5730
		public abstract void WriteRaw(string data);

		// Token: 0x06001663 RID: 5731
		public abstract void WriteBase64(byte[] buffer, int index, int count);

		// Token: 0x06001664 RID: 5732 RVA: 0x000DA017 File Offset: 0x000D8C17
		public virtual void WriteBinHex(byte[] buffer, int index, int count)
		{
			BinHexEncoder.Encode(buffer, index, count, this);
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06001665 RID: 5733
		public abstract WriteState WriteState { get; }

		// Token: 0x06001666 RID: 5734 RVA: 0x00070D8A File Offset: 0x0006F98A
		public virtual void Close()
		{
		}

		// Token: 0x06001667 RID: 5735
		public abstract void Flush();

		// Token: 0x06001668 RID: 5736
		[return: Nullable(2)]
		public abstract string LookupPrefix(string ns);

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001669 RID: 5737 RVA: 0x0007108E File Offset: 0x0006FC8E
		public virtual XmlSpace XmlSpace
		{
			get
			{
				return XmlSpace.Default;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x0600166A RID: 5738 RVA: 0x00070E99 File Offset: 0x0006FA99
		[Nullable(2)]
		public virtual string XmlLang
		{
			[NullableContext(2)]
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x000DA022 File Offset: 0x000D8C22
		public virtual void WriteNmToken(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw new ArgumentException(SR.Xml_EmptyName);
			}
			this.WriteString(XmlConvert.VerifyNMTOKEN(name, ExceptionType.ArgumentException));
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x000DA047 File Offset: 0x000D8C47
		public virtual void WriteName(string name)
		{
			this.WriteString(XmlConvert.VerifyQName(name, ExceptionType.ArgumentException));
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x000DA058 File Offset: 0x000D8C58
		public virtual void WriteQualifiedName(string localName, [Nullable(2)] string ns)
		{
			if (ns != null && ns.Length > 0)
			{
				string text = this.LookupPrefix(ns);
				if (text == null)
				{
					throw new ArgumentException(SR.Format(SR.Xml_UndefNamespace, ns));
				}
				this.WriteString(text);
				this.WriteString(":");
			}
			this.WriteString(localName);
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x000DA0A6 File Offset: 0x000D8CA6
		public virtual void WriteValue(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.WriteString(XmlUntypedConverter.Untyped.ToString(value, null));
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x000DA0C8 File Offset: 0x000D8CC8
		[NullableContext(2)]
		public virtual void WriteValue(string value)
		{
			if (value == null)
			{
				return;
			}
			this.WriteString(value);
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x000DA0D5 File Offset: 0x000D8CD5
		public virtual void WriteValue(bool value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x000DA0E3 File Offset: 0x000D8CE3
		public virtual void WriteValue(DateTime value)
		{
			this.WriteString(XmlConvert.ToString(value, XmlDateTimeSerializationMode.RoundtripKind));
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x000DA0F2 File Offset: 0x000D8CF2
		public virtual void WriteValue(DateTimeOffset value)
		{
			if (value.Offset != TimeSpan.Zero)
			{
				this.WriteValue(value.LocalDateTime);
				return;
			}
			this.WriteValue(value.UtcDateTime);
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x000DA122 File Offset: 0x000D8D22
		public virtual void WriteValue(double value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x000DA130 File Offset: 0x000D8D30
		public virtual void WriteValue(float value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x000DA13E File Offset: 0x000D8D3E
		public virtual void WriteValue(decimal value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x000DA14C File Offset: 0x000D8D4C
		public virtual void WriteValue(int value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x000DA15A File Offset: 0x000D8D5A
		public virtual void WriteValue(long value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x000DA168 File Offset: 0x000D8D68
		public virtual void WriteAttributes(XmlReader reader, bool defattr)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (reader.NodeType == XmlNodeType.Element || reader.NodeType == XmlNodeType.XmlDeclaration)
			{
				if (reader.MoveToFirstAttribute())
				{
					this.WriteAttributes(reader, defattr);
					reader.MoveToElement();
					return;
				}
			}
			else
			{
				if (reader.NodeType != XmlNodeType.Attribute)
				{
					throw new XmlException(SR.Xml_InvalidPosition, string.Empty);
				}
				do
				{
					if (defattr || !reader.IsDefaultInternal)
					{
						this.WriteStartAttribute(reader.Prefix, reader.LocalName, reader.NamespaceURI);
						while (reader.ReadAttributeValue())
						{
							if (reader.NodeType == XmlNodeType.EntityReference)
							{
								this.WriteEntityRef(reader.Name);
							}
							else
							{
								this.WriteString(reader.Value);
							}
						}
						this.WriteEndAttribute();
					}
				}
				while (reader.MoveToNextAttribute());
			}
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x000DA228 File Offset: 0x000D8E28
		public virtual void WriteNode(XmlReader reader, bool defattr)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			bool canReadValueChunk = reader.CanReadValueChunk;
			int num = (reader.NodeType == XmlNodeType.None) ? -1 : reader.Depth;
			do
			{
				switch (reader.NodeType)
				{
				case XmlNodeType.Element:
					this.WriteStartElement(reader.Prefix, reader.LocalName, reader.NamespaceURI);
					this.WriteAttributes(reader, defattr);
					if (reader.IsEmptyElement)
					{
						this.WriteEndElement();
					}
					break;
				case XmlNodeType.Text:
					if (canReadValueChunk)
					{
						if (this._writeNodeBuffer == null)
						{
							this._writeNodeBuffer = new char[1024];
						}
						int count;
						while ((count = reader.ReadValueChunk(this._writeNodeBuffer, 0, 1024)) > 0)
						{
							this.WriteChars(this._writeNodeBuffer, 0, count);
						}
					}
					else
					{
						this.WriteString(reader.Value);
					}
					break;
				case XmlNodeType.CDATA:
					this.WriteCData(reader.Value);
					break;
				case XmlNodeType.EntityReference:
					this.WriteEntityRef(reader.Name);
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.XmlDeclaration:
					this.WriteProcessingInstruction(reader.Name, reader.Value);
					break;
				case XmlNodeType.Comment:
					this.WriteComment(reader.Value);
					break;
				case XmlNodeType.DocumentType:
					this.WriteDocType(reader.Name, reader.GetAttribute("PUBLIC"), reader.GetAttribute("SYSTEM"), reader.Value);
					break;
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					this.WriteWhitespace(reader.Value);
					break;
				case XmlNodeType.EndElement:
					this.WriteFullEndElement();
					break;
				}
			}
			while (reader.Read() && (num < reader.Depth || (num == reader.Depth && reader.NodeType == XmlNodeType.EndElement)));
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x000DA3E8 File Offset: 0x000D8FE8
		public virtual void WriteNode(XPathNavigator navigator, bool defattr)
		{
			if (navigator == null)
			{
				throw new ArgumentNullException("navigator");
			}
			int num = 0;
			navigator = navigator.Clone();
			for (;;)
			{
				IL_18:
				bool flag = false;
				switch (navigator.NodeType)
				{
				case XPathNodeType.Root:
					flag = true;
					break;
				case XPathNodeType.Element:
					this.WriteStartElement(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI);
					if (navigator.MoveToFirstAttribute())
					{
						do
						{
							IXmlSchemaInfo schemaInfo = navigator.SchemaInfo;
							if (defattr || schemaInfo == null || !schemaInfo.IsDefault)
							{
								this.WriteStartAttribute(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI);
								this.WriteString(navigator.Value);
								this.WriteEndAttribute();
							}
						}
						while (navigator.MoveToNextAttribute());
						navigator.MoveToParent();
					}
					if (navigator.MoveToFirstNamespace(XPathNamespaceScope.Local))
					{
						this.WriteLocalNamespaces(navigator);
						navigator.MoveToParent();
					}
					flag = true;
					break;
				case XPathNodeType.Text:
					this.WriteString(navigator.Value);
					break;
				case XPathNodeType.SignificantWhitespace:
				case XPathNodeType.Whitespace:
					this.WriteWhitespace(navigator.Value);
					break;
				case XPathNodeType.ProcessingInstruction:
					this.WriteProcessingInstruction(navigator.LocalName, navigator.Value);
					break;
				case XPathNodeType.Comment:
					this.WriteComment(navigator.Value);
					break;
				}
				if (flag)
				{
					if (navigator.MoveToFirstChild())
					{
						num++;
						continue;
					}
					if (navigator.NodeType == XPathNodeType.Element)
					{
						if (navigator.IsEmptyElement)
						{
							this.WriteEndElement();
						}
						else
						{
							this.WriteFullEndElement();
						}
					}
				}
				while (num != 0)
				{
					if (navigator.MoveToNext())
					{
						goto IL_18;
					}
					num--;
					navigator.MoveToParent();
					if (navigator.NodeType == XPathNodeType.Element)
					{
						this.WriteFullEndElement();
					}
				}
				break;
			}
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x000DA56B File Offset: 0x000D916B
		public void WriteElementString(string localName, [Nullable(2)] string value)
		{
			this.WriteElementString(localName, null, value);
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x000DA576 File Offset: 0x000D9176
		[NullableContext(2)]
		public void WriteElementString([Nullable(1)] string localName, string ns, string value)
		{
			this.WriteStartElement(localName, ns);
			if (value != null && value.Length != 0)
			{
				this.WriteString(value);
			}
			this.WriteEndElement();
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x000DA598 File Offset: 0x000D9198
		[NullableContext(2)]
		public void WriteElementString(string prefix, [Nullable(1)] string localName, string ns, string value)
		{
			this.WriteStartElement(prefix, localName, ns);
			if (value != null && value.Length != 0)
			{
				this.WriteString(value);
			}
			this.WriteEndElement();
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x000DA5BE File Offset: 0x000D91BE
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x000DA5C7 File Offset: 0x000D91C7
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.WriteState != WriteState.Closed)
			{
				this.Close();
			}
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x000DA5DC File Offset: 0x000D91DC
		private void WriteLocalNamespaces(XPathNavigator nsNav)
		{
			string localName = nsNav.LocalName;
			string value = nsNav.Value;
			if (nsNav.MoveToNextNamespace(XPathNamespaceScope.Local))
			{
				this.WriteLocalNamespaces(nsNav);
			}
			if (localName.Length == 0)
			{
				this.WriteAttributeString(string.Empty, "xmlns", "http://www.w3.org/2000/xmlns/", value);
				return;
			}
			this.WriteAttributeString("xmlns", localName, "http://www.w3.org/2000/xmlns/", value);
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x000DA638 File Offset: 0x000D9238
		public static XmlWriter Create(string outputFileName)
		{
			if (outputFileName == null)
			{
				throw new ArgumentNullException("outputFileName");
			}
			FileStream fileStream = new FileStream(outputFileName, FileMode.Create, FileAccess.Write, FileShare.Read);
			XmlWriter result;
			try
			{
				XmlWriterSettings settings = new XmlWriterSettings
				{
					CloseOutput = true
				};
				XmlWriter writer = new XmlEncodedRawTextWriter(fileStream, settings);
				result = new XmlWellFormedWriter(writer, settings);
			}
			catch
			{
				fileStream.Dispose();
				throw;
			}
			return result;
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x000DA698 File Offset: 0x000D9298
		public static XmlWriter Create(string outputFileName, [Nullable(2)] XmlWriterSettings settings)
		{
			if (settings == null)
			{
				settings = XmlWriterSettings.s_defaultWriterSettings;
			}
			return settings.CreateWriter(outputFileName);
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x000DA6AC File Offset: 0x000D92AC
		public static XmlWriter Create(Stream output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			XmlWriterSettings s_defaultWriterSettings = XmlWriterSettings.s_defaultWriterSettings;
			XmlWriter writer = new XmlUtf8RawTextWriter(output, s_defaultWriterSettings);
			return new XmlWellFormedWriter(writer, s_defaultWriterSettings);
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x000DA6DC File Offset: 0x000D92DC
		public static XmlWriter Create(Stream output, [Nullable(2)] XmlWriterSettings settings)
		{
			if (settings == null)
			{
				settings = XmlWriterSettings.s_defaultWriterSettings;
			}
			return settings.CreateWriter(output);
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x000DA6F0 File Offset: 0x000D92F0
		public static XmlWriter Create(TextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			XmlWriterSettings s_defaultWriterSettings = XmlWriterSettings.s_defaultWriterSettings;
			XmlWriter writer = new XmlEncodedRawTextWriter(output, s_defaultWriterSettings);
			return new XmlWellFormedWriter(writer, s_defaultWriterSettings);
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x000DA720 File Offset: 0x000D9320
		public static XmlWriter Create(TextWriter output, [Nullable(2)] XmlWriterSettings settings)
		{
			if (settings == null)
			{
				settings = XmlWriterSettings.s_defaultWriterSettings;
			}
			return settings.CreateWriter(output);
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x000DA733 File Offset: 0x000D9333
		public static XmlWriter Create(StringBuilder output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			return XmlWriter.Create(new StringWriter(output, CultureInfo.InvariantCulture));
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x000DA753 File Offset: 0x000D9353
		public static XmlWriter Create(StringBuilder output, [Nullable(2)] XmlWriterSettings settings)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (settings == null)
			{
				settings = XmlWriterSettings.s_defaultWriterSettings;
			}
			return settings.CreateWriter(new StringWriter(output, CultureInfo.InvariantCulture));
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x000DA77E File Offset: 0x000D937E
		public static XmlWriter Create(XmlWriter output)
		{
			return XmlWriter.Create(output, null);
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x000DA787 File Offset: 0x000D9387
		public static XmlWriter Create(XmlWriter output, [Nullable(2)] XmlWriterSettings settings)
		{
			if (settings == null)
			{
				settings = XmlWriterSettings.s_defaultWriterSettings;
			}
			return settings.CreateWriter(output);
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteStartDocumentAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteStartDocumentAsync(bool standalone)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteEndDocumentAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x00077CEF File Offset: 0x000768EF
		[NullableContext(2)]
		[return: Nullable(1)]
		public virtual Task WriteDocTypeAsync([Nullable(1)] string name, string pubid, string sysid, string subset)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteStartElementAsync([Nullable(2)] string prefix, string localName, [Nullable(2)] string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteEndElementAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteFullEndElementAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x000DA79C File Offset: 0x000D939C
		[NullableContext(2)]
		[return: Nullable(1)]
		public Task WriteAttributeStringAsync(string prefix, [Nullable(1)] string localName, string ns, string value)
		{
			Task task = this.WriteStartAttributeAsync(prefix, localName, ns);
			if (task.IsSuccess())
			{
				return this.WriteStringAsync(value).CallTaskFuncWhenFinishAsync((XmlWriter thisRef) => thisRef.WriteEndAttributeAsync(), this);
			}
			return this.WriteAttributeStringAsyncHelper(task, value);
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x000DA7F4 File Offset: 0x000D93F4
		private Task WriteAttributeStringAsyncHelper(Task task, string value)
		{
			XmlWriter.<WriteAttributeStringAsyncHelper>d__82 <WriteAttributeStringAsyncHelper>d__;
			<WriteAttributeStringAsyncHelper>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteAttributeStringAsyncHelper>d__.<>4__this = this;
			<WriteAttributeStringAsyncHelper>d__.task = task;
			<WriteAttributeStringAsyncHelper>d__.value = value;
			<WriteAttributeStringAsyncHelper>d__.<>1__state = -1;
			<WriteAttributeStringAsyncHelper>d__.<>t__builder.Start<XmlWriter.<WriteAttributeStringAsyncHelper>d__82>(ref <WriteAttributeStringAsyncHelper>d__);
			return <WriteAttributeStringAsyncHelper>d__.<>t__builder.Task;
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x00077CEF File Offset: 0x000768EF
		protected internal virtual Task WriteStartAttributeAsync([Nullable(2)] string prefix, string localName, [Nullable(2)] string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x00077CEF File Offset: 0x000768EF
		protected internal virtual Task WriteEndAttributeAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteCDataAsync([Nullable(2)] string text)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteCommentAsync([Nullable(2)] string text)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteProcessingInstructionAsync(string name, [Nullable(2)] string text)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteEntityRefAsync(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteCharEntityAsync(char ch)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteWhitespaceAsync([Nullable(2)] string ws)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteStringAsync([Nullable(2)] string text)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteRawAsync(char[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteRawAsync(string data)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x000DA847 File Offset: 0x000D9447
		public virtual Task WriteBinHexAsync(byte[] buffer, int index, int count)
		{
			return BinHexEncoder.EncodeAsync(buffer, index, count, this);
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task FlushAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x000DA852 File Offset: 0x000D9452
		public virtual Task WriteNmTokenAsync(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw new ArgumentException(SR.Xml_EmptyName);
			}
			return this.WriteStringAsync(XmlConvert.VerifyNMTOKEN(name, ExceptionType.ArgumentException));
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x000DA877 File Offset: 0x000D9477
		public virtual Task WriteNameAsync(string name)
		{
			return this.WriteStringAsync(XmlConvert.VerifyQName(name, ExceptionType.ArgumentException));
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x000DA888 File Offset: 0x000D9488
		public virtual Task WriteQualifiedNameAsync(string localName, [Nullable(2)] string ns)
		{
			XmlWriter.<WriteQualifiedNameAsync>d__101 <WriteQualifiedNameAsync>d__;
			<WriteQualifiedNameAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteQualifiedNameAsync>d__.<>4__this = this;
			<WriteQualifiedNameAsync>d__.localName = localName;
			<WriteQualifiedNameAsync>d__.ns = ns;
			<WriteQualifiedNameAsync>d__.<>1__state = -1;
			<WriteQualifiedNameAsync>d__.<>t__builder.Start<XmlWriter.<WriteQualifiedNameAsync>d__101>(ref <WriteQualifiedNameAsync>d__);
			return <WriteQualifiedNameAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x000DA8DC File Offset: 0x000D94DC
		public virtual Task WriteAttributesAsync(XmlReader reader, bool defattr)
		{
			XmlWriter.<WriteAttributesAsync>d__102 <WriteAttributesAsync>d__;
			<WriteAttributesAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteAttributesAsync>d__.<>4__this = this;
			<WriteAttributesAsync>d__.reader = reader;
			<WriteAttributesAsync>d__.defattr = defattr;
			<WriteAttributesAsync>d__.<>1__state = -1;
			<WriteAttributesAsync>d__.<>t__builder.Start<XmlWriter.<WriteAttributesAsync>d__102>(ref <WriteAttributesAsync>d__);
			return <WriteAttributesAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x000DA92F File Offset: 0x000D952F
		public virtual Task WriteNodeAsync(XmlReader reader, bool defattr)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (reader.Settings != null && reader.Settings.Async)
			{
				return this.WriteNodeAsync_CallAsyncReader(reader, defattr);
			}
			return this.WriteNodeAsync_CallSyncReader(reader, defattr);
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x000DA968 File Offset: 0x000D9568
		internal Task WriteNodeAsync_CallSyncReader(XmlReader reader, bool defattr)
		{
			XmlWriter.<WriteNodeAsync_CallSyncReader>d__104 <WriteNodeAsync_CallSyncReader>d__;
			<WriteNodeAsync_CallSyncReader>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteNodeAsync_CallSyncReader>d__.<>4__this = this;
			<WriteNodeAsync_CallSyncReader>d__.reader = reader;
			<WriteNodeAsync_CallSyncReader>d__.defattr = defattr;
			<WriteNodeAsync_CallSyncReader>d__.<>1__state = -1;
			<WriteNodeAsync_CallSyncReader>d__.<>t__builder.Start<XmlWriter.<WriteNodeAsync_CallSyncReader>d__104>(ref <WriteNodeAsync_CallSyncReader>d__);
			return <WriteNodeAsync_CallSyncReader>d__.<>t__builder.Task;
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x000DA9BC File Offset: 0x000D95BC
		internal Task WriteNodeAsync_CallAsyncReader(XmlReader reader, bool defattr)
		{
			XmlWriter.<WriteNodeAsync_CallAsyncReader>d__105 <WriteNodeAsync_CallAsyncReader>d__;
			<WriteNodeAsync_CallAsyncReader>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteNodeAsync_CallAsyncReader>d__.<>4__this = this;
			<WriteNodeAsync_CallAsyncReader>d__.reader = reader;
			<WriteNodeAsync_CallAsyncReader>d__.defattr = defattr;
			<WriteNodeAsync_CallAsyncReader>d__.<>1__state = -1;
			<WriteNodeAsync_CallAsyncReader>d__.<>t__builder.Start<XmlWriter.<WriteNodeAsync_CallAsyncReader>d__105>(ref <WriteNodeAsync_CallAsyncReader>d__);
			return <WriteNodeAsync_CallAsyncReader>d__.<>t__builder.Task;
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x000DAA10 File Offset: 0x000D9610
		public virtual Task WriteNodeAsync(XPathNavigator navigator, bool defattr)
		{
			XmlWriter.<WriteNodeAsync>d__106 <WriteNodeAsync>d__;
			<WriteNodeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteNodeAsync>d__.<>4__this = this;
			<WriteNodeAsync>d__.navigator = navigator;
			<WriteNodeAsync>d__.defattr = defattr;
			<WriteNodeAsync>d__.<>1__state = -1;
			<WriteNodeAsync>d__.<>t__builder.Start<XmlWriter.<WriteNodeAsync>d__106>(ref <WriteNodeAsync>d__);
			return <WriteNodeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x000DAA64 File Offset: 0x000D9664
		public Task WriteElementStringAsync([Nullable(2)] string prefix, string localName, [Nullable(2)] string ns, string value)
		{
			XmlWriter.<WriteElementStringAsync>d__107 <WriteElementStringAsync>d__;
			<WriteElementStringAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteElementStringAsync>d__.<>4__this = this;
			<WriteElementStringAsync>d__.prefix = prefix;
			<WriteElementStringAsync>d__.localName = localName;
			<WriteElementStringAsync>d__.ns = ns;
			<WriteElementStringAsync>d__.value = value;
			<WriteElementStringAsync>d__.<>1__state = -1;
			<WriteElementStringAsync>d__.<>t__builder.Start<XmlWriter.<WriteElementStringAsync>d__107>(ref <WriteElementStringAsync>d__);
			return <WriteElementStringAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x000DAAC8 File Offset: 0x000D96C8
		private Task WriteLocalNamespacesAsync(XPathNavigator nsNav)
		{
			XmlWriter.<WriteLocalNamespacesAsync>d__108 <WriteLocalNamespacesAsync>d__;
			<WriteLocalNamespacesAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteLocalNamespacesAsync>d__.<>4__this = this;
			<WriteLocalNamespacesAsync>d__.nsNav = nsNav;
			<WriteLocalNamespacesAsync>d__.<>1__state = -1;
			<WriteLocalNamespacesAsync>d__.<>t__builder.Start<XmlWriter.<WriteLocalNamespacesAsync>d__108>(ref <WriteLocalNamespacesAsync>d__);
			return <WriteLocalNamespacesAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x000DAB14 File Offset: 0x000D9714
		public ValueTask DisposeAsync()
		{
			XmlWriter.<DisposeAsync>d__109 <DisposeAsync>d__;
			<DisposeAsync>d__.<>t__builder = AsyncValueTaskMethodBuilder.Create();
			<DisposeAsync>d__.<>4__this = this;
			<DisposeAsync>d__.<>1__state = -1;
			<DisposeAsync>d__.<>t__builder.Start<XmlWriter.<DisposeAsync>d__109>(ref <DisposeAsync>d__);
			return <DisposeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x000DAB58 File Offset: 0x000D9758
		protected virtual ValueTask DisposeAsyncCore()
		{
			if (this.WriteState != WriteState.Closed)
			{
				this.Dispose(true);
			}
			return default(ValueTask);
		}

		// Token: 0x04000BCE RID: 3022
		private char[] _writeNodeBuffer;
	}
}
