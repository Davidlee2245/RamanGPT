using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Output;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Utilities;
using dnSpy.Output.Settings;
using dnSpy.Properties;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Output
{
	// Token: 0x0200024B RID: 587
	[Export(typeof(IOutputServiceInternal))]
	[Export(typeof(IOutputService))]
	internal sealed class OutputService : ViewModelBase, IOutputServiceInternal, IOutputService
	{
		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x000581E6 File Offset: 0x000563E6
		public ICommand ClearAllCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.ClearAll();
				}, (object a) => this.CanClearAll);
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x00058205 File Offset: 0x00056405
		public ICommand SaveCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.SaveText();
				}, (object a) => this.CanSaveText);
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x00058224 File Offset: 0x00056424
		public string ClearAllToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Output_ClearAll_ToolTip, dnSpy_Resources.ShortCutKeyCtrlL);
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x00058235 File Offset: 0x00056435
		public string SaveToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Output_Save_ToolTip, dnSpy_Resources.ShortCutKeyCtrlS);
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x00058246 File Offset: 0x00056446
		public string WordWrapToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Output_WordWrap_ToolTip, dnSpy_Resources.ShortCutKeyCtrlECtrlW);
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x060015E6 RID: 5606 RVA: 0x00058257 File Offset: 0x00056457
		// (set) Token: 0x060015E7 RID: 5607 RVA: 0x0005826E File Offset: 0x0005646E
		public bool WordWrap
		{
			get
			{
				return (this.outputWindowOptionsService.Default.WordWrapStyle & WordWrapStyles.WordWrap) > WordWrapStyles.None;
			}
			set
			{
				if (this.WordWrap != value)
				{
					if (value)
					{
						this.outputWindowOptionsService.Default.WordWrapStyle |= WordWrapStyles.WordWrap;
						return;
					}
					this.outputWindowOptionsService.Default.WordWrapStyle &= ~WordWrapStyles.WordWrap;
				}
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x060015E8 RID: 5608 RVA: 0x000582AE File Offset: 0x000564AE
		// (set) Token: 0x060015E9 RID: 5609 RVA: 0x000582C0 File Offset: 0x000564C0
		public bool ShowLineNumbers
		{
			get
			{
				return this.outputWindowOptionsService.Default.LineNumberMargin;
			}
			set
			{
				this.outputWindowOptionsService.Default.LineNumberMargin = value;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x060015EA RID: 5610 RVA: 0x000582D3 File Offset: 0x000564D3
		// (set) Token: 0x060015EB RID: 5611 RVA: 0x000582E5 File Offset: 0x000564E5
		public bool ShowTimestamps
		{
			get
			{
				return this.outputWindowOptionsService.Default.ShowTimestamps;
			}
			set
			{
				this.outputWindowOptionsService.Default.ShowTimestamps = value;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x000582F8 File Offset: 0x000564F8
		public object TextEditorUIObject
		{
			get
			{
				OutputBufferVM outputBufferVM = this.SelectedOutputBufferVM;
				if (outputBufferVM == null)
				{
					return null;
				}
				return outputBufferVM.TextEditorUIObject;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x0005830B File Offset: 0x0005650B
		public IInputElement FocusedElement
		{
			get
			{
				OutputBufferVM outputBufferVM = this.SelectedOutputBufferVM;
				if (outputBufferVM == null)
				{
					return null;
				}
				return outputBufferVM.FocusedElement;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x0005831E File Offset: 0x0005651E
		public bool HasOutputWindows
		{
			get
			{
				return this.SelectedOutputBufferVM != null;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x00058329 File Offset: 0x00056529
		public double ZoomLevel
		{
			get
			{
				OutputBufferVM outputBufferVM = this.SelectedOutputBufferVM;
				if (outputBufferVM == null)
				{
					return 100.0;
				}
				return outputBufferVM.ZoomLevel;
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x00058344 File Offset: 0x00056544
		// (set) Token: 0x060015F1 RID: 5617 RVA: 0x0005834C File Offset: 0x0005654C
		public OutputBufferVM SelectedOutputBufferVM
		{
			get
			{
				return this.selectedOutputBufferVM;
			}
			set
			{
				if (this.selectedOutputBufferVM != value)
				{
					this.selectedOutputBufferVM = value;
					this.outputServiceSettingsImpl.SelectedGuid = ((value != null) ? value.Guid : Guid.Empty);
					base.OnPropertyChanged("SelectedOutputBufferVM");
					base.OnPropertyChanged("TextEditorUIObject");
					base.OnPropertyChanged("FocusedElement");
					base.OnPropertyChanged("HasOutputWindows");
				}
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060015F2 RID: 5618 RVA: 0x000583B0 File Offset: 0x000565B0
		public ObservableCollection<OutputBufferVM> OutputBuffers
		{
			get
			{
				return this.outputBuffers;
			}
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x000583B8 File Offset: 0x000565B8
		[ImportingConstructor]
		private OutputService(IOutputWindowOptionsService outputWindowOptionsService, IEditorOperationsFactoryService editorOperationsFactoryService, ILogEditorProvider logEditorProvider, OutputServiceSettingsImpl outputServiceSettingsImpl, IPickSaveFilename pickSaveFilename, IMenuService menuService, [ImportMany] IEnumerable<Lazy<IOutputServiceListener, IOutputServiceListenerMetadata>> outputServiceListeners)
		{
			OutputService <>4__this = this;
			this.outputWindowOptionsService = outputWindowOptionsService;
			outputWindowOptionsService.OptionChanged += this.OutputWindowOptionsService_OptionChanged;
			this.editorOperationsFactoryService = editorOperationsFactoryService;
			this.logEditorProvider = logEditorProvider;
			this.outputServiceSettingsImpl = outputServiceSettingsImpl;
			this.prevSelectedGuid = outputServiceSettingsImpl.SelectedGuid;
			this.pickSaveFilename = pickSaveFilename;
			this.menuService = menuService;
			this.outputBuffers = new ObservableCollection<OutputBufferVM>();
			this.outputBuffers.CollectionChanged += this.OutputBuffers_CollectionChanged;
			(from a in outputServiceListeners
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IOutputServiceListener, IOutputServiceListenerMetadata>>();
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Send, new Action(delegate()
			{
				foreach (Lazy<IOutputServiceListener, IOutputServiceListenerMetadata> lazy in outputServiceListeners)
				{
					IOutputServiceListener2 outputServiceListener = lazy.Value as IOutputServiceListener2;
					if (outputServiceListener != null)
					{
						outputServiceListener.Initialize(<>4__this);
					}
				}
			}));
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x00058497 File Offset: 0x00056697
		private void OutputWindowOptionsService_OptionChanged(object sender, OptionChangedEventArgs e)
		{
			if (e.OptionId == "TextView/WordWrapStyle")
			{
				base.OnPropertyChanged("WordWrap");
			}
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x000584B8 File Offset: 0x000566B8
		private void OutputBuffers_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			if (this.SelectedOutputBufferVM == null)
			{
				this.SelectedOutputBufferVM = this.OutputBuffers.FirstOrDefault<OutputBufferVM>();
			}
			if (e.NewItems != null)
			{
				foreach (object obj in e.NewItems)
				{
					OutputBufferVM vm = (OutputBufferVM)obj;
					if (vm.Guid == this.prevSelectedGuid && this.prevSelectedGuid != Guid.Empty)
					{
						this.SelectedOutputBufferVM = vm;
						this.prevSelectedGuid = Guid.Empty;
						break;
					}
				}
			}
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x00058564 File Offset: 0x00056764
		public IOutputTextPane Create(Guid guid, string name, string contentType)
		{
			return this.Create(guid, name, contentType);
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x0005856F File Offset: 0x0005676F
		public IOutputTextPane Create(Guid guid, string name, IContentType contentType)
		{
			return this.Create(guid, name, contentType);
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x0005857C File Offset: 0x0005677C
		private IOutputTextPane Create(Guid guid, string name, object contentTypeObj)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			OutputBufferVM vm = this.OutputBuffers.FirstOrDefault((OutputBufferVM a) => a.Guid == guid);
			if (vm != null)
			{
				return vm;
			}
			LogEditorOptions logEditorOptions = new LogEditorOptions
			{
				MenuGuid = new Guid?(new Guid(MenuConstants.GUIDOBJ_LOG_TEXTEDITORCONTROL_GUID)),
				ContentType = (contentTypeObj as IContentType),
				ContentTypeString = (contentTypeObj as string),
				CreateGuidObjects = ((GuidObjectsProviderArgs args) => this.CreateGuidObjects(args))
			};
			logEditorOptions.ExtraRoles.Add("dnSpy-OutputTextPane");
			ILogEditor logEditor = this.logEditorProvider.Create(logEditorOptions);
			logEditor.TextView.Options.SetOptionValue<string>(DefaultWpfViewOptions.AppearanceCategory, "OutputWindow");
			this.menuService.InitializeContextMenu(logEditor.TextViewHost.HostControl, Guid.NewGuid(), null, null, null);
			vm = new OutputBufferVM(this.editorOperationsFactoryService, guid, name, logEditor);
			int index = this.GetSortedInsertIndex(vm);
			this.OutputBuffers.Insert(index, vm);
			while (index < this.OutputBuffers.Count)
			{
				this.OutputBuffers[index].Index = index++;
			}
			OutputTextPaneUtils.AddInstance(vm, logEditor.TextView);
			return vm;
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x000586CE File Offset: 0x000568CE
		private IEnumerable<GuidObject> CreateGuidObjects(GuidObjectsProviderArgs args)
		{
			yield return new GuidObject(MenuConstants.GUIDOBJ_OUTPUT_SERVICE_GUID, this);
			IOutputTextPane vm = this.SelectedOutputBufferVM;
			if (vm != null)
			{
				yield return new GuidObject(MenuConstants.GUIDOBJ_ACTIVE_OUTPUT_TEXTPANE_GUID, vm);
			}
			yield break;
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x000586E0 File Offset: 0x000568E0
		private int GetSortedInsertIndex(OutputBufferVM vm)
		{
			for (int i = 0; i < this.OutputBuffers.Count; i++)
			{
				if (StringComparer.InvariantCultureIgnoreCase.Compare(vm.Name, this.OutputBuffers[i].Name) < 0)
				{
					return i;
				}
			}
			return this.OutputBuffers.Count;
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x00058734 File Offset: 0x00056934
		public IOutputTextPane Find(Guid guid)
		{
			return this.OutputBuffers.FirstOrDefault((OutputBufferVM a) => a.Guid == guid);
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00058765 File Offset: 0x00056965
		public IOutputTextPane GetTextPane(Guid guid)
		{
			return this.Find(guid) ?? new NotPresentOutputWriter(this, guid);
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x0005877C File Offset: 0x0005697C
		public void Select(Guid guid)
		{
			OutputBufferVM vm = this.OutputBuffers.FirstOrDefault((OutputBufferVM a) => a.Guid == guid);
			if (vm != null)
			{
				this.SelectedOutputBufferVM = vm;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x000587B8 File Offset: 0x000569B8
		public bool CanCopy
		{
			get
			{
				OutputBufferVM outputBufferVM = this.SelectedOutputBufferVM;
				return outputBufferVM != null && outputBufferVM.CanCopy;
			}
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x000587CB File Offset: 0x000569CB
		public void Copy()
		{
			OutputBufferVM outputBufferVM = this.SelectedOutputBufferVM;
			if (outputBufferVM == null)
			{
				return;
			}
			outputBufferVM.Copy();
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x000587DD File Offset: 0x000569DD
		public bool CanClearAll
		{
			get
			{
				return this.SelectedOutputBufferVM != null;
			}
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x000587E8 File Offset: 0x000569E8
		public void ClearAll()
		{
			if (!this.CanClearAll)
			{
				return;
			}
			OutputBufferVM outputBufferVM = this.SelectedOutputBufferVM;
			if (outputBufferVM == null)
			{
				return;
			}
			outputBufferVM.Clear();
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001602 RID: 5634 RVA: 0x00058803 File Offset: 0x00056A03
		public bool CanSaveText
		{
			get
			{
				return this.SelectedOutputBufferVM != null;
			}
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x00058810 File Offset: 0x00056A10
		public void SaveText()
		{
			if (!this.CanSaveText)
			{
				return;
			}
			OutputBufferVM vm = this.SelectedOutputBufferVM;
			string filename = this.pickSaveFilename.GetFilename(this.GetFilename(vm), "txt", OutputService.TEXTFILES_FILTER);
			if (filename == null)
			{
				return;
			}
			try
			{
				File.WriteAllText(filename, vm.GetText(), Encoding.UTF8);
			}
			catch (Exception ex)
			{
				MsgBox.Instance.Show(ex, null, null);
			}
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x00058884 File Offset: 0x00056A84
		private string GetFilename(OutputBufferVM vm)
		{
			string s = vm.Name.Replace(" ", string.Empty);
			return dnSpy_Resources.Window_Output + "-" + s + ".txt";
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x000588BC File Offset: 0x00056ABC
		public bool CanSelectLog(int index)
		{
			return index < this.OutputBuffers.Count;
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x000588CC File Offset: 0x00056ACC
		public OutputBufferVM SelectLog(int index)
		{
			if (!this.CanSelectLog(index))
			{
				return null;
			}
			this.SelectedOutputBufferVM = this.OutputBuffers[index];
			return this.SelectedOutputBufferVM;
		}

		// Token: 0x04000820 RID: 2080
		private OutputBufferVM selectedOutputBufferVM;

		// Token: 0x04000821 RID: 2081
		private readonly ObservableCollection<OutputBufferVM> outputBuffers;

		// Token: 0x04000822 RID: 2082
		private readonly ILogEditorProvider logEditorProvider;

		// Token: 0x04000823 RID: 2083
		private readonly OutputServiceSettingsImpl outputServiceSettingsImpl;

		// Token: 0x04000824 RID: 2084
		private readonly IPickSaveFilename pickSaveFilename;

		// Token: 0x04000825 RID: 2085
		private Guid prevSelectedGuid;

		// Token: 0x04000826 RID: 2086
		private readonly IEditorOperationsFactoryService editorOperationsFactoryService;

		// Token: 0x04000827 RID: 2087
		private readonly IMenuService menuService;

		// Token: 0x04000828 RID: 2088
		private readonly IOutputWindowOptionsService outputWindowOptionsService;

		// Token: 0x04000829 RID: 2089
		private static readonly string TEXTFILES_FILTER = dnSpy_Resources.TextFiles + " (*.txt)|*.txt|" + dnSpy_Resources.AllFiles + " (*.*)|*.*";
	}
}
