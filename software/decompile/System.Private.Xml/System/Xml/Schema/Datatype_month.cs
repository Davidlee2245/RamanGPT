using System;

namespace System.Xml.Schema
{
	// Token: 0x020002F8 RID: 760
	internal class Datatype_month : Datatype_dateTimeBase
	{
		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06001F1F RID: 7967 RVA: 0x0010D6A9 File Offset: 0x0010C2A9
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GMonth;
			}
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x0010D6AD File Offset: 0x0010C2AD
		internal Datatype_month() : base(XsdDateTimeFlags.GMonth)
		{
		}
	}
}
