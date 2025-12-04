using System;

namespace System.Xml.Schema
{
	// Token: 0x0200030A RID: 778
	internal class Datatype_nonPositiveInteger : Datatype_integer
	{
		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06001F7C RID: 8060 RVA: 0x0010DB1C File Offset: 0x0010C71C
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_nonPositiveInteger.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06001F7D RID: 8061 RVA: 0x0010DB23 File Offset: 0x0010C723
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NonPositiveInteger;
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06001F7E RID: 8062 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040010C7 RID: 4295
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(decimal.MinValue, 0m);
	}
}
