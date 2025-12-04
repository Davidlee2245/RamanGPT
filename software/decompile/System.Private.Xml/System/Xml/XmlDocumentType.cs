using System;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000254 RID: 596
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlDocumentType : XmlLinkedNode
	{
		// Token: 0x060019C8 RID: 6600 RVA: 0x000EAE98 File Offset: 0x000E9A98
		[NullableContext(2)]
		protected internal XmlDocumentType([Nullable(1)] string name, string publicId, string systemId, string internalSubset, [Nullable(1)] XmlDocument doc) : base(doc)
		{
			this._name = name;
			this._publicId = publicId;
			this._systemId = systemId;
			this._namespaces = true;
			this._internalSubset = internalSubset;
			if (!doc.IsLoading)
			{
				doc.IsLoading = true;
				XmlLoader xmlLoader = new XmlLoader();
				xmlLoader.ParseDocumentType(this);
				doc.IsLoading = false;
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x000EAEF7 File Offset: 0x000E9AF7
		public override string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060019CA RID: 6602 RVA: 0x000EAEF7 File Offset: 0x000E9AF7
		public override string LocalName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x000EAEFF File Offset: 0x000E9AFF
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.DocumentType;
			}
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x000EAF03 File Offset: 0x000E9B03
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateDocumentType(this._name, this._publicId, this._systemId, this._internalSubset);
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x060019CE RID: 6606 RVA: 0x000EAF28 File Offset: 0x000E9B28
		public XmlNamedNodeMap Entities
		{
			get
			{
				if (this._entities == null)
				{
					this._entities = new XmlNamedNodeMap(this);
				}
				return this._entities;
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x060019CF RID: 6607 RVA: 0x000EAF44 File Offset: 0x000E9B44
		public XmlNamedNodeMap Notations
		{
			get
			{
				if (this._notations == null)
				{
					this._notations = new XmlNamedNodeMap(this);
				}
				return this._notations;
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x000EAF60 File Offset: 0x000E9B60
		[Nullable(2)]
		public string PublicId
		{
			[NullableContext(2)]
			get
			{
				return this._publicId;
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x060019D1 RID: 6609 RVA: 0x000EAF68 File Offset: 0x000E9B68
		[Nullable(2)]
		public string SystemId
		{
			[NullableContext(2)]
			get
			{
				return this._systemId;
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x060019D2 RID: 6610 RVA: 0x000EAF70 File Offset: 0x000E9B70
		[Nullable(2)]
		public string InternalSubset
		{
			[NullableContext(2)]
			get
			{
				return this._internalSubset;
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x060019D3 RID: 6611 RVA: 0x000EAF78 File Offset: 0x000E9B78
		internal bool ParseWithNamespaces
		{
			get
			{
				return this._namespaces;
			}
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x000EAF80 File Offset: 0x000E9B80
		public override void WriteTo(XmlWriter w)
		{
			w.WriteDocType(this._name, this._publicId, this._systemId, this._internalSubset);
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x000EAFA0 File Offset: 0x000E9BA0
		// (set) Token: 0x060019D7 RID: 6615 RVA: 0x000EAFA8 File Offset: 0x000E9BA8
		[Nullable(2)]
		internal SchemaInfo DtdSchemaInfo
		{
			get
			{
				return this._schemaInfo;
			}
			set
			{
				this._schemaInfo = value;
			}
		}

		// Token: 0x04000D74 RID: 3444
		private readonly string _name;

		// Token: 0x04000D75 RID: 3445
		private readonly string _publicId;

		// Token: 0x04000D76 RID: 3446
		private readonly string _systemId;

		// Token: 0x04000D77 RID: 3447
		private readonly string _internalSubset;

		// Token: 0x04000D78 RID: 3448
		private bool _namespaces;

		// Token: 0x04000D79 RID: 3449
		private XmlNamedNodeMap _entities;

		// Token: 0x04000D7A RID: 3450
		private XmlNamedNodeMap _notations;

		// Token: 0x04000D7B RID: 3451
		private SchemaInfo _schemaInfo;
	}
}
