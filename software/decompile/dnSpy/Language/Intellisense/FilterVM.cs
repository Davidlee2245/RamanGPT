using System;
using System.ComponentModel;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Language.Intellisense;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002E4 RID: 740
	internal sealed class FilterVM : INotifyPropertyChanged
	{
		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06001972 RID: 6514 RVA: 0x00064780 File Offset: 0x00062980
		// (remove) Token: 0x06001973 RID: 6515 RVA: 0x000647B8 File Offset: 0x000629B8
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001974 RID: 6516 RVA: 0x000647ED File Offset: 0x000629ED
		public ImageReference ImageReference { get; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001975 RID: 6517 RVA: 0x000647F5 File Offset: 0x000629F5
		// (set) Token: 0x06001976 RID: 6518 RVA: 0x00064804 File Offset: 0x00062A04
		public bool IsChecked
		{
			get
			{
				return this.filter.IsChecked;
			}
			set
			{
				if (this.filter.IsChecked != value)
				{
					this.filter.IsChecked = value;
					PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
					if (propertyChanged != null)
					{
						propertyChanged(this, new PropertyChangedEventArgs("IsChecked"));
					}
					this.owner.OnIsCheckedChanged(this);
				}
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001977 RID: 6519 RVA: 0x00064853 File Offset: 0x00062A53
		// (set) Token: 0x06001978 RID: 6520 RVA: 0x00064860 File Offset: 0x00062A60
		public bool IsEnabled
		{
			get
			{
				return this.filter.IsEnabled;
			}
			set
			{
				if (this.filter.IsEnabled != value)
				{
					this.filter.IsEnabled = value;
					PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
					if (propertyChanged == null)
					{
						return;
					}
					propertyChanged(this, new PropertyChangedEventArgs("IsEnabled"));
				}
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001979 RID: 6521 RVA: 0x00064897 File Offset: 0x00062A97
		public string ToolTip
		{
			get
			{
				return this.filter.ToolTip;
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x0600197A RID: 6522 RVA: 0x000648A4 File Offset: 0x00062AA4
		public string AccessKey
		{
			get
			{
				return this.filter.AccessKey;
			}
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x000648B1 File Offset: 0x00062AB1
		public FilterVM(DsIntellisenseFilter filter, CompletionPresenter owner, ImageReference imageReference)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter");
			}
			this.filter = filter;
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.owner = owner;
			this.ImageReference = imageReference;
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x000648EC File Offset: 0x00062AEC
		public void Dispose()
		{
		}

		// Token: 0x0400099C RID: 2460
		private readonly CompletionPresenter owner;

		// Token: 0x0400099D RID: 2461
		private readonly DsIntellisenseFilter filter;
	}
}
