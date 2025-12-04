using System;
using MS.Internal.WindowsBase;

namespace MS.Internal.Xaml
{
	// Token: 0x020000B9 RID: 185
	[FriendAccessAllowed]
	[Serializable]
	internal struct SecurityCriticalDataForSet<T>
	{
		// Token: 0x060007E1 RID: 2017 RVA: 0x00034C50 File Offset: 0x00033A50
		internal SecurityCriticalDataForSet(T value)
		{
			this._value = value;
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00034C59 File Offset: 0x00033A59
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x00034C50 File Offset: 0x00033A50
		internal T Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x040003D9 RID: 985
		private T _value;
	}
}
