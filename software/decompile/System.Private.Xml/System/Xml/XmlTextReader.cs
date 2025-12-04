using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Xml
{
	// Token: 0x02000172 RID: 370
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlTextReader : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x0600110F RID: 4367 RVA: 0x000B05CD File Offset: 0x000AF1CD
		protected XmlTextReader()
		{
			this._impl = new XmlTextReaderImpl();
			this._impl.OuterReader = this;
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x000B05EC File Offset: 0x000AF1EC
		protected XmlTextReader(XmlNameTable nt)
		{
			this._impl = new XmlTextReaderImpl(nt);
			this._impl.OuterReader = this;
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x000B060C File Offset: 0x000AF20C
		public XmlTextReader(Stream input)
		{
			this._impl = new XmlTextReaderImpl(input);
			this._impl.OuterReader = this;
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x000B062C File Offset: 0x000AF22C
		public XmlTextReader(string url, Stream input)
		{
			this._impl = new XmlTextReaderImpl(url, input);
			this._impl.OuterReader = this;
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x000B064D File Offset: 0x000AF24D
		public XmlTextReader(Stream input, XmlNameTable nt)
		{
			this._impl = new XmlTextReaderImpl(input, nt);
			this._impl.OuterReader = this;
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x000B066E File Offset: 0x000AF26E
		public XmlTextReader(string url, Stream input, XmlNameTable nt)
		{
			this._impl = new XmlTextReaderImpl(url, input, nt);
			this._impl.OuterReader = this;
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x000B0690 File Offset: 0x000AF290
		public XmlTextReader(TextReader input)
		{
			this._impl = new XmlTextReaderImpl(input);
			this._impl.OuterReader = this;
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x000B06B0 File Offset: 0x000AF2B0
		public XmlTextReader(string url, TextReader input)
		{
			this._impl = new XmlTextReaderImpl(url, input);
			this._impl.OuterReader = this;
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x000B06D1 File Offset: 0x000AF2D1
		public XmlTextReader(TextReader input, XmlNameTable nt)
		{
			this._impl = new XmlTextReaderImpl(input, nt);
			this._impl.OuterReader = this;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x000B06F2 File Offset: 0x000AF2F2
		public XmlTextReader(string url, TextReader input, XmlNameTable nt)
		{
			this._impl = new XmlTextReaderImpl(url, input, nt);
			this._impl.OuterReader = this;
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x000B0714 File Offset: 0x000AF314
		public XmlTextReader(Stream xmlFragment, XmlNodeType fragType, [Nullable(2)] XmlParserContext context)
		{
			this._impl = new XmlTextReaderImpl(xmlFragment, fragType, context);
			this._impl.OuterReader = this;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x000B0736 File Offset: 0x000AF336
		public XmlTextReader(string xmlFragment, XmlNodeType fragType, [Nullable(2)] XmlParserContext context)
		{
			this._impl = new XmlTextReaderImpl(xmlFragment, fragType, context);
			this._impl.OuterReader = this;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x000B0758 File Offset: 0x000AF358
		public XmlTextReader(string url)
		{
			this._impl = new XmlTextReaderImpl(url, new NameTable());
			this._impl.OuterReader = this;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000B077D File Offset: 0x000AF37D
		public XmlTextReader(string url, XmlNameTable nt)
		{
			this._impl = new XmlTextReaderImpl(url, nt);
			this._impl.OuterReader = this;
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x000B079E File Offset: 0x000AF39E
		public override XmlNodeType NodeType
		{
			get
			{
				return this._impl.NodeType;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x000B07AB File Offset: 0x000AF3AB
		public override string Name
		{
			get
			{
				return this._impl.Name;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x000B07B8 File Offset: 0x000AF3B8
		public override string LocalName
		{
			get
			{
				return this._impl.LocalName;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x000B07C5 File Offset: 0x000AF3C5
		public override string NamespaceURI
		{
			get
			{
				return this._impl.NamespaceURI;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001121 RID: 4385 RVA: 0x000B07D2 File Offset: 0x000AF3D2
		public override string Prefix
		{
			get
			{
				return this._impl.Prefix;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001122 RID: 4386 RVA: 0x000B07DF File Offset: 0x000AF3DF
		public override bool HasValue
		{
			get
			{
				return this._impl.HasValue;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001123 RID: 4387 RVA: 0x000B07EC File Offset: 0x000AF3EC
		public override string Value
		{
			get
			{
				return this._impl.Value;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x000B07F9 File Offset: 0x000AF3F9
		public override int Depth
		{
			get
			{
				return this._impl.Depth;
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001125 RID: 4389 RVA: 0x000B0806 File Offset: 0x000AF406
		[Nullable(2)]
		public override string BaseURI
		{
			[NullableContext(2)]
			get
			{
				return this._impl.BaseURI;
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x000B0813 File Offset: 0x000AF413
		public override bool IsEmptyElement
		{
			get
			{
				return this._impl.IsEmptyElement;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001127 RID: 4391 RVA: 0x000B0820 File Offset: 0x000AF420
		public override bool IsDefault
		{
			get
			{
				return this._impl.IsDefault;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x000B082D File Offset: 0x000AF42D
		public override char QuoteChar
		{
			get
			{
				return this._impl.QuoteChar;
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001129 RID: 4393 RVA: 0x000B083A File Offset: 0x000AF43A
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._impl.XmlSpace;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x000B0847 File Offset: 0x000AF447
		public override string XmlLang
		{
			get
			{
				return this._impl.XmlLang;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x000B0854 File Offset: 0x000AF454
		public override int AttributeCount
		{
			get
			{
				return this._impl.AttributeCount;
			}
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x000B0861 File Offset: 0x000AF461
		[return: Nullable(2)]
		public override string GetAttribute(string name)
		{
			return this._impl.GetAttribute(name);
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x000B086F File Offset: 0x000AF46F
		[NullableContext(2)]
		public override string GetAttribute([Nullable(1)] string localName, string namespaceURI)
		{
			return this._impl.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x000B087E File Offset: 0x000AF47E
		public override string GetAttribute(int i)
		{
			return this._impl.GetAttribute(i);
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x000B088C File Offset: 0x000AF48C
		public override bool MoveToAttribute(string name)
		{
			return this._impl.MoveToAttribute(name);
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x000B089A File Offset: 0x000AF49A
		public override bool MoveToAttribute(string localName, [Nullable(2)] string namespaceURI)
		{
			return this._impl.MoveToAttribute(localName, namespaceURI);
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x000B08A9 File Offset: 0x000AF4A9
		public override void MoveToAttribute(int i)
		{
			this._impl.MoveToAttribute(i);
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x000B08B7 File Offset: 0x000AF4B7
		public override bool MoveToFirstAttribute()
		{
			return this._impl.MoveToFirstAttribute();
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x000B08C4 File Offset: 0x000AF4C4
		public override bool MoveToNextAttribute()
		{
			return this._impl.MoveToNextAttribute();
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x000B08D1 File Offset: 0x000AF4D1
		public override bool MoveToElement()
		{
			return this._impl.MoveToElement();
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x000B08DE File Offset: 0x000AF4DE
		public override bool ReadAttributeValue()
		{
			return this._impl.ReadAttributeValue();
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x000B08EB File Offset: 0x000AF4EB
		public override bool Read()
		{
			return this._impl.Read();
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x000B08F8 File Offset: 0x000AF4F8
		public override bool EOF
		{
			get
			{
				return this._impl.EOF;
			}
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x000B0905 File Offset: 0x000AF505
		public override void Close()
		{
			this._impl.Close();
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x000B0912 File Offset: 0x000AF512
		public override ReadState ReadState
		{
			get
			{
				return this._impl.ReadState;
			}
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x000B091F File Offset: 0x000AF51F
		public override void Skip()
		{
			this._impl.Skip();
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x000B092C File Offset: 0x000AF52C
		public override XmlNameTable NameTable
		{
			get
			{
				return this._impl.NameTable;
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x000B093C File Offset: 0x000AF53C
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

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x000B0964 File Offset: 0x000AF564
		public override void ResolveEntity()
		{
			this._impl.ResolveEntity();
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x000B0971 File Offset: 0x000AF571
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			return this._impl.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x000B0981 File Offset: 0x000AF581
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			return this._impl.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x000B0991 File Offset: 0x000AF591
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this._impl.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x000B09A1 File Offset: 0x000AF5A1
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this._impl.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool CanReadValueChunk
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x000B09B1 File Offset: 0x000AF5B1
		public override string ReadString()
		{
			this._impl.MoveOffEntityReference();
			return base.ReadString();
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0007108E File Offset: 0x0006FC8E
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x000B09C4 File Offset: 0x000AF5C4
		public int LineNumber
		{
			get
			{
				return this._impl.LineNumber;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x000B09D1 File Offset: 0x000AF5D1
		public int LinePosition
		{
			get
			{
				return this._impl.LinePosition;
			}
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x000B09DE File Offset: 0x000AF5DE
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this._impl.GetNamespacesInScope(scope);
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x000B09EC File Offset: 0x000AF5EC
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this._impl.LookupNamespace(prefix);
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x000B09FA File Offset: 0x000AF5FA
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this._impl.LookupPrefix(namespaceName);
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x000B09DE File Offset: 0x000AF5DE
		public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this._impl.GetNamespacesInScope(scope);
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x0600114D RID: 4429 RVA: 0x000B0A08 File Offset: 0x000AF608
		// (set) Token: 0x0600114E RID: 4430 RVA: 0x000B0A15 File Offset: 0x000AF615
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

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x000B0A23 File Offset: 0x000AF623
		// (set) Token: 0x06001150 RID: 4432 RVA: 0x000B0A30 File Offset: 0x000AF630
		public bool Normalization
		{
			get
			{
				return this._impl.Normalization;
			}
			set
			{
				this._impl.Normalization = value;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x000B0A3E File Offset: 0x000AF63E
		[Nullable(2)]
		public Encoding Encoding
		{
			[NullableContext(2)]
			get
			{
				return this._impl.Encoding;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x000B0A4B File Offset: 0x000AF64B
		// (set) Token: 0x06001153 RID: 4435 RVA: 0x000B0A58 File Offset: 0x000AF658
		public WhitespaceHandling WhitespaceHandling
		{
			get
			{
				return this._impl.WhitespaceHandling;
			}
			set
			{
				this._impl.WhitespaceHandling = value;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x000B0A66 File Offset: 0x000AF666
		// (set) Token: 0x06001155 RID: 4437 RVA: 0x000B0A76 File Offset: 0x000AF676
		[Obsolete("Use DtdProcessing property instead.")]
		public bool ProhibitDtd
		{
			get
			{
				return this._impl.DtdProcessing == DtdProcessing.Prohibit;
			}
			set
			{
				this._impl.DtdProcessing = (value ? DtdProcessing.Prohibit : DtdProcessing.Parse);
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x000B0A8A File Offset: 0x000AF68A
		// (set) Token: 0x06001157 RID: 4439 RVA: 0x000B0A97 File Offset: 0x000AF697
		public DtdProcessing DtdProcessing
		{
			get
			{
				return this._impl.DtdProcessing;
			}
			set
			{
				this._impl.DtdProcessing = value;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x000B0AA5 File Offset: 0x000AF6A5
		// (set) Token: 0x06001159 RID: 4441 RVA: 0x000B0AB2 File Offset: 0x000AF6B2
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

		// Token: 0x17000656 RID: 1622
		// (set) Token: 0x0600115A RID: 4442 RVA: 0x000B0AC0 File Offset: 0x000AF6C0
		[Nullable(2)]
		public XmlResolver XmlResolver
		{
			[NullableContext(2)]
			set
			{
				this._impl.XmlResolver = value;
			}
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x000B0ACE File Offset: 0x000AF6CE
		public void ResetState()
		{
			this._impl.ResetState();
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x000B0ADB File Offset: 0x000AF6DB
		public TextReader GetRemainder()
		{
			return this._impl.GetRemainder();
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x000B0AE8 File Offset: 0x000AF6E8
		public int ReadChars(char[] buffer, int index, int count)
		{
			return this._impl.ReadChars(buffer, index, count);
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x000B0AF8 File Offset: 0x000AF6F8
		public int ReadBase64(byte[] array, int offset, int len)
		{
			return this._impl.ReadBase64(array, offset, len);
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x000B0B08 File Offset: 0x000AF708
		public int ReadBinHex(byte[] array, int offset, int len)
		{
			return this._impl.ReadBinHex(array, offset, len);
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x000B0B18 File Offset: 0x000AF718
		internal XmlTextReaderImpl Impl
		{
			get
			{
				return this._impl;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x000B0B20 File Offset: 0x000AF720
		[Nullable(2)]
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				return this._impl.NamespaceManager;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (set) Token: 0x06001162 RID: 4450 RVA: 0x000B0B2D File Offset: 0x000AF72D
		internal bool XmlValidatingReaderCompatibilityMode
		{
			set
			{
				this._impl.XmlValidatingReaderCompatibilityMode = value;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x000B0B3B File Offset: 0x000AF73B
		[Nullable(2)]
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this._impl.DtdInfo;
			}
		}

		// Token: 0x04000725 RID: 1829
		private readonly XmlTextReaderImpl _impl;
	}
}
