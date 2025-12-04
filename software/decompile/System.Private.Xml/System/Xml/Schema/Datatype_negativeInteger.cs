using System;

namespace System.Xml.Schema
{
	// Token: 0x0200030B RID: 779
	internal class Datatype_negativeInteger : Datatype_nonPositiveInteger
	{
		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06001F81 RID: 8065 RVA: 0x0010DB4A File Offset: 0x0010C74A
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_negativeInteger.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06001F82 RID: 8066 RVA: 0x0010DB51 File Offset: 0x0010C751
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NegativeInteger;
			}
		}

		// Token: 0x040010C8 RID: 4296
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(decimal.MinValue, -1m);
	}
}
