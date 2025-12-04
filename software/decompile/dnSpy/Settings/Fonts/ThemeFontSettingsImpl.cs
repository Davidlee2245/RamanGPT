using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Settings.Fonts;

namespace dnSpy.Settings.Fonts
{
	// Token: 0x020001ED RID: 493
	internal sealed class ThemeFontSettingsImpl : ThemeFontSettings
	{
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x0004A9CE File Offset: 0x00048BCE
		public override string Name { get; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x0004A9D6 File Offset: 0x00048BD6
		public override FontType FontType { get; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x0004A9DE File Offset: 0x00048BDE
		public override FontSettings Active
		{
			get
			{
				return this.active;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x0004A9E6 File Offset: 0x00048BE6
		internal IEnumerable<FontSettingsImpl> FontSettings
		{
			get
			{
				return this.toSettings.Values.ToArray<FontSettingsImpl>();
			}
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0004A9F8 File Offset: 0x00048BF8
		public ThemeFontSettingsImpl(string name, FontType fontType, DefaultFontInfo defaultFontInfo)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.Name = name;
			this.FontType = fontType;
			this.toSettings = new Dictionary<Guid, FontSettingsImpl>();
			this.defaultFontInfo = defaultFontInfo;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0004AA2F File Offset: 0x00048C2F
		internal void Initialize(Guid activeThemeGuid)
		{
			this.active = this.GetSettings(activeThemeGuid);
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0004AA40 File Offset: 0x00048C40
		public override FontSettings GetSettings(Guid themeGuid)
		{
			FontSettingsImpl settings;
			if (this.toSettings.TryGetValue(themeGuid, out settings))
			{
				return settings;
			}
			settings = new FontSettingsImpl(this, themeGuid, this.defaultFontInfo.FontFamily, this.defaultFontInfo.FontSize);
			this.toSettings.Add(themeGuid, settings);
			EventHandler<FontSettingsCreatedEventArgs> fontSettingsCreated = this.FontSettingsCreated;
			if (fontSettingsCreated != null)
			{
				fontSettingsCreated(this, new FontSettingsCreatedEventArgs(settings));
			}
			return settings;
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0004AAA4 File Offset: 0x00048CA4
		internal void SetActive(Guid themeGuid)
		{
			FontSettings settings = this.GetSettings(themeGuid);
			if (this.Active == settings)
			{
				return;
			}
			this.active = settings;
			base.OnPropertyChanged("Active");
		}

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x060010D7 RID: 4311 RVA: 0x0004AAD8 File Offset: 0x00048CD8
		// (remove) Token: 0x060010D8 RID: 4312 RVA: 0x0004AB10 File Offset: 0x00048D10
		internal event EventHandler<FontSettingsCreatedEventArgs> FontSettingsCreated;

		// Token: 0x04000709 RID: 1801
		private readonly Dictionary<Guid, FontSettingsImpl> toSettings;

		// Token: 0x0400070A RID: 1802
		private readonly DefaultFontInfo defaultFontInfo;

		// Token: 0x0400070B RID: 1803
		private FontSettings active;
	}
}
