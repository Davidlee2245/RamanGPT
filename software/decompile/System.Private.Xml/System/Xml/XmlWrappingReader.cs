using System;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200020D RID: 525
	internal class XmlWrappingReader : XmlReader, IXmlLineInfo
	{
		// Token: 0x060015DB RID: 5595 RVA: 0x000D99E6 File Offset: 0x000D85E6
		internal XmlWrappingReader(XmlReader baseReader)
		{
			this.reader = baseReader;
			this.readerAsIXmlLineInfo = (baseReader as IXmlLineInfo);
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060015DC RID: 5596 RVA: 0x000D9A01 File Offset: 0x000D8601
		public override XmlReaderSettings Settings
		{
			get
			{
				return this.reader.Settings;
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x000D9A0E File Offset: 0x000D860E
		public override XmlNodeType NodeType
		{
			get
			{
				return this.reader.NodeType;
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x000D9A1B File Offset: 0x000D861B
		public override string Name
		{
			get
			{
				return this.reader.Name;
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x000D9A28 File Offset: 0x000D8628
		public override string LocalName
		{
			get
			{
				return this.reader.LocalName;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x000D9A35 File Offset: 0x000D8635
		public override string NamespaceURI
		{
			get
			{
				return this.reader.NamespaceURI;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x000D9A42 File Offset: 0x000D8642
		public override string Prefix
		{
			get
			{
				return this.reader.Prefix;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x000D9A4F File Offset: 0x000D864F
		public override bool HasValue
		{
			get
			{
				return this.reader.HasValue;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x000D9A5C File Offset: 0x000D865C
		public override string Value
		{
			get
			{
				return this.reader.Value;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x000D9A69 File Offset: 0x000D8669
		public override int Depth
		{
			get
			{
				return this.reader.Depth;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x000AC2AE File Offset: 0x000AAEAE
		public override string BaseURI
		{
			get
			{
				return this.reader.BaseURI;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060015E6 RID: 5606 RVA: 0x000AC2BB File Offset: 0x000AAEBB
		public override bool IsEmptyElement
		{
			get
			{
				return this.reader.IsEmptyElement;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060015E7 RID: 5607 RVA: 0x000D9A76 File Offset: 0x000D8676
		public override bool IsDefault
		{
			get
			{
				return this.reader.IsDefault;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060015E8 RID: 5608 RVA: 0x000D9A83 File Offset: 0x000D8683
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.reader.XmlSpace;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060015E9 RID: 5609 RVA: 0x000D9A90 File Offset: 0x000D8690
		public override string XmlLang
		{
			get
			{
				return this.reader.XmlLang;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060015EA RID: 5610 RVA: 0x000D9A9D File Offset: 0x000D869D
		public override Type ValueType
		{
			get
			{
				return this.reader.ValueType;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060015EB RID: 5611 RVA: 0x000D9AAA File Offset: 0x000D86AA
		public override int AttributeCount
		{
			get
			{
				return this.reader.AttributeCount;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x000D9AB7 File Offset: 0x000D86B7
		public override bool EOF
		{
			get
			{
				return this.reader.EOF;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x000D9AC4 File Offset: 0x000D86C4
		public override ReadState ReadState
		{
			get
			{
				return this.reader.ReadState;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x000D9AD1 File Offset: 0x000D86D1
		public override bool HasAttributes
		{
			get
			{
				return this.reader.HasAttributes;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x000AC301 File Offset: 0x000AAF01
		public override XmlNameTable NameTable
		{
			get
			{
				return this.reader.NameTable;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x000D9ADE File Offset: 0x000D86DE
		public override bool CanResolveEntity
		{
			get
			{
				return this.reader.CanResolveEntity;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x000D9AEB File Offset: 0x000D86EB
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this.reader.SchemaInfo;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060015F2 RID: 5618 RVA: 0x000D9AF8 File Offset: 0x000D86F8
		public override char QuoteChar
		{
			get
			{
				return this.reader.QuoteChar;
			}
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x000D9B05 File Offset: 0x000D8705
		public override string GetAttribute(string name)
		{
			return this.reader.GetAttribute(name);
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x000D9B13 File Offset: 0x000D8713
		public override string GetAttribute(string name, string namespaceURI)
		{
			return this.reader.GetAttribute(name, namespaceURI);
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x000D9B22 File Offset: 0x000D8722
		public override string GetAttribute(int i)
		{
			return this.reader.GetAttribute(i);
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x000D9B30 File Offset: 0x000D8730
		public override bool MoveToAttribute(string name)
		{
			return this.reader.MoveToAttribute(name);
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x000D9B3E File Offset: 0x000D873E
		public override bool MoveToAttribute(string name, string ns)
		{
			return this.reader.MoveToAttribute(name, ns);
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x000D9B4D File Offset: 0x000D874D
		public override void MoveToAttribute(int i)
		{
			this.reader.MoveToAttribute(i);
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x000D9B5B File Offset: 0x000D875B
		public override bool MoveToFirstAttribute()
		{
			return this.reader.MoveToFirstAttribute();
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x000D9B68 File Offset: 0x000D8768
		public override bool MoveToNextAttribute()
		{
			return this.reader.MoveToNextAttribute();
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x000D9B75 File Offset: 0x000D8775
		public override bool MoveToElement()
		{
			return this.reader.MoveToElement();
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x000D9B82 File Offset: 0x000D8782
		public override bool Read()
		{
			return this.reader.Read();
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x000D9B8F File Offset: 0x000D878F
		public override void Close()
		{
			this.reader.Close();
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x000D9B9C File Offset: 0x000D879C
		public override void Skip()
		{
			this.reader.Skip();
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x000D9BA9 File Offset: 0x000D87A9
		public override string LookupNamespace(string prefix)
		{
			return this.reader.LookupNamespace(prefix);
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x000D9BB7 File Offset: 0x000D87B7
		public override void ResolveEntity()
		{
			this.reader.ResolveEntity();
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x000D9BC4 File Offset: 0x000D87C4
		public override bool ReadAttributeValue()
		{
			return this.reader.ReadAttributeValue();
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x000D9BD1 File Offset: 0x000D87D1
		public virtual bool HasLineInfo()
		{
			return this.readerAsIXmlLineInfo != null && this.readerAsIXmlLineInfo.HasLineInfo();
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001603 RID: 5635 RVA: 0x000D9BE8 File Offset: 0x000D87E8
		public virtual int LineNumber
		{
			get
			{
				if (this.readerAsIXmlLineInfo != null)
				{
					return this.readerAsIXmlLineInfo.LineNumber;
				}
				return 0;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001604 RID: 5636 RVA: 0x000D9BFF File Offset: 0x000D87FF
		public virtual int LinePosition
		{
			get
			{
				if (this.readerAsIXmlLineInfo != null)
				{
					return this.readerAsIXmlLineInfo.LinePosition;
				}
				return 0;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x000D9C16 File Offset: 0x000D8816
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this.reader.DtdInfo;
			}
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x000D9C23 File Offset: 0x000D8823
		public override Task<string> GetValueAsync()
		{
			return this.reader.GetValueAsync();
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x000D9C30 File Offset: 0x000D8830
		public override Task<bool> ReadAsync()
		{
			return this.reader.ReadAsync();
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x000D9C3D File Offset: 0x000D883D
		public override Task SkipAsync()
		{
			return this.reader.SkipAsync();
		}

		// Token: 0x04000BC3 RID: 3011
		protected XmlReader reader;

		// Token: 0x04000BC4 RID: 3012
		protected IXmlLineInfo readerAsIXmlLineInfo;
	}
}
