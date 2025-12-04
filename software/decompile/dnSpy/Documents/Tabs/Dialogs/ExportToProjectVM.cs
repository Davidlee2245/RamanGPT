using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.MVVM;
using dnSpy.Decompiler.MSBuild;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000660 RID: 1632
	internal sealed class ExportToProjectVM : ViewModelBase
	{
		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x0600313A RID: 12602 RVA: 0x000C723D File Offset: 0x000C543D
		public ICommand PickDestDirCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.PickDestDir();
				}, (object a) => this.CanPickDestDir);
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x0600313B RID: 12603 RVA: 0x000C725C File Offset: 0x000C545C
		public ICommand ExportProjectsCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.ExportProjects();
				}, (object a) => this.CanExportProjects);
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x0600313C RID: 12604 RVA: 0x000C727B File Offset: 0x000C547B
		public ICommand GenerateNewProjectGuidCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.ProjectGuid.Value = new Guid?(Guid.NewGuid());
				}, null);
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x0600313D RID: 12605 RVA: 0x000C728F File Offset: 0x000C548F
		// (set) Token: 0x0600313E RID: 12606 RVA: 0x000C7297 File Offset: 0x000C5497
		public string Directory
		{
			get
			{
				return this.directory;
			}
			set
			{
				if (this.directory != value)
				{
					this.directory = value;
					base.OnPropertyChanged("Directory");
					base.HasErrorUpdated();
				}
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x0600313F RID: 12607 RVA: 0x000C72BF File Offset: 0x000C54BF
		// (set) Token: 0x06003140 RID: 12608 RVA: 0x000C72C7 File Offset: 0x000C54C7
		public string SolutionFilename
		{
			get
			{
				return this.solutionFilename;
			}
			set
			{
				if (this.solutionFilename != value)
				{
					this.solutionFilename = value;
					base.OnPropertyChanged("SolutionFilename");
					base.HasErrorUpdated();
				}
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06003141 RID: 12609 RVA: 0x000C72EF File Offset: 0x000C54EF
		// (set) Token: 0x06003142 RID: 12610 RVA: 0x000C72F7 File Offset: 0x000C54F7
		public bool CreateSolution
		{
			get
			{
				return this.createSolution;
			}
			set
			{
				if (this.createSolution != value)
				{
					this.createSolution = value;
					base.OnPropertyChanged("CreateSolution");
					base.HasErrorUpdated();
				}
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06003143 RID: 12611 RVA: 0x000C731A File Offset: 0x000C551A
		// (set) Token: 0x06003144 RID: 12612 RVA: 0x000C732C File Offset: 0x000C552C
		public ProjectVersion ProjectVersion
		{
			get
			{
				return (ProjectVersion)this.ProjectVersionVM.SelectedItem;
			}
			set
			{
				this.ProjectVersionVM.SelectedItem = value;
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06003145 RID: 12613 RVA: 0x000C733F File Offset: 0x000C553F
		public EnumListVM ProjectVersionVM { get; } = new EnumListVM(EnumVM.Create(typeof(ProjectVersion), Array.Empty<object>()));

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06003146 RID: 12614 RVA: 0x000C7347 File Offset: 0x000C5547
		public ObservableCollection<DecompilerVM> AllDecompilers
		{
			get
			{
				return this.allDecompilers;
			}
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06003147 RID: 12615 RVA: 0x000C734F File Offset: 0x000C554F
		// (set) Token: 0x06003148 RID: 12616 RVA: 0x000C7357 File Offset: 0x000C5557
		public DecompilerVM Decompiler
		{
			get
			{
				return this.decompiler;
			}
			set
			{
				if (this.decompiler != value)
				{
					this.decompiler = value;
					base.OnPropertyChanged("Decompiler");
				}
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06003149 RID: 12617 RVA: 0x000C7374 File Offset: 0x000C5574
		public NullableGuidVM ProjectGuid { get; }

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x0600314A RID: 12618 RVA: 0x000C737C File Offset: 0x000C557C
		// (set) Token: 0x0600314B RID: 12619 RVA: 0x000C7384 File Offset: 0x000C5584
		public bool DontReferenceStdLib
		{
			get
			{
				return this.dontReferenceStdLib;
			}
			set
			{
				if (this.dontReferenceStdLib != value)
				{
					this.dontReferenceStdLib = value;
					base.OnPropertyChanged("DontReferenceStdLib");
				}
			}
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x0600314C RID: 12620 RVA: 0x000C73A1 File Offset: 0x000C55A1
		// (set) Token: 0x0600314D RID: 12621 RVA: 0x000C73A9 File Offset: 0x000C55A9
		public bool UnpackResources
		{
			get
			{
				return this.unpackResources;
			}
			set
			{
				if (this.unpackResources != value)
				{
					this.unpackResources = value;
					base.OnPropertyChanged("UnpackResources");
					base.OnPropertyChanged("CanCreateResX");
					base.OnPropertyChanged("CanDecompileBaml");
				}
			}
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x0600314E RID: 12622 RVA: 0x000C73DC File Offset: 0x000C55DC
		// (set) Token: 0x0600314F RID: 12623 RVA: 0x000C73E4 File Offset: 0x000C55E4
		public bool CreateResX
		{
			get
			{
				return this.createResX;
			}
			set
			{
				if (this.createResX != value)
				{
					this.createResX = value;
					base.OnPropertyChanged("CreateResX");
				}
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06003150 RID: 12624 RVA: 0x000C7401 File Offset: 0x000C5601
		// (set) Token: 0x06003151 RID: 12625 RVA: 0x000C7409 File Offset: 0x000C5609
		public bool DecompileXaml
		{
			get
			{
				return this.decompileXaml;
			}
			set
			{
				if (this.decompileXaml != value)
				{
					this.decompileXaml = value;
					base.OnPropertyChanged("DecompileXaml");
				}
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06003152 RID: 12626 RVA: 0x000C7426 File Offset: 0x000C5626
		// (set) Token: 0x06003153 RID: 12627 RVA: 0x000C742E File Offset: 0x000C562E
		public bool OpenProject
		{
			get
			{
				return this.openProject;
			}
			set
			{
				if (this.openProject != value)
				{
					this.openProject = value;
					base.OnPropertyChanged("OpenProject");
				}
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06003154 RID: 12628 RVA: 0x000C744B File Offset: 0x000C564B
		public bool CanDecompileBaml
		{
			get
			{
				return this.UnpackResources && this.canDecompileBaml;
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06003155 RID: 12629 RVA: 0x000C745D File Offset: 0x000C565D
		public bool CanCreateResX
		{
			get
			{
				return this.UnpackResources && this.TheState == ExportToProjectVM.State.Editing && false;
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06003156 RID: 12630 RVA: 0x000C7472 File Offset: 0x000C5672
		// (set) Token: 0x06003157 RID: 12631 RVA: 0x000C747A File Offset: 0x000C567A
		public string FilesToExportMessage
		{
			get
			{
				return this.filesToExportMessage;
			}
			set
			{
				if (this.filesToExportMessage != value)
				{
					this.filesToExportMessage = value;
					base.OnPropertyChanged("FilesToExportMessage");
				}
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06003158 RID: 12632 RVA: 0x000C749C File Offset: 0x000C569C
		// (set) Token: 0x06003159 RID: 12633 RVA: 0x000C74A4 File Offset: 0x000C56A4
		public bool IsIndeterminate
		{
			get
			{
				return this.isIndeterminate;
			}
			set
			{
				if (this.isIndeterminate != value)
				{
					this.isIndeterminate = value;
					base.OnPropertyChanged("IsIndeterminate");
				}
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x0600315A RID: 12634 RVA: 0x000C74C1 File Offset: 0x000C56C1
		// (set) Token: 0x0600315B RID: 12635 RVA: 0x000C74C9 File Offset: 0x000C56C9
		public double ProgressMinimum
		{
			get
			{
				return this.progressMinimum;
			}
			set
			{
				if (this.progressMinimum != value)
				{
					this.progressMinimum = value;
					base.OnPropertyChanged("ProgressMinimum");
				}
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x0600315C RID: 12636 RVA: 0x000C74E6 File Offset: 0x000C56E6
		// (set) Token: 0x0600315D RID: 12637 RVA: 0x000C74EE File Offset: 0x000C56EE
		public double ProgressMaximum
		{
			get
			{
				return this.progressMaximum;
			}
			set
			{
				if (this.progressMaximum != value)
				{
					this.progressMaximum = value;
					base.OnPropertyChanged("ProgressMaximum");
				}
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x0600315E RID: 12638 RVA: 0x000C750B File Offset: 0x000C570B
		// (set) Token: 0x0600315F RID: 12639 RVA: 0x000C7513 File Offset: 0x000C5713
		public double TotalProgress
		{
			get
			{
				return this.totalProgress;
			}
			set
			{
				if (this.totalProgress != value)
				{
					this.totalProgress = value;
					base.OnPropertyChanged("TotalProgress");
				}
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06003160 RID: 12640 RVA: 0x000C7530 File Offset: 0x000C5730
		// (set) Token: 0x06003161 RID: 12641 RVA: 0x000C7538 File Offset: 0x000C5738
		private ExportToProjectVM.State TheState
		{
			get
			{
				return this.state;
			}
			set
			{
				if (this.state != value)
				{
					this.state = value;
					base.OnPropertyChanged("CanEditSettings");
					base.OnPropertyChanged("IsComplete");
					base.OnPropertyChanged("IsNotComplete");
					base.OnPropertyChanged("IsExporting");
					base.OnPropertyChanged("CanCreateResX");
				}
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06003162 RID: 12642 RVA: 0x000C758C File Offset: 0x000C578C
		public bool IsComplete
		{
			get
			{
				return this.TheState == ExportToProjectVM.State.Complete;
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06003163 RID: 12643 RVA: 0x000C7597 File Offset: 0x000C5797
		public bool IsNotComplete
		{
			get
			{
				return !this.IsComplete;
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06003164 RID: 12644 RVA: 0x000C75A2 File Offset: 0x000C57A2
		public bool IsExporting
		{
			get
			{
				return this.TheState == ExportToProjectVM.State.Exporting;
			}
		}

		// Token: 0x06003165 RID: 12645 RVA: 0x000C75B0 File Offset: 0x000C57B0
		public ExportToProjectVM(IPickDirectory pickDirectory, IDecompilerService decompilerService, IExportTask exportTask, bool canDecompileBaml)
		{
			this.pickDirectory = pickDirectory;
			this.exportTask = exportTask;
			this.canDecompileBaml = canDecompileBaml;
			this.unpackResources = true;
			this.createResX = true;
			this.decompileXaml = canDecompileBaml;
			this.createSolution = true;
			this.ProjectVersionVM.SelectedItem = ProjectVersion.VS2010;
			this.allDecompilers = new ObservableCollection<DecompilerVM>(from a in decompilerService.AllDecompilers
			where a.ProjectFileExtension != null
			select new DecompilerVM(a));
			this.decompiler = this.allDecompilers.First<DecompilerVM>();
			this.isIndeterminate = false;
			this.ProjectGuid = new NullableGuidVM(new Guid?(Guid.NewGuid()), delegate(DataFieldVM a)
			{
				base.HasErrorUpdated();
			});
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06003166 RID: 12646 RVA: 0x000C76C3 File Offset: 0x000C58C3
		private bool CanPickDestDir
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003167 RID: 12647 RVA: 0x000C76C8 File Offset: 0x000C58C8
		private void PickDestDir()
		{
			string newDir = this.pickDirectory.GetDirectory(this.Directory);
			if (newDir != null)
			{
				this.Directory = newDir;
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06003168 RID: 12648 RVA: 0x000C76F1 File Offset: 0x000C58F1
		private bool CanExportProjects
		{
			get
			{
				return this.TheState == ExportToProjectVM.State.Editing && !this.HasError;
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06003169 RID: 12649 RVA: 0x000C7706 File Offset: 0x000C5906
		public bool CanEditSettings
		{
			get
			{
				return this.TheState == ExportToProjectVM.State.Editing;
			}
		}

		// Token: 0x0600316A RID: 12650 RVA: 0x000C7711 File Offset: 0x000C5911
		private void ExportProjects()
		{
			this.TheState = ExportToProjectVM.State.Exporting;
			this.exportTask.Execute(this);
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x000C7726 File Offset: 0x000C5926
		public void Cancel()
		{
			this.exportTask.Cancel(this);
		}

		// Token: 0x0600316C RID: 12652 RVA: 0x000C7734 File Offset: 0x000C5934
		public void OnExportComplete()
		{
			this.TheState = ExportToProjectVM.State.Complete;
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x000C7740 File Offset: 0x000C5940
		public void AddError(string msg)
		{
			this.ExportErrors = true;
			if (this.errorLog.Length < 8192)
			{
				string newValue = this.ErrorLog + msg + Environment.NewLine;
				if (newValue.Length > 8192)
				{
					newValue = newValue.Substring(0, 8192) + "[...]";
				}
				this.ErrorLog = newValue;
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x0600316E RID: 12654 RVA: 0x000C77A3 File Offset: 0x000C59A3
		// (set) Token: 0x0600316F RID: 12655 RVA: 0x000C77AB File Offset: 0x000C59AB
		public string ErrorLog
		{
			get
			{
				return this.errorLog;
			}
			set
			{
				if (this.errorLog != value)
				{
					this.errorLog = value;
					base.OnPropertyChanged("ErrorLog");
				}
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06003170 RID: 12656 RVA: 0x000C77CD File Offset: 0x000C59CD
		// (set) Token: 0x06003171 RID: 12657 RVA: 0x000C77D5 File Offset: 0x000C59D5
		public bool ExportErrors
		{
			get
			{
				return this.exportErrors;
			}
			set
			{
				if (this.exportErrors != value)
				{
					this.exportErrors = value;
					base.OnPropertyChanged("ExportErrors");
					base.OnPropertyChanged("NoExportErrors");
				}
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06003172 RID: 12658 RVA: 0x000C77FD File Offset: 0x000C59FD
		public bool NoExportErrors
		{
			get
			{
				return !this.exportErrors;
			}
		}

		// Token: 0x06003173 RID: 12659 RVA: 0x000C7808 File Offset: 0x000C5A08
		protected override string Verify(string columnName)
		{
			if (columnName == "Directory")
			{
				if (string.IsNullOrWhiteSpace(this.Directory))
				{
					return dnSpy_Resources.Error_MissingDestinationFolder;
				}
				if (File.Exists(this.Directory))
				{
					return dnSpy_Resources.Error_FileAlreadyExists;
				}
				return string.Empty;
			}
			else
			{
				if (!this.CreateSolution || !(columnName == "SolutionFilename"))
				{
					return string.Empty;
				}
				if (string.IsNullOrWhiteSpace(this.SolutionFilename))
				{
					return dnSpy_Resources.Error_MissingFilename;
				}
				return string.Empty;
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06003174 RID: 12660 RVA: 0x000C7881 File Offset: 0x000C5A81
		public override bool HasError
		{
			get
			{
				return !string.IsNullOrEmpty(this.Verify("Directory")) || !string.IsNullOrEmpty(this.Verify("SolutionFilename")) || this.ProjectGuid.HasError;
			}
		}

		// Token: 0x040012E4 RID: 4836
		private string directory;

		// Token: 0x040012E5 RID: 4837
		private string solutionFilename;

		// Token: 0x040012E6 RID: 4838
		private bool createSolution;

		// Token: 0x040012E8 RID: 4840
		private readonly ObservableCollection<DecompilerVM> allDecompilers;

		// Token: 0x040012E9 RID: 4841
		private DecompilerVM decompiler;

		// Token: 0x040012EB RID: 4843
		private bool dontReferenceStdLib;

		// Token: 0x040012EC RID: 4844
		private bool unpackResources;

		// Token: 0x040012ED RID: 4845
		private bool createResX;

		// Token: 0x040012EE RID: 4846
		private bool decompileXaml;

		// Token: 0x040012EF RID: 4847
		private bool openProject;

		// Token: 0x040012F0 RID: 4848
		private readonly bool canDecompileBaml;

		// Token: 0x040012F1 RID: 4849
		private string filesToExportMessage;

		// Token: 0x040012F2 RID: 4850
		private bool isIndeterminate;

		// Token: 0x040012F3 RID: 4851
		private double progressMinimum;

		// Token: 0x040012F4 RID: 4852
		private double progressMaximum;

		// Token: 0x040012F5 RID: 4853
		private double totalProgress;

		// Token: 0x040012F6 RID: 4854
		private ExportToProjectVM.State state;

		// Token: 0x040012F7 RID: 4855
		private readonly IPickDirectory pickDirectory;

		// Token: 0x040012F8 RID: 4856
		private readonly IExportTask exportTask;

		// Token: 0x040012F9 RID: 4857
		private string errorLog = string.Empty;

		// Token: 0x040012FA RID: 4858
		private bool exportErrors;

		// Token: 0x02000BE7 RID: 3047
		private enum State
		{
			// Token: 0x040022A1 RID: 8865
			Editing,
			// Token: 0x040022A2 RID: 8866
			Exporting,
			// Token: 0x040022A3 RID: 8867
			Complete
		}
	}
}
