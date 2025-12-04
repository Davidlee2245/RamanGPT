using System;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Settings
{
	// Token: 0x02000064 RID: 100
	internal abstract class GeneralAppSettingsPageBase : AppSettingsPage
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000393 RID: 915 RVA: 0x000124E7 File Offset: 0x000106E7
		public sealed override string Title
		{
			get
			{
				return dnSpy_Resources.GeneralSettings;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000394 RID: 916 RVA: 0x000124EE File Offset: 0x000106EE
		public sealed override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000395 RID: 917 RVA: 0x000124F1 File Offset: 0x000106F1
		public bool UseVirtualSpaceEnabled
		{
			get
			{
				return this.UseVirtualSpace || !this.WordWrap;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00012506 File Offset: 0x00010706
		public bool WordWrapEnabled
		{
			get
			{
				return this.WordWrap || !this.UseVirtualSpace;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000397 RID: 919 RVA: 0x0001251B File Offset: 0x0001071B
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00012523 File Offset: 0x00010723
		public bool UseVirtualSpace
		{
			get
			{
				return this.useVirtualSpace;
			}
			set
			{
				if (this.useVirtualSpace != value)
				{
					this.useVirtualSpace = value;
					base.OnPropertyChanged("UseVirtualSpace");
					base.OnPropertyChanged("UseVirtualSpaceEnabled");
					base.OnPropertyChanged("WordWrapEnabled");
				}
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00012556 File Offset: 0x00010756
		// (set) Token: 0x0600039A RID: 922 RVA: 0x0001255E File Offset: 0x0001075E
		public bool WordWrap
		{
			get
			{
				return this.wordWrap;
			}
			set
			{
				if (this.wordWrap != value)
				{
					this.wordWrap = value;
					base.OnPropertyChanged("WordWrap");
					base.OnPropertyChanged("UseVirtualSpaceEnabled");
					base.OnPropertyChanged("WordWrapEnabled");
				}
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00012591 File Offset: 0x00010791
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00012599 File Offset: 0x00010799
		public bool WordWrapVisualGlyphs
		{
			get
			{
				return this.wordWrapVisualGlyphs;
			}
			set
			{
				if (this.wordWrapVisualGlyphs != value)
				{
					this.wordWrapVisualGlyphs = value;
					base.OnPropertyChanged("WordWrapVisualGlyphs");
				}
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600039D RID: 925 RVA: 0x000125B6 File Offset: 0x000107B6
		// (set) Token: 0x0600039E RID: 926 RVA: 0x000125BE File Offset: 0x000107BE
		public bool ShowLineNumbers
		{
			get
			{
				return this.showLineNumbers;
			}
			set
			{
				if (this.showLineNumbers != value)
				{
					this.showLineNumbers = value;
					base.OnPropertyChanged("ShowLineNumbers");
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600039F RID: 927 RVA: 0x000125DB File Offset: 0x000107DB
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x000125E3 File Offset: 0x000107E3
		public bool HighlightCurrentLine
		{
			get
			{
				return this.highlightCurrentLine;
			}
			set
			{
				if (this.highlightCurrentLine != value)
				{
					this.highlightCurrentLine = value;
					base.OnPropertyChanged("HighlightCurrentLine");
				}
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00012600 File Offset: 0x00010800
		protected GeneralAppSettingsPageBase(ICommonEditorOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.options = options;
			this.UseVirtualSpace = options.UseVirtualSpace;
			this.ShowLineNumbers = options.LineNumberMargin;
			this.WordWrap = ((options.WordWrapStyle & WordWrapStyles.WordWrap) > WordWrapStyles.None);
			this.WordWrapVisualGlyphs = ((options.WordWrapStyle & WordWrapStyles.VisibleGlyphs) > WordWrapStyles.None);
			this.HighlightCurrentLine = options.EnableHighlightCurrentLine;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00012670 File Offset: 0x00010870
		public override void OnApply()
		{
			this.options.UseVirtualSpace = this.UseVirtualSpace;
			this.options.LineNumberMargin = this.ShowLineNumbers;
			this.options.EnableHighlightCurrentLine = this.HighlightCurrentLine;
			WordWrapStyles newStyle = this.options.WordWrapStyle;
			if (this.WordWrap)
			{
				newStyle |= WordWrapStyles.WordWrap;
			}
			else
			{
				newStyle &= ~WordWrapStyles.WordWrap;
			}
			if (this.WordWrapVisualGlyphs)
			{
				newStyle |= WordWrapStyles.VisibleGlyphs;
			}
			else
			{
				newStyle &= ~WordWrapStyles.VisibleGlyphs;
			}
			this.options.WordWrapStyle = newStyle;
		}

		// Token: 0x04000151 RID: 337
		private bool useVirtualSpace;

		// Token: 0x04000152 RID: 338
		private bool wordWrap;

		// Token: 0x04000153 RID: 339
		private bool wordWrapVisualGlyphs;

		// Token: 0x04000154 RID: 340
		private bool showLineNumbers;

		// Token: 0x04000155 RID: 341
		private bool highlightCurrentLine;

		// Token: 0x04000156 RID: 342
		private readonly ICommonEditorOptions options;
	}
}
