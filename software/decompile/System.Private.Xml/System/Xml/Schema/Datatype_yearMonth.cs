using System;

namespace System.Xml.Schema
{
	// Token: 0x020002F4 RID: 756
	internal class Datatype_yearMonth : Datatype_dateTimeBase
	{
		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06001F17 RID: 7959 RVA: 0x0010D67A File Offset: 0x0010C27A
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GYearMonth;
			}
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x0010D67E File Offset: 0x0010C27E
		internal Datatype_yearMonth() : base(XsdDateTimeFlags.GYearMonth)
		{
		}
	}
}
