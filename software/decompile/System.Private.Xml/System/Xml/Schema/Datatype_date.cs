using System;

namespace System.Xml.Schema
{
	// Token: 0x020002F3 RID: 755
	internal class Datatype_date : Datatype_dateTimeBase
	{
		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06001F15 RID: 7957 RVA: 0x0010D66D File Offset: 0x0010C26D
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Date;
			}
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x0010D671 File Offset: 0x0010C271
		internal Datatype_date() : base(XsdDateTimeFlags.Date)
		{
		}
	}
}
