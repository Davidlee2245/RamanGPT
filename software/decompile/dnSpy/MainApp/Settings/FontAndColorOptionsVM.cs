using System;
using System.Windows.Media;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings.FontsAndColors;

namespace dnSpy.MainApp.Settings
{
	// Token: 0x020002C6 RID: 710
	internal sealed class FontAndColorOptionsVM : ViewModelBase
	{
		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x00060AB3 File Offset: 0x0005ECB3
		public string DisplayName
		{
			get
			{
				return this.options.DisplayName;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001852 RID: 6226 RVA: 0x00060AC0 File Offset: 0x0005ECC0
		public string Name
		{
			get
			{
				return this.options.Name;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x00060ACD File Offset: 0x0005ECCD
		// (set) Token: 0x06001854 RID: 6228 RVA: 0x00060AD5 File Offset: 0x0005ECD5
		public FontFamilyVM FontFamilyVM
		{
			get
			{
				return this.fontFamilyVM;
			}
			set
			{
				if (this.fontFamilyVM != value)
				{
					this.fontFamilyVM = value;
					this.FontFamily = this.fontFamilyVM.FontFamily;
					base.OnPropertyChanged("FontFamilyVM");
				}
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001855 RID: 6229 RVA: 0x00060B03 File Offset: 0x0005ED03
		// (set) Token: 0x06001856 RID: 6230 RVA: 0x00060B18 File Offset: 0x0005ED18
		public FontFamily FontFamily
		{
			get
			{
				return this.options.FontOption.FontFamily;
			}
			set
			{
				if (this.options.FontOption.FontFamily == null || this.options.FontOption.FontFamily.Source != value.Source)
				{
					this.options.FontOption.FontFamily = value;
					base.OnPropertyChanged("FontFamily");
				}
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001857 RID: 6231 RVA: 0x00060B75 File Offset: 0x0005ED75
		// (set) Token: 0x06001858 RID: 6232 RVA: 0x00060B87 File Offset: 0x0005ED87
		public double FontSize
		{
			get
			{
				return this.options.FontOption.FontSize;
			}
			set
			{
				if (this.options.FontOption.FontSize != value)
				{
					this.options.FontOption.FontSize = FontUtilities.FilterFontSize(value);
					base.OnPropertyChanged("FontSize");
				}
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001859 RID: 6233 RVA: 0x00060BBD File Offset: 0x0005EDBD
		public FontCollection FontCollection { get; }

		// Token: 0x0600185A RID: 6234 RVA: 0x00060BC8 File Offset: 0x0005EDC8
		public FontAndColorOptionsVM(FontAndColorOptions options, FontCollection fontCollection)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.options = options;
			if (fontCollection == null)
			{
				throw new ArgumentNullException("fontCollection");
			}
			this.FontCollection = fontCollection;
			this.fontFamilyVM = new FontFamilyVM(this.FontFamily);
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x00060C18 File Offset: 0x0005EE18
		public void OnApply()
		{
			this.options.OnApply();
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x00060C25 File Offset: 0x0005EE25
		public void OnClosed()
		{
			this.options.OnClosed();
		}

		// Token: 0x0400092F RID: 2351
		private FontFamilyVM fontFamilyVM;

		// Token: 0x04000931 RID: 2353
		private readonly FontAndColorOptions options;
	}
}
