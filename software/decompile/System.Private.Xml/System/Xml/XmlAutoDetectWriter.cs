using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace System.Xml
{
	// Token: 0x0200013F RID: 319
	internal class XmlAutoDetectWriter : XmlRawWriter, IRemovableWriter
	{
		// Token: 0x06000E74 RID: 3700 RVA: 0x000A3CB4 File Offset: 0x000A28B4
		private XmlAutoDetectWriter(XmlWriterSettings writerSettings)
		{
			this._writerSettings = writerSettings.Clone();
			this._writerSettings.ReadOnly = true;
			this._eventCache = new XmlEventCache(string.Empty, true);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x000A3CE5 File Offset: 0x000A28E5
		public XmlAutoDetectWriter(TextWriter textWriter, XmlWriterSettings writerSettings) : this(writerSettings)
		{
			this._textWriter = textWriter;
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x000A3CF5 File Offset: 0x000A28F5
		public XmlAutoDetectWriter(Stream strm, XmlWriterSettings writerSettings) : this(writerSettings)
		{
			this._strm = strm;
		}

		// Token: 0x170005CF RID: 1487
		// (set) Token: 0x06000E77 RID: 3703 RVA: 0x000A3D05 File Offset: 0x000A2905
		public OnRemoveWriter OnRemoveWriterEvent
		{
			set
			{
				this._onRemove = value;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x000A3D0E File Offset: 0x000A290E
		public override XmlWriterSettings Settings
		{
			get
			{
				return this._writerSettings;
			}
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x000A3D16 File Offset: 0x000A2916
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x000A3D2F File Offset: 0x000A292F
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (this._wrapped == null)
			{
				if (ns.Length == 0 && XmlAutoDetectWriter.IsHtmlTag(localName))
				{
					this.CreateWrappedWriter(XmlOutputMethod.Html);
				}
				else
				{
					this.CreateWrappedWriter(XmlOutputMethod.Xml);
				}
			}
			this._wrapped.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x000A3D67 File Offset: 0x000A2967
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x000A3D7E File Offset: 0x000A297E
		public override void WriteEndAttribute()
		{
			this._wrapped.WriteEndAttribute();
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x000A3D8B File Offset: 0x000A298B
		public override void WriteCData(string text)
		{
			if (this.TextBlockCreatesWriter(text))
			{
				this._wrapped.WriteCData(text);
				return;
			}
			this._eventCache.WriteCData(text);
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x000A3DAF File Offset: 0x000A29AF
		public override void WriteComment(string text)
		{
			if (this._wrapped == null)
			{
				this._eventCache.WriteComment(text);
				return;
			}
			this._wrapped.WriteComment(text);
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x000A3DD2 File Offset: 0x000A29D2
		public override void WriteProcessingInstruction(string name, string text)
		{
			if (this._wrapped == null)
			{
				this._eventCache.WriteProcessingInstruction(name, text);
				return;
			}
			this._wrapped.WriteProcessingInstruction(name, text);
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x000A3DF7 File Offset: 0x000A29F7
		public override void WriteWhitespace(string ws)
		{
			if (this._wrapped == null)
			{
				this._eventCache.WriteWhitespace(ws);
				return;
			}
			this._wrapped.WriteWhitespace(ws);
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x000A3E1A File Offset: 0x000A2A1A
		public override void WriteString(string text)
		{
			if (this.TextBlockCreatesWriter(text))
			{
				this._wrapped.WriteString(text);
				return;
			}
			this._eventCache.WriteString(text);
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x000A3E3E File Offset: 0x000A2A3E
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x000A3E4E File Offset: 0x000A2A4E
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteRaw(new string(buffer, index, count));
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x000A3E5E File Offset: 0x000A2A5E
		public override void WriteRaw(string data)
		{
			if (this.TextBlockCreatesWriter(data))
			{
				this._wrapped.WriteRaw(data);
				return;
			}
			this._eventCache.WriteRaw(data);
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x000A3E82 File Offset: 0x000A2A82
		public override void WriteEntityRef(string name)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteEntityRef(name);
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x000A3E97 File Offset: 0x000A2A97
		public override void WriteCharEntity(char ch)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteCharEntity(ch);
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x000A3EAC File Offset: 0x000A2AAC
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x000A3EC2 File Offset: 0x000A2AC2
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteBase64(buffer, index, count);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x000A3ED9 File Offset: 0x000A2AD9
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteBinHex(buffer, index, count);
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x000A3EF0 File Offset: 0x000A2AF0
		public override void Close()
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.Close();
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x000A3F04 File Offset: 0x000A2B04
		public override void Flush()
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.Flush();
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x000A3F18 File Offset: 0x000A2B18
		public override void WriteValue(object value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteValue(value);
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x000A3F2D File Offset: 0x000A2B2D
		public override void WriteValue(string value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteValue(value);
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x000A3F42 File Offset: 0x000A2B42
		public override void WriteValue(bool value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteValue(value);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x000A3F57 File Offset: 0x000A2B57
		public override void WriteValue(DateTime value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteValue(value);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x000A3F6C File Offset: 0x000A2B6C
		public override void WriteValue(DateTimeOffset value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteValue(value);
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x000A3F81 File Offset: 0x000A2B81
		public override void WriteValue(double value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteValue(value);
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x000A3F96 File Offset: 0x000A2B96
		public override void WriteValue(float value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteValue(value);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x000A3FAB File Offset: 0x000A2BAB
		public override void WriteValue(decimal value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteValue(value);
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x000A3FC0 File Offset: 0x000A2BC0
		public override void WriteValue(int value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteValue(value);
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x000A3FD5 File Offset: 0x000A2BD5
		public override void WriteValue(long value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteValue(value);
		}

		// Token: 0x170005D1 RID: 1489
		// (set) Token: 0x06000E96 RID: 3734 RVA: 0x000A3FEA File Offset: 0x000A2BEA
		internal override IXmlNamespaceResolver NamespaceResolver
		{
			set
			{
				this._resolver = value;
				if (this._wrapped == null)
				{
					this._eventCache.NamespaceResolver = value;
					return;
				}
				this._wrapped.NamespaceResolver = value;
			}
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x000A4014 File Offset: 0x000A2C14
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteXmlDeclaration(standalone);
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x000A4029 File Offset: 0x000A2C29
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteXmlDeclaration(xmldecl);
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x000A403E File Offset: 0x000A2C3E
		internal override void StartElementContent()
		{
			this._wrapped.StartElementContent();
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x000A404B File Offset: 0x000A2C4B
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this._wrapped.WriteEndElement(prefix, localName, ns);
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x000A405B File Offset: 0x000A2C5B
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this._wrapped.WriteFullEndElement(prefix, localName, ns);
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x000A406B File Offset: 0x000A2C6B
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteNamespaceDeclaration(prefix, ns);
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x000A4081 File Offset: 0x000A2C81
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return this._wrapped.SupportsNamespaceDeclarationInChunks;
			}
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x000A408E File Offset: 0x000A2C8E
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this._wrapped.WriteStartNamespaceDeclaration(prefix);
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x000A40A3 File Offset: 0x000A2CA3
		internal override void WriteEndNamespaceDeclaration()
		{
			this._wrapped.WriteEndNamespaceDeclaration();
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x000A40B0 File Offset: 0x000A2CB0
		private static bool IsHtmlTag(string tagName)
		{
			return tagName.Length == 4 && (tagName[0] == 'H' || tagName[0] == 'h') && (tagName[1] == 'T' || tagName[1] == 't') && (tagName[2] == 'M' || tagName[2] == 'm') && (tagName[3] == 'L' || tagName[3] == 'l');
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x000A4129 File Offset: 0x000A2D29
		[MemberNotNull("_wrapped")]
		private void EnsureWrappedWriter(XmlOutputMethod outMethod)
		{
			if (this._wrapped == null)
			{
				this.CreateWrappedWriter(outMethod);
			}
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x000A413C File Offset: 0x000A2D3C
		[MemberNotNullWhen(true, "_wrapped")]
		private bool TextBlockCreatesWriter(string textBlock)
		{
			if (this._wrapped == null)
			{
				if (XmlCharType.Instance.IsOnlyWhitespace(textBlock))
				{
					return false;
				}
				this.CreateWrappedWriter(XmlOutputMethod.Xml);
			}
			return true;
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x000A416C File Offset: 0x000A2D6C
		[MemberNotNull("_wrapped")]
		private void CreateWrappedWriter(XmlOutputMethod outMethod)
		{
			this._writerSettings.ReadOnly = false;
			this._writerSettings.OutputMethod = outMethod;
			if (outMethod == XmlOutputMethod.Html && this._writerSettings.IndentInternal == TriState.Unknown)
			{
				this._writerSettings.Indent = true;
			}
			this._writerSettings.ReadOnly = true;
			if (this._textWriter != null)
			{
				this._wrapped = ((XmlWellFormedWriter)XmlWriter.Create(this._textWriter, this._writerSettings)).RawWriter;
			}
			else
			{
				this._wrapped = ((XmlWellFormedWriter)XmlWriter.Create(this._strm, this._writerSettings)).RawWriter;
			}
			this._eventCache.EndEvents();
			this._eventCache.EventsToWriter(this._wrapped);
			if (this._onRemove != null)
			{
				this._onRemove(this._wrapped);
			}
		}

		// Token: 0x040005D3 RID: 1491
		private XmlRawWriter _wrapped;

		// Token: 0x040005D4 RID: 1492
		private OnRemoveWriter _onRemove;

		// Token: 0x040005D5 RID: 1493
		private readonly XmlWriterSettings _writerSettings;

		// Token: 0x040005D6 RID: 1494
		private readonly XmlEventCache _eventCache;

		// Token: 0x040005D7 RID: 1495
		private readonly TextWriter _textWriter;

		// Token: 0x040005D8 RID: 1496
		private readonly Stream _strm;
	}
}
