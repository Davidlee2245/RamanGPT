using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005AE RID: 1454
	internal abstract class Mapping
	{
		// Token: 0x06003C01 RID: 15361 RVA: 0x000700C8 File Offset: 0x0006ECC8
		internal Mapping()
		{
		}

		// Token: 0x06003C02 RID: 15362 RVA: 0x00197558 File Offset: 0x00196158
		protected Mapping(Mapping mapping)
		{
			this._isSoap = mapping._isSoap;
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06003C03 RID: 15363 RVA: 0x0019756C File Offset: 0x0019616C
		// (set) Token: 0x06003C04 RID: 15364 RVA: 0x00197574 File Offset: 0x00196174
		internal bool IsSoap
		{
			get
			{
				return this._isSoap;
			}
			set
			{
				this._isSoap = value;
			}
		}

		// Token: 0x0400210F RID: 8463
		private bool _isSoap;
	}
}
