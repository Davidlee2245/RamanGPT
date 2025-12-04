using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using MS.Internal;

namespace System.ComponentModel
{
	// Token: 0x02000132 RID: 306
	public abstract class GroupDescription : INotifyPropertyChanged
	{
		// Token: 0x06000A94 RID: 2708 RVA: 0x0004925A File Offset: 0x0004785A
		protected GroupDescription()
		{
			this._explicitGroupNames = new ObservableCollection<object>();
			this._explicitGroupNames.CollectionChanged += this.OnGroupNamesChanged;
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000A95 RID: 2709 RVA: 0x00049284 File Offset: 0x00047884
		// (remove) Token: 0x06000A96 RID: 2710 RVA: 0x0004928D File Offset: 0x0004788D
		event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
		{
			add
			{
				this.PropertyChanged += value;
			}
			remove
			{
				this.PropertyChanged -= value;
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000A97 RID: 2711 RVA: 0x00049298 File Offset: 0x00047898
		// (remove) Token: 0x06000A98 RID: 2712 RVA: 0x000492D0 File Offset: 0x000478D0
		protected virtual event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06000A99 RID: 2713 RVA: 0x00049305 File Offset: 0x00047905
		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, e);
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x0004931C File Offset: 0x0004791C
		public ObservableCollection<object> GroupNames
		{
			get
			{
				return this._explicitGroupNames;
			}
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00049324 File Offset: 0x00047924
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGroupNames()
		{
			return this._explicitGroupNames.Count > 0;
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x00049334 File Offset: 0x00047934
		public SortDescriptionCollection SortDescriptions
		{
			get
			{
				if (this._sort == null)
				{
					this.SetSortDescriptions(new SortDescriptionCollection());
				}
				return this._sort;
			}
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0004934F File Offset: 0x0004794F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSortDescriptions()
		{
			return this._sort != null && this._sort.Count > 0;
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x00049369 File Offset: 0x00047969
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x00049371 File Offset: 0x00047971
		public IComparer CustomSort
		{
			get
			{
				return this._customSort;
			}
			set
			{
				this._customSort = value;
				this.SetSortDescriptions(null);
				this.OnPropertyChanged(new PropertyChangedEventArgs("CustomSort"));
			}
		}

		// Token: 0x06000AA0 RID: 2720
		public abstract object GroupNameFromItem(object item, int level, CultureInfo culture);

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00049391 File Offset: 0x00047991
		public virtual bool NamesMatch(object groupName, object itemName)
		{
			return object.Equals(groupName, itemName);
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0004939A File Offset: 0x0004799A
		internal SortDescriptionCollection SortDescriptionsInternal
		{
			get
			{
				return this._sort;
			}
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000493A2 File Offset: 0x000479A2
		private void OnGroupNamesChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			this.OnPropertyChanged(new PropertyChangedEventArgs("GroupNames"));
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x000493B4 File Offset: 0x000479B4
		private void SetSortDescriptions(SortDescriptionCollection descriptions)
		{
			if (this._sort != null)
			{
				((INotifyCollectionChanged)this._sort).CollectionChanged -= this.SortDescriptionsChanged;
			}
			bool flag = this._sort != descriptions;
			this._sort = descriptions;
			if (this._sort != null)
			{
				Invariant.Assert(this._sort.Count == 0, "must be empty SortDescription collection");
				((INotifyCollectionChanged)this._sort).CollectionChanged += this.SortDescriptionsChanged;
			}
			if (flag)
			{
				this.OnPropertyChanged(new PropertyChangedEventArgs("SortDescriptions"));
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x0004943C File Offset: 0x00047A3C
		private void SortDescriptionsChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			if (this._sort.Count > 0 && this._customSort != null)
			{
				this._customSort = null;
				this.OnPropertyChanged(new PropertyChangedEventArgs("CustomSort"));
			}
			this.OnPropertyChanged(new PropertyChangedEventArgs("SortDescriptions"));
		}

		// Token: 0x04001149 RID: 4425
		private ObservableCollection<object> _explicitGroupNames;

		// Token: 0x0400114A RID: 4426
		private SortDescriptionCollection _sort;

		// Token: 0x0400114B RID: 4427
		private IComparer _customSort;
	}
}
