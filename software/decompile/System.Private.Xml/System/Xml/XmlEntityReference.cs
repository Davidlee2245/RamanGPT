using System;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x0200025D RID: 605
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlEntityReference : XmlLinkedNode
	{
		// Token: 0x06001A60 RID: 6752 RVA: 0x000ED008 File Offset: 0x000EBC08
		protected internal XmlEntityReference(string name, XmlDocument doc) : base(doc)
		{
			if (!doc.IsLoading && name.Length > 0 && name[0] == '#')
			{
				throw new ArgumentException(SR.Xdom_InvalidCharacter_EntityReference);
			}
			this._name = doc.NameTable.Add(name);
			doc.fEntRefNodesPresent = true;
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x000ED05C File Offset: 0x000EBC5C
		public override string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001A62 RID: 6754 RVA: 0x000ED05C File Offset: 0x000EBC5C
		public override string LocalName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x0007140A File Offset: 0x0007000A
		// (set) Token: 0x06001A64 RID: 6756 RVA: 0x000ED064 File Offset: 0x000EBC64
		[Nullable(2)]
		public override string Value
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
				throw new InvalidOperationException(SR.Xdom_EntRef_SetVal);
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x00071693 File Offset: 0x00070293
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.EntityReference;
			}
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x000ED070 File Offset: 0x000EBC70
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateEntityReference(this._name);
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06001A68 RID: 6760 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x000ED090 File Offset: 0x000EBC90
		internal override void SetParent(XmlNode node)
		{
			base.SetParent(node);
			if (this.LastNode == null && node != null && node != this.OwnerDocument)
			{
				XmlLoader xmlLoader = new XmlLoader();
				xmlLoader.ExpandEntityReference(this);
			}
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x000ED0C5 File Offset: 0x000EBCC5
		internal override void SetParentForLoad(XmlNode node)
		{
			this.SetParent(node);
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x000ED0CE File Offset: 0x000EBCCE
		// (set) Token: 0x06001A6C RID: 6764 RVA: 0x000ED0D6 File Offset: 0x000EBCD6
		[Nullable(2)]
		internal override XmlLinkedNode LastNode
		{
			get
			{
				return this._lastChild;
			}
			set
			{
				this._lastChild = value;
			}
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x000EC32C File Offset: 0x000EAF2C
		internal override bool IsValidChildType(XmlNodeType type)
		{
			switch (type)
			{
			case XmlNodeType.Element:
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.EntityReference:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				return true;
			}
			return false;
		}

		// Token: 0x06001A6E RID: 6766 RVA: 0x000ED0DF File Offset: 0x000EBCDF
		public override void WriteTo(XmlWriter w)
		{
			w.WriteEntityRef(this._name);
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x000EA504 File Offset: 0x000E9104
		public override void WriteContentTo(XmlWriter w)
		{
			foreach (object obj in this)
			{
				XmlNode xmlNode = (XmlNode)obj;
				xmlNode.WriteTo(w);
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06001A70 RID: 6768 RVA: 0x000ED0ED File Offset: 0x000EBCED
		public override string BaseURI
		{
			get
			{
				return this.OwnerDocument.BaseURI;
			}
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x000ED0FC File Offset: 0x000EBCFC
		private string ConstructBaseURI(string baseURI, string systemId)
		{
			if (baseURI == null)
			{
				return systemId;
			}
			int num = baseURI.LastIndexOf('/') + 1;
			string str = baseURI;
			if (num > 0 && num < baseURI.Length)
			{
				str = baseURI.Substring(0, num);
			}
			else if (num == 0)
			{
				str += "\\";
			}
			return str + systemId.Replace('\\', '/');
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001A72 RID: 6770 RVA: 0x000ED154 File Offset: 0x000EBD54
		internal string ChildBaseURI
		{
			get
			{
				XmlEntity entityNode = this.OwnerDocument.GetEntityNode(this._name);
				if (entityNode == null)
				{
					return string.Empty;
				}
				if (!string.IsNullOrEmpty(entityNode.SystemId))
				{
					return this.ConstructBaseURI(entityNode.BaseURI, entityNode.SystemId);
				}
				return entityNode.BaseURI;
			}
		}

		// Token: 0x04000DAD RID: 3501
		private readonly string _name;

		// Token: 0x04000DAE RID: 3502
		private XmlLinkedNode _lastChild;
	}
}
