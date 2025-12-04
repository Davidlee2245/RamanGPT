using System;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200005F RID: 95
	[FriendAccessAllowed]
	internal class SecurityCriticalDataClass<T>
	{
		// Token: 0x06000446 RID: 1094 RVA: 0x0003242E File Offset: 0x00030A2E
		internal SecurityCriticalDataClass(T value)
		{
			this._value = value;
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0003243D File Offset: 0x00030A3D
		internal T Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x040008B8 RID: 2232
		private T _value;
	}
}
