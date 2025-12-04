using System;

namespace System.Xml.Schema
{
	// Token: 0x020002F5 RID: 757
	internal class Datatype_year : Datatype_dateTimeBase
	{
		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06001F19 RID: 7961 RVA: 0x0010D687 File Offset: 0x0010C287
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GYear;
			}
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x0010D68B File Offset: 0x0010C28B
		internal Datatype_year() : base(XsdDateTimeFlags.GYear)
		{
		}
	}
}
