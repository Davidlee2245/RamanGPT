using System;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Properties;

namespace dnSpy.Hex.Settings
{
	// Token: 0x02000348 RID: 840
	internal abstract class AdvancedAppSettingsPageBase : AppSettingsPage
	{
		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001CC7 RID: 7367 RVA: 0x000708F4 File Offset: 0x0006EAF4
		public sealed override string Title
		{
			get
			{
				return dnSpy_Resources.AdvancedSettings;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x000708FB File Offset: 0x0006EAFB
		public sealed override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x000708FE File Offset: 0x0006EAFE
		// (set) Token: 0x06001CCA RID: 7370 RVA: 0x00070906 File Offset: 0x0006EB06
		public bool ShowColumnLines
		{
			get
			{
				return this.showColumnLines;
			}
			set
			{
				if (this.showColumnLines != value)
				{
					this.showColumnLines = value;
					base.OnPropertyChanged("ShowColumnLines");
				}
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x00070923 File Offset: 0x0006EB23
		// (set) Token: 0x06001CCC RID: 7372 RVA: 0x0007092B File Offset: 0x0006EB2B
		public bool RemoveExtraTextLineVerticalPixels
		{
			get
			{
				return this.removeExtraTextLineVerticalPixels;
			}
			set
			{
				if (this.removeExtraTextLineVerticalPixels != value)
				{
					this.removeExtraTextLineVerticalPixels = value;
					base.OnPropertyChanged("RemoveExtraTextLineVerticalPixels");
				}
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001CCD RID: 7373 RVA: 0x00070948 File Offset: 0x0006EB48
		// (set) Token: 0x06001CCE RID: 7374 RVA: 0x00070950 File Offset: 0x0006EB50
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

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001CCF RID: 7375 RVA: 0x0007096D File Offset: 0x0006EB6D
		// (set) Token: 0x06001CD0 RID: 7376 RVA: 0x00070975 File Offset: 0x0006EB75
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

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001CD1 RID: 7377 RVA: 0x00070992 File Offset: 0x0006EB92
		// (set) Token: 0x06001CD2 RID: 7378 RVA: 0x0007099A File Offset: 0x0006EB9A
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

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x000709B7 File Offset: 0x0006EBB7
		// (set) Token: 0x06001CD4 RID: 7380 RVA: 0x000709BF File Offset: 0x0006EBBF
		public bool EnableMouseWheelZoom
		{
			get
			{
				return this.enableMouseWheelZoom;
			}
			set
			{
				if (this.enableMouseWheelZoom != value)
				{
					this.enableMouseWheelZoom = value;
					base.OnPropertyChanged("EnableMouseWheelZoom");
				}
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x000709DC File Offset: 0x0006EBDC
		public EnumListVM ColumnLine0VM { get; }

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001CD6 RID: 7382 RVA: 0x000709E4 File Offset: 0x0006EBE4
		// (set) Token: 0x06001CD7 RID: 7383 RVA: 0x000709F6 File Offset: 0x0006EBF6
		public HexColumnLineKind ColumnLine0
		{
			get
			{
				return (HexColumnLineKind)this.ColumnLine0VM.SelectedItem;
			}
			set
			{
				this.ColumnLine0VM.SelectedItem = value;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001CD8 RID: 7384 RVA: 0x00070A09 File Offset: 0x0006EC09
		public EnumListVM ColumnLine1VM { get; }

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x00070A11 File Offset: 0x0006EC11
		// (set) Token: 0x06001CDA RID: 7386 RVA: 0x00070A23 File Offset: 0x0006EC23
		public HexColumnLineKind ColumnLine1
		{
			get
			{
				return (HexColumnLineKind)this.ColumnLine1VM.SelectedItem;
			}
			set
			{
				this.ColumnLine1VM.SelectedItem = value;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06001CDB RID: 7387 RVA: 0x00070A36 File Offset: 0x0006EC36
		public EnumListVM ColumnGroupLine0VM { get; }

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06001CDC RID: 7388 RVA: 0x00070A3E File Offset: 0x0006EC3E
		// (set) Token: 0x06001CDD RID: 7389 RVA: 0x00070A50 File Offset: 0x0006EC50
		public HexColumnLineKind ColumnGroupLine0
		{
			get
			{
				return (HexColumnLineKind)this.ColumnGroupLine0VM.SelectedItem;
			}
			set
			{
				this.ColumnGroupLine0VM.SelectedItem = value;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06001CDE RID: 7390 RVA: 0x00070A63 File Offset: 0x0006EC63
		public EnumListVM ColumnGroupLine1VM { get; }

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001CDF RID: 7391 RVA: 0x00070A6B File Offset: 0x0006EC6B
		// (set) Token: 0x06001CE0 RID: 7392 RVA: 0x00070A7D File Offset: 0x0006EC7D
		public HexColumnLineKind ColumnGroupLine1
		{
			get
			{
				return (HexColumnLineKind)this.ColumnGroupLine1VM.SelectedItem;
			}
			set
			{
				this.ColumnGroupLine1VM.SelectedItem = value;
			}
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x00070A90 File Offset: 0x0006EC90
		private static string GetDashedText(int px)
		{
			return dnSpy_Resources.BlockStructureLineKind_DashedLines + " (" + px.ToString() + "px)";
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x00070AB0 File Offset: 0x0006ECB0
		protected AdvancedAppSettingsPageBase(CommonEditorOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.options = options;
			this.ColumnLine0VM = new EnumListVM(AdvancedAppSettingsPageBase.hexColumnLineKindList);
			this.ColumnLine1VM = new EnumListVM(AdvancedAppSettingsPageBase.hexColumnLineKindList);
			this.ColumnGroupLine0VM = new EnumListVM(AdvancedAppSettingsPageBase.hexColumnLineKindList);
			this.ColumnGroupLine1VM = new EnumListVM(AdvancedAppSettingsPageBase.hexColumnLineKindList);
			this.ShowColumnLines = options.ShowColumnLines;
			this.RemoveExtraTextLineVerticalPixels = options.RemoveExtraTextLineVerticalPixels;
			this.SelectionMargin = options.SelectionMargin;
			this.GlyphMargin = options.GlyphMargin;
			this.ZoomControl = options.ZoomControl;
			this.EnableMouseWheelZoom = options.EnableMouseWheelZoom;
			this.ColumnLine0 = options.ColumnLine0;
			this.ColumnLine1 = options.ColumnLine1;
			this.ColumnGroupLine0 = options.ColumnGroupLine0;
			this.ColumnGroupLine1 = options.ColumnGroupLine1;
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x00070B94 File Offset: 0x0006ED94
		public override void OnApply()
		{
			this.options.ShowColumnLines = this.ShowColumnLines;
			this.options.RemoveExtraTextLineVerticalPixels = this.RemoveExtraTextLineVerticalPixels;
			this.options.SelectionMargin = this.SelectionMargin;
			this.options.GlyphMargin = this.GlyphMargin;
			this.options.ZoomControl = this.ZoomControl;
			this.options.EnableMouseWheelZoom = this.EnableMouseWheelZoom;
			this.options.ColumnLine0 = this.ColumnLine0;
			this.options.ColumnLine1 = this.ColumnLine1;
			this.options.ColumnGroupLine0 = this.ColumnGroupLine0;
			this.options.ColumnGroupLine1 = this.ColumnGroupLine1;
		}

		// Token: 0x04000AB3 RID: 2739
		private bool showColumnLines;

		// Token: 0x04000AB4 RID: 2740
		private bool removeExtraTextLineVerticalPixels;

		// Token: 0x04000AB5 RID: 2741
		private bool selectionMargin;

		// Token: 0x04000AB6 RID: 2742
		private bool glyphMargin;

		// Token: 0x04000AB7 RID: 2743
		private bool zoomControl;

		// Token: 0x04000AB8 RID: 2744
		private bool enableMouseWheelZoom;

		// Token: 0x04000ABD RID: 2749
		private static readonly EnumVM[] hexColumnLineKindList = new EnumVM[]
		{
			new EnumVM(HexColumnLineKind.None, dnSpy_Resources.BlockStructureLineKind_None),
			new EnumVM(HexColumnLineKind.Solid, dnSpy_Resources.BlockStructureLineKind_SolidLines),
			new EnumVM(HexColumnLineKind.Dashed_1_1, AdvancedAppSettingsPageBase.GetDashedText(1)),
			new EnumVM(HexColumnLineKind.Dashed_2_2, AdvancedAppSettingsPageBase.GetDashedText(2)),
			new EnumVM(HexColumnLineKind.Dashed_3_3, AdvancedAppSettingsPageBase.GetDashedText(3)),
			new EnumVM(HexColumnLineKind.Dashed_4_4, AdvancedAppSettingsPageBase.GetDashedText(4))
		};

		// Token: 0x04000ABE RID: 2750
		private readonly CommonEditorOptions options;
	}
}
