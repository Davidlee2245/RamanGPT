using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005BB RID: 1467
	internal class SpecialMapping : TypeMapping
	{
		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06003C89 RID: 15497 RVA: 0x00198283 File Offset: 0x00196E83
		// (set) Token: 0x06003C8A RID: 15498 RVA: 0x0019828B File Offset: 0x00196E8B
		internal bool NamedAny
		{
			get
			{
				return this._namedAny;
			}
			set
			{
				this._namedAny = value;
			}
		}

		// Token: 0x04002143 RID: 8515
		private bool _namedAny;
	}
}
