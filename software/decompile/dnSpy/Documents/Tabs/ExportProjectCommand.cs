using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using dnlib.DotNet;
using dnlib.PE;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.ETW;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.TreeView;
using dnSpy.Decompiler.MSBuild;
using dnSpy.Documents.Tabs.Dialogs;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005A9 RID: 1449
	[ExportMenuItem(OwnerGuid = "DC3B8109-21BB-40E8-9999-FC6526C3DD15", Header = "res:ExportToProjectCommand", Icon = "img:dnSpy.Images,Solution", Group = "0,557C4B2D-5966-41AF-BFCA-D0A36DB5D6D8", Order = 0.0)]
	internal sealed class ExportProjectCommand : MenuItemBase
	{
		// Token: 0x06002D83 RID: 11651 RVA: 0x000B9AAC File Offset: 0x000B7CAC
		[ImportingConstructor]
		private ExportProjectCommand(IAppWindow appWindow, IDocumentTreeView documentTreeView, IDecompilerService decompilerService, IDocumentTreeViewSettings documentTreeViewSettings, IExportToProjectSettings exportToProjectSettings, [ImportMany] IEnumerable<Lazy<IBamlDecompiler>> bamlDecompilers, [ImportMany] IEnumerable<Lazy<IXamlOutputOptionsProvider>> xamlOutputOptionsProviders)
		{
			this.appWindow = appWindow;
			this.documentTreeView = documentTreeView;
			this.decompilerService = decompilerService;
			this.documentTreeViewSettings = documentTreeViewSettings;
			this.exportToProjectSettings = exportToProjectSettings;
			this.bamlDecompiler = bamlDecompilers.FirstOrDefault<Lazy<IBamlDecompiler>>();
			this.xamlOutputOptionsProvider = xamlOutputOptionsProviders.FirstOrDefault<Lazy<IXamlOutputOptionsProvider>>();
		}

		// Token: 0x06002D84 RID: 11652 RVA: 0x000B9AFE File Offset: 0x000B7CFE
		public override bool IsEnabled(IMenuItemContext context)
		{
			if (this.GetModules().Length != 0)
			{
				return this.decompilerService.AllDecompilers.Any((IDecompiler a) => a.ProjectFileExtension != null);
			}
			return false;
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x000B9B3C File Offset: 0x000B7D3C
		public override void Execute(IMenuItemContext context)
		{
			ModuleDef[] modules = this.GetModules();
			if (modules.Length == 0)
			{
				return;
			}
			IDecompiler decompiler = this.decompilerService.Decompiler;
			if (decompiler.ProjectFileExtension == null)
			{
				decompiler = this.decompilerService.AllDecompilers.FirstOrDefault((IDecompiler a) => a.ProjectFileExtension != null);
				if (decompiler == null)
				{
					return;
				}
			}
			ExportProjectCommand.ExportTask task = new ExportProjectCommand.ExportTask(this, modules);
			ExportToProjectVM vm = new ExportToProjectVM(new PickDirectory(), this.decompilerService, task, this.bamlDecompiler != null);
			task.vm = vm;
			vm.ProjectVersion = this.exportToProjectSettings.ProjectVersion;
			vm.CreateResX = this.documentTreeViewSettings.DeserializeResources;
			vm.DontReferenceStdLib = modules.Any((ModuleDef a) => a.Assembly.IsCorLib());
			vm.Decompiler = vm.AllDecompilers.First((DecompilerVM a) => a.Decompiler == decompiler);
			vm.SolutionFilename = ExportProjectCommand.GetSolutionFilename(modules);
			vm.FilesToExportMessage = ExportProjectCommand.CreateFilesToExportMessage(modules);
			ExportToProjectDlg win = new ExportToProjectDlg();
			task.dlg = win;
			win.DataContext = vm;
			win.Owner = this.appWindow.MainWindow;
			using (this.documentTreeView.DocumentService.DisableAssemblyLoad())
			{
				win.ShowDialog();
			}
			if (vm.IsComplete)
			{
				this.exportToProjectSettings.ProjectVersion = vm.ProjectVersion;
			}
			task.Dispose();
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x000B9CE4 File Offset: 0x000B7EE4
		private static string CreateFilesToExportMessage(ModuleDef[] modules)
		{
			if (modules.Length == 1)
			{
				return dnSpy_Resources.ExportToProject_ExportFileMessage;
			}
			return string.Format(dnSpy_Resources.ExportToProject_ExportNFilesMessage, modules.Length);
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x000B9D04 File Offset: 0x000B7F04
		private static string GetSolutionFilename(IEnumerable<ModuleDef> modules)
		{
			foreach (ModuleDef e in modules.OrderBy(delegate(ModuleDef a)
			{
				if ((a.Characteristics & Characteristics.Dll) != ~(Characteristics.RelocsStripped | Characteristics.ExecutableImage | Characteristics.LineNumsStripped | Characteristics.LocalSymsStripped | Characteristics.AggressiveWsTrim | Characteristics.LargeAddressAware | Characteristics.Reserved1 | Characteristics.BytesReversedLo | Characteristics.Bit32Machine | Characteristics.DebugStripped | Characteristics.RemovableRunFromSwap | Characteristics.NetRunFromSwap | Characteristics.System | Characteristics.Dll | Characteristics.UpSystemOnly | Characteristics.BytesReversedHi))
				{
					return 1;
				}
				return 0;
			}))
			{
				string name = (e.IsManifestModule && e.Assembly != null) ? ExportProjectCommand.GetSolutionName(e.Assembly.Name) : ExportProjectCommand.GetSolutionName(e.Name);
				if (!string.IsNullOrWhiteSpace(name))
				{
					return name;
				}
			}
			return ExportProjectCommand.GetSolutionName("solution");
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x000B9DBC File Offset: 0x000B7FBC
		private static string GetSolutionName(string name)
		{
			if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
			{
				name = name.Substring(0, name.Length - 4);
			}
			else if (name.EndsWith(".netmodule", StringComparison.OrdinalIgnoreCase))
			{
				name = name.Substring(0, name.Length - 10);
			}
			if (!string.IsNullOrWhiteSpace(name))
			{
				return name + ".sln";
			}
			return null;
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x000B9E30 File Offset: 0x000B8030
		private ModuleDef[] GetModules()
		{
			HashSet<ModuleDef> hashSet = new HashSet<ModuleDef>();
			TreeNodeData[] topLevelSelection = this.documentTreeView.TreeView.TopLevelSelection;
			int j = 0;
			while (j < topLevelSelection.Length)
			{
				TreeNodeData i = topLevelSelection[j];
				AssemblyDocumentNode asmNode = i.GetAssemblyNode();
				if (asmNode != null)
				{
					asmNode.TreeNode.EnsureChildrenLoaded();
					using (IEnumerator<ModuleDocumentNode> enumerator = asmNode.TreeNode.DataChildren.OfType<ModuleDocumentNode>().GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							ModuleDocumentNode c = enumerator.Current;
							hashSet.Add(c.Document.ModuleDef);
						}
						goto IL_A6;
					}
					goto IL_87;
				}
				goto IL_87;
				IL_A6:
				j++;
				continue;
				IL_87:
				ModuleDocumentNode modNode = i.GetModuleNode();
				if (modNode != null)
				{
					hashSet.Add(modNode.Document.ModuleDef);
					goto IL_A6;
				}
				goto IL_A6;
			}
			hashSet.Remove(null);
			return hashSet.ToArray<ModuleDef>();
		}

		// Token: 0x0400118B RID: 4491
		private readonly IAppWindow appWindow;

		// Token: 0x0400118C RID: 4492
		private readonly IDocumentTreeView documentTreeView;

		// Token: 0x0400118D RID: 4493
		private readonly IDecompilerService decompilerService;

		// Token: 0x0400118E RID: 4494
		private readonly IDocumentTreeViewSettings documentTreeViewSettings;

		// Token: 0x0400118F RID: 4495
		private readonly IExportToProjectSettings exportToProjectSettings;

		// Token: 0x04001190 RID: 4496
		private readonly Lazy<IBamlDecompiler> bamlDecompiler;

		// Token: 0x04001191 RID: 4497
		private readonly Lazy<IXamlOutputOptionsProvider> xamlOutputOptionsProvider;

		// Token: 0x02000B7B RID: 2939
		private sealed class ExportTask : IExportTask, IMSBuildProjectWriterLogger, IMSBuildProgressListener
		{
			// Token: 0x06004864 RID: 18532 RVA: 0x0010A054 File Offset: 0x00108254
			public ExportTask(ExportProjectCommand owner, ModuleDef[] modules)
			{
				this.owner = owner;
				this.modules = modules;
				this.cancellationTokenSource = new CancellationTokenSource();
				this.cancellationToken = this.cancellationTokenSource.Token;
				this.dispatcher = Dispatcher.CurrentDispatcher;
				if (owner.bamlDecompiler != null)
				{
					this.bamlDecompiler = owner.bamlDecompiler.Value;
					Lazy<IXamlOutputOptionsProvider> lazy = owner.xamlOutputOptionsProvider;
					this.xamlOutputOptionsProvider = ((lazy != null) ? lazy.Value : null);
				}
			}

			// Token: 0x06004865 RID: 18533 RVA: 0x0010A0E3 File Offset: 0x001082E3
			public void Dispose()
			{
				if (this.disposed)
				{
					return;
				}
				this.disposed = true;
				this.cancellationTokenSource.Cancel();
				this.cancellationTokenSource.Dispose();
			}

			// Token: 0x06004866 RID: 18534 RVA: 0x0010A10B File Offset: 0x0010830B
			public void Cancel(ExportToProjectVM vm)
			{
				this.cancellationTokenSource.Cancel();
				this.dlg.Close();
			}

			// Token: 0x06004867 RID: 18535 RVA: 0x0010A124 File Offset: 0x00108324
			public void Execute(ExportToProjectVM vm)
			{
				ExportProjectCommand.ExportTask.<>c__DisplayClass13_0 CS$<>8__locals1 = new ExportProjectCommand.ExportTask.<>c__DisplayClass13_0();
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.vm = vm;
				CS$<>8__locals1.vm.ProgressMinimum = 0.0;
				CS$<>8__locals1.vm.ProgressMaximum = 1.0;
				CS$<>8__locals1.vm.TotalProgress = 0.0;
				CS$<>8__locals1.vm.IsIndeterminate = false;
				DnSpyEventSource.Log.ExportToProjectStart();
				Task.Factory.StartNew(delegate()
				{
					DecompilationContext decompilationContext2 = new DecompilationContext();
					decompilationContext2.CancellationToken = CS$<>8__locals1.<>4__this.cancellationToken;
					Func<IDisposable> getDisableAssemblyLoad;
					if ((getDisableAssemblyLoad = CS$<>8__locals1.<>9__2) == null)
					{
						getDisableAssemblyLoad = (CS$<>8__locals1.<>9__2 = (() => CS$<>8__locals1.<>4__this.owner.documentTreeView.DocumentService.DisableAssemblyLoad()));
					}
					decompilationContext2.GetDisableAssemblyLoad = getDisableAssemblyLoad;
					decompilationContext2.AsyncMethodBodyDecompilation = false;
					DecompilationContext decompilationContext = decompilationContext2;
					ProjectCreatorOptions options = new ProjectCreatorOptions(CS$<>8__locals1.vm.Directory, CS$<>8__locals1.<>4__this.cancellationToken);
					options.ProjectVersion = CS$<>8__locals1.vm.ProjectVersion;
					if (CS$<>8__locals1.vm.CreateSolution)
					{
						options.SolutionFilename = CS$<>8__locals1.vm.SolutionFilename;
					}
					options.Logger = CS$<>8__locals1.<>4__this;
					options.ProgressListener = CS$<>8__locals1.<>4__this;
					bool hasProjectGuid = CS$<>8__locals1.vm.ProjectGuid.Value != null;
					string guidFormat = null;
					int guidNum = 0;
					if (hasProjectGuid)
					{
						string text = CS$<>8__locals1.vm.ProjectGuid.Value.ToString();
						guidNum = int.Parse(text.Substring(28, 8), NumberStyles.HexNumber);
						guidFormat = text.Substring(0, 28) + "{0:X8}";
					}
					foreach (ModuleDef module in CS$<>8__locals1.<>4__this.modules.OrderBy((ModuleDef a) => a.Location, StringComparer.InvariantCultureIgnoreCase))
					{
						ProjectModuleOptions projOpts = new ProjectModuleOptions(module, CS$<>8__locals1.vm.Decompiler.Decompiler, decompilationContext)
						{
							DontReferenceStdLib = CS$<>8__locals1.vm.DontReferenceStdLib,
							UnpackResources = CS$<>8__locals1.vm.UnpackResources,
							CreateResX = CS$<>8__locals1.vm.CreateResX,
							DecompileXaml = CS$<>8__locals1.vm.DecompileXaml,
							ProjectGuid = (hasProjectGuid ? new Guid(string.Format(guidFormat, guidNum++)) : Guid.NewGuid())
						};
						if (CS$<>8__locals1.<>4__this.bamlDecompiler != null)
						{
							ExportProjectCommand.ExportTask.<>c__DisplayClass13_1 CS$<>8__locals2 = new ExportProjectCommand.ExportTask.<>c__DisplayClass13_1();
							CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
							CS$<>8__locals2.o = BamlDecompilerOptions.Create(CS$<>8__locals1.vm.Decompiler.Decompiler);
							ExportProjectCommand.ExportTask.<>c__DisplayClass13_1 CS$<>8__locals3 = CS$<>8__locals2;
							IXamlOutputOptionsProvider xamlOutputOptionsProvider = CS$<>8__locals1.<>4__this.xamlOutputOptionsProvider;
							CS$<>8__locals3.outputOptions = (((xamlOutputOptionsProvider != null) ? xamlOutputOptionsProvider.Default : null) ?? new XamlOutputOptions());
							projOpts.DecompileBaml = ((ModuleDef a, byte[] b, CancellationToken c, Stream d) => CS$<>8__locals2.CS$<>8__locals1.<>4__this.bamlDecompiler.Decompile(a, b, c, CS$<>8__locals2.o, d, CS$<>8__locals2.outputOptions));
						}
						options.ProjectModules.Add(projOpts);
					}
					MSBuildProjectCreator creator = new MSBuildProjectCreator(options);
					creator.Create();
					if (CS$<>8__locals1.vm.CreateSolution)
					{
						CS$<>8__locals1.<>4__this.fileToOpen = creator.SolutionFilename;
						return;
					}
					CS$<>8__locals1.<>4__this.fileToOpen = creator.ProjectFilenames.FirstOrDefault<string>();
				}, this.cancellationToken).ContinueWith(delegate(Task t)
				{
					DnSpyEventSource.Log.ExportToProjectStop();
					AggregateException ex = t.Exception;
					if (ex != null)
					{
						CS$<>8__locals1.<>4__this.Error(string.Format(dnSpy_Resources.ErrorExceptionOccurred, ex));
					}
					CS$<>8__locals1.<>4__this.EmtpyErrorList();
					CS$<>8__locals1.vm.OnExportComplete();
					if (!CS$<>8__locals1.vm.ExportErrors)
					{
						CS$<>8__locals1.<>4__this.dlg.Close();
						if (CS$<>8__locals1.vm.OpenProject)
						{
							CS$<>8__locals1.<>4__this.OpenProject();
						}
					}
				}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.FromCurrentSynchronizationContext());
			}

			// Token: 0x06004868 RID: 18536 RVA: 0x0010A1D0 File Offset: 0x001083D0
			private void OpenProject()
			{
				if (!File.Exists(this.fileToOpen))
				{
					return;
				}
				try
				{
					Process.Start(new ProcessStartInfo(this.fileToOpen)
					{
						UseShellExecute = true
					});
				}
				catch
				{
				}
			}

			// Token: 0x06004869 RID: 18537 RVA: 0x0010A21C File Offset: 0x0010841C
			public void Error(string message)
			{
				List<string> obj = this.errorList;
				bool start;
				lock (obj)
				{
					this.errorList.Add(message);
					start = (this.errorList.Count == 1);
				}
				if (start)
				{
					this.dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(this.EmtpyErrorList));
				}
			}

			// Token: 0x0600486A RID: 18538 RVA: 0x0010A290 File Offset: 0x00108490
			private void EmtpyErrorList()
			{
				List<string> list = new List<string>();
				List<string> obj = this.errorList;
				lock (obj)
				{
					list.AddRange(this.errorList);
					this.errorList.Clear();
				}
				if (list.Count > 0)
				{
					this.vm.AddError(string.Join(Environment.NewLine, list.ToArray()));
				}
			}

			// Token: 0x0600486B RID: 18539 RVA: 0x0010A30C File Offset: 0x0010850C
			void IMSBuildProgressListener.SetMaxProgress(int maxProgress)
			{
				this.dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(delegate()
				{
					this.vm.ProgressMinimum = 0.0;
					this.vm.ProgressMaximum = (double)maxProgress;
					this.vm.IsIndeterminate = false;
				}));
			}

			// Token: 0x0600486C RID: 18540 RVA: 0x0010A348 File Offset: 0x00108548
			void IMSBuildProgressListener.SetProgress(int progress)
			{
				object obj = this.newProgressLock;
				bool start;
				lock (obj)
				{
					int? num = this.newProgress;
					start = (num == null);
					num = this.newProgress;
					if (num == null || progress > this.newProgress.Value)
					{
						this.newProgress = new int?(progress);
					}
				}
				if (start)
				{
					this.dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
					{
						object obj2 = this.newProgressLock;
						int? newValue;
						lock (obj2)
						{
							newValue = this.newProgress;
							this.newProgress = null;
						}
						if (newValue != null)
						{
							this.vm.TotalProgress = (double)newValue.Value;
						}
					}));
				}
			}

			// Token: 0x04002119 RID: 8473
			private readonly ExportProjectCommand owner;

			// Token: 0x0400211A RID: 8474
			private readonly ModuleDef[] modules;

			// Token: 0x0400211B RID: 8475
			private readonly CancellationTokenSource cancellationTokenSource;

			// Token: 0x0400211C RID: 8476
			private readonly CancellationToken cancellationToken;

			// Token: 0x0400211D RID: 8477
			private readonly Dispatcher dispatcher;

			// Token: 0x0400211E RID: 8478
			private readonly IBamlDecompiler bamlDecompiler;

			// Token: 0x0400211F RID: 8479
			private readonly IXamlOutputOptionsProvider xamlOutputOptionsProvider;

			// Token: 0x04002120 RID: 8480
			internal ExportToProjectDlg dlg;

			// Token: 0x04002121 RID: 8481
			internal ExportToProjectVM vm;

			// Token: 0x04002122 RID: 8482
			private bool disposed;

			// Token: 0x04002123 RID: 8483
			private string fileToOpen;

			// Token: 0x04002124 RID: 8484
			private readonly List<string> errorList = new List<string>();

			// Token: 0x04002125 RID: 8485
			private readonly object newProgressLock = new object();

			// Token: 0x04002126 RID: 8486
			private int? newProgress;
		}
	}
}
