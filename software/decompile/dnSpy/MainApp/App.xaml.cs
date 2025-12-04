using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Threading;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.ETW;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Resources;
using dnSpy.Contracts.Settings;
using dnSpy.Controls;
using dnSpy.Culture;
using dnSpy.Documents.Tabs.Dialogs;
using dnSpy.Documents.TreeView;
using dnSpy.Extension;
using dnSpy.Images;
using dnSpy.Roslyn.CSharp.EditorFeatures;
using dnSpy.Roslyn.EditorFeatures;
using dnSpy.Roslyn.Text.Classification;
using dnSpy.Roslyn.VisualBasic.EditorFeatures;
using dnSpy.Scripting;
using dnSpy.Settings;
using Microsoft.VisualStudio.Composition;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.MainApp
{
	// Token: 0x02000279 RID: 633
	internal sealed partial class App : Application
	{
		// Token: 0x060016A3 RID: 5795 RVA: 0x0005A953 File Offset: 0x00058B53
		private static void NotExecuted()
		{
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x0005A958 File Offset: 0x00058B58
		private static void InstallExceptionHandlers()
		{
			TaskScheduler.UnobservedTaskException += delegate(object s, UnobservedTaskExceptionEventArgs e)
			{
				e.SetObserved();
			};
			if (!Debugger.IsAttached)
			{
				AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e)
				{
					App.ShowException(e.ExceptionObject as Exception);
				};
				Dispatcher.CurrentDispatcher.UnhandledException += delegate(object s, DispatcherUnhandledExceptionEventArgs e)
				{
					App.ShowException(e.Exception);
					e.Handled = true;
				};
			}
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x0005A9E2 File Offset: 0x00058BE2
		private static void ShowException(Exception ex)
		{
			MessageBox.Show(((ex != null) ? ex.ToString() : null) ?? "Unknown exception", "dnSpy", MessageBoxButton.OK, MessageBoxImage.Hand);
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x0005AA08 File Offset: 0x00058C08
		public App(bool readSettings, Stopwatch startupStopwatch)
		{
			App <>4__this = this;
			this.resourceManagerTokenCacheImpl = new ResourceManagerTokenCacheImpl();
			this.args = new AppCommandLineArgs();
			this.initializeMEFTask = Task.Run<ExportProvider>(() => <>4__this.InitializeMEF(readSettings, readSettings));
			this.startupStopwatch = startupStopwatch;
			this.resourceManagerTokenCacheImpl.TokensUpdated += this.ResourceManagerTokenCacheImpl_TokensUpdated;
			ResourceHelper.SetResourceManagerTokenCache(this.resourceManagerTokenCacheImpl);
			AppDirectories.SetSettingsFilename(this.args.SettingsFilename);
			this.AddAppContextFixes();
			App.InstallExceptionHandlers();
			this.InitializeComponent();
			this.UIFixes();
			base.Exit += this.App_Exit;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x0005AAD9 File Offset: 0x00058CD9
		private void AddAppContextFixes()
		{
			AppContext.SetSwitch("Switch.MS.Internal.DoNotApplyLayoutRoundingToMarginsAndBorderThickness", true);
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x0005AAE8 File Offset: 0x00058CE8
		private ExportProvider InitializeMEF(bool readSettings, bool useCache)
		{
			this.mefAssemblies = this.GetAssemblies();
			Resolver resolver = Resolver.DefaultInstance;
			ExportProvider exportProvider = (this.TryCreateExportProviderFactoryCached(resolver, useCache, out this.resourceManagerTokensOffset) ?? this.CreateExportProviderFactorySlow(resolver)).CreateExportProvider();
			exportProvider.GetExportedValue<ServiceLocator>().SetExportProvider(base.Dispatcher, exportProvider);
			if (readSettings)
			{
				ISettingsService settingsService = exportProvider.GetExportedValue<ISettingsService>();
				try
				{
					new XmlSettingsReader(settingsService, null).Read();
				}
				catch
				{
				}
			}
			return exportProvider;
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x0005AB6C File Offset: 0x00058D6C
		private static string GetCachedCompositionConfigurationFilename()
		{
			return Path.Combine(BGJitUtils.GetFolder(), "dnSpy-mef-info.bin");
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x0005AB80 File Offset: 0x00058D80
		private IExportProviderFactory TryCreateExportProviderFactoryCached(Resolver resolver, bool useCache, out long resourceManagerTokensOffset)
		{
			resourceManagerTokensOffset = -1L;
			if (!useCache)
			{
				return null;
			}
			IExportProviderFactory result;
			try
			{
				result = this.TryCreateExportProviderFactoryCachedCore(resolver, out resourceManagerTokensOffset);
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x0005ABB8 File Offset: 0x00058DB8
		private IExportProviderFactory TryCreateExportProviderFactoryCachedCore(Resolver resolver, out long resourceManagerTokensOffset)
		{
			resourceManagerTokensOffset = -1L;
			string filename = App.GetCachedCompositionConfigurationFilename();
			if (!File.Exists(filename))
			{
				return null;
			}
			Stream cachedStream = null;
			IExportProviderFactory result;
			try
			{
				try
				{
					cachedStream = File.OpenRead(filename);
					if (!new CachedMefInfo(this.mefAssemblies, cachedStream).CheckFile(this.resourceManagerTokenCacheImpl, out resourceManagerTokensOffset))
					{
						return null;
					}
				}
				catch (Exception ex2) when (App.<TryCreateExportProviderFactoryCachedCore>g__IsFileIOException|20_0(ex2))
				{
					return null;
				}
				try
				{
					result = new CachedComposition().LoadExportProviderFactoryAsync(cachedStream, resolver, default(CancellationToken)).Result;
				}
				catch (AggregateException ex) when (ex.InnerExceptions.Count == 1 && App.<TryCreateExportProviderFactoryCachedCore>g__IsFileIOException|20_0(ex.InnerExceptions[0]))
				{
					result = null;
				}
			}
			finally
			{
				if (cachedStream != null)
				{
					cachedStream.Dispose();
				}
			}
			return result;
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x0005ACB0 File Offset: 0x00058EB0
		private IExportProviderFactory CreateExportProviderFactorySlow(Resolver resolver)
		{
			DiscoveredParts parts = new AttributedPartDiscoveryV1(resolver).CreatePartsAsync(this.mefAssemblies, null, default(CancellationToken)).Result;
			ComposableCatalog catalog = ComposableCatalog.Create(resolver).AddParts(parts);
			CompositionConfiguration config = CompositionConfiguration.Create(catalog);
			this.writingCachedMefFile = true;
			Task.Run(() => this.SaveMefStateAsync(config)).ContinueWith(delegate(Task t)
			{
				AggregateException exception = t.Exception;
				this.writingCachedMefFile = false;
			}, CancellationToken.None);
			return config.CreateExportProviderFactory();
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x0005AD40 File Offset: 0x00058F40
		private Task SaveMefStateAsync(CompositionConfiguration config)
		{
			App.<SaveMefStateAsync>d__23 <SaveMefStateAsync>d__;
			<SaveMefStateAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SaveMefStateAsync>d__.<>4__this = this;
			<SaveMefStateAsync>d__.config = config;
			<SaveMefStateAsync>d__.<>1__state = -1;
			<SaveMefStateAsync>d__.<>t__builder.Start<App.<SaveMefStateAsync>d__23>(ref <SaveMefStateAsync>d__);
			return <SaveMefStateAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x0005AD8B File Offset: 0x00058F8B
		private void ResourceManagerTokenCacheImpl_TokensUpdated(object sender, EventArgs e)
		{
			this.OnTokensUpdated();
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x0005AD93 File Offset: 0x00058F93
		private void OnTokensUpdated()
		{
			if (this.writingCachedMefFile)
			{
				base.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(this.OnTokensUpdated));
				return;
			}
			this.UpdateResourceManagerTokens();
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x0005ADC0 File Offset: 0x00058FC0
		private void UpdateResourceManagerTokens()
		{
			long tokensOffset = this.resourceManagerTokensOffset;
			if (tokensOffset < 0L)
			{
				return;
			}
			string filename = App.GetCachedCompositionConfigurationFilename();
			if (!File.Exists(filename))
			{
				return;
			}
			bool deleteFile = true;
			try
			{
				using (FileStream cachedStream = File.OpenWrite(filename))
				{
					new CachedMefInfo(this.mefAssemblies, cachedStream).UpdateResourceManagerTokens(tokensOffset, this.resourceManagerTokenCacheImpl);
					deleteFile = false;
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (SecurityException)
			{
			}
			if (deleteFile)
			{
				try
				{
					File.Delete(filename);
				}
				catch
				{
				}
			}
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x0005AE74 File Offset: 0x00059074
		private Assembly[] GetAssemblies()
		{
			this.dotNetAssemblyLoader.AddSearchPath(AppDirectories.BinDirectory);
			List<Assembly> list = new List<Assembly>();
			list.Add(base.GetType().Assembly);
			list.Add(typeof(MetroWindow).Assembly);
			list.Add(typeof(RoslynClassifier).Assembly);
			list.Add(typeof(ConvertTabsToSpaces).Assembly);
			list.Add(typeof(AutoScrollEnabled).Assembly);
			list.Add(typeof(HighlightCurrentLineOption).Assembly);
			list.Add(typeof(Dummy).Assembly);
			list.Add(typeof(Dummy).Assembly);
			list.Add(typeof(Dummy).Assembly);
			foreach (Assembly asm in this.LoadExtensionAssemblies())
			{
				list.Add(asm);
			}
			return list.ToArray();
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x0005AF78 File Offset: 0x00059178
		private Assembly[] LoadExtensionAssemblies()
		{
			string dir = AppDirectories.BinDirectory;
			IEnumerable<string> unsortedFiles = this.GetExtensionFiles(dir);
			if (!string.IsNullOrEmpty(this.args.ExtraExtensionDirectory))
			{
				unsortedFiles = unsortedFiles.Concat(this.GetExtensionFiles(this.args.ExtraExtensionDirectory));
			}
			string[] files = unsortedFiles.OrderBy((string a) => a, StringComparer.OrdinalIgnoreCase).ToArray<string>();
			foreach (string file in files)
			{
				this.dotNetAssemblyLoader.AddSearchPath(Path.GetDirectoryName(file));
			}
			List<Assembly> asms = new List<Assembly>();
			foreach (string file2 in files)
			{
				try
				{
					if (File.Exists(file2))
					{
						if (this.CanLoadExtension(file2))
						{
							Assembly asm = Assembly.LoadFrom(file2);
							if (this.CanLoadExtension(asm))
							{
								asms.Add(asm);
								this.loadedExtensions.Add(new LoadedExtension(asm));
							}
						}
					}
				}
				catch (Exception)
				{
				}
			}
			return asms.ToArray();
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x0005B0A0 File Offset: 0x000592A0
		private IEnumerable<string> GetExtensionFiles(string baseDir)
		{
			foreach (string f in App.GetFiles(baseDir, "*.x.dll"))
			{
				yield return f;
			}
			string[] array = null;
			string extensionsSubDir = Path.Combine(baseDir, "Extensions");
			if (Directory.Exists(extensionsSubDir))
			{
				foreach (string f2 in App.GetFiles(extensionsSubDir, "*.x.dll"))
				{
					yield return f2;
				}
				array = null;
				foreach (string d in App.GetDirectories(extensionsSubDir))
				{
					foreach (string f3 in App.GetFiles(d, "*.x.dll"))
					{
						yield return f3;
					}
					string[] array2 = null;
				}
				array = null;
			}
			yield break;
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x0005B0B0 File Offset: 0x000592B0
		private static string[] GetFiles(string dir, string searchPattern)
		{
			string[] result;
			try
			{
				result = Directory.GetFiles(dir, searchPattern);
			}
			catch
			{
				result = Array.Empty<string>();
			}
			return result;
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x0005B0E4 File Offset: 0x000592E4
		private static string[] GetDirectories(string dir)
		{
			string[] result;
			try
			{
				result = Directory.GetDirectories(dir);
			}
			catch
			{
				result = Array.Empty<string>();
			}
			return result;
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x0005B114 File Offset: 0x00059314
		private bool CanLoadExtension(string file)
		{
			ExtensionConfig config = ExtensionConfigReader.Read(file + ".xml");
			return config.IsSupportedOSversion(Environment.OSVersion.Version) && config.IsSupportedFrameworkVersion(Environment.Version) && config.IsSupportedAppVersion(base.GetType().Assembly.GetName().Version);
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x0005B170 File Offset: 0x00059370
		private bool CanLoadExtension(Assembly asm)
		{
			byte[] ourPublicKeyToken = base.GetType().Assembly.GetName().GetPublicKeyToken();
			Version minimumVersion = new Version(5, 0, 0, 0);
			foreach (AssemblyName a in asm.GetReferencedAssemblies())
			{
				if (App.Equals(ourPublicKeyToken, a.GetPublicKeyToken()) && a.Version < minimumVersion)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x0005B1D8 File Offset: 0x000593D8
		private static bool Equals(byte[] a, byte[] b)
		{
			if (a == null || b == null || a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060016B9 RID: 5817
		[DllImport("user32")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		// Token: 0x060016BA RID: 5818
		[DllImport("user32")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool EnumWindows(App.EnumWindowsProc lpEnumFunc, IntPtr lParam);

		// Token: 0x060016BB RID: 5819
		[DllImport("user32", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

		// Token: 0x060016BC RID: 5820
		[DllImport("user32", CharSet = CharSet.Auto)]
		private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, ref App.COPYDATASTRUCT lParam);

		// Token: 0x060016BD RID: 5821 RVA: 0x0005B20E File Offset: 0x0005940E
		private void SwitchToOtherInstance()
		{
			App.EnumWindows(new App.EnumWindowsProc(this.EnumWindowsHandler), IntPtr.Zero);
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x0005B228 File Offset: 0x00059428
		private unsafe bool EnumWindowsHandler(IntPtr hWnd, IntPtr lParam)
		{
			StringBuilder sb = new StringBuilder(256);
			App.GetWindowText(hWnd, sb, sb.Capacity);
			if (sb.ToString().StartsWith("dnSpy ", StringComparison.Ordinal))
			{
				string[] args = Environment.GetCommandLineArgs();
				args[0] = "dnSpy";
				string msg = string.Join(Environment.NewLine, args);
				App.COPYDATASTRUCT data;
				data.dwData = App.COPYDATASTRUCT_dwData;
				data.cbData = msg.Length * 2;
				void* ptr;
				if (msg == null)
				{
					ptr = null;
				}
				else
				{
					fixed (char* ptr2 = msg.GetPinnableReference())
					{
						ptr = (void*)ptr2;
					}
				}
				void* pmsg = ptr;
				data.lpData = new IntPtr(pmsg);
				if (App.SendMessage(hWnd, 74U, IntPtr.Zero, ref data) == App.COPYDATASTRUCT_result)
				{
					if (this.args.Activate)
					{
						App.SetForegroundWindow(hWnd);
					}
					Environment.Exit(0);
				}
				char* ptr2 = null;
			}
			return true;
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x0005B2F8 File Offset: 0x000594F8
		private unsafe IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			if (msg != 74)
			{
				return IntPtr.Zero;
			}
			App.COPYDATASTRUCT data = *(App.COPYDATASTRUCT*)((void*)lParam);
			if (data.dwData != App.COPYDATASTRUCT_dwData)
			{
				return IntPtr.Zero;
			}
			string[] args = new string((char*)((void*)data.lpData), 0, data.cbData / 2).Split(new string[]
			{
				Environment.NewLine
			}, StringSplitOptions.None);
			if (args[0] != "dnSpy")
			{
				return IntPtr.Zero;
			}
			this.HandleAppArgs(new AppCommandLineArgs(args.Skip(1).ToArray<string>()));
			handled = true;
			return App.COPYDATASTRUCT_result;
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x0005B398 File Offset: 0x00059598
		private void MainWindow_SourceInitialized(object sender, EventArgs e)
		{
			this.appWindow.MainWindow.SourceInitialized -= this.MainWindow_SourceInitialized;
			HwndSource hwndSource = PresentationSource.FromVisual(this.appWindow.MainWindow) as HwndSource;
			if (hwndSource != null)
			{
				hwndSource.AddHook(new HwndSourceHook(this.WndProc));
			}
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x0005B3EC File Offset: 0x000595EC
		private void App_Exit(object sender, ExitEventArgs e)
		{
			ExtensionService extensionService = this.extensionService;
			if (extensionService != null)
			{
				extensionService.OnAppExit();
			}
			IDsLoaderService dsLoaderService = this.dsLoaderService;
			if (dsLoaderService != null)
			{
				dsLoaderService.Save();
			}
			try
			{
				ExportProvider exportProvider = this.exportProvider;
				SettingsService settingsService = (exportProvider != null) ? exportProvider.GetExportedValue<SettingsService>() : null;
				if (settingsService != null)
				{
					new XmlSettingsWriter(settingsService, null).Write();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x0005B458 File Offset: 0x00059658
		private void UIFixes()
		{
			ApplicationCommands.Redo.InputGestures.Add(new KeyGesture(Key.Z, ModifierKeys.Control | ModifierKeys.Shift));
			this.FixEditorContextMenuStyle();
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x0005B478 File Offset: 0x00059678
		private void FixEditorContextMenuStyle()
		{
			Type type = typeof(ContextMenu).Module.GetType("System.Windows.Documents.TextEditorContextMenu+EditorContextMenu", false, false);
			if (type == null)
			{
				return;
			}
			object style = base.Resources["EditorContextMenuStyle"];
			if (style == null)
			{
				return;
			}
			base.Resources.Remove("EditorContextMenuStyle");
			base.Resources.Add(type, style);
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x0005B4D8 File Offset: 0x000596D8
		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);
			this.exportProvider = this.initializeMEFTask.GetAwaiter().GetResult();
			if (this.args.SingleInstance && !this.exportProvider.GetExportedValue<AppSettingsImpl>().AllowMoreThanOneInstance)
			{
				this.SwitchToOtherInstance();
			}
			this.exportProvider.GetExportedValue<CultureService>().Initialize(this.args);
			this.exportProvider.GetExportedValue<IDpiService>();
			DsImageConverter.imageService = this.exportProvider.GetExportedValue<IImageService>();
			this.appWindow = this.exportProvider.GetExportedValue<AppWindow>();
			this.extensionService = this.exportProvider.GetExportedValue<ExtensionService>();
			this.dsLoaderService = this.exportProvider.GetExportedValue<IDsLoaderService>();
			this.extensionService.LoadedExtensions = this.loadedExtensions;
			this.appWindow.CommandLineArgs = this.args;
			Window win = this.appWindow.InitializeMainWindow();
			this.appWindow.MainWindow.SourceInitialized += this.MainWindow_SourceInitialized;
			this.dsLoaderService.OnAppLoaded += this.DsLoaderService_OnAppLoaded;
			this.dsLoaderService.Initialize(this.appWindow, win, this.args);
			this.extensionService.LoadExtensions(base.Resources.MergedDictionaries);
			win.Show();
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x0005B624 File Offset: 0x00059824
		private void DsLoaderService_OnAppLoaded(object sender, EventArgs e)
		{
			this.startupStopwatch.Stop();
			DnSpyEventSource.Log.StartupStop();
			Stopwatch sw = this.startupStopwatch;
			this.startupStopwatch = null;
			if (this.args.ShowStartupTime)
			{
				App.ShowElapsedTime(sw);
			}
			this.dsLoaderService.OnAppLoaded -= this.DsLoaderService_OnAppLoaded;
			this.appWindow.AppLoaded = true;
			this.extensionService.OnAppLoaded();
			this.HandleAppArgs(this.args);
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x0005B6A1 File Offset: 0x000598A1
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void ShowElapsedTime(Stopwatch sw)
		{
			MsgBox.Instance.Show(string.Format("{0} ms, {1} ticks", sw.ElapsedMilliseconds, sw.ElapsedTicks), MsgBoxButton.OK, null);
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x0005B6D0 File Offset: 0x000598D0
		private void HandleAppArgs(IAppCommandLineArgs appArgs)
		{
			if (appArgs.Activate && this.appWindow.MainWindow.WindowState == WindowState.Minimized)
			{
				WindowUtils.SetState(this.appWindow.MainWindow, WindowState.Normal);
			}
			IDecompiler decompiler = this.GetDecompiler(appArgs.Language);
			if (decompiler != null)
			{
				this.exportProvider.GetExportedValue<IDecompilerService>().Decompiler = decompiler;
			}
			if (appArgs.FullScreen != null)
			{
				this.appWindow.MainWindow.IsFullScreen = appArgs.FullScreen.Value;
			}
			if (appArgs.NewTab)
			{
				this.exportProvider.GetExportedValue<IDocumentTabService>().OpenEmptyTab();
			}
			string[] files = appArgs.Filenames.ToArray<string>();
			if (files.Length != 0)
			{
				AssemblyExplorerMostRecentlyUsedList mruList = this.exportProvider.GetExportedValue<AssemblyExplorerMostRecentlyUsedList>();
				OpenDocumentsHelper.OpenDocuments(this.exportProvider.GetExportedValue<IDocumentTabService>().DocumentTreeView, this.appWindow.MainWindow, mruList, files, false);
			}
			if (files.Length != 0)
			{
				Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
				{
					this.HandleAppArgs2(appArgs);
				}));
				return;
			}
			this.HandleAppArgs2(appArgs);
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x0005B810 File Offset: 0x00059A10
		private void HandleAppArgs2(IAppCommandLineArgs appArgs)
		{
			foreach (Lazy<IAppCommandLineArgsHandler> lazy in from a in this.exportProvider.GetExports<IAppCommandLineArgsHandler>()
			orderby a.Value.Order
			select a)
			{
				lazy.Value.OnNewArgs(appArgs);
			}
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x0005B88C File Offset: 0x00059A8C
		private IDecompiler GetDecompiler(string language)
		{
			if (string.IsNullOrEmpty(language))
			{
				return null;
			}
			IDecompilerService decompilerService = this.exportProvider.GetExportedValue<IDecompilerService>();
			Guid guid;
			if (Guid.TryParse(language, out guid))
			{
				IDecompiler lang = decompilerService.Find(guid);
				if (lang != null)
				{
					return lang;
				}
			}
			return decompilerService.AllDecompilers.FirstOrDefault((IDecompiler a) => StringComparer.OrdinalIgnoreCase.Equals(a.UniqueNameUI, language)) ?? decompilerService.AllDecompilers.FirstOrDefault((IDecompiler a) => StringComparer.OrdinalIgnoreCase.Equals(a.GenericNameUI, language));
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x0005B969 File Offset: 0x00059B69
		[CompilerGenerated]
		internal static bool <TryCreateExportProviderFactoryCachedCore>g__IsFileIOException|20_0(Exception ex)
		{
			return ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException;
		}

		// Token: 0x0400086D RID: 2157
		private readonly ResourceManagerTokenCacheImpl resourceManagerTokenCacheImpl;

		// Token: 0x0400086E RID: 2158
		private long resourceManagerTokensOffset;

		// Token: 0x0400086F RID: 2159
		private volatile Assembly[] mefAssemblies;

		// Token: 0x04000870 RID: 2160
		private AppWindow appWindow;

		// Token: 0x04000871 RID: 2161
		private ExtensionService extensionService;

		// Token: 0x04000872 RID: 2162
		private IDsLoaderService dsLoaderService;

		// Token: 0x04000873 RID: 2163
		private readonly List<LoadedExtension> loadedExtensions = new List<LoadedExtension>();

		// Token: 0x04000874 RID: 2164
		private readonly IAppCommandLineArgs args;

		// Token: 0x04000875 RID: 2165
		private ExportProvider exportProvider;

		// Token: 0x04000876 RID: 2166
		private readonly DotNetAssemblyLoader dotNetAssemblyLoader = new DotNetAssemblyLoader(AssemblyLoadContext.Default);

		// Token: 0x04000877 RID: 2167
		private Task<ExportProvider> initializeMEFTask;

		// Token: 0x04000878 RID: 2168
		private Stopwatch startupStopwatch;

		// Token: 0x04000879 RID: 2169
		private bool writingCachedMefFile;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr COPYDATASTRUCT_dwData = new IntPtr(298430802);

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr COPYDATASTRUCT_result = new IntPtr(1633656174);

		// Token: 0x0400087C RID: 2172
		private const string COPYDATASTRUCT_HEADER = "dnSpy";

		// Token: 0x020009D8 RID: 2520
		// (Invoke) Token: 0x06004056 RID: 16470
		[return: MarshalAs(UnmanagedType.Bool)]
		private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

		// Token: 0x020009D9 RID: 2521
		private struct COPYDATASTRUCT
		{
			// Token: 0x04001ACC RID: 6860
			public IntPtr dwData;

			// Token: 0x04001ACD RID: 6861
			public int cbData;

			// Token: 0x04001ACE RID: 6862
			public IntPtr lpData;
		}
	}
}
