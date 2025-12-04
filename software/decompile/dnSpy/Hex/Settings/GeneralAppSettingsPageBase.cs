using System;
using System.Linq;
using System.Text;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Properties;

namespace dnSpy.Hex.Settings
{
	// Token: 0x0200034A RID: 842
	internal abstract class GeneralAppSettingsPageBase : AppSettingsPage
	{
		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06001D1A RID: 7450 RVA: 0x000711E7 File Offset: 0x0006F3E7
		public sealed override string Title
		{
			get
			{
				return dnSpy_Resources.GeneralSettings;
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x000711EE File Offset: 0x0006F3EE
		public sealed override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x000711F1 File Offset: 0x0006F3F1
		// (set) Token: 0x06001D1D RID: 7453 RVA: 0x000711F9 File Offset: 0x0006F3F9
		public bool EnableHighlightCurrentLine
		{
			get
			{
				return this.enableHighlightCurrentLine;
			}
			set
			{
				if (this.enableHighlightCurrentLine != value)
				{
					this.enableHighlightCurrentLine = value;
					base.OnPropertyChanged("EnableHighlightCurrentLine");
				}
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06001D1E RID: 7454 RVA: 0x00071216 File Offset: 0x0006F416
		// (set) Token: 0x06001D1F RID: 7455 RVA: 0x0007121E File Offset: 0x0006F41E
		public bool HighlightStructureUnderMouseCursor
		{
			get
			{
				return this.highlightStructureUnderMouseCursor;
			}
			set
			{
				if (this.highlightStructureUnderMouseCursor != value)
				{
					this.highlightStructureUnderMouseCursor = value;
					base.OnPropertyChanged("HighlightStructureUnderMouseCursor");
				}
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001D20 RID: 7456 RVA: 0x0007123B File Offset: 0x0006F43B
		// (set) Token: 0x06001D21 RID: 7457 RVA: 0x00071243 File Offset: 0x0006F443
		public bool HighlightCurrentValue
		{
			get
			{
				return this.highlightCurrentValue;
			}
			set
			{
				if (this.highlightCurrentValue != value)
				{
					this.highlightCurrentValue = value;
					base.OnPropertyChanged("HighlightCurrentValue");
				}
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001D22 RID: 7458 RVA: 0x00071260 File Offset: 0x0006F460
		// (set) Token: 0x06001D23 RID: 7459 RVA: 0x00071268 File Offset: 0x0006F468
		public bool HighlightActiveColumn
		{
			get
			{
				return this.highlightActiveColumn;
			}
			set
			{
				if (this.highlightActiveColumn != value)
				{
					this.highlightActiveColumn = value;
					base.OnPropertyChanged("HighlightActiveColumn");
				}
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x00071285 File Offset: 0x0006F485
		// (set) Token: 0x06001D25 RID: 7461 RVA: 0x0007128D File Offset: 0x0006F48D
		public bool ValuesLowerCaseHex
		{
			get
			{
				return this.valuesLowerCaseHex;
			}
			set
			{
				if (this.valuesLowerCaseHex != value)
				{
					this.valuesLowerCaseHex = value;
					base.OnPropertyChanged("ValuesLowerCaseHex");
				}
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x000712AA File Offset: 0x0006F4AA
		// (set) Token: 0x06001D27 RID: 7463 RVA: 0x000712B2 File Offset: 0x0006F4B2
		public bool OffsetLowerCaseHex
		{
			get
			{
				return this.offsetLowerCaseHex;
			}
			set
			{
				if (this.offsetLowerCaseHex != value)
				{
					this.offsetLowerCaseHex = value;
					base.OnPropertyChanged("OffsetLowerCaseHex");
				}
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x000712CF File Offset: 0x0006F4CF
		// (set) Token: 0x06001D29 RID: 7465 RVA: 0x000712D7 File Offset: 0x0006F4D7
		public bool EnableColorization
		{
			get
			{
				return this.enableColorization;
			}
			set
			{
				if (this.enableColorization != value)
				{
					this.enableColorization = value;
					base.OnPropertyChanged("EnableColorization");
				}
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x000712F4 File Offset: 0x0006F4F4
		public Int32VM GroupSizeInBytesVM { get; }

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x000712FC File Offset: 0x0006F4FC
		public EnumListVM HexOffsetFormatVM { get; }

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x00071304 File Offset: 0x0006F504
		// (set) Token: 0x06001D2D RID: 7469 RVA: 0x00071316 File Offset: 0x0006F516
		public HexOffsetFormat HexOffsetFormat
		{
			get
			{
				return (HexOffsetFormat)this.HexOffsetFormatVM.SelectedItem;
			}
			set
			{
				this.HexOffsetFormatVM.SelectedItem = value;
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x00071329 File Offset: 0x0006F529
		public EnumListVM EncodingInfoVM { get; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001D2F RID: 7471 RVA: 0x00071331 File Offset: 0x0006F531
		// (set) Token: 0x06001D30 RID: 7472 RVA: 0x00071343 File Offset: 0x0006F543
		public EncodingInfo EncodingInfo
		{
			get
			{
				return (EncodingInfo)this.EncodingInfoVM.SelectedItem;
			}
			set
			{
				this.EncodingInfoVM.SelectedItem = value;
			}
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x00071354 File Offset: 0x0006F554
		protected GeneralAppSettingsPageBase(CommonEditorOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.options = options;
			this.GroupSizeInBytesVM = new Int32VM(delegate(DataFieldVM a)
			{
			}, new bool?(true))
			{
				Min = 0,
				Max = int.MaxValue
			};
			this.HexOffsetFormatVM = new EnumListVM(GeneralAppSettingsPageBase.hexOffsetFormatList);
			this.EncodingInfoVM = new EnumListVM((from a in Encoding.GetEncodings().OrderBy((EncodingInfo a) => a.DisplayName, StringComparer.CurrentCultureIgnoreCase)
			select new EnumVM(a, a.DisplayName)).ToArray<EnumVM>());
			this.EnableHighlightCurrentLine = options.EnableHighlightCurrentLine;
			this.HighlightCurrentValue = options.HighlightCurrentValue;
			this.HighlightStructureUnderMouseCursor = options.HighlightStructureUnderMouseCursor;
			this.HighlightActiveColumn = options.HighlightActiveColumn;
			this.ValuesLowerCaseHex = options.ValuesLowerCaseHex;
			this.OffsetLowerCaseHex = options.OffsetLowerCaseHex;
			this.EnableColorization = options.EnableColorization;
			this.GroupSizeInBytesVM.Value = options.GroupSizeInBytes;
			this.HexOffsetFormat = options.HexOffsetFormat;
			EncodingInfo encodingInfo;
			if ((encodingInfo = this.GetEncodingInfo(options.EncodingCodePage)) == null && (encodingInfo = this.GetEncodingInfo(Encoding.UTF8.CodePage)) == null)
			{
				EnumVM enumVM = this.EncodingInfoVM.Items.FirstOrDefault<EnumVM>();
				encodingInfo = (EncodingInfo)((enumVM != null) ? enumVM.Value : null);
			}
			this.EncodingInfo = encodingInfo;
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x000714F0 File Offset: 0x0006F6F0
		private EncodingInfo GetEncodingInfo(int codePage)
		{
			foreach (EnumVM enumVM in this.EncodingInfoVM.Items)
			{
				EncodingInfo info = (EncodingInfo)enumVM.Value;
				if (info.CodePage == codePage)
				{
					return info;
				}
			}
			return null;
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x00071558 File Offset: 0x0006F758
		public override void OnApply()
		{
			this.options.EnableHighlightCurrentLine = this.EnableHighlightCurrentLine;
			this.options.HighlightStructureUnderMouseCursor = this.HighlightStructureUnderMouseCursor;
			this.options.HighlightCurrentValue = this.HighlightCurrentValue;
			this.options.HighlightActiveColumn = this.HighlightActiveColumn;
			this.options.ValuesLowerCaseHex = this.ValuesLowerCaseHex;
			this.options.OffsetLowerCaseHex = this.OffsetLowerCaseHex;
			this.options.EnableColorization = this.EnableColorization;
			this.options.HexOffsetFormat = this.HexOffsetFormat;
			if (!this.GroupSizeInBytesVM.HasError)
			{
				this.options.GroupSizeInBytes = this.GroupSizeInBytesVM.Value;
			}
			EncodingInfo encodingInfo = this.EncodingInfo;
			if (encodingInfo != null)
			{
				this.options.EncodingCodePage = encodingInfo.CodePage;
			}
		}

		// Token: 0x04000AC1 RID: 2753
		private bool enableHighlightCurrentLine;

		// Token: 0x04000AC2 RID: 2754
		private bool highlightStructureUnderMouseCursor;

		// Token: 0x04000AC3 RID: 2755
		private bool highlightCurrentValue;

		// Token: 0x04000AC4 RID: 2756
		private bool highlightActiveColumn;

		// Token: 0x04000AC5 RID: 2757
		private bool valuesLowerCaseHex;

		// Token: 0x04000AC6 RID: 2758
		private bool offsetLowerCaseHex;

		// Token: 0x04000AC7 RID: 2759
		private bool enableColorization;

		// Token: 0x04000ACA RID: 2762
		private static readonly EnumVM[] hexOffsetFormatList = new EnumVM[]
		{
			new EnumVM(HexOffsetFormat.Hex, "6789ABCD"),
			new EnumVM(HexOffsetFormat.HexCSharp, "0x6789ABCD"),
			new EnumVM(HexOffsetFormat.HexVisualBasic, "&H6789ABCD"),
			new EnumVM(HexOffsetFormat.HexAssembly, "6789ABCDh")
		};

		// Token: 0x04000ACC RID: 2764
		private readonly CommonEditorOptions options;
	}
}
