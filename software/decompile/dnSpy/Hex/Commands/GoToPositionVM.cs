using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using dnSpy.Contracts.MVVM;
using dnSpy.Properties;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004D4 RID: 1236
	internal sealed class GoToPositionVM : ViewModelBase
	{
		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x0600281C RID: 10268 RVA: 0x000A73F8 File Offset: 0x000A55F8
		public Integer64VM OffsetVM { get; }

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x0600281D RID: 10269 RVA: 0x000A7400 File Offset: 0x000A5600
		public ICommand SelectPositionAbsoluteCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.PositionKind = PositionKind.Absolute;
				}, null);
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x0600281E RID: 10270 RVA: 0x000A7414 File Offset: 0x000A5614
		public ICommand SelectPositionFileCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.PositionKind = PositionKind.File;
				}, null);
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x0600281F RID: 10271 RVA: 0x000A7428 File Offset: 0x000A5628
		public ICommand SelectPositionRVACommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.PositionKind = PositionKind.RVA;
				}, null);
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06002820 RID: 10272 RVA: 0x000A743C File Offset: 0x000A563C
		public ICommand SelectPositionCurrentCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.PositionKind = PositionKind.CurrentPosition;
				}, null);
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06002821 RID: 10273 RVA: 0x000A7450 File Offset: 0x000A5650
		public ObservableCollection<PositionVM> PositionsCollection { get; }

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06002822 RID: 10274 RVA: 0x000A7458 File Offset: 0x000A5658
		// (set) Token: 0x06002823 RID: 10275 RVA: 0x000A7460 File Offset: 0x000A5660
		public PositionVM SelectedItem
		{
			get
			{
				return this.selectedItem;
			}
			set
			{
				if (this.selectedItem != value)
				{
					this.selectedItem = value;
					base.OnPropertyChanged("SelectedItem");
				}
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x000A747D File Offset: 0x000A567D
		// (set) Token: 0x06002825 RID: 10277 RVA: 0x000A748C File Offset: 0x000A568C
		public PositionKind PositionKind
		{
			get
			{
				return this.SelectedItem.Kind;
			}
			set
			{
				this.SelectedItem = this.PositionsCollection.First((PositionVM a) => a.Kind == value);
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06002826 RID: 10278 RVA: 0x000A74C3 File Offset: 0x000A56C3
		// (set) Token: 0x06002827 RID: 10279 RVA: 0x000A74CB File Offset: 0x000A56CB
		public bool SelectToNewPosition
		{
			get
			{
				return this.selectToNewPosition;
			}
			set
			{
				if (value != this.selectToNewPosition)
				{
					this.selectToNewPosition = value;
					base.OnPropertyChanged("SelectToNewPosition");
				}
			}
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x000A74E8 File Offset: 0x000A56E8
		public GoToPositionVM(ulong offset)
		{
			this.PositionsCollection = new ObservableCollection<PositionVM>();
			this.PositionsCollection.Add(new PositionVM(PositionKind.Absolute, dnSpy_Resources.GoToAbsolutePosition, dnSpy_Resources.ShortCutKeyCtrl1));
			this.PositionsCollection.Add(new PositionVM(PositionKind.File, dnSpy_Resources.GoToFilePosition, dnSpy_Resources.ShortCutKeyCtrl2));
			this.PositionsCollection.Add(new PositionVM(PositionKind.RVA, "RVA", dnSpy_Resources.ShortCutKeyCtrl3));
			this.PositionsCollection.Add(new PositionVM(PositionKind.CurrentPosition, dnSpy_Resources.GoToCurrentPosition, dnSpy_Resources.ShortCutKeyCtrl4));
			this.OffsetVM = new Integer64VM(offset, delegate(DataFieldVM a)
			{
				base.HasErrorUpdated();
			});
			this.selectedItem = this.PositionsCollection[0];
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06002829 RID: 10281 RVA: 0x000A759C File Offset: 0x000A579C
		public override bool HasError
		{
			get
			{
				return this.OffsetVM.HasError;
			}
		}

		// Token: 0x04000F6A RID: 3946
		private PositionVM selectedItem;

		// Token: 0x04000F6B RID: 3947
		private bool selectToNewPosition;
	}
}
