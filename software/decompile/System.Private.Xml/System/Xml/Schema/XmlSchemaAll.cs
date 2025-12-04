using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200035B RID: 859
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaAll : XmlSchemaGroupBase
	{
		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x060022D9 RID: 8921 RVA: 0x00124764 File Offset: 0x00123364
		[XmlElement("element", typeof(XmlSchemaElement))]
		public override XmlSchemaObjectCollection Items
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x060022DA RID: 8922 RVA: 0x0012476C File Offset: 0x0012336C
		internal override bool IsEmpty
		{
			get
			{
				return base.IsEmpty || this._items.Count == 0;
			}
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x00124786 File Offset: 0x00123386
		internal override void SetItems(XmlSchemaObjectCollection newItems)
		{
			this._items = newItems;
		}

		// Token: 0x04001360 RID: 4960
		private XmlSchemaObjectCollection _items = new XmlSchemaObjectCollection();
	}
}
