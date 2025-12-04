using System;

namespace System.Xml.Schema
{
	// Token: 0x02000315 RID: 789
	internal class Datatype_positiveInteger : Datatype_nonNegativeInteger
	{
		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x0010E1EF File Offset: 0x0010CDEF
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_positiveInteger.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06001FCC RID: 8140 RVA: 0x0010E1F6 File Offset: 0x0010CDF6
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.PositiveInteger;
			}
		}

		// Token: 0x040010E2 RID: 4322
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(1m, decimal.MaxValue);
	}
}
