using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x0200016D RID: 365
	[FriendAccessAllowed]
	internal class UncommonField<T>
	{
		// Token: 0x06000E08 RID: 3592 RVA: 0x00053648 File Offset: 0x00051C48
		public UncommonField() : this(default(T))
		{
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x00053664 File Offset: 0x00051C64
		public UncommonField(T defaultValue)
		{
			this._defaultValue = defaultValue;
			this._hasBeenSet = false;
			object synchronized = DependencyProperty.Synchronized;
			lock (synchronized)
			{
				this._globalIndex = DependencyProperty.GetUniqueGlobalIndex(null, null);
				DependencyProperty.RegisteredPropertyList.Add();
			}
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x000536CC File Offset: 0x00051CCC
		public void SetValue(DependencyObject instance, T value)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			EntryIndex entryIndex = instance.LookupEntry(this._globalIndex);
			if (value != this._defaultValue)
			{
				instance.SetEffectiveValue(entryIndex, null, this._globalIndex, null, value, BaseValueSourceInternal.Local);
				this._hasBeenSet = true;
				return;
			}
			instance.UnsetEffectiveValue(entryIndex, null, null);
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x00053730 File Offset: 0x00051D30
		public T GetValue(DependencyObject instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			if (this._hasBeenSet)
			{
				EntryIndex entryIndex = instance.LookupEntry(this._globalIndex);
				if (entryIndex.Found)
				{
					object localValue = instance.EffectiveValues[(int)entryIndex.Index].LocalValue;
					if (localValue != DependencyProperty.UnsetValue)
					{
						return (T)((object)localValue);
					}
				}
				return this._defaultValue;
			}
			return this._defaultValue;
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x000537A0 File Offset: 0x00051DA0
		public void ClearValue(DependencyObject instance)
		{
			if (instance != null)
			{
				EntryIndex entryIndex = instance.LookupEntry(this._globalIndex);
				instance.UnsetEffectiveValue(entryIndex, null, null);
				return;
			}
			throw new ArgumentNullException("instance");
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x000537D1 File Offset: 0x00051DD1
		internal int GlobalIndex
		{
			get
			{
				return this._globalIndex;
			}
		}

		// Token: 0x04001211 RID: 4625
		private T _defaultValue;

		// Token: 0x04001212 RID: 4626
		private int _globalIndex;

		// Token: 0x04001213 RID: 4627
		private bool _hasBeenSet;
	}
}
