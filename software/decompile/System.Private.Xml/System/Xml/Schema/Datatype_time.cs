using System;

namespace System.Xml.Schema
{
	// Token: 0x020002F2 RID: 754
	internal class Datatype_time : Datatype_dateTimeBase
	{
		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06001F13 RID: 7955 RVA: 0x0010D669 File Offset: 0x0010C269
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Time;
			}
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x0010D660 File Offset: 0x0010C260
		internal Datatype_time() : base(XsdDateTimeFlags.Time)
		{
		}
	}
}
