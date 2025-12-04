using System;

namespace System.Xml.Schema
{
	// Token: 0x02000310 RID: 784
	internal class Datatype_nonNegativeInteger : Datatype_integer
	{
		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06001FA6 RID: 8102 RVA: 0x0010DEAE File Offset: 0x0010CAAE
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_nonNegativeInteger.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06001FA7 RID: 8103 RVA: 0x0010DEB5 File Offset: 0x0010CAB5
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NonNegativeInteger;
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06001FA8 RID: 8104 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040010D5 RID: 4309
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(0m, decimal.MaxValue);
	}
}
