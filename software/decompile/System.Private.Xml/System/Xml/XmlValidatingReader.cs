using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x020001D6 RID: 470
	[NullableContext(1)]
	[Nullable(0)]
	[Obsolete("Use XmlReader created by XmlReader.Create() method using appropriate XmlReaderSettings instead. https://go.microsoft.com/fwlink/?linkid=14202")]
	public class XmlValidatingReader : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x0600144C RID: 5196 RVA: 0x000CEE62 File Offset: 0x000CDA62
		public XmlValidatingReader(XmlReader reader)
		{
			this._impl = new XmlValidatingReaderImpl(reader);
			this._impl.OuterReader = this;
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x000CEE82 File Offset: 0x000CDA82
		public XmlValidatingReader(string xmlFragment, XmlNodeType fragType, XmlParserContext context)
		{
			if (xmlFragment == null)
			{
				throw new ArgumentNullException("xmlFragment");
			}
			this._impl = new XmlValidatingReaderImpl(xmlFragment, fragType, context);
			this._impl.OuterReader = this;
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x000CEEB2 File Offset: 0x000CDAB2
		public XmlValidatingReader(Stream xmlFragment, XmlNodeType fragType, XmlParserContext context)
		{
			if (xmlFragment == null)
			{
				throw new ArgumentNullException("xmlFragment");
			}
			this._impl = new XmlValidatingReaderImpl(xmlFragment, fragType, context);
			this._impl.OuterReader = this;
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x000CEEE2 File Offset: 0x000CDAE2
		public override XmlNodeType NodeType
		{
			get
			{
				return this._impl.NodeType;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x000CEEEF File Offset: 0x000CDAEF
		public override string Name
		{
			get
			{
				return this._impl.Name;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001451 RID: 5201 RVA: 0x000CEEFC File Offset: 0x000CDAFC
		public override string LocalName
		{
			get
			{
				return this._impl.LocalName;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x000CEF09 File Offset: 0x000CDB09
		public override string NamespaceURI
		{
			get
			{
				return this._impl.NamespaceURI;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x000CEF16 File Offset: 0x000CDB16
		public override string Prefix
		{
			get
			{
				return this._impl.Prefix;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x000CEF23 File Offset: 0x000CDB23
		public override bool HasValue
		{
			get
			{
				return this._impl.HasValue;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x000CEF30 File Offset: 0x000CDB30
		public override string Value
		{
			get
			{
				return this._impl.Value;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x000CEF3D File Offset: 0x000CDB3D
		public override int Depth
		{
			get
			{
				return this._impl.Depth;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x000CEF4A File Offset: 0x000CDB4A
		[Nullable(2)]
		public override string BaseURI
		{
			[NullableContext(2)]
			get
			{
				return this._impl.BaseURI;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x000CEF57 File Offset: 0x000CDB57
		public override bool IsEmptyElement
		{
			get
			{
				return this._impl.IsEmptyElement;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x000CEF64 File Offset: 0x000CDB64
		public override bool IsDefault
		{
			get
			{
				return this._impl.IsDefault;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x000CEF71 File Offset: 0x000CDB71
		public override char QuoteChar
		{
			get
			{
				return this._impl.QuoteChar;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x000CEF7E File Offset: 0x000CDB7E
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._impl.XmlSpace;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x000CEF8B File Offset: 0x000CDB8B
		public override string XmlLang
		{
			get
			{
				return this._impl.XmlLang;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x000CEF98 File Offset: 0x000CDB98
		public override int AttributeCount
		{
			get
			{
				return this._impl.AttributeCount;
			}
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x000CEFA5 File Offset: 0x000CDBA5
		[return: Nullable(2)]
		public override string GetAttribute(string name)
		{
			return this._impl.GetAttribute(name);
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x000CEFB3 File Offset: 0x000CDBB3
		[NullableContext(2)]
		public override string GetAttribute([Nullable(1)] string localName, string namespaceURI)
		{
			return this._impl.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x000CEFC2 File Offset: 0x000CDBC2
		public override string GetAttribute(int i)
		{
			return this._impl.GetAttribute(i);
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x000CEFD0 File Offset: 0x000CDBD0
		public override bool MoveToAttribute(string name)
		{
			return this._impl.MoveToAttribute(name);
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x000CEFDE File Offset: 0x000CDBDE
		public override bool MoveToAttribute(string localName, [Nullable(2)] string namespaceURI)
		{
			return this._impl.MoveToAttribute(localName, namespaceURI);
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x000CEFED File Offset: 0x000CDBED
		public override void MoveToAttribute(int i)
		{
			this._impl.MoveToAttribute(i);
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x000CEFFB File Offset: 0x000CDBFB
		public override bool MoveToFirstAttribute()
		{
			return this._impl.MoveToFirstAttribute();
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x000CF008 File Offset: 0x000CDC08
		public override bool MoveToNextAttribute()
		{
			return this._impl.MoveToNextAttribute();
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x000CF015 File Offset: 0x000CDC15
		public override bool MoveToElement()
		{
			return this._impl.MoveToElement();
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x000CF022 File Offset: 0x000CDC22
		public override bool ReadAttributeValue()
		{
			return this._impl.ReadAttributeValue();
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x000CF02F File Offset: 0x000CDC2F
		public override bool Read()
		{
			return this._impl.Read();
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001469 RID: 5225 RVA: 0x000CF03C File Offset: 0x000CDC3C
		public override bool EOF
		{
			get
			{
				return this._impl.EOF;
			}
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x000CF049 File Offset: 0x000CDC49
		public override void Close()
		{
			this._impl.Close();
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x000CF056 File Offset: 0x000CDC56
		public override ReadState ReadState
		{
			get
			{
				return this._impl.ReadState;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x0600146C RID: 5228 RVA: 0x000CF063 File Offset: 0x000CDC63
		public override XmlNameTable NameTable
		{
			get
			{
				return this._impl.NameTable;
			}
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x000CF070 File Offset: 0x000CDC70
		[return: Nullable(2)]
		public override string LookupNamespace(string prefix)
		{
			string text = this._impl.LookupNamespace(prefix);
			if (text != null && text.Length == 0)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x0600146E RID: 5230 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x000CF098 File Offset: 0x000CDC98
		public override void ResolveEntity()
		{
			this._impl.ResolveEntity();
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001470 RID: 5232 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x000CF0A5 File Offset: 0x000CDCA5
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			return this._impl.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x000CF0B5 File Offset: 0x000CDCB5
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			return this._impl.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x000CF0C5 File Offset: 0x000CDCC5
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this._impl.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x000CF0D5 File Offset: 0x000CDCD5
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this._impl.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x000CF0E5 File Offset: 0x000CDCE5
		public override string ReadString()
		{
			this._impl.MoveOffEntityReference();
			return base.ReadString();
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x0007108E File Offset: 0x0006FC8E
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001477 RID: 5239 RVA: 0x000CF0F8 File Offset: 0x000CDCF8
		public int LineNumber
		{
			get
			{
				return this._impl.LineNumber;
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x000CF105 File Offset: 0x000CDD05
		public int LinePosition
		{
			get
			{
				return this._impl.LinePosition;
			}
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x000CF112 File Offset: 0x000CDD12
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this._impl.GetNamespacesInScope(scope);
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x000CF120 File Offset: 0x000CDD20
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this._impl.LookupNamespace(prefix);
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x000CF12E File Offset: 0x000CDD2E
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this._impl.LookupPrefix(namespaceName);
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600147C RID: 5244 RVA: 0x000CF13C File Offset: 0x000CDD3C
		// (remove) Token: 0x0600147D RID: 5245 RVA: 0x000CF14A File Offset: 0x000CDD4A
		public event ValidationEventHandler ValidationEventHandler
		{
			add
			{
				this._impl.ValidationEventHandler += value;
			}
			remove
			{
				this._impl.ValidationEventHandler -= value;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x0600147E RID: 5246 RVA: 0x000CF158 File Offset: 0x000CDD58
		[Nullable(2)]
		public object SchemaType
		{
			[NullableContext(2)]
			get
			{
				return this._impl.SchemaType;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x0600147F RID: 5247 RVA: 0x000CF165 File Offset: 0x000CDD65
		public XmlReader Reader
		{
			get
			{
				return this._impl.Reader;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x000CF172 File Offset: 0x000CDD72
		// (set) Token: 0x06001481 RID: 5249 RVA: 0x000CF17F File Offset: 0x000CDD7F
		public ValidationType ValidationType
		{
			get
			{
				return this._impl.ValidationType;
			}
			set
			{
				this._impl.ValidationType = value;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001482 RID: 5250 RVA: 0x000CF18D File Offset: 0x000CDD8D
		public XmlSchemaCollection Schemas
		{
			get
			{
				return this._impl.Schemas;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001483 RID: 5251 RVA: 0x000CF19A File Offset: 0x000CDD9A
		// (set) Token: 0x06001484 RID: 5252 RVA: 0x000CF1A7 File Offset: 0x000CDDA7
		public EntityHandling EntityHandling
		{
			get
			{
				return this._impl.EntityHandling;
			}
			set
			{
				this._impl.EntityHandling = value;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (set) Token: 0x06001485 RID: 5253 RVA: 0x000CF1B5 File Offset: 0x000CDDB5
		public XmlResolver XmlResolver
		{
			set
			{
				this._impl.XmlResolver = value;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x000CF1C3 File Offset: 0x000CDDC3
		// (set) Token: 0x06001487 RID: 5255 RVA: 0x000CF1D0 File Offset: 0x000CDDD0
		public bool Namespaces
		{
			get
			{
				return this._impl.Namespaces;
			}
			set
			{
				this._impl.Namespaces = value;
			}
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x000CF1DE File Offset: 0x000CDDDE
		[NullableContext(2)]
		public object ReadTypedValue()
		{
			return this._impl.ReadTypedValue();
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001489 RID: 5257 RVA: 0x000CF1EB File Offset: 0x000CDDEB
		[Nullable(2)]
		public Encoding Encoding
		{
			[NullableContext(2)]
			get
			{
				return this._impl.Encoding;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x0600148A RID: 5258 RVA: 0x000CF1F8 File Offset: 0x000CDDF8
		internal XmlValidatingReaderImpl Impl
		{
			get
			{
				return this._impl;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x0600148B RID: 5259 RVA: 0x000CF200 File Offset: 0x000CDE00
		[Nullable(2)]
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this._impl.DtdInfo;
			}
		}

		// Token: 0x04000A43 RID: 2627
		private readonly XmlValidatingReaderImpl _impl;
	}
}
