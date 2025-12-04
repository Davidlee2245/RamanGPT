using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Reflection;
using System.Security.Principal;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.Tabs;
using dnSpy.Controls;
using dnSpy.Events;
using dnSpy.Properties;

namespace dnSpy.MainApp
{
	// Token: 0x02000280 RID: 640
	[Export]
	[Export(typeof(IAppWindow))]
	internal sealed class AppWindow : IAppWindow, IDsLoaderContentProvider
	{
		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x0005C871 File Offset: 0x0005AA71
		public IAppStatusBar StatusBar
		{
			get
			{
				return this.statusBar;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001700 RID: 5888 RVA: 0x0005C879 File Offset: 0x0005AA79
		Window IAppWindow.MainWindow
		{
			get
			{
				return this.mainWindow;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001701 RID: 5889 RVA: 0x0005C881 File Offset: 0x0005AA81
		internal MainWindow MainWindow
		{
			get
			{
				return this.mainWindow;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06001702 RID: 5890 RVA: 0x0005C889 File Offset: 0x0005AA89
		public IWpfCommands MainWindowCommands
		{
			get
			{
				return this.mainWindowCommands;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x0005C891 File Offset: 0x0005AA91
		// (set) Token: 0x06001704 RID: 5892 RVA: 0x0005C899 File Offset: 0x0005AA99
		public bool AppLoaded { get; internal set; }

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x0005C8A2 File Offset: 0x0005AAA2
		public string AssemblyInformationalVersion
		{
			get
			{
				return this.assemblyInformationalVersion;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001706 RID: 5894 RVA: 0x0005C8AA File Offset: 0x0005AAAA
		// (set) Token: 0x06001707 RID: 5895 RVA: 0x0005C8B2 File Offset: 0x0005AAB2
		public IAppCommandLineArgs CommandLineArgs
		{
			get
			{
				return this.commandLineArgs;
			}
			set
			{
				this.commandLineArgs = value;
			}
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x0005C8BC File Offset: 0x0005AABC
		[ImportingConstructor]
		private AppWindow(ISettingsService settingsService, IDocumentTabService documentTabService, AppToolBar appToolBar, MainWindowControl mainWindowControl, IWpfCommandService wpfCommandService)
		{
			this.assemblyInformationalVersion = AppWindow.CalculateAssemblyInformationalVersion(base.GetType().Assembly);
			this.uiSettings = new AppWindow.UISettings(settingsService);
			this.uiSettings.Read();
			this.stackedContent = new StackedContent<IStackedContentChild>(true, 6.0, new Thickness?(new Thickness(6.0)));
			this.documentTabService = documentTabService;
			this.statusBar = new AppStatusBar();
			this.appToolBar = appToolBar;
			this.mainWindowControl = mainWindowControl;
			this.wpfCommandService = wpfCommandService;
			this.mainWindowCommands = wpfCommandService.GetCommands(ControlConstants.GUID_MAINWINDOW);
			this.mainWindowClosing = new WeakEventList<CancelEventArgs>();
			this.mainWindowClosed = new WeakEventList<EventArgs>();
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x0005C980 File Offset: 0x0005AB80
		private static string CalculateAssemblyInformationalVersion(Assembly asm)
		{
			object[] attrs = asm.GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false);
			AssemblyInformationalVersionAttribute attr = (attrs.Length == 0) ? null : (attrs[0] as AssemblyInformationalVersionAttribute);
			if (attr != null)
			{
				return attr.InformationalVersion;
			}
			return asm.GetName().Version.ToString();
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x0005C9CC File Offset: 0x0005ABCC
		public Window InitializeMainWindow()
		{
			StackedContent<IStackedContentChild> sc = new StackedContent<IStackedContentChild>(false, 6.0, null);
			sc.AddChild(this.appToolBar, StackedContentChildInfo.CreateVertical(new GridLength(0.0, GridUnitType.Auto), null, null), -1);
			sc.AddChild(this.stackedContent, StackedContentChildInfo.CreateVertical(new GridLength(1.0, GridUnitType.Star), null, null), -1);
			sc.AddChild(this.statusBar, StackedContentChildInfo.CreateVertical(new GridLength(0.0, GridUnitType.Auto), null, null), -1);
			this.mainWindow = new MainWindow(sc.UIObject);
			this.AddTitleInfo((IntPtr.Size == 4) ? "32-bit" : "64-bit");
			this.AddTitleInfo(".NET");
			if (AppWindow.IsAdministrator())
			{
				this.AddTitleInfo(dnSpy_Resources.User_Administrator);
			}
			this.wpfCommandService.Add(ControlConstants.GUID_MAINWINDOW, this.mainWindow);
			new SavedWindowStateRestorer(this.mainWindow, this.uiSettings.SavedWindowState, AppWindow.DefaultWindowLocation);
			this.mainWindow.Closing += this.MainWindow_Closing;
			this.mainWindow.Closed += this.MainWindow_Closed;
			this.mainWindow.GotKeyboardFocus += this.MainWindow_GotKeyboardFocus;
			this.RefreshToolBar();
			return this.mainWindow;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x0005CB58 File Offset: 0x0005AD58
		private static bool IsAdministrator()
		{
			bool result;
			using (WindowsIdentity id = WindowsIdentity.GetCurrent())
			{
				result = new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
			}
			return result;
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x0005CB9C File Offset: 0x0005AD9C
		void IDsLoaderContentProvider.SetLoadingContent(object content)
		{
			this.stackedContent.AddChild(StackedContentChildImpl.GetOrCreate(content, content), null, -1);
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x0005CBB4 File Offset: 0x0005ADB4
		void IDsLoaderContentProvider.RemoveLoadingContent()
		{
			this.stackedContent.Clear();
			this.stackedContent.AddChild(this.mainWindowControl, null, -1);
			this.mainWindowControl.Initialize(StackedContentChildImpl.GetOrCreate(this.documentTabService.TabGroupService, this.documentTabService.TabGroupService.UIObject), this.uiSettings.MainWindowControlState);
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x0005CC18 File Offset: 0x0005AE18
		private void MainWindow_Closing(object sender, CancelEventArgs e)
		{
			this.mainWindowClosing.Raise(this, e);
			if (e.Cancel)
			{
				return;
			}
			this.uiSettings.SavedWindowState = new SavedWindowState(this.mainWindow);
			this.uiSettings.MainWindowControlState = this.mainWindowControl.CreateState();
			this.uiSettings.Write();
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x0005CC72 File Offset: 0x0005AE72
		private void MainWindow_Closed(object sender, EventArgs e)
		{
			this.mainWindowClosed.Raise(this, e);
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x0005CC84 File Offset: 0x0005AE84
		private void MainWindow_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			if (e.NewFocus == this.MainWindow)
			{
				ITabGroup g = this.documentTabService.TabGroupService.ActiveTabGroup;
				if (g != null && g.ActiveTabContent != null)
				{
					g.SetFocus(g.ActiveTabContent);
					e.Handled = true;
					return;
				}
			}
		}

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06001711 RID: 5905 RVA: 0x0005CCCF File Offset: 0x0005AECF
		// (remove) Token: 0x06001712 RID: 5906 RVA: 0x0005CCDD File Offset: 0x0005AEDD
		public event EventHandler<CancelEventArgs> MainWindowClosing
		{
			add
			{
				this.mainWindowClosing.Add(value);
			}
			remove
			{
				this.mainWindowClosing.Remove(value);
			}
		}

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06001713 RID: 5907 RVA: 0x0005CCEB File Offset: 0x0005AEEB
		// (remove) Token: 0x06001714 RID: 5908 RVA: 0x0005CCF9 File Offset: 0x0005AEF9
		public event EventHandler<EventArgs> MainWindowClosed
		{
			add
			{
				this.mainWindowClosed.Add(value);
			}
			remove
			{
				this.mainWindowClosed.Remove(value);
			}
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x0005CD07 File Offset: 0x0005AF07
		public void RefreshToolBar()
		{
			if (this.mainWindow != null)
			{
				this.appToolBar.Initialize(this.mainWindow);
			}
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x0005CD22 File Offset: 0x0005AF22
		private void UpdateTitle()
		{
			this.mainWindow.Title = this.GetDefaultTitle();
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x0005CD38 File Offset: 0x0005AF38
		private string GetDefaultTitle()
		{
			return string.Concat(new string[]
			{
				"dnSpy ",
				this.AssemblyInformationalVersion,
				" (",
				string.Join(", ", this.titleInfos.ToArray()),
				")"
			});
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x0005CD89 File Offset: 0x0005AF89
		public void AddTitleInfo(string info)
		{
			if (this.titleInfos.Contains(info))
			{
				return;
			}
			this.titleInfos.Add(info);
			this.UpdateTitle();
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x0005CDAC File Offset: 0x0005AFAC
		public void RemoveTitleInfo(string info)
		{
			if (this.titleInfos.Remove(info))
			{
				this.UpdateTitle();
			}
		}

		// Token: 0x0400089F RID: 2207
		private readonly IDocumentTabService documentTabService;

		// Token: 0x040008A0 RID: 2208
		private readonly AppStatusBar statusBar;

		// Token: 0x040008A1 RID: 2209
		private MainWindow mainWindow;

		// Token: 0x040008A2 RID: 2210
		private readonly IWpfCommands mainWindowCommands;

		// Token: 0x040008A4 RID: 2212
		private readonly string assemblyInformationalVersion;

		// Token: 0x040008A5 RID: 2213
		private IAppCommandLineArgs commandLineArgs;

		// Token: 0x040008A6 RID: 2214
		private readonly AppWindow.UISettings uiSettings;

		// Token: 0x040008A7 RID: 2215
		private readonly IWpfCommandService wpfCommandService;

		// Token: 0x040008A8 RID: 2216
		private readonly StackedContent<IStackedContentChild> stackedContent;

		// Token: 0x040008A9 RID: 2217
		private readonly AppToolBar appToolBar;

		// Token: 0x040008AA RID: 2218
		private readonly MainWindowControl mainWindowControl;

		// Token: 0x040008AB RID: 2219
		private static readonly Rect DefaultWindowLocation = new Rect(10.0, 10.0, 1300.0, 730.0);

		// Token: 0x040008AC RID: 2220
		private readonly WeakEventList<CancelEventArgs> mainWindowClosing;

		// Token: 0x040008AD RID: 2221
		private readonly WeakEventList<EventArgs> mainWindowClosed;

		// Token: 0x040008AE RID: 2222
		private readonly List<string> titleInfos = new List<string>();

		// Token: 0x020009E4 RID: 2532
		private sealed class UISettings
		{
			// Token: 0x06004083 RID: 16515 RVA: 0x000F19F7 File Offset: 0x000EFBF7
			public UISettings(ISettingsService settingsService)
			{
				this.settingsService = settingsService;
				this.SavedWindowState = null;
				this.MainWindowControlState = null;
			}

			// Token: 0x06004084 RID: 16516 RVA: 0x000F1A14 File Offset: 0x000EFC14
			public void Read()
			{
				ISettingsSection sect = this.settingsService.GetOrCreateSection(AppWindow.UISettings.SETTINGS_GUID);
				this.SavedWindowState = new SavedWindowState().Read(sect.GetOrCreateSection("SavedWindowState"));
				this.MainWindowControlState = new MainWindowControlState().Read(sect.GetOrCreateSection("MainWindowControlState"));
			}

			// Token: 0x06004085 RID: 16517 RVA: 0x000F1A68 File Offset: 0x000EFC68
			public void Write()
			{
				ISettingsSection sect = this.settingsService.RecreateSection(AppWindow.UISettings.SETTINGS_GUID);
				this.SavedWindowState.Write(sect.GetOrCreateSection("SavedWindowState"));
				this.MainWindowControlState.Write(sect.GetOrCreateSection("MainWindowControlState"));
			}

			// Token: 0x04001AFB RID: 6907
			private static readonly Guid SETTINGS_GUID = new Guid("33E1988B-8EFF-4F4C-A064-FA99A7D0C64D");

			// Token: 0x04001AFC RID: 6908
			private const string SAVEDWINDOWSTATE_SECTION = "SavedWindowState";

			// Token: 0x04001AFD RID: 6909
			private const string MAINWINDOWCONTROLSTATE_SECTION = "MainWindowControlState";

			// Token: 0x04001AFE RID: 6910
			private readonly ISettingsService settingsService;

			// Token: 0x04001AFF RID: 6911
			public SavedWindowState SavedWindowState;

			// Token: 0x04001B00 RID: 6912
			public MainWindowControlState MainWindowControlState;
		}
	}
}
