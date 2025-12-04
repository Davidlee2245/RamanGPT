using System;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200002D RID: 45
	[FriendAccessAllowed]
	[Serializable]
	internal struct SecurityCriticalDataForSet<T>
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x0002DF6F File Offset: 0x0002C56F
		internal SecurityCriticalDataForSet(T value)
		{
			this._value = value;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0002DF78 File Offset: 0x0002C578
		// (set) Token: 0x060002DB RID: 731 RVA: 0x0002DF6F File Offset: 0x0002C56F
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

		// Token: 0x04000818 RID: 2072
		private T _value;
	}
}
