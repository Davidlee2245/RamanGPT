using System;
using System.Collections;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003AB RID: 939
	internal class XmlSchemaSubstitutionGroup : XmlSchemaObject
	{
		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06002585 RID: 9605 RVA: 0x00129F8C File Offset: 0x00128B8C
		[XmlIgnore]
		internal ArrayList Members
		{
			get
			{
				return this._membersList;
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06002586 RID: 9606 RVA: 0x00129F94 File Offset: 0x00128B94
		// (set) Token: 0x06002587 RID: 9607 RVA: 0x00129F9C File Offset: 0x00128B9C
		[XmlIgnore]
		internal XmlQualifiedName Examplar
		{
			get
			{
				return this._examplar;
			}
			set
			{
				this._examplar = value;
			}
		}

		// Token: 0x04001464 RID: 5220
		private readonly ArrayList _membersList = new ArrayList();

		// Token: 0x04001465 RID: 5221
		private XmlQualifiedName _examplar = XmlQualifiedName.Empty;
	}
}
