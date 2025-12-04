using System;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200005E RID: 94
	[FriendAccessAllowed]
	internal struct SecurityCriticalData<T>
	{
		// Token: 0x06000444 RID: 1092 RVA: 0x0003241D File Offset: 0x00030A1D
		internal SecurityCriticalData(T value)
		{
			this._value = value;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00032426 File Offset: 0x00030A26
		internal T Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x040008B7 RID: 2231
		private T _value;
	}
}
