using System;

namespace System.Xml.Schema
{
	// Token: 0x020002F6 RID: 758
	internal class Datatype_monthDay : Datatype_dateTimeBase
	{
		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06001F1B RID: 7963 RVA: 0x0007086E File Offset: 0x0006F46E
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GMonthDay;
			}
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x0010D695 File Offset: 0x0010C295
		internal Datatype_monthDay() : base(XsdDateTimeFlags.GMonthDay)
		{
		}
	}
}
