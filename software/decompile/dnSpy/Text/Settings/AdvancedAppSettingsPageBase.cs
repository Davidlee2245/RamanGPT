using System;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Properties;

namespace dnSpy.Text.Settings
{
	// Token: 0x02000062 RID: 98
	internal abstract class AdvancedAppSettingsPageBase : AppSettingsPage
	{
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00011A11 File Offset: 0x0000FC11
		public sealed override string Title
		{
			get
			{
				return dnSpy_Resources.AdvancedSettings;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00011A18 File Offset: 0x0000FC18
		public sealed override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00011A1B File Offset: 0x0000FC1B
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00011A23 File Offset: 0x0000FC23
		public bool ReferenceHighlighting
		{
			get
			{
				return this.referenceHighlighting;
			}
			set
			{
				if (this.referenceHighlighting != value)
				{
					this.referenceHighlighting = value;
					base.OnPropertyChanged("ReferenceHighlighting");
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00011A40 File Offset: 0x0000FC40
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00011A48 File Offset: 0x0000FC48
		public bool HighlightRelatedKeywords
		{
			get
			{
				return this.highlightRelatedKeywords;
			}
			set
			{
				if (this.highlightRelatedKeywords != value)
				{
					this.highlightRelatedKeywords = value;
					base.OnPropertyChanged("HighlightRelatedKeywords");
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00011A65 File Offset: 0x0000FC65
		// (set) Token: 0x06000341 RID: 833 RVA: 0x00011A6D File Offset: 0x0000FC6D
		public bool HighlightMatchingBrace
		{
			get
			{
				return this.highlightMatchingBrace;
			}
			set
			{
				if (this.highlightMatchingBrace != value)
				{
					this.highlightMatchingBrace = value;
					base.OnPropertyChanged("HighlightMatchingBrace");
				}
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00011A8A File Offset: 0x0000FC8A
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00011A92 File Offset: 0x0000FC92
		public bool LineSeparators
		{
			get
			{
				return this.lineSeparators;
			}
			set
			{
				if (this.lineSeparators != value)
				{
					this.lineSeparators = value;
					base.OnPropertyChanged("LineSeparators");
				}
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00011AAF File Offset: 0x0000FCAF
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00011AB7 File Offset: 0x0000FCB7
		public bool ShowBlockStructure
		{
			get
			{
				return this.showBlockStructure;
			}
			set
			{
				if (this.showBlockStructure != value)
				{
					this.showBlockStructure = value;
					base.OnPropertyChanged("ShowBlockStructure");
				}
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00011AD4 File Offset: 0x0000FCD4
		public EnumListVM BlockStructureLineKindVM { get; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000347 RID: 839 RVA: 0x00011ADC File Offset: 0x0000FCDC
		// (set) Token: 0x06000348 RID: 840 RVA: 0x00011AEE File Offset: 0x0000FCEE
		public BlockStructureLineKind BlockStructureLineKind
		{
			get
			{
				return (BlockStructureLineKind)this.BlockStructureLineKindVM.SelectedItem;
			}
			set
			{
				this.BlockStructureLineKindVM.SelectedItem = value;
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00011B01 File Offset: 0x0000FD01
		private static string GetDashedText(int px)
		{
			return dnSpy_Resources.BlockStructureLineKind_DashedLines + " (" + px.ToString() + "px)";
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00011B1E File Offset: 0x0000FD1E
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00011B26 File Offset: 0x0000FD26
		public bool CompressEmptyOrWhitespaceLines
		{
			get
			{
				return this.compressEmptyOrWhitespaceLines;
			}
			set
			{
				if (this.compressEmptyOrWhitespaceLines != value)
				{
					this.compressEmptyOrWhitespaceLines = value;
					base.OnPropertyChanged("CompressEmptyOrWhitespaceLines");
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00011B43 File Offset: 0x0000FD43
		// (set) Token: 0x0600034D RID: 845 RVA: 0x00011B4B File Offset: 0x0000FD4B
		public bool CompressNonLetterLines
		{
			get
			{
				return this.compressNonLetterLines;
			}
			set
			{
				if (this.compressNonLetterLines != value)
				{
					this.compressNonLetterLines = value;
					base.OnPropertyChanged("CompressNonLetterLines");
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00011B68 File Offset: 0x0000FD68
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00011B70 File Offset: 0x0000FD70
		public bool MinimumLineSpacing
		{
			get
			{
				return this.minimumLineSpacing;
			}
			set
			{
				if (this.minimumLineSpacing != value)
				{
					this.minimumLineSpacing = value;
					base.OnPropertyChanged("MinimumLineSpacing");
				}
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00011B8D File Offset: 0x0000FD8D
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00011B95 File Offset: 0x0000FD95
		public bool SelectionMargin
		{
			get
			{
				return this.selectionMargin;
			}
			set
			{
				if (this.selectionMargin != value)
				{
					this.selectionMargin = value;
					base.OnPropertyChanged("SelectionMargin");
				}
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00011BB2 File Offset: 0x0000FDB2
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00011BBA File Offset: 0x0000FDBA
		public bool GlyphMargin
		{
			get
			{
				return this.glyphMargin;
			}
			set
			{
				if (this.glyphMargin != value)
				{
					this.glyphMargin = value;
					base.OnPropertyChanged("GlyphMargin");
				}
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00011BD7 File Offset: 0x0000FDD7
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00011BDF File Offset: 0x0000FDDF
		public bool MouseWheelZoom
		{
			get
			{
				return this.mouseWheelZoom;
			}
			set
			{
				if (this.mouseWheelZoom != value)
				{
					this.mouseWheelZoom = value;
					base.OnPropertyChanged("MouseWheelZoom");
				}
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00011BFC File Offset: 0x0000FDFC
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00011C04 File Offset: 0x0000FE04
		public bool ZoomControl
		{
			get
			{
				return this.zoomControl;
			}
			set
			{
				if (this.zoomControl != value)
				{
					this.zoomControl = value;
					base.OnPropertyChanged("ZoomControl");
				}
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00011C21 File Offset: 0x0000FE21
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00011C29 File Offset: 0x0000FE29
		public bool ForceClearTypeIfNeeded
		{
			get
			{
				return this.forceClearTypeIfNeeded;
			}
			set
			{
				if (this.forceClearTypeIfNeeded != value)
				{
					this.forceClearTypeIfNeeded = value;
					base.OnPropertyChanged("ForceClearTypeIfNeeded");
				}
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00011C48 File Offset: 0x0000FE48
		protected AdvancedAppSettingsPageBase(ICommonEditorOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.options = options;
			this.BlockStructureLineKindVM = new EnumListVM(AdvancedAppSettingsPageBase.blockStructureLineKindList);
			this.ReferenceHighlighting = options.ReferenceHighlighting;
			this.HighlightRelatedKeywords = options.HighlightRelatedKeywords;
			this.HighlightMatchingBrace = options.BraceMatching;
			this.LineSeparators = options.LineSeparators;
			this.ShowBlockStructure = options.ShowBlockStructure;
			this.BlockStructureLineKind = options.BlockStructureLineKind;
			this.CompressEmptyOrWhitespaceLines = options.CompressEmptyOrWhitespaceLines;
			this.CompressNonLetterLines = options.CompressNonLetterLines;
			this.MinimumLineSpacing = options.RemoveExtraTextLineVerticalPixels;
			this.SelectionMargin = options.SelectionMargin;
			this.GlyphMargin = options.GlyphMargin;
			this.MouseWheelZoom = options.EnableMouseWheelZoom;
			this.ZoomControl = options.ZoomControl;
			this.ForceClearTypeIfNeeded = options.ForceClearTypeIfNeeded;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00011D2C File Offset: 0x0000FF2C
		public override void OnApply()
		{
			this.options.ReferenceHighlighting = this.ReferenceHighlighting;
			this.options.HighlightRelatedKeywords = this.HighlightRelatedKeywords;
			this.options.BraceMatching = this.HighlightMatchingBrace;
			this.options.LineSeparators = this.LineSeparators;
			this.options.ShowBlockStructure = this.ShowBlockStructure;
			this.options.BlockStructureLineKind = this.BlockStructureLineKind;
			this.options.CompressEmptyOrWhitespaceLines = this.CompressEmptyOrWhitespaceLines;
			this.options.CompressNonLetterLines = this.CompressNonLetterLines;
			this.options.RemoveExtraTextLineVerticalPixels = this.MinimumLineSpacing;
			this.options.SelectionMargin = this.SelectionMargin;
			this.options.GlyphMargin = this.GlyphMargin;
			this.options.EnableMouseWheelZoom = this.MouseWheelZoom;
			this.options.ZoomControl = this.ZoomControl;
			this.options.ForceClearTypeIfNeeded = this.ForceClearTypeIfNeeded;
		}

		// Token: 0x0400013F RID: 319
		private bool referenceHighlighting;

		// Token: 0x04000140 RID: 320
		private bool highlightRelatedKeywords;

		// Token: 0x04000141 RID: 321
		private bool highlightMatchingBrace;

		// Token: 0x04000142 RID: 322
		private bool lineSeparators;

		// Token: 0x04000143 RID: 323
		private bool showBlockStructure;

		// Token: 0x04000145 RID: 325
		private static readonly EnumVM[] blockStructureLineKindList = new EnumVM[]
		{
			new EnumVM(BlockStructureLineKind.Solid, dnSpy_Resources.BlockStructureLineKind_SolidLines),
			new EnumVM(BlockStructureLineKind.Dashed_1_1, AdvancedAppSettingsPageBase.GetDashedText(1)),
			new EnumVM(BlockStructureLineKind.Dashed_2_2, AdvancedAppSettingsPageBase.GetDashedText(2)),
			new EnumVM(BlockStructureLineKind.Dashed_3_3, AdvancedAppSettingsPageBase.GetDashedText(3)),
			new EnumVM(BlockStructureLineKind.Dashed_4_4, AdvancedAppSettingsPageBase.GetDashedText(4))
		};

		// Token: 0x04000146 RID: 326
		private bool compressEmptyOrWhitespaceLines;

		// Token: 0x04000147 RID: 327
		private bool compressNonLetterLines;

		// Token: 0x04000148 RID: 328
		private bool minimumLineSpacing;

		// Token: 0x04000149 RID: 329
		private bool selectionMargin;

		// Token: 0x0400014A RID: 330
		private bool glyphMargin;

		// Token: 0x0400014B RID: 331
		private bool mouseWheelZoom;

		// Token: 0x0400014C RID: 332
		private bool zoomControl;

		// Token: 0x0400014D RID: 333
		private bool forceClearTypeIfNeeded;

		// Token: 0x0400014E RID: 334
		private readonly ICommonEditorOptions options;
	}
}
