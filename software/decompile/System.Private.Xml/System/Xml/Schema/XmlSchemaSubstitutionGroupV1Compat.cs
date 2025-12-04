using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003AC RID: 940
	internal class XmlSchemaSubstitutionGroupV1Compat : XmlSchemaSubstitutionGroup
	{
		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06002589 RID: 9609 RVA: 0x00129FC3 File Offset: 0x00128BC3
		[XmlIgnore]
		internal XmlSchemaChoice Choice
		{
			get
			{
				return this._choice;
			}
		}

		// Token: 0x04001466 RID: 5222
		private readonly XmlSchemaChoice _choice = new XmlSchemaChoice();
	}
}
