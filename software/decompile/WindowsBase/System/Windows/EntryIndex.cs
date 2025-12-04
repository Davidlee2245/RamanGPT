using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000155 RID: 341
	[FriendAccessAllowed]
	internal struct EntryIndex
	{
		// Token: 0x06000C83 RID: 3203 RVA: 0x0004F786 File Offset: 0x0004DD86
		public EntryIndex(uint index)
		{
			this._store = (index | 2147483648U);
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0004F795 File Offset: 0x0004DD95
		public EntryIndex(uint index, bool found)
		{
			this._store = (index & 2147483647U);
			if (found)
			{
				this._store |= 2147483648U;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0004F7B9 File Offset: 0x0004DDB9
		public bool Found
		{
			get
			{
				return (this._store & 2147483648U) > 0U;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0004F7CA File Offset: 0x0004DDCA
		public uint Index
		{
			get
			{
				return this._store & 2147483647U;
			}
		}

		// Token: 0x040011DA RID: 4570
		private uint _store;
	}
}
