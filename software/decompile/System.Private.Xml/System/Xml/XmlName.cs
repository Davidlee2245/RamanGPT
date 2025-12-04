using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000262 RID: 610
	internal class XmlName : IXmlSchemaInfo
	{
		// Token: 0x06001A96 RID: 6806 RVA: 0x000EEA4F File Offset: 0x000ED64F
		public static XmlName Create(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo)
		{
			if (schemaInfo == null)
			{
				return new XmlName(prefix, localName, ns, hashCode, ownerDoc, next);
			}
			return new XmlNameEx(prefix, localName, ns, hashCode, ownerDoc, next, schemaInfo);
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x000EEA72 File Offset: 0x000ED672
		internal XmlName(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next)
		{
			this._prefix = prefix;
			this._localName = localName;
			this._ns = ns;
			this._name = null;
			this._hashCode = hashCode;
			this.ownerDoc = ownerDoc;
			this.next = next;
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x000EEAAE File Offset: 0x000ED6AE
		public string LocalName
		{
			get
			{
				return this._localName;
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001A99 RID: 6809 RVA: 0x000EEAB6 File Offset: 0x000ED6B6
		public string NamespaceURI
		{
			get
			{
				return this._ns;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001A9A RID: 6810 RVA: 0x000EEABE File Offset: 0x000ED6BE
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x000EEAC6 File Offset: 0x000ED6C6
		public int HashCode
		{
			get
			{
				return this._hashCode;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001A9C RID: 6812 RVA: 0x000EEACE File Offset: 0x000ED6CE
		public XmlDocument OwnerDocument
		{
			get
			{
				return this.ownerDoc;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x000EEAD8 File Offset: 0x000ED6D8
		public string Name
		{
			get
			{
				if (this._name == null)
				{
					if (this._prefix.Length > 0)
					{
						if (this._localName.Length > 0)
						{
							string array = this._prefix + ":" + this._localName;
							XmlNameTable nameTable = this.ownerDoc.NameTable;
							lock (nameTable)
							{
								if (this._name == null)
								{
									this._name = this.ownerDoc.NameTable.Add(array);
								}
								goto IL_99;
							}
						}
						this._name = this._prefix;
					}
					else
					{
						this._name = this._localName;
					}
				}
				IL_99:
				return this._name;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001A9E RID: 6814 RVA: 0x00070238 File Offset: 0x0006EE38
		public virtual XmlSchemaValidity Validity
		{
			get
			{
				return XmlSchemaValidity.NotKnown;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x00070238 File Offset: 0x0006EE38
		public virtual bool IsDefault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x00070238 File Offset: 0x0006EE38
		public virtual bool IsNil
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x0007140A File Offset: 0x0007000A
		public virtual XmlSchemaSimpleType MemberType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001AA2 RID: 6818 RVA: 0x0007140A File Offset: 0x0007000A
		public virtual XmlSchemaType SchemaType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x0007140A File Offset: 0x0007000A
		public virtual XmlSchemaElement SchemaElement
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001AA4 RID: 6820 RVA: 0x0007140A File Offset: 0x0007000A
		public virtual XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x000EEB94 File Offset: 0x000ED794
		public virtual bool Equals(IXmlSchemaInfo schemaInfo)
		{
			return schemaInfo == null;
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x000EEB9C File Offset: 0x000ED79C
		public static int GetHashCode(string name)
		{
			int result = 0;
			if (name != null)
			{
				return string.GetHashCode(name.AsSpan(name.LastIndexOf(':') + 1));
			}
			return result;
		}

		// Token: 0x04000DB8 RID: 3512
		private readonly string _prefix;

		// Token: 0x04000DB9 RID: 3513
		private readonly string _localName;

		// Token: 0x04000DBA RID: 3514
		private readonly string _ns;

		// Token: 0x04000DBB RID: 3515
		private string _name;

		// Token: 0x04000DBC RID: 3516
		private readonly int _hashCode;

		// Token: 0x04000DBD RID: 3517
		internal XmlDocument ownerDoc;

		// Token: 0x04000DBE RID: 3518
		internal XmlName next;
	}
}
