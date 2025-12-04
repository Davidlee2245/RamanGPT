using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003A0 RID: 928
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlSchemaSequence : XmlSchemaGroupBase
	{
		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06002515 RID: 9493 RVA: 0x00127D15 File Offset: 0x00126915
		[XmlElement("group", typeof(XmlSchemaGroupRef))]
		[XmlElement("element", typeof(XmlSchemaElement))]
		[XmlElement("choice", typeof(XmlSchemaChoice))]
		[XmlElement("sequence", typeof(XmlSchemaSequence))]
		[XmlElement("any", typeof(XmlSchemaAny))]
		public override XmlSchemaObjectCollection Items
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06002516 RID: 9494 RVA: 0x00127D1D File Offset: 0x0012691D
		internal override bool IsEmpty
		{
			get
			{
				return base.IsEmpty || this._items.Count == 0;
			}
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x00127D37 File Offset: 0x00126937
		internal override void SetItems(XmlSchemaObjectCollection newItems)
		{
			this._items = newItems;
		}

		// Token: 0x0400143B RID: 5179
		private XmlSchemaObjectCollection _items = new XmlSchemaObjectCollection();
	}
}
