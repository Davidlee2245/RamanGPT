using System;

namespace System.Xml.Schema
{
	// Token: 0x020002F7 RID: 759
	internal class Datatype_day : Datatype_dateTimeBase
	{
		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06001F1D RID: 7965 RVA: 0x0010CD47 File Offset: 0x0010B947
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GDay;
			}
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x0010D69F File Offset: 0x0010C29F
		internal Datatype_day() : base(XsdDateTimeFlags.GDay)
		{
		}
	}
}
