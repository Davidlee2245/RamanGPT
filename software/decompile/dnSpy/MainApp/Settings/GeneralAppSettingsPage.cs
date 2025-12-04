using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Contracts.Themes;
using dnSpy.Documents;
using dnSpy.Documents.Tabs;
using dnSpy.Documents.TreeView;
using dnSpy.Properties;
using dnSpy.Themes;

namespace dnSpy.MainApp.Settings
{
	// Token: 0x020002CA RID: 714
	internal sealed class GeneralAppSettingsPage : AppSettingsPage, IAppSettingsPage2
	{
		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001867 RID: 6247 RVA: 0x00060D48 File Offset: 0x0005EF48
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("66B8E553-3961-4B0D-8948-F399FA78A809");
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001868 RID: 6248 RVA: 0x00060D54 File Offset: 0x0005EF54
		public override Guid Guid
		{
			get
			{
				return new Guid("776184ED-10F6-466C-8B66-716936C29A5A");
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001869 RID: 6249 RVA: 0x00060D60 File Offset: 0x0005EF60
		public override double Order
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x0600186A RID: 6250 RVA: 0x00060D6B File Offset: 0x0005EF6B
		public override string Title
		{
			get
			{
				return dnSpy_Resources.GeneralSettings;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x0600186B RID: 6251 RVA: 0x00060D72 File Offset: 0x0005EF72
		public override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x0600186C RID: 6252 RVA: 0x00060D75 File Offset: 0x0005EF75
		public ICommand ClearAllWarningsCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.messageBoxService.EnableAllWarnings();
				}, (object a) => this.messageBoxService.CanEnableAllWarnings);
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x0600186D RID: 6253 RVA: 0x00060D94 File Offset: 0x0005EF94
		public ObservableCollection<ThemeVM> ThemesVM { get; }

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x00060D9C File Offset: 0x0005EF9C
		// (set) Token: 0x0600186F RID: 6255 RVA: 0x00060DA4 File Offset: 0x0005EFA4
		public ThemeVM SelectedThemeVM
		{
			get
			{
				return this.selectedThemeVM;
			}
			set
			{
				if (this.selectedThemeVM != value)
				{
					this.selectedThemeVM = value;
					base.OnPropertyChanged("SelectedThemeVM");
				}
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x00060DC1 File Offset: 0x0005EFC1
		// (set) Token: 0x06001871 RID: 6257 RVA: 0x00060DCC File Offset: 0x0005EFCC
		public bool? WindowsExplorerIntegration
		{
			get
			{
				return this.windowsExplorerIntegration;
			}
			set
			{
				bool? flag = this.windowsExplorerIntegration;
				bool? flag2 = value;
				if (!(flag.GetValueOrDefault() == flag2.GetValueOrDefault() & flag != null == (flag2 != null)))
				{
					this.windowsExplorerIntegration = value;
					base.OnPropertyChanged("WindowsExplorerIntegration");
				}
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x00060E17 File Offset: 0x0005F017
		// (set) Token: 0x06001873 RID: 6259 RVA: 0x00060E1F File Offset: 0x0005F01F
		public bool AllowMoreThanOneInstance
		{
			get
			{
				return this.allowMoreThanOneInstance;
			}
			set
			{
				if (this.allowMoreThanOneInstance != value)
				{
					this.allowMoreThanOneInstance = value;
					base.OnPropertyChanged("AllowMoreThanOneInstance");
				}
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x00060E3C File Offset: 0x0005F03C
		// (set) Token: 0x06001875 RID: 6261 RVA: 0x00060E44 File Offset: 0x0005F044
		public bool DecompileFullType
		{
			get
			{
				return this.decompileFullType;
			}
			set
			{
				if (this.decompileFullType != value)
				{
					this.decompileFullType = value;
					base.OnPropertyChanged("DecompileFullType");
				}
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001876 RID: 6262 RVA: 0x00060E61 File Offset: 0x0005F061
		// (set) Token: 0x06001877 RID: 6263 RVA: 0x00060E69 File Offset: 0x0005F069
		public bool RestoreTabs
		{
			get
			{
				return this.restoreTabs;
			}
			set
			{
				if (this.restoreTabs != value)
				{
					this.restoreTabs = value;
					base.OnPropertyChanged("RestoreTabs");
				}
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001878 RID: 6264 RVA: 0x00060E86 File Offset: 0x0005F086
		// (set) Token: 0x06001879 RID: 6265 RVA: 0x00060E8E File Offset: 0x0005F08E
		public bool DeserializeResources
		{
			get
			{
				return this.deserializeResources;
			}
			set
			{
				if (this.deserializeResources != value)
				{
					this.deserializeResources = value;
					base.OnPropertyChanged("DeserializeResources");
				}
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x0600187A RID: 6266 RVA: 0x00060EAB File Offset: 0x0005F0AB
		// (set) Token: 0x0600187B RID: 6267 RVA: 0x00060EB3 File Offset: 0x0005F0B3
		public bool UseMemoryMappedIO
		{
			get
			{
				return this.useMemoryMappedIO;
			}
			set
			{
				if (this.useMemoryMappedIO != value)
				{
					this.useMemoryMappedIO = value;
					base.OnPropertyChanged("UseMemoryMappedIO");
				}
			}
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x00060ED0 File Offset: 0x0005F0D0
		public GeneralAppSettingsPage(IThemeServiceImpl themeService, IWindowsExplorerIntegrationService windowsExplorerIntegrationService, IDocumentTabServiceSettings documentTabServiceSettings, DocumentTreeViewSettingsImpl documentTreeViewSettings, IDsDocumentServiceSettings documentServiceSettings, AppSettingsImpl appSettings, MessageBoxService messageBoxService)
		{
			IThemeServiceImpl themeServiceImpl = themeService;
			if (themeServiceImpl == null)
			{
				throw new ArgumentNullException("themeService");
			}
			this.themeService = themeServiceImpl;
			if (windowsExplorerIntegrationService == null)
			{
				throw new ArgumentNullException("windowsExplorerIntegrationService");
			}
			this.windowsExplorerIntegrationService = windowsExplorerIntegrationService;
			if (documentTabServiceSettings == null)
			{
				throw new ArgumentNullException("documentTabServiceSettings");
			}
			this.documentTabServiceSettings = documentTabServiceSettings;
			if (documentTreeViewSettings == null)
			{
				throw new ArgumentNullException("documentTreeViewSettings");
			}
			this.documentTreeViewSettings = documentTreeViewSettings;
			if (documentServiceSettings == null)
			{
				throw new ArgumentNullException("documentServiceSettings");
			}
			this.documentServiceSettings = documentServiceSettings;
			if (appSettings == null)
			{
				throw new ArgumentNullException("appSettings");
			}
			this.appSettings = appSettings;
			if (messageBoxService == null)
			{
				throw new ArgumentNullException("messageBoxService");
			}
			this.messageBoxService = messageBoxService;
			this.ThemesVM = new ObservableCollection<ThemeVM>(from a in themeService.VisibleThemes
			select new ThemeVM(a));
			if (!this.ThemesVM.Any((ThemeVM a) => a.Theme == themeService.Theme))
			{
				this.ThemesVM.Add(new ThemeVM(themeService.Theme));
			}
			this.SelectedThemeVM = this.ThemesVM.FirstOrDefault((ThemeVM a) => a.Theme == themeService.Theme);
			this.WindowsExplorerIntegration = windowsExplorerIntegrationService.WindowsExplorerIntegration;
			this.AllowMoreThanOneInstance = appSettings.AllowMoreThanOneInstance;
			this.DecompileFullType = documentTabServiceSettings.DecompileFullType;
			this.RestoreTabs = documentTabServiceSettings.RestoreTabs;
			this.DeserializeResources = documentTreeViewSettings.DeserializeResources;
			this.UseMemoryMappedIO = documentServiceSettings.UseMemoryMappedIO;
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x00061069 File Offset: 0x0005F269
		public override string[] GetSearchStrings()
		{
			return (from a in this.ThemesVM
			select a.Name).ToArray<string>();
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0006109A File Offset: 0x0005F29A
		public override void OnApply()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x000610A4 File Offset: 0x0005F2A4
		public void OnApply(IAppRefreshSettings appRefreshSettings)
		{
			if (this.SelectedThemeVM != null)
			{
				this.themeService.Theme = this.SelectedThemeVM.Theme;
			}
			this.windowsExplorerIntegrationService.WindowsExplorerIntegration = this.WindowsExplorerIntegration;
			this.appSettings.AllowMoreThanOneInstance = this.AllowMoreThanOneInstance;
			this.documentTabServiceSettings.DecompileFullType = this.DecompileFullType;
			this.documentTabServiceSettings.RestoreTabs = this.RestoreTabs;
			this.documentTreeViewSettings.DeserializeResources = this.DeserializeResources;
			if (this.documentServiceSettings.UseMemoryMappedIO != this.UseMemoryMappedIO)
			{
				this.documentServiceSettings.UseMemoryMappedIO = this.UseMemoryMappedIO;
				if (!this.documentServiceSettings.UseMemoryMappedIO)
				{
					appRefreshSettings.Add(AppSettingsConstants.DISABLE_MEMORY_MAPPED_IO, null);
				}
			}
		}

		// Token: 0x0400093B RID: 2363
		private readonly IThemeServiceImpl themeService;

		// Token: 0x0400093C RID: 2364
		private readonly IWindowsExplorerIntegrationService windowsExplorerIntegrationService;

		// Token: 0x0400093D RID: 2365
		private readonly IDocumentTabServiceSettings documentTabServiceSettings;

		// Token: 0x0400093E RID: 2366
		private readonly DocumentTreeViewSettingsImpl documentTreeViewSettings;

		// Token: 0x0400093F RID: 2367
		private readonly IDsDocumentServiceSettings documentServiceSettings;

		// Token: 0x04000940 RID: 2368
		private readonly AppSettingsImpl appSettings;

		// Token: 0x04000941 RID: 2369
		private readonly MessageBoxService messageBoxService;

		// Token: 0x04000943 RID: 2371
		private ThemeVM selectedThemeVM;

		// Token: 0x04000944 RID: 2372
		private bool? windowsExplorerIntegration;

		// Token: 0x04000945 RID: 2373
		private bool allowMoreThanOneInstance;

		// Token: 0x04000946 RID: 2374
		private bool decompileFullType;

		// Token: 0x04000947 RID: 2375
		private bool restoreTabs;

		// Token: 0x04000948 RID: 2376
		private bool deserializeResources;

		// Token: 0x04000949 RID: 2377
		private bool useMemoryMappedIO;
	}
}
