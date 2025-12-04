using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004D1 RID: 1233
	internal sealed class GoToMetadataVM : ViewModelBase
	{
		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060027F9 RID: 10233 RVA: 0x000A6EDD File Offset: 0x000A50DD
		public ICommand GoToMetadataBlobCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.GoToMetadataKind = GoToMetadataKind.Blob;
				}, null);
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060027FA RID: 10234 RVA: 0x000A6EF1 File Offset: 0x000A50F1
		public ICommand GoToMetadatatStringsCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.GoToMetadataKind = GoToMetadataKind.Strings;
				}, null);
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060027FB RID: 10235 RVA: 0x000A6F05 File Offset: 0x000A5105
		public ICommand GoToMetadataUSCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.GoToMetadataKind = GoToMetadataKind.US;
				}, null);
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060027FC RID: 10236 RVA: 0x000A6F19 File Offset: 0x000A5119
		public ICommand GoToMetadataGUIDCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.GoToMetadataKind = GoToMetadataKind.GUID;
				}, null);
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060027FD RID: 10237 RVA: 0x000A6F2D File Offset: 0x000A512D
		public ICommand GoToMetadataTableCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.GoToMetadataKind = GoToMetadataKind.Table;
				}, null);
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x000A6F41 File Offset: 0x000A5141
		public ICommand GoToMetadataMemberRvaCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.GoToMetadataKind = GoToMetadataKind.MemberRva;
				}, (object a) => this.peHeaders != null);
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060027FF RID: 10239 RVA: 0x000A6F60 File Offset: 0x000A5160
		public bool IsOffset
		{
			get
			{
				GoToMetadataKind kind = this.SelectedItem.Kind;
				if (kind <= GoToMetadataKind.US)
				{
					return true;
				}
				if (kind - GoToMetadataKind.GUID > 2)
				{
					throw new InvalidOperationException();
				}
				return false;
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06002800 RID: 10240 RVA: 0x000A6F90 File Offset: 0x000A5190
		public bool IsToken
		{
			get
			{
				GoToMetadataKind kind = this.SelectedItem.Kind;
				if (kind <= GoToMetadataKind.GUID)
				{
					return false;
				}
				if (kind - GoToMetadataKind.Table > 1)
				{
					throw new InvalidOperationException();
				}
				return true;
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06002801 RID: 10241 RVA: 0x000A6FC0 File Offset: 0x000A51C0
		public bool IsIndex
		{
			get
			{
				switch (this.SelectedItem.Kind)
				{
				case GoToMetadataKind.Blob:
				case GoToMetadataKind.Strings:
				case GoToMetadataKind.US:
				case GoToMetadataKind.Table:
				case GoToMetadataKind.MemberRva:
					return false;
				case GoToMetadataKind.GUID:
					return true;
				default:
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06002802 RID: 10242 RVA: 0x000A7002 File Offset: 0x000A5202
		public ObservableCollection<GoToMetadataKindVM> GoToMetadataCollection { get; }

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06002803 RID: 10243 RVA: 0x000A700A File Offset: 0x000A520A
		// (set) Token: 0x06002804 RID: 10244 RVA: 0x000A7014 File Offset: 0x000A5214
		public GoToMetadataKindVM SelectedItem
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
					base.OnPropertyChanged("IsOffset");
					base.OnPropertyChanged("IsToken");
					base.OnPropertyChanged("IsIndex");
					this.offsetTokenVM.GoToMetadataKind = this.GoToMetadataKind;
					base.HasErrorUpdated();
				}
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06002805 RID: 10245 RVA: 0x000A7074 File Offset: 0x000A5274
		// (set) Token: 0x06002806 RID: 10246 RVA: 0x000A7084 File Offset: 0x000A5284
		public GoToMetadataKind GoToMetadataKind
		{
			get
			{
				return this.SelectedItem.Kind;
			}
			set
			{
				this.SelectedItem = this.GoToMetadataCollection.First((GoToMetadataKindVM a) => a.Kind == value);
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06002807 RID: 10247 RVA: 0x000A70BB File Offset: 0x000A52BB
		public object OffsetToken
		{
			get
			{
				return this.offsetTokenVM;
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06002808 RID: 10248 RVA: 0x000A70C3 File Offset: 0x000A52C3
		public uint OffsetTokenValue
		{
			get
			{
				return this.offsetTokenVM.Value;
			}
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x000A70D0 File Offset: 0x000A52D0
		public GoToMetadataVM(HexBuffer buffer, DotNetMetadataHeaders mdHeaders, PeHeaders peHeaders, uint value)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (mdHeaders == null)
			{
				throw new ArgumentNullException("mdHeaders");
			}
			this.peHeaders = peHeaders;
			this.offsetTokenVM = new GoToMetadataVM.OffsetTokenVM(buffer, mdHeaders, peHeaders, value, delegate(DataFieldVM a)
			{
				base.HasErrorUpdated();
			});
			this.GoToMetadataCollection = new ObservableCollection<GoToMetadataKindVM>();
			this.GoToMetadataCollection.Add(new GoToMetadataKindVM(GoToMetadataKind.Table, dnSpy_Resources.GoToMetadataToken, dnSpy_Resources.ShortCutKeyCtrl1));
			if (peHeaders != null)
			{
				this.GoToMetadataCollection.Add(new GoToMetadataKindVM(GoToMetadataKind.MemberRva, dnSpy_Resources.GoToMetadataMethodBody, dnSpy_Resources.ShortCutKeyCtrl2));
			}
			this.GoToMetadataCollection.Add(new GoToMetadataKindVM(GoToMetadataKind.Blob, "#Blob", dnSpy_Resources.ShortCutKeyCtrl3));
			this.GoToMetadataCollection.Add(new GoToMetadataKindVM(GoToMetadataKind.Strings, "#Strings", dnSpy_Resources.ShortCutKeyCtrl4));
			this.GoToMetadataCollection.Add(new GoToMetadataKindVM(GoToMetadataKind.US, "#US", dnSpy_Resources.ShortCutKeyCtrl5));
			this.GoToMetadataCollection.Add(new GoToMetadataKindVM(GoToMetadataKind.GUID, "#GUID", dnSpy_Resources.ShortCutKeyCtrl6));
			this.selectedItem = this.GoToMetadataCollection[0];
			this.offsetTokenVM.GoToMetadataKind = this.GoToMetadataKind;
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x0600280A RID: 10250 RVA: 0x000A71F5 File Offset: 0x000A53F5
		public override bool HasError
		{
			get
			{
				return this.offsetTokenVM.HasError;
			}
		}

		// Token: 0x04000F5F RID: 3935
		private GoToMetadataKindVM selectedItem;

		// Token: 0x04000F60 RID: 3936
		private GoToMetadataVM.OffsetTokenVM offsetTokenVM;

		// Token: 0x04000F61 RID: 3937
		private readonly PeHeaders peHeaders;

		// Token: 0x02000AD7 RID: 2775
		private sealed class OffsetTokenVM : NumberDataFieldVM<uint, uint>
		{
			// Token: 0x0600452C RID: 17708 RVA: 0x00101370 File Offset: 0x000FF570
			public OffsetTokenVM(HexBuffer buffer, DotNetMetadataHeaders mdHeaders, PeHeaders peHeaders, uint value, Action<DataFieldVM> onUpdated) : base(onUpdated, 0U, uint.MaxValue, null)
			{
				base.SetValueFromConstructor(value);
				this.buffer = buffer;
				this.mdHeaders = mdHeaders;
				this.peHeaders = peHeaders;
			}

			// Token: 0x1700120A RID: 4618
			// (get) Token: 0x0600452D RID: 17709 RVA: 0x001013AD File Offset: 0x000FF5AD
			// (set) Token: 0x0600452E RID: 17710 RVA: 0x001013B5 File Offset: 0x000FF5B5
			public GoToMetadataKind GoToMetadataKind
			{
				get
				{
					return this.goToMetadataKind;
				}
				set
				{
					if (this.goToMetadataKind != value)
					{
						this.goToMetadataKind = value;
						base.ForceWriteStringValue(base.StringValue);
					}
				}
			}

			// Token: 0x0600452F RID: 17711 RVA: 0x001013D3 File Offset: 0x000FF5D3
			protected override string OnNewValue(uint value)
			{
				return SimpleTypeConverter.ToString((long)((ulong)value), (long)((ulong)base.Min), (long)((ulong)base.Max), base.UseDecimal);
			}

			// Token: 0x06004530 RID: 17712 RVA: 0x001013F0 File Offset: 0x000FF5F0
			protected override string ConvertToValue(out uint value)
			{
				string error;
				value = SimpleTypeConverter.ParseUInt32(base.StringValue, base.Min, base.Max, out error);
				if (error != null)
				{
					return error;
				}
				if (!this.CheckOffsetToken(value))
				{
					return dnSpy_Resources.GoToMetadataInvalidOffsetOrToken;
				}
				return null;
			}

			// Token: 0x06004531 RID: 17713 RVA: 0x00101430 File Offset: 0x000FF630
			private bool CheckOffsetToken(uint value)
			{
				switch (this.GoToMetadataKind)
				{
				case GoToMetadataKind.Blob:
					return this.mdHeaders.BlobStream != null && value < this.mdHeaders.BlobStream.Span.Span.Length;
				case GoToMetadataKind.Strings:
					return this.mdHeaders.StringsStream != null && value < this.mdHeaders.StringsStream.Span.Span.Length;
				case GoToMetadataKind.US:
					if (value >> 24 == 112U)
					{
						value &= 16777215U;
					}
					return this.mdHeaders.USStream != null && value < this.mdHeaders.USStream.Span.Span.Length;
				case GoToMetadataKind.GUID:
					if (value != 0U)
					{
						GUIDHeap guidstream = this.mdHeaders.GUIDStream;
						return guidstream != null && guidstream.IsValidIndex(value);
					}
					return false;
				case GoToMetadataKind.Table:
					return this.GetMDTable(value) != null;
				case GoToMetadataKind.MemberRva:
				{
					if (this.peHeaders == null)
					{
						return false;
					}
					MDTable mdTable = this.GetMDTable(value);
					if (mdTable == null)
					{
						return false;
					}
					if (mdTable.Table != Table.Method && mdTable.Table != Table.FieldRVA)
					{
						return false;
					}
					HexPosition pos = mdTable.Span.Start + ((value & 16777215U) - 1U) * mdTable.RowSize;
					return this.buffer.ReadUInt32(pos) > 0U;
				}
				default:
					throw new InvalidOperationException();
				}
			}

			// Token: 0x06004532 RID: 17714 RVA: 0x001015C0 File Offset: 0x000FF7C0
			private MDTable GetMDTable(uint token)
			{
				TablesHeap tablesStream = this.mdHeaders.TablesStream;
				if (tablesStream == null)
				{
					return null;
				}
				uint table = token >> 24;
				if (table >= (uint)tablesStream.MDTables.Count)
				{
					return null;
				}
				MDTable mdTable = tablesStream.MDTables[(int)table];
				if (mdTable == null || !mdTable.IsValidRID(token & 16777215U))
				{
					return null;
				}
				return mdTable;
			}

			// Token: 0x04001EF2 RID: 7922
			private readonly HexBuffer buffer;

			// Token: 0x04001EF3 RID: 7923
			private readonly DotNetMetadataHeaders mdHeaders;

			// Token: 0x04001EF4 RID: 7924
			private readonly PeHeaders peHeaders;

			// Token: 0x04001EF5 RID: 7925
			private GoToMetadataKind goToMetadataKind;
		}
	}
}
