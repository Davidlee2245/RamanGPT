using System;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000A7 RID: 167
	[FriendAccessAllowed]
	internal class SecurityCriticalDataForMultipleGetAndSet<T>
	{
		// Token: 0x060001C5 RID: 453 RVA: 0x000878D4 File Offset: 0x00085ED4
		internal SecurityCriticalDataForMultipleGetAndSet(T value)
		{
			this._value = value;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x000878E3 File Offset: 0x00085EE3
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x000878EB File Offset: 0x00085EEB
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

		// Token: 0x04000429 RID: 1065
		private T _value;
	}
}
