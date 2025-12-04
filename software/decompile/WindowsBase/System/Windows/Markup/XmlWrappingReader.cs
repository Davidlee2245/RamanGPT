using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;

namespace System.Windows.Markup
{
	// Token: 0x020001B6 RID: 438
	internal class XmlWrappingReader : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x060010ED RID: 4333 RVA: 0x0005DDDE File Offset: 0x0005C3DE
		internal XmlWrappingReader(XmlReader baseReader)
		{
			this.Reader = baseReader;
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x0005DDED File Offset: 0x0005C3ED
		public override XmlReaderSettings Settings
		{
			get
			{
				return this._reader.Settings;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x0005DDFA File Offset: 0x0005C3FA
		public override XmlNodeType NodeType
		{
			get
			{
				return this._reader.NodeType;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x0005DE07 File Offset: 0x0005C407
		public override string Name
		{
			get
			{
				return this._reader.Name;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0005DE14 File Offset: 0x0005C414
		public override string LocalName
		{
			get
			{
				return this._reader.LocalName;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x0005DE21 File Offset: 0x0005C421
		public override string NamespaceURI
		{
			get
			{
				return this._reader.NamespaceURI;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0005DE2E File Offset: 0x0005C42E
		public override string Prefix
		{
			get
			{
				return this._reader.Prefix;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x0005DE3B File Offset: 0x0005C43B
		public override bool HasValue
		{
			get
			{
				return this._reader.HasValue;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x0005DE48 File Offset: 0x0005C448
		public override string Value
		{
			get
			{
				return this._reader.Value;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x0005DE55 File Offset: 0x0005C455
		public override int Depth
		{
			get
			{
				return this._reader.Depth;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0005DE62 File Offset: 0x0005C462
		public override string BaseURI
		{
			get
			{
				return this._reader.BaseURI;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x0005DE6F File Offset: 0x0005C46F
		public override bool IsEmptyElement
		{
			get
			{
				return this._reader.IsEmptyElement;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x0005DE7C File Offset: 0x0005C47C
		public override bool IsDefault
		{
			get
			{
				return this._reader.IsDefault;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x0005DE89 File Offset: 0x0005C489
		public override char QuoteChar
		{
			get
			{
				return this._reader.QuoteChar;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x0005DE96 File Offset: 0x0005C496
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._reader.XmlSpace;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x0005DEA3 File Offset: 0x0005C4A3
		public override string XmlLang
		{
			get
			{
				return this._reader.XmlLang;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x0005DEB0 File Offset: 0x0005C4B0
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this._reader.SchemaInfo;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0005DEBD File Offset: 0x0005C4BD
		public override Type ValueType
		{
			get
			{
				return this._reader.ValueType;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x0005DECA File Offset: 0x0005C4CA
		public override int AttributeCount
		{
			get
			{
				return this._reader.AttributeCount;
			}
		}

		// Token: 0x17000324 RID: 804
		public override string this[int i]
		{
			get
			{
				return this._reader[i];
			}
		}

		// Token: 0x17000325 RID: 805
		public override string this[string name]
		{
			get
			{
				return this._reader[name];
			}
		}

		// Token: 0x17000326 RID: 806
		public override string this[string name, string namespaceURI]
		{
			get
			{
				return this._reader[name, namespaceURI];
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x0005DF02 File Offset: 0x0005C502
		public override bool CanResolveEntity
		{
			get
			{
				return this._reader.CanResolveEntity;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0005DF0F File Offset: 0x0005C50F
		public override bool EOF
		{
			get
			{
				return this._reader.EOF;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x0005DF1C File Offset: 0x0005C51C
		public override ReadState ReadState
		{
			get
			{
				return this._reader.ReadState;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0005DF29 File Offset: 0x0005C529
		public override bool HasAttributes
		{
			get
			{
				return this._reader.HasAttributes;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0005DF36 File Offset: 0x0005C536
		public override XmlNameTable NameTable
		{
			get
			{
				return this._reader.NameTable;
			}
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x0005DF43 File Offset: 0x0005C543
		public override string GetAttribute(string name)
		{
			return this._reader.GetAttribute(name);
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0005DF51 File Offset: 0x0005C551
		public override string GetAttribute(string name, string namespaceURI)
		{
			return this._reader.GetAttribute(name, namespaceURI);
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x0005DF60 File Offset: 0x0005C560
		public override string GetAttribute(int i)
		{
			return this._reader.GetAttribute(i);
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x0005DF6E File Offset: 0x0005C56E
		public override bool MoveToAttribute(string name)
		{
			return this._reader.MoveToAttribute(name);
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0005DF7C File Offset: 0x0005C57C
		public override bool MoveToAttribute(string name, string ns)
		{
			return this._reader.MoveToAttribute(name, ns);
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0005DF8B File Offset: 0x0005C58B
		public override void MoveToAttribute(int i)
		{
			this._reader.MoveToAttribute(i);
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x0005DF99 File Offset: 0x0005C599
		public override bool MoveToFirstAttribute()
		{
			return this._reader.MoveToFirstAttribute();
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x0005DFA6 File Offset: 0x0005C5A6
		public override bool MoveToNextAttribute()
		{
			return this._reader.MoveToNextAttribute();
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0005DFB3 File Offset: 0x0005C5B3
		public override bool MoveToElement()
		{
			return this._reader.MoveToElement();
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x0005DFC0 File Offset: 0x0005C5C0
		public override bool Read()
		{
			return this._reader.Read();
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x0005DFCD File Offset: 0x0005C5CD
		public override void Close()
		{
			this._reader.Close();
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x0005DFDA File Offset: 0x0005C5DA
		public override void Skip()
		{
			this._reader.Skip();
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x0005DFE7 File Offset: 0x0005C5E7
		public override string LookupNamespace(string prefix)
		{
			return this._reader.LookupNamespace(prefix);
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0005DFF5 File Offset: 0x0005C5F5
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			if (this._readerAsResolver != null)
			{
				return this._readerAsResolver.LookupPrefix(namespaceName);
			}
			return null;
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x0005E00D File Offset: 0x0005C60D
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			if (this._readerAsResolver != null)
			{
				return this._readerAsResolver.GetNamespacesInScope(scope);
			}
			return null;
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x0005E025 File Offset: 0x0005C625
		public override void ResolveEntity()
		{
			this._reader.ResolveEntity();
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0005E032 File Offset: 0x0005C632
		public override bool ReadAttributeValue()
		{
			return this._reader.ReadAttributeValue();
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0005E040 File Offset: 0x0005C640
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					((IDisposable)this._reader).Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0005E078 File Offset: 0x0005C678
		public virtual bool HasLineInfo()
		{
			return this._readerAsIXmlLineInfo != null && this._readerAsIXmlLineInfo.HasLineInfo();
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x0600111B RID: 4379 RVA: 0x0005E08F File Offset: 0x0005C68F
		public virtual int LineNumber
		{
			get
			{
				if (this._readerAsIXmlLineInfo != null)
				{
					return this._readerAsIXmlLineInfo.LineNumber;
				}
				return 0;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x0005E0A6 File Offset: 0x0005C6A6
		public virtual int LinePosition
		{
			get
			{
				if (this._readerAsIXmlLineInfo != null)
				{
					return this._readerAsIXmlLineInfo.LinePosition;
				}
				return 0;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x0005E0BD File Offset: 0x0005C6BD
		// (set) Token: 0x0600111E RID: 4382 RVA: 0x0005E0C5 File Offset: 0x0005C6C5
		protected XmlReader Reader
		{
			get
			{
				return this._reader;
			}
			set
			{
				this._reader = value;
				this._readerAsIXmlLineInfo = (value as IXmlLineInfo);
				this._readerAsResolver = (value as IXmlNamespaceResolver);
			}
		}

		// Token: 0x040013D1 RID: 5073
		protected XmlReader _reader;

		// Token: 0x040013D2 RID: 5074
		protected IXmlLineInfo _readerAsIXmlLineInfo;

		// Token: 0x040013D3 RID: 5075
		protected IXmlNamespaceResolver _readerAsResolver;
	}
}
