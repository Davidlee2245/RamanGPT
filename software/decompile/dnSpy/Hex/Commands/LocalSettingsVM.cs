using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor.HexGroups;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004E3 RID: 1251
	internal sealed class LocalSettingsVM : ViewModelBase
	{
		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x0600286F RID: 10351 RVA: 0x000A8A60 File Offset: 0x000A6C60
		public ICommand ReinitializeCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.Reinitialize();
				}, null);
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06002870 RID: 10352 RVA: 0x000A8A74 File Offset: 0x000A6C74
		public ICommand ResetToDefaultCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.ResetToDefault();
				}, (object a) => this.ResetToDefaultCanExecute());
			}
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x000A8A93 File Offset: 0x000A6C93
		// (set) Token: 0x06002872 RID: 10354 RVA: 0x000A8A9B File Offset: 0x000A6C9B
		public bool ShowOffsetColumn
		{
			get
			{
				return this.showOffset;
			}
			set
			{
				if (this.showOffset != value)
				{
					this.showOffset = value;
					base.OnPropertyChanged("ShowOffsetColumn");
				}
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x000A8AB8 File Offset: 0x000A6CB8
		// (set) Token: 0x06002874 RID: 10356 RVA: 0x000A8AC0 File Offset: 0x000A6CC0
		public bool ShowValuesColumn
		{
			get
			{
				return this.showValues;
			}
			set
			{
				if (this.showValues != value)
				{
					this.showValues = value;
					base.OnPropertyChanged("ShowValuesColumn");
				}
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06002875 RID: 10357 RVA: 0x000A8ADD File Offset: 0x000A6CDD
		// (set) Token: 0x06002876 RID: 10358 RVA: 0x000A8AE5 File Offset: 0x000A6CE5
		public bool ShowAsciiColumn
		{
			get
			{
				return this.showAscii;
			}
			set
			{
				if (this.showAscii != value)
				{
					this.showAscii = value;
					base.OnPropertyChanged("ShowAsciiColumn");
				}
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06002877 RID: 10359 RVA: 0x000A8B02 File Offset: 0x000A6D02
		// (set) Token: 0x06002878 RID: 10360 RVA: 0x000A8B0A File Offset: 0x000A6D0A
		public bool UseRelativePositions
		{
			get
			{
				return this.useRelativeOffsets;
			}
			set
			{
				if (this.useRelativeOffsets != value)
				{
					this.useRelativeOffsets = value;
					base.OnPropertyChanged("UseRelativePositions");
				}
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06002879 RID: 10361 RVA: 0x000A8B27 File Offset: 0x000A6D27
		public UInt64VM StartPositionVM { get; }

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x0600287A RID: 10362 RVA: 0x000A8B2F File Offset: 0x000A6D2F
		public UInt64VM EndPositionVM { get; }

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x0600287B RID: 10363 RVA: 0x000A8B37 File Offset: 0x000A6D37
		public UInt64VM BasePositionVM { get; }

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x0600287C RID: 10364 RVA: 0x000A8B3F File Offset: 0x000A6D3F
		public Int32VM OffsetBitSizeVM { get; }

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x0600287D RID: 10365 RVA: 0x000A8B47 File Offset: 0x000A6D47
		public Int32VM BytesPerLineVM { get; }

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x000A8B4F File Offset: 0x000A6D4F
		public EnumListVM HexValuesDisplayFormatVM { get; }

		// Token: 0x0600287F RID: 10367 RVA: 0x000A8B58 File Offset: 0x000A6D58
		public LocalSettingsVM(LocalGroupOptions options, LocalGroupOptions defaultOptions)
		{
			this.origOptions = options;
			this.defaultOptions = defaultOptions;
			this.BytesPerLineVM = new Int32VM(delegate(DataFieldVM a)
			{
				base.HasErrorUpdated();
			}, new bool?(true))
			{
				Min = HexBufferLineFormatterOptions.MinBytesPerLine,
				Max = HexBufferLineFormatterOptions.MaxBytesPerLine
			};
			this.OffsetBitSizeVM = new Int32VM(delegate(DataFieldVM a)
			{
				base.HasErrorUpdated();
			}, new bool?(true))
			{
				Min = HexBufferLineFormatterOptions.MinOffsetBitSize,
				Max = HexBufferLineFormatterOptions.MaxOffsetBitSize
			};
			this.BasePositionVM = new UInt64VM(delegate(DataFieldVM a)
			{
				base.HasErrorUpdated();
			}, null);
			this.StartPositionVM = new UInt64VM(delegate(DataFieldVM a)
			{
				base.HasErrorUpdated();
			}, null);
			this.EndPositionVM = new UInt64VM(delegate(DataFieldVM a)
			{
				base.HasErrorUpdated();
			}, null);
			this.HexValuesDisplayFormatVM = new EnumListVM(LocalSettingsVM.hexValuesDisplayFormatList);
			this.Reinitialize();
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x000A8C58 File Offset: 0x000A6E58
		public LocalGroupOptions TryGetLocalGroupOptions()
		{
			LocalGroupOptions options = new LocalGroupOptions();
			options.ShowOffsetColumn = this.ShowOffsetColumn;
			options.ShowValuesColumn = this.ShowValuesColumn;
			options.ShowAsciiColumn = this.ShowAsciiColumn;
			if (this.StartPositionVM.HasError)
			{
				return null;
			}
			options.StartPosition = this.StartPositionVM.Value;
			if (this.EndPositionVM.HasError)
			{
				return null;
			}
			options.EndPosition = new HexPosition(this.EndPositionVM.Value) + 1;
			if (this.BasePositionVM.HasError)
			{
				return null;
			}
			options.BasePosition = this.BasePositionVM.Value;
			options.UseRelativePositions = this.UseRelativePositions;
			if (this.OffsetBitSizeVM.HasError)
			{
				return null;
			}
			options.OffsetBitSize = this.OffsetBitSizeVM.Value;
			options.HexValuesDisplayFormat = (HexValuesDisplayFormat)this.HexValuesDisplayFormatVM.SelectedItem;
			if (this.BytesPerLineVM.HasError)
			{
				return null;
			}
			options.BytesPerLine = this.BytesPerLineVM.Value;
			return options;
		}

		// Token: 0x06002881 RID: 10369 RVA: 0x000A8D6C File Offset: 0x000A6F6C
		private bool ResetToDefaultCanExecute()
		{
			return !this.defaultOptions.Equals(this.TryGetLocalGroupOptions());
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x000A8D82 File Offset: 0x000A6F82
		private void ResetToDefault()
		{
			this.InitializeFrom(this.defaultOptions);
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x000A8D90 File Offset: 0x000A6F90
		private void Reinitialize()
		{
			this.InitializeFrom(this.origOptions);
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x000A8DA0 File Offset: 0x000A6FA0
		private void InitializeFrom(LocalGroupOptions options)
		{
			this.ShowOffsetColumn = options.ShowOffsetColumn;
			this.ShowValuesColumn = options.ShowValuesColumn;
			this.ShowAsciiColumn = options.ShowAsciiColumn;
			this.StartPositionVM.Value = options.StartPosition.ToUInt64();
			this.EndPositionVM.Value = ((options.EndPosition > HexPosition.Zero) ? (options.EndPosition - 1) : options.EndPosition).ToUInt64();
			this.BasePositionVM.Value = options.BasePosition.ToUInt64();
			this.UseRelativePositions = options.UseRelativePositions;
			this.OffsetBitSizeVM.Value = options.OffsetBitSize;
			this.HexValuesDisplayFormatVM.SelectedItem = options.HexValuesDisplayFormat;
			this.BytesPerLineVM.Value = options.BytesPerLine;
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06002885 RID: 10373 RVA: 0x000A8E88 File Offset: 0x000A7088
		public override bool HasError
		{
			get
			{
				return this.BytesPerLineVM.HasError || this.OffsetBitSizeVM.HasError || this.BasePositionVM.HasError || this.StartPositionVM.HasError || this.EndPositionVM.HasError;
			}
		}

		// Token: 0x04000FA1 RID: 4001
		private readonly LocalGroupOptions origOptions;

		// Token: 0x04000FA2 RID: 4002
		private readonly LocalGroupOptions defaultOptions;

		// Token: 0x04000FA3 RID: 4003
		private bool showOffset;

		// Token: 0x04000FA4 RID: 4004
		private bool showValues;

		// Token: 0x04000FA5 RID: 4005
		private bool showAscii;

		// Token: 0x04000FA6 RID: 4006
		private bool useRelativeOffsets;

		// Token: 0x04000FAD RID: 4013
		private static readonly EnumVM[] hexValuesDisplayFormatList = (from a in SettingsConstants.ValueFormatList
		select new EnumVM(a.Item1, a.Item2)).ToArray<EnumVM>();
	}
}
