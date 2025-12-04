using System;
using System.Windows.Media;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Settings.Fonts;

namespace dnSpy.Settings.Fonts
{
	// Token: 0x020001EB RID: 491
	internal sealed class FontSettingsImpl : FontSettings
	{
		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0004A8F6 File Offset: 0x00048AF6
		public override ThemeFontSettings ThemeFontSettings { get; }

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x0004A8FE File Offset: 0x00048AFE
		public override Guid ThemeGuid { get; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x0004A906 File Offset: 0x00048B06
		// (set) Token: 0x060010CB RID: 4299 RVA: 0x0004A90E File Offset: 0x00048B0E
		public override FontFamily FontFamily
		{
			get
			{
				return this.fontFamily;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.fontFamily.Source != value.Source)
				{
					this.fontFamily = value;
					base.OnPropertyChanged("FontFamily");
				}
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x0004A948 File Offset: 0x00048B48
		// (set) Token: 0x060010CD RID: 4301 RVA: 0x0004A950 File Offset: 0x00048B50
		public override double FontSize
		{
			get
			{
				return this.fontSize;
			}
			set
			{
				double newValue = FontUtilities.FilterFontSize(value);
				if (this.fontSize != newValue)
				{
					this.fontSize = newValue;
					base.OnPropertyChanged("FontSize");
				}
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0004A980 File Offset: 0x00048B80
		public FontSettingsImpl(ThemeFontSettings owner, Guid themeGuid, FontFamily fontFamily, double fontSize)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.ThemeFontSettings = owner;
			this.ThemeGuid = themeGuid;
			if (fontFamily == null)
			{
				throw new ArgumentNullException("fontFamily");
			}
			this.fontFamily = fontFamily;
			this.FontSize = fontSize;
		}

		// Token: 0x04000702 RID: 1794
		private FontFamily fontFamily;

		// Token: 0x04000703 RID: 1795
		private double fontSize;
	}
}
