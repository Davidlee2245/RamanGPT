using System;
using System.Collections;
using System.Windows;
using MS.Internal.PresentationCore;

namespace MS.Utility
{
	// Token: 0x02000008 RID: 8
	[FriendAccessAllowed]
	internal class DTypeMap
	{
		// Token: 0x0600000C RID: 12 RVA: 0x000845CA File Offset: 0x00082BCA
		public DTypeMap(int entryCount)
		{
			this._entryCount = entryCount;
			this._entries = new object[this._entryCount];
			this._activeDTypes = new ItemStructList<DependencyObjectType>(128);
		}

		// Token: 0x17000001 RID: 1
		public object this[DependencyObjectType dType]
		{
			get
			{
				if (dType.Id < this._entryCount)
				{
					return this._entries[dType.Id];
				}
				if (this._overFlow != null)
				{
					return this._overFlow[dType];
				}
				return null;
			}
			set
			{
				if (dType.Id < this._entryCount)
				{
					this._entries[dType.Id] = value;
				}
				else
				{
					if (this._overFlow == null)
					{
						this._overFlow = new Hashtable();
					}
					this._overFlow[dType] = value;
				}
				this._activeDTypes.Add(dType);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00084687 File Offset: 0x00082C87
		public ItemStructList<DependencyObjectType> ActiveDTypes
		{
			get
			{
				return this._activeDTypes;
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00084690 File Offset: 0x00082C90
		public void Clear()
		{
			for (int i = 0; i < this._entryCount; i++)
			{
				this._entries[i] = null;
			}
			for (int j = 0; j < this._activeDTypes.Count; j++)
			{
				this._activeDTypes.List[j] = null;
			}
			if (this._overFlow != null)
			{
				this._overFlow.Clear();
			}
		}

		// Token: 0x04000003 RID: 3
		private int _entryCount;

		// Token: 0x04000004 RID: 4
		private object[] _entries;

		// Token: 0x04000005 RID: 5
		private Hashtable _overFlow;

		// Token: 0x04000006 RID: 6
		private ItemStructList<DependencyObjectType> _activeDTypes;
	}
}
