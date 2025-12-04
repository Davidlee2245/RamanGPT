using System;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Properties;
using dnSpy.Text.Editor;

namespace dnSpy.Text.Settings
{
	// Token: 0x02000067 RID: 103
	internal abstract class TabsAppSettingsPageBase : AppSettingsPage
	{
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0001279C File Offset: 0x0001099C
		public sealed override string Title
		{
			get
			{
				return dnSpy_Resources.TabsSettings;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x000127A3 File Offset: 0x000109A3
		public sealed override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x000127A6 File Offset: 0x000109A6
		public Int32VM TabSizeVM { get; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x000127AE File Offset: 0x000109AE
		public Int32VM IndentSizeVM { get; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x000127B6 File Offset: 0x000109B6
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x000127BE File Offset: 0x000109BE
		public bool ConvertTabsToSpaces
		{
			get
			{
				return this.convertTabsToSpaces;
			}
			set
			{
				if (this.convertTabsToSpaces != value)
				{
					this.convertTabsToSpaces = value;
					base.OnPropertyChanged("ConvertTabsToSpaces");
				}
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000127DC File Offset: 0x000109DC
		protected TabsAppSettingsPageBase(ICommonEditorOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.options = options;
			this.TabSizeVM = new Int32VM(options.TabSize, delegate(DataFieldVM a)
			{
			}, new bool?(true))
			{
				Min = OptionsHelpers.MinimumTabSize,
				Max = OptionsHelpers.MaximumTabSize
			};
			this.IndentSizeVM = new Int32VM(options.IndentSize, delegate(DataFieldVM a)
			{
			}, new bool?(true))
			{
				Min = OptionsHelpers.MinimumIndentSize,
				Max = OptionsHelpers.MaximumIndentSize
			};
			this.ConvertTabsToSpaces = options.ConvertTabsToSpaces;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000128AC File Offset: 0x00010AAC
		public override void OnApply()
		{
			if (!this.TabSizeVM.HasError)
			{
				this.options.TabSize = this.TabSizeVM.Value;
			}
			if (!this.IndentSizeVM.HasError)
			{
				this.options.IndentSize = this.IndentSizeVM.Value;
			}
			this.options.ConvertTabsToSpaces = this.ConvertTabsToSpaces;
		}

		// Token: 0x0400015C RID: 348
		private bool convertTabsToSpaces;

		// Token: 0x0400015D RID: 349
		private readonly ICommonEditorOptions options;
	}
}
