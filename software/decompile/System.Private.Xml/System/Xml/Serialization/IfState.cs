using System;
using System.Reflection.Emit;

namespace System.Xml.Serialization
{
	// Token: 0x02000595 RID: 1429
	internal class IfState
	{
		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06003B61 RID: 15201 RVA: 0x00194903 File Offset: 0x00193503
		// (set) Token: 0x06003B62 RID: 15202 RVA: 0x0019490B File Offset: 0x0019350B
		internal Label EndIf
		{
			get
			{
				return this._endIf;
			}
			set
			{
				this._endIf = value;
			}
		}

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06003B63 RID: 15203 RVA: 0x00194914 File Offset: 0x00193514
		// (set) Token: 0x06003B64 RID: 15204 RVA: 0x0019491C File Offset: 0x0019351C
		internal Label ElseBegin
		{
			get
			{
				return this._elseBegin;
			}
			set
			{
				this._elseBegin = value;
			}
		}

		// Token: 0x040020CE RID: 8398
		private Label _elseBegin;

		// Token: 0x040020CF RID: 8399
		private Label _endIf;
	}
}
