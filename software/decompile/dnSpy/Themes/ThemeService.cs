using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Security;
using System.Windows;
using System.Xml.Linq;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Themes;
using dnSpy.Events;
using Microsoft.Win32;

namespace dnSpy.Themes
{
	// Token: 0x02000029 RID: 41
	[Export(typeof(IThemeService))]
	[Export(typeof(IThemeServiceImpl))]
	internal sealed class ThemeService : IThemeServiceImpl, IThemeService
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000C864 File Offset: 0x0000AA64
		// (set) Token: 0x06000156 RID: 342 RVA: 0x0000C86C File Offset: 0x0000AA6C
		public ITheme Theme
		{
			get
			{
				return this.theme;
			}
			set
			{
				if (this.theme != value)
				{
					this.theme = value;
					this.themeSettings.ThemeGuid = new Guid?(value.Guid);
					this.InitializeResources();
					this.themeChangedHighPriority.Raise(this, new ThemeChangedEventArgs());
					this.themeChanged.Raise(this, new ThemeChangedEventArgs());
					this.themeChangedLowPriority.Raise(this, new ThemeChangedEventArgs());
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000C8D8 File Offset: 0x0000AAD8
		public IEnumerable<ITheme> AllThemes
		{
			get
			{
				return from x in this.themes.Values
				orderby x.Order
				select x;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000158 RID: 344 RVA: 0x0000C909 File Offset: 0x0000AB09
		public IEnumerable<ITheme> VisibleThemes
		{
			get
			{
				foreach (ITheme theme in this.AllThemes)
				{
					if (this.Settings.ShowAllThemes || this.IsHighContrast || !theme.IsHighContrast)
					{
						yield return theme;
					}
				}
				IEnumerator<ITheme> enumerator = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000C919 File Offset: 0x0000AB19
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000C921 File Offset: 0x0000AB21
		public bool IsHighContrast
		{
			get
			{
				return this.isHighContrast;
			}
			set
			{
				if (this.isHighContrast != value)
				{
					this.isHighContrast = value;
					this.SwitchThemeIfNecessary();
				}
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600015B RID: 347 RVA: 0x0000C939 File Offset: 0x0000AB39
		// (remove) Token: 0x0600015C RID: 348 RVA: 0x0000C947 File Offset: 0x0000AB47
		public event EventHandler<ThemeChangedEventArgs> ThemeChangedHighPriority
		{
			add
			{
				this.themeChangedHighPriority.Add(value);
			}
			remove
			{
				this.themeChangedHighPriority.Remove(value);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600015D RID: 349 RVA: 0x0000C955 File Offset: 0x0000AB55
		// (remove) Token: 0x0600015E RID: 350 RVA: 0x0000C963 File Offset: 0x0000AB63
		public event EventHandler<ThemeChangedEventArgs> ThemeChanged
		{
			add
			{
				this.themeChanged.Add(value);
			}
			remove
			{
				this.themeChanged.Remove(value);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600015F RID: 351 RVA: 0x0000C971 File Offset: 0x0000AB71
		// (remove) Token: 0x06000160 RID: 352 RVA: 0x0000C97F File Offset: 0x0000AB7F
		public event EventHandler<ThemeChangedEventArgs> ThemeChangedLowPriority
		{
			add
			{
				this.themeChangedLowPriority.Add(value);
			}
			remove
			{
				this.themeChangedLowPriority.Remove(value);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000C98D File Offset: 0x0000AB8D
		public ThemeSettings Settings
		{
			get
			{
				return this.themeSettings;
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000C998 File Offset: 0x0000AB98
		[ImportingConstructor]
		private ThemeService(ThemeSettings themeSettings)
		{
			this.themeSettings = themeSettings;
			this.themeChangedHighPriority = new WeakEventList<ThemeChangedEventArgs>();
			this.themeChanged = new WeakEventList<ThemeChangedEventArgs>();
			this.themeChangedLowPriority = new WeakEventList<ThemeChangedEventArgs>();
			this.themes = new Dictionary<Guid, Theme>();
			this.Load();
			SystemEvents.UserPreferenceChanged += delegate(object s, UserPreferenceChangedEventArgs e)
			{
				this.IsHighContrast = SystemParameters.HighContrast;
			};
			this.IsHighContrast = SystemParameters.HighContrast;
			this.Initialize(themeSettings.ThemeGuid ?? ThemeService.DefaultThemeGuid);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000CA24 File Offset: 0x0000AC24
		private void InitializeResources()
		{
			Application app = Application.Current;
			if (app != null)
			{
				((Theme)this.Theme).UpdateResources(app.Resources);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000CA50 File Offset: 0x0000AC50
		private Guid CurrentDefaultThemeGuid
		{
			get
			{
				if (!this.IsHighContrast)
				{
					return ThemeService.DefaultThemeGuid;
				}
				return ThemeService.DefaultHighContrastThemeGuid;
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000CA68 File Offset: 0x0000AC68
		private ITheme GetThemeOrDefault(Guid guid)
		{
			Theme theme;
			if (this.themes.TryGetValue(guid, out theme))
			{
				return theme;
			}
			if (this.themes.TryGetValue(ThemeService.DefaultThemeGuid, out theme))
			{
				return theme;
			}
			return this.AllThemes.First<ITheme>();
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000CAA8 File Offset: 0x0000ACA8
		private void SwitchThemeIfNecessary()
		{
			if (this.theme == null || this.theme.IsHighContrast != this.IsHighContrast)
			{
				this.Theme = this.GetThemeOrDefault(this.CurrentDefaultThemeGuid);
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
		private void Load()
		{
			foreach (string basePath in this.GetDnthemePaths())
			{
				string[] files;
				try
				{
					if (!Directory.Exists(basePath))
					{
						continue;
					}
					files = Directory.GetFiles(basePath, "*.dntheme", SearchOption.TopDirectoryOnly);
				}
				catch (IOException)
				{
					continue;
				}
				catch (UnauthorizedAccessException)
				{
					continue;
				}
				catch (SecurityException)
				{
					continue;
				}
				foreach (string filename in files)
				{
					this.Load(filename);
				}
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000CB88 File Offset: 0x0000AD88
		private IEnumerable<string> GetDnthemePaths()
		{
			return AppDirectories.GetDirectories("Themes");
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000CB94 File Offset: 0x0000AD94
		private Theme Load(string filename)
		{
			try
			{
				XElement root = XDocument.Load(filename).Root;
				if (((root != null) ? root.Name : null) != "theme")
				{
					return null;
				}
				Theme theme = new Theme(root);
				if (string.IsNullOrEmpty(theme.MenuName))
				{
					return null;
				}
				this.themes[theme.Guid] = theme;
				return theme;
			}
			catch (Exception)
			{
			}
			return null;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000CC14 File Offset: 0x0000AE14
		private void Initialize(Guid themeGuid)
		{
			ITheme theme = this.GetThemeOrDefault(themeGuid);
			if (theme.IsHighContrast != this.IsHighContrast)
			{
				theme = (this.GetThemeOrDefault(this.CurrentDefaultThemeGuid) ?? theme);
			}
			this.Theme = theme;
		}

		// Token: 0x04000067 RID: 103
		private readonly Dictionary<Guid, Theme> themes;

		// Token: 0x04000068 RID: 104
		private ITheme theme;

		// Token: 0x04000069 RID: 105
		private bool isHighContrast;

		// Token: 0x0400006A RID: 106
		private readonly WeakEventList<ThemeChangedEventArgs> themeChangedHighPriority;

		// Token: 0x0400006B RID: 107
		private readonly WeakEventList<ThemeChangedEventArgs> themeChanged;

		// Token: 0x0400006C RID: 108
		private readonly WeakEventList<ThemeChangedEventArgs> themeChangedLowPriority;

		// Token: 0x0400006D RID: 109
		private readonly ThemeSettings themeSettings;

		// Token: 0x0400006E RID: 110
		private static readonly Guid DefaultThemeGuid = ThemeConstants.THEME_DARK_GUID;

		// Token: 0x0400006F RID: 111
		private static readonly Guid DefaultHighContrastThemeGuid = ThemeConstants.THEME_HIGHCONTRAST_GUID;
	}
}
