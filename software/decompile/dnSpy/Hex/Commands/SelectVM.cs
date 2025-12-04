using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.MVVM;
using dnSpy.Properties;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004E5 RID: 1253
	internal sealed class SelectVM : ViewModelBase
	{
		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06002894 RID: 10388 RVA: 0x000A90FD File Offset: 0x000A72FD
		public HexPositionVM StartVM { get; }

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06002895 RID: 10389 RVA: 0x000A9105 File Offset: 0x000A7305
		public HexPositionVM EndVM { get; }

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06002896 RID: 10390 RVA: 0x000A910D File Offset: 0x000A730D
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

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06002897 RID: 10391 RVA: 0x000A9121 File Offset: 0x000A7321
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

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06002898 RID: 10392 RVA: 0x000A9135 File Offset: 0x000A7335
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

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06002899 RID: 10393 RVA: 0x000A9149 File Offset: 0x000A7349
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

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x0600289A RID: 10394 RVA: 0x000A915D File Offset: 0x000A735D
		public ICommand SelectPositionCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.PositionLengthKind = SelectPositionLengthKind.Position;
				}, null);
			}
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x0600289B RID: 10395 RVA: 0x000A9171 File Offset: 0x000A7371
		public ICommand SelectLengthCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.PositionLengthKind = SelectPositionLengthKind.Length;
				}, null);
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x0600289C RID: 10396 RVA: 0x000A9185 File Offset: 0x000A7385
		public ObservableCollection<PositionVM> PositionsCollection { get; }

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x0600289D RID: 10397 RVA: 0x000A918D File Offset: 0x000A738D
		public ObservableCollection<PositionLengthVM> PositionLengthCollection { get; }

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600289E RID: 10398 RVA: 0x000A9195 File Offset: 0x000A7395
		// (set) Token: 0x0600289F RID: 10399 RVA: 0x000A919D File Offset: 0x000A739D
		public PositionVM PositionsCollectionSelectedItem
		{
			get
			{
				return this.positionsCollectionSelectedItem;
			}
			set
			{
				if (this.positionsCollectionSelectedItem != value)
				{
					this.positionsCollectionSelectedItem = value;
					base.OnPropertyChanged("PositionsCollectionSelectedItem");
				}
			}
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x060028A0 RID: 10400 RVA: 0x000A91BA File Offset: 0x000A73BA
		// (set) Token: 0x060028A1 RID: 10401 RVA: 0x000A91C2 File Offset: 0x000A73C2
		public PositionLengthVM PositionLengthCollectionSelectedItem
		{
			get
			{
				return this.positionLengthCollectionSelectedItem;
			}
			set
			{
				if (this.positionLengthCollectionSelectedItem != value)
				{
					this.positionLengthCollectionSelectedItem = value;
					base.OnPropertyChanged("PositionLengthCollectionSelectedItem");
				}
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x060028A2 RID: 10402 RVA: 0x000A91DF File Offset: 0x000A73DF
		// (set) Token: 0x060028A3 RID: 10403 RVA: 0x000A91EC File Offset: 0x000A73EC
		public PositionKind PositionKind
		{
			get
			{
				return this.PositionsCollectionSelectedItem.Kind;
			}
			set
			{
				this.PositionsCollectionSelectedItem = this.PositionsCollection.First((PositionVM a) => a.Kind == value);
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x060028A4 RID: 10404 RVA: 0x000A9223 File Offset: 0x000A7423
		// (set) Token: 0x060028A5 RID: 10405 RVA: 0x000A9230 File Offset: 0x000A7430
		public SelectPositionLengthKind PositionLengthKind
		{
			get
			{
				return this.PositionLengthCollectionSelectedItem.Kind;
			}
			set
			{
				this.PositionLengthCollectionSelectedItem = this.PositionLengthCollection.First((PositionLengthVM a) => a.Kind == value);
			}
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x000A9268 File Offset: 0x000A7468
		public SelectVM(HexPosition start, HexPosition end)
		{
			this.StartVM = new HexPositionVM(start, delegate(DataFieldVM a)
			{
				base.HasErrorUpdated();
			}, new bool?(false));
			this.EndVM = new HexPositionVM(end, delegate(DataFieldVM a)
			{
				base.HasErrorUpdated();
			}, new bool?(false));
			this.PositionsCollection = new ObservableCollection<PositionVM>();
			this.PositionsCollection.Add(new PositionVM(PositionKind.Absolute, dnSpy_Resources.GoToAbsolutePosition, dnSpy_Resources.ShortCutKeyCtrl1));
			this.PositionsCollection.Add(new PositionVM(PositionKind.File, dnSpy_Resources.GoToFilePosition, dnSpy_Resources.ShortCutKeyCtrl2));
			this.PositionsCollection.Add(new PositionVM(PositionKind.RVA, "RVA", dnSpy_Resources.ShortCutKeyCtrl3));
			this.PositionsCollection.Add(new PositionVM(PositionKind.CurrentPosition, dnSpy_Resources.GoToCurrentPosition, dnSpy_Resources.ShortCutKeyCtrl4));
			this.positionsCollectionSelectedItem = this.PositionsCollection[0];
			this.PositionLengthCollection = new ObservableCollection<PositionLengthVM>();
			this.PositionLengthCollection.Add(new PositionLengthVM(SelectPositionLengthKind.Position, dnSpy_Resources.GoToAbsolutePosition, dnSpy_Resources.ShortCutKeyCtrlO));
			this.PositionLengthCollection.Add(new PositionLengthVM(SelectPositionLengthKind.Length, dnSpy_Resources.SelectLength, dnSpy_Resources.ShortCutKeyCtrlL));
			this.positionLengthCollectionSelectedItem = this.PositionLengthCollection[0];
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x060028A7 RID: 10407 RVA: 0x000A9393 File Offset: 0x000A7593
		public override bool HasError
		{
			get
			{
				return this.StartVM.HasError || this.EndVM.HasError;
			}
		}

		// Token: 0x04000FB5 RID: 4021
		private PositionVM positionsCollectionSelectedItem;

		// Token: 0x04000FB6 RID: 4022
		private PositionLengthVM positionLengthCollectionSelectedItem;
	}
}
