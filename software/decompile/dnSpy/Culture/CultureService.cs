using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using dnSpy.Contracts.App;

namespace dnSpy.Culture
{
	// Token: 0x020006B5 RID: 1717
	[Export]
	[Export(typeof(ICultureService))]
	internal sealed class CultureService : ICultureService
	{
		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x0600340A RID: 13322 RVA: 0x000D069F File Offset: 0x000CE89F
		public bool HasExtraLanguages
		{
			get
			{
				this.InitializeSupportedLanguages();
				return this.extraLanguages.Length != 0;
			}
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x0600340B RID: 13323 RVA: 0x000D06B4 File Offset: 0x000CE8B4
		public IEnumerable<LanguageInfo> AllLanguages
		{
			get
			{
				this.InitializeSupportedLanguages();
				HashSet<LanguageInfo> langs = new HashSet<LanguageInfo>();
				langs.Add(LanguageInfo.CreateSystemLanguage());
				foreach (CultureInfo ci in this.extraLanguages)
				{
					langs.Add(LanguageInfo.Create(ci));
				}
				LanguageInfo defaultLang = LanguageInfo.Create(new CultureInfo(CultureService.DEFAULT_CULTURE));
				if (!langs.Contains(defaultLang))
				{
					langs.Add(defaultLang);
				}
				return langs;
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x0600340C RID: 13324 RVA: 0x000D0724 File Offset: 0x000CE924
		// (set) Token: 0x0600340D RID: 13325 RVA: 0x000D0748 File Offset: 0x000CE948
		public LanguageInfo Language
		{
			get
			{
				CultureInfo cultureInfo = this.UICulture;
				if (cultureInfo != null)
				{
					return LanguageInfo.Create(cultureInfo);
				}
				return LanguageInfo.CreateSystemLanguage();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Type == LanguageType.CultureInfo)
				{
					CultureSettings cultureSettings = this.cultureSettings;
					CultureInfo cultureInfo = value.CultureInfo;
					cultureSettings.UIName = (((cultureInfo != null) ? cultureInfo.Name : null) ?? "???");
					return;
				}
				this.cultureSettings.UIName = string.Empty;
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x0600340E RID: 13326 RVA: 0x000D07A3 File Offset: 0x000CE9A3
		private CultureInfo UICulture
		{
			get
			{
				return CultureService.TryCreateCultureInfo(this.cultureSettings.UIName);
			}
		}

		// Token: 0x0600340F RID: 13327 RVA: 0x000D07B5 File Offset: 0x000CE9B5
		[ImportingConstructor]
		private CultureService(CultureSettingsImpl cultureSettings)
		{
			this.cultureSettings = cultureSettings;
			this.InitializeCulture(this.UICulture ?? Thread.CurrentThread.CurrentUICulture);
		}

		// Token: 0x06003410 RID: 13328 RVA: 0x000D07DE File Offset: 0x000CE9DE
		public void Initialize(IAppCommandLineArgs args)
		{
			this.InitializeCulture(CultureService.TryCreateCultureInfo(args.Culture));
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x000D07F1 File Offset: 0x000CE9F1
		private void InitializeCulture(CultureInfo info)
		{
			if (info == null)
			{
				return;
			}
			Thread.CurrentThread.CurrentUICulture = info;
			CultureInfo.DefaultThreadCurrentUICulture = info;
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x000D0808 File Offset: 0x000CEA08
		private static CultureInfo TryCreateCultureInfo(string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				try
				{
					return new CultureInfo(name);
				}
				catch (CultureNotFoundException)
				{
				}
				catch
				{
				}
			}
			return null;
		}

		// Token: 0x06003413 RID: 13331 RVA: 0x000D084C File Offset: 0x000CEA4C
		private void InitializeSupportedLanguages()
		{
			if (this.extraLanguages != null)
			{
				return;
			}
			HashSet<CultureInfo> langs = new HashSet<CultureInfo>();
			foreach (string di in CultureService.GetDirectories(AppDirectories.BinDirectory))
			{
				if (CultureService.GetFiles(di, "dnSpy.resources.dll").Length != 0)
				{
					CultureInfo ci = CultureService.TryCreateCultureInfo(Path.GetFileName(di));
					if (ci != null)
					{
						langs.Add(ci);
					}
				}
			}
			this.extraLanguages = langs.OrderBy((CultureInfo a) => a.NativeName, StringComparer.InvariantCultureIgnoreCase).ToArray<CultureInfo>();
		}

		// Token: 0x06003414 RID: 13332 RVA: 0x000D08E4 File Offset: 0x000CEAE4
		private static string[] GetDirectories(string dir)
		{
			try
			{
				return Directory.GetDirectories(dir);
			}
			catch
			{
			}
			return Array.Empty<string>();
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x000D0914 File Offset: 0x000CEB14
		private static string[] GetFiles(string dir, string searchPattern)
		{
			try
			{
				return Directory.GetFiles(dir, searchPattern);
			}
			catch
			{
			}
			return Array.Empty<string>();
		}

		// Token: 0x04001439 RID: 5177
		private static readonly string DEFAULT_CULTURE = "en";

		// Token: 0x0400143A RID: 5178
		private CultureInfo[] extraLanguages;

		// Token: 0x0400143B RID: 5179
		private readonly CultureSettingsImpl cultureSettings;
	}
}
