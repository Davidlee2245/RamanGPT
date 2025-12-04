using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.Settings.Fonts;

namespace dnSpy.Settings.Fonts
{
	// Token: 0x020001F0 RID: 496
	[Export(typeof(ThemeFontSettingsSerializer))]
	internal sealed class ThemeFontSettingsSerializerImpl : ThemeFontSettingsSerializer
	{
		// Token: 0x060010DF RID: 4319 RVA: 0x0004AB73 File Offset: 0x00048D73
		[ImportingConstructor]
		private ThemeFontSettingsSerializerImpl(ISettingsService settingsService)
		{
			this.toThemeFontSettingsSection = new Dictionary<string, ISettingsSection>(StringComparer.Ordinal);
			this.toFontSettingsSection = new Dictionary<ThemeFontSettingsSerializerImpl.FontSettingsKey, ISettingsSection>(EqualityComparer<ThemeFontSettingsSerializerImpl.FontSettingsKey>.Default);
			this.rootSection = settingsService.GetOrCreateSection(ThemeFontSettingsSerializerImpl.SETTINGS_GUID);
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0004ABAC File Offset: 0x00048DAC
		public override ThemeFontSettingsData[] Deserialize()
		{
			List<ThemeFontSettingsData> list = new List<ThemeFontSettingsData>();
			foreach (ISettingsSection tfsSection in this.rootSection.SectionsWithName("ThemeFontSettings"))
			{
				string name = tfsSection.Attribute<string>("name");
				if (name != null)
				{
					if (this.TryGetThemeFontSettingsSection(name) != null)
					{
						this.rootSection.RemoveSection(tfsSection);
					}
					else
					{
						list.Add(this.DeserializeThemeFontSettingsData(tfsSection, name));
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0004AC20 File Offset: 0x00048E20
		public override void Remove(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			ISettingsSection section = this.TryGetThemeFontSettingsSection(name);
			if (section != null)
			{
				this.rootSection.RemoveSection(section);
			}
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0004AC54 File Offset: 0x00048E54
		private ThemeFontSettingsData DeserializeThemeFontSettingsData(ISettingsSection tfsSection, string name)
		{
			List<FontSettingsData> list = new List<FontSettingsData>();
			foreach (ISettingsSection fontSection in tfsSection.SectionsWithName("FontSettings"))
			{
				Guid? themeGuid = fontSection.Attribute<Guid?>("theme-guid");
				string fontFamily = fontSection.Attribute<string>("font-family");
				double? fontSize = fontSection.Attribute<double?>("font-size");
				if (themeGuid == null || string.IsNullOrWhiteSpace(fontFamily) || fontSize == null || this.TryGetThemeFontSettingsSection(name, themeGuid.Value) != null)
				{
					tfsSection.RemoveSection(fontSection);
				}
				else
				{
					this.toFontSettingsSection[new ThemeFontSettingsSerializerImpl.FontSettingsKey(name, themeGuid.Value)] = fontSection;
					list.Add(new FontSettingsData(themeGuid.Value, fontFamily, fontSize.Value));
				}
			}
			this.toThemeFontSettingsSection[name] = tfsSection;
			return new ThemeFontSettingsData(name, list.ToArray());
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0004AD34 File Offset: 0x00048F34
		public override void Serialize(FontSettings fontSettings)
		{
			if (fontSettings == null)
			{
				throw new ArgumentNullException("fontSettings");
			}
			ISettingsSection themeFontSettingsSection = this.GetThemeFontSettingsSection(fontSettings.ThemeFontSettings.Name, fontSettings.ThemeGuid);
			themeFontSettingsSection.Attribute<string>("font-family", fontSettings.FontFamily.Source);
			themeFontSettingsSection.Attribute<double>("font-size", fontSettings.FontSize);
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0004AD8C File Offset: 0x00048F8C
		private ISettingsSection TryGetThemeFontSettingsSection(string name)
		{
			ISettingsSection section;
			this.toThemeFontSettingsSection.TryGetValue(name, out section);
			return section;
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0004ADAC File Offset: 0x00048FAC
		private ISettingsSection TryGetThemeFontSettingsSection(string name, Guid themeGuid)
		{
			ISettingsSection section;
			this.toFontSettingsSection.TryGetValue(new ThemeFontSettingsSerializerImpl.FontSettingsKey(name, themeGuid), out section);
			return section;
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0004ADD0 File Offset: 0x00048FD0
		private ISettingsSection GetThemeFontSettingsSection(string name)
		{
			ISettingsSection section = this.TryGetThemeFontSettingsSection(name);
			if (section != null)
			{
				return section;
			}
			section = this.rootSection.CreateSection("ThemeFontSettings");
			section.Attribute<string>("name", name);
			this.toThemeFontSettingsSection.Add(name, section);
			return section;
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0004AE18 File Offset: 0x00049018
		private ISettingsSection GetThemeFontSettingsSection(string name, Guid themeGuid)
		{
			ISettingsSection tfsSection = this.GetThemeFontSettingsSection(name);
			ISettingsSection section = this.TryGetThemeFontSettingsSection(name, themeGuid);
			if (section != null)
			{
				return section;
			}
			section = tfsSection.CreateSection("FontSettings");
			section.Attribute<Guid>("theme-guid", themeGuid);
			this.toFontSettingsSection.Add(new ThemeFontSettingsSerializerImpl.FontSettingsKey(name, themeGuid), section);
			return section;
		}

		// Token: 0x0400070E RID: 1806
		private static readonly Guid SETTINGS_GUID = new Guid("B744AE6D-24E0-47A3-ACF6-388ECCB1C65A");

		// Token: 0x0400070F RID: 1807
		private const string ThemeFontSettingsSection = "ThemeFontSettings";

		// Token: 0x04000710 RID: 1808
		private const string ThemeFontSettingsAttrName = "name";

		// Token: 0x04000711 RID: 1809
		private const string FontSettingsSection = "FontSettings";

		// Token: 0x04000712 RID: 1810
		private const string FontSettingsAttrThemeGuid = "theme-guid";

		// Token: 0x04000713 RID: 1811
		private const string FontSettingsAttrFontFamily = "font-family";

		// Token: 0x04000714 RID: 1812
		private const string FontSettingsAttrFontSize = "font-size";

		// Token: 0x04000715 RID: 1813
		private readonly ISettingsSection rootSection;

		// Token: 0x04000716 RID: 1814
		private readonly Dictionary<string, ISettingsSection> toThemeFontSettingsSection;

		// Token: 0x04000717 RID: 1815
		private readonly Dictionary<ThemeFontSettingsSerializerImpl.FontSettingsKey, ISettingsSection> toFontSettingsSection;

		// Token: 0x0200099F RID: 2463
		private readonly struct FontSettingsKey : IEquatable<ThemeFontSettingsSerializerImpl.FontSettingsKey>
		{
			// Token: 0x06003F6A RID: 16234 RVA: 0x000EF29F File Offset: 0x000ED49F
			public FontSettingsKey(string name, Guid themeGuid)
			{
				this.name = name;
				this.themeGuid = themeGuid;
			}

			// Token: 0x06003F6B RID: 16235 RVA: 0x000EF2AF File Offset: 0x000ED4AF
			public bool Equals(ThemeFontSettingsSerializerImpl.FontSettingsKey other)
			{
				return StringComparer.Ordinal.Equals(this.name, other.name) && this.themeGuid == other.themeGuid;
			}

			// Token: 0x06003F6C RID: 16236 RVA: 0x000EF2DC File Offset: 0x000ED4DC
			public override bool Equals(object obj)
			{
				return obj is ThemeFontSettingsSerializerImpl.FontSettingsKey && this.Equals((ThemeFontSettingsSerializerImpl.FontSettingsKey)obj);
			}

			// Token: 0x06003F6D RID: 16237 RVA: 0x000EF2F4 File Offset: 0x000ED4F4
			public override int GetHashCode()
			{
				return StringComparer.Ordinal.GetHashCode(this.name) ^ this.themeGuid.GetHashCode();
			}

			// Token: 0x04001A36 RID: 6710
			private readonly string name;

			// Token: 0x04001A37 RID: 6711
			private readonly Guid themeGuid;
		}
	}
}
