using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000364 RID: 868
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaChoice : XmlSchemaGroupBase
	{
		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06002343 RID: 9027 RVA: 0x00124E89 File Offset: 0x00123A89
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

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06002344 RID: 9028 RVA: 0x00124E91 File Offset: 0x00123A91
		internal override bool IsEmpty
		{
			get
			{
				return base.IsEmpty;
			}
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x00124E99 File Offset: 0x00123A99
		internal override void SetItems(XmlSchemaObjectCollection newItems)
		{
			this._items = newItems;
		}

		// Token: 0x04001383 RID: 4995
		private XmlSchemaObjectCollection _items = new XmlSchemaObjectCollection();
	}
}
