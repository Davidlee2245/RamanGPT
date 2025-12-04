using System;

namespace System.Xml.Schema
{
	// Token: 0x02000366 RID: 870
	internal sealed class XmlSchemaCollectionNode
	{
		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x00125433 File Offset: 0x00124033
		// (set) Token: 0x06002368 RID: 9064 RVA: 0x0012543B File Offset: 0x0012403B
		internal string NamespaceURI
		{
			get
			{
				return this._namespaceUri;
			}
			set
			{
				this._namespaceUri = value;
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06002369 RID: 9065 RVA: 0x00125444 File Offset: 0x00124044
		// (set) Token: 0x0600236A RID: 9066 RVA: 0x0012544C File Offset: 0x0012404C
		internal SchemaInfo SchemaInfo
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

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x0600236B RID: 9067 RVA: 0x00125455 File Offset: 0x00124055
		// (set) Token: 0x0600236C RID: 9068 RVA: 0x0012545D File Offset: 0x0012405D
		internal XmlSchema Schema
		{
			get
			{
				return this._schema;
			}
			set
			{
				this._schema = value;
			}
		}

		// Token: 0x0400138B RID: 5003
		private string _namespaceUri;

		// Token: 0x0400138C RID: 5004
		private SchemaInfo _schemaInfo;

		// Token: 0x0400138D RID: 5005
		private XmlSchema _schema;
	}
}
