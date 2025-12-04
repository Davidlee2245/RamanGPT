using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Operations;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x02000489 RID: 1161
	internal sealed class HexViewSearchServiceImpl : HexViewSearchService, INotifyPropertyChanged
	{
		// Token: 0x140000C0 RID: 192
		// (add) Token: 0x060026C8 RID: 9928 RVA: 0x000A3218 File Offset: 0x000A1418
		// (remove) Token: 0x060026C9 RID: 9929 RVA: 0x000A3250 File Offset: 0x000A1450
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x060026CA RID: 9930 RVA: 0x000A3285 File Offset: 0x000A1485
		private void OnPropertyChanged(string propName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged == null)
			{
				return;
			}
			propertyChanged(this, new PropertyChangedEventArgs(propName));
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x060026CB RID: 9931 RVA: 0x000A329E File Offset: 0x000A149E
		// (set) Token: 0x060026CC RID: 9932 RVA: 0x000A32A6 File Offset: 0x000A14A6
		public bool FoundMatch
		{
			get
			{
				return this.foundMatch;
			}
			set
			{
				if (this.foundMatch != value)
				{
					this.foundMatch = value;
					this.OnPropertyChanged("FoundMatch");
				}
			}
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x060026CD RID: 9933 RVA: 0x000A32C3 File Offset: 0x000A14C3
		// (set) Token: 0x060026CE RID: 9934 RVA: 0x000A32CB File Offset: 0x000A14CB
		public bool Searching
		{
			get
			{
				return this.searching;
			}
			set
			{
				if (this.searching != value)
				{
					this.searching = value;
					this.OnPropertyChanged("Searching");
				}
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x060026CF RID: 9935 RVA: 0x000A32E8 File Offset: 0x000A14E8
		// (set) Token: 0x060026D0 RID: 9936 RVA: 0x000A32F0 File Offset: 0x000A14F0
		public string SearchString
		{
			get
			{
				return this.searchString;
			}
			set
			{
				this.SetSearchString(value, true);
			}
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x000A32FC File Offset: 0x000A14FC
		private void SetSearchString(string newSearchString, bool canSearch = true)
		{
			bool restartSearch = false;
			bool updateMarkers = false;
			if (this.searchString != newSearchString)
			{
				this.searchString = (newSearchString ?? string.Empty);
				this.SaveSettings();
				this.OnPropertyChanged("SearchString");
				restartSearch = true;
				updateMarkers = true;
			}
			if (updateMarkers)
			{
				this.UpdateHexMarkerSearch();
			}
			if (restartSearch && canSearch)
			{
				this.RestartSearch();
			}
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x060026D2 RID: 9938 RVA: 0x000A3354 File Offset: 0x000A1554
		public string ToggleReplaceModeToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_ToggleReplaceModeToolTip, null);
			}
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x060026D3 RID: 9939 RVA: 0x000A3361 File Offset: 0x000A1561
		public string FindPreviousToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_FindPreviousToolTip, dnSpy_Resources.ShortCutKeyShiftF3);
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x060026D4 RID: 9940 RVA: 0x000A3372 File Offset: 0x000A1572
		public string FindNextToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_FindNextToolTip, dnSpy_Resources.ShortCutKeyF3);
			}
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x060026D5 RID: 9941 RVA: 0x000A3383 File Offset: 0x000A1583
		public string CloseToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_CloseToolTip, dnSpy_Resources.ShortCutKeyEsc);
			}
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x060026D6 RID: 9942 RVA: 0x000A3394 File Offset: 0x000A1594
		public string ReplaceNextToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_ReplaceNextToolTip, dnSpy_Resources.ShortCutKeyAltR);
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x060026D7 RID: 9943 RVA: 0x000A33A5 File Offset: 0x000A15A5
		public string ReplaceAllToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_ReplaceAllToolTip, dnSpy_Resources.ShortCutKeyAltA);
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x060026D8 RID: 9944 RVA: 0x000A33B6 File Offset: 0x000A15B6
		public string MatchCaseToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_MatchCaseToolTip, dnSpy_Resources.ShortCutKeyAltC);
			}
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x060026D9 RID: 9945 RVA: 0x000A33C7 File Offset: 0x000A15C7
		public string BigEndianToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_BigEndianToolTip, dnSpy_Resources.ShortCutKeyAltB);
			}
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x060026DA RID: 9946 RVA: 0x000A33D8 File Offset: 0x000A15D8
		public ICommand CloseSearchUICommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.CloseSearchControl();
				}, null);
			}
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x060026DB RID: 9947 RVA: 0x000A33EC File Offset: 0x000A15EC
		public ICommand FindNextCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.FindNext(true);
				}, null);
			}
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x060026DC RID: 9948 RVA: 0x000A3400 File Offset: 0x000A1600
		public ICommand FindPreviousCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.FindNext(false);
				}, null);
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x060026DD RID: 9949 RVA: 0x000A3414 File Offset: 0x000A1614
		public ICommand ReplaceNextCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.ReplaceNext();
				}, (object a) => this.CanReplaceNext);
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x060026DE RID: 9950 RVA: 0x000A3433 File Offset: 0x000A1633
		public ICommand ReplaceAllCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.ReplaceAll();
				}, (object a) => this.CanReplaceAll);
			}
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x000A3452 File Offset: 0x000A1652
		public ICommand ToggleFindReplaceCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.ToggleFindReplace();
				}, (object a) => this.CanToggleFindReplace);
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x060026E0 RID: 9952 RVA: 0x000A3471 File Offset: 0x000A1671
		// (set) Token: 0x060026E1 RID: 9953 RVA: 0x000A3479 File Offset: 0x000A1679
		public string ReplaceString
		{
			get
			{
				return this.replaceString;
			}
			set
			{
				if (this.replaceString != value)
				{
					this.replaceString = (value ?? string.Empty);
					this.SaveSettings();
					this.OnPropertyChanged("ReplaceString");
				}
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x060026E2 RID: 9954 RVA: 0x000A34AA File Offset: 0x000A16AA
		// (set) Token: 0x060026E3 RID: 9955 RVA: 0x000A34B2 File Offset: 0x000A16B2
		public bool MatchCase
		{
			get
			{
				return this.matchCase;
			}
			set
			{
				if (this.matchCase != value)
				{
					this.matchCase = value;
					this.SaveSettings();
					this.OnPropertyChanged("MatchCase");
					this.RestartSearchAndUpdateMarkers();
				}
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x060026E4 RID: 9956 RVA: 0x000A34DB File Offset: 0x000A16DB
		// (set) Token: 0x060026E5 RID: 9957 RVA: 0x000A34E3 File Offset: 0x000A16E3
		public bool IsBigEndian
		{
			get
			{
				return this.isBigEndian;
			}
			set
			{
				if (this.isBigEndian != value)
				{
					this.isBigEndian = value;
					this.SaveSettings();
					this.OnPropertyChanged("IsBigEndian");
					this.RestartSearchAndUpdateMarkers();
				}
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x060026E6 RID: 9958 RVA: 0x000A350C File Offset: 0x000A170C
		// (set) Token: 0x060026E7 RID: 9959 RVA: 0x000A351C File Offset: 0x000A171C
		public HexDataKind DataKind
		{
			get
			{
				return this.selectedDataKindVM.DataKind;
			}
			set
			{
				this.SelectedDataKindVM = this.dataKinds.First((DataKindVM a) => a.DataKind == value);
			}
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x060026E8 RID: 9960 RVA: 0x000A3553 File Offset: 0x000A1753
		public IList DataKinds
		{
			get
			{
				return this.dataKinds;
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x060026E9 RID: 9961 RVA: 0x000A355B File Offset: 0x000A175B
		// (set) Token: 0x060026EA RID: 9962 RVA: 0x000A3563 File Offset: 0x000A1763
		public object SelectedDataKindVM
		{
			get
			{
				return this.selectedDataKindVM;
			}
			set
			{
				if (this.selectedDataKindVM != value)
				{
					this.selectedDataKindVM = (DataKindVM)value;
					this.SaveSettings();
					this.OnPropertyChanged("SelectedDataKindVM");
					this.RestartSearchAndUpdateMarkers();
				}
			}
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x000A3591 File Offset: 0x000A1791
		private static string GetStringDataKind(string encodingName)
		{
			return "String (" + encodingName + ")";
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x000A35A4 File Offset: 0x000A17A4
		public HexViewSearchServiceImpl(WpfHexView wpfHexView, HexSearchServiceFactory hexSearchServiceFactory, SearchSettings searchSettings, IMessageBoxService messageBoxService, HexEditorOperationsFactoryService editorOperationsFactoryService)
		{
			if (editorOperationsFactoryService == null)
			{
				throw new ArgumentNullException("editorOperationsFactoryService");
			}
			this.dataKinds = new ObservableCollection<DataKindVM>(HexViewSearchServiceImpl.dataKindVMList);
			this.selectedDataKindVM = this.dataKinds.First<DataKindVM>();
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			this.editorOperations = editorOperationsFactoryService.GetEditorOperations(wpfHexView);
			if (hexSearchServiceFactory == null)
			{
				throw new ArgumentNullException("hexSearchServiceFactory");
			}
			this.hexSearchServiceFactory = hexSearchServiceFactory;
			if (searchSettings == null)
			{
				throw new ArgumentNullException("searchSettings");
			}
			this.searchSettings = searchSettings;
			if (messageBoxService == null)
			{
				throw new ArgumentNullException("messageBoxService");
			}
			this.messageBoxService = messageBoxService;
			this.listeners = new List<IHexMarkerListener>();
			this.searchString = string.Empty;
			this.replaceString = string.Empty;
			this.searchKind = HexViewSearchServiceImpl.SearchKind.None;
			this.searchControlPosition = HexViewSearchServiceImpl.SearchControlPosition.TopRight;
			wpfHexView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.Find, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.ShowFind();
			}));
			wpfHexView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.Replace, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.ShowReplace();
			}));
			wpfHexView.Closed += this.WpfHexView_Closed;
			this.UseGlobalSettings(true);
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000A36F0 File Offset: 0x000A18F0
		public override CommandTargetStatus CanExecuteSearchControl(Guid group, int cmdId)
		{
			if (this.wpfHexView.IsClosed)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (!this.IsSearchControlVisible)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (this.inIncrementalSearch && group == CommandConstants.HexEditorGroup && (cmdId <= 3 || cmdId - 30 <= 8))
			{
				return CommandTargetStatus.Handled;
			}
			if (group == CommandConstants.HexEditorGroup && cmdId == 50)
			{
				return CommandTargetStatus.Handled;
			}
			if (!this.searchControl.IsKeyboardFocusWithin)
			{
				return CommandTargetStatus.NotHandled;
			}
			return CommandTargetStatus.LetWpfHandleCommand;
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000A3760 File Offset: 0x000A1960
		public override CommandTargetStatus ExecuteSearchControl(Guid group, int cmdId, object args, ref object result)
		{
			if (this.wpfHexView.IsClosed)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (!this.IsSearchControlVisible)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.HexEditorGroup && cmdId == 50)
			{
				if (this.inIncrementalSearch)
				{
					this.wpfHexView.Selection.Clear();
				}
				this.CloseSearchControl();
				return CommandTargetStatus.Handled;
			}
			if (this.inIncrementalSearch)
			{
				if (group == CommandConstants.HexEditorGroup)
				{
					switch (cmdId)
					{
					case 0:
					{
						string s = args as string;
						if (s != null && s.IndexOfAny(LineConstants.newLineChars) < 0)
						{
							this.SetIncrementalSearchString(this.SearchString + s);
						}
						else
						{
							this.CancelIncrementalSearch();
						}
						return CommandTargetStatus.Handled;
					}
					case 1:
						if (this.SearchString.Length != 0)
						{
							this.SetIncrementalSearchString(this.SearchString.Substring(0, this.SearchString.Length - 1));
						}
						return CommandTargetStatus.Handled;
					case 2:
						this.CancelIncrementalSearch();
						return CommandTargetStatus.Handled;
					case 3:
						this.SetIncrementalSearchString(this.SearchString + "\t");
						return CommandTargetStatus.Handled;
					default:
						if (cmdId - 30 <= 8)
						{
							return CommandTargetStatus.NotHandled;
						}
						break;
					}
				}
				else if (group == CommandConstants.StandardGroup && cmdId - 8 <= 1)
				{
					return CommandTargetStatus.NotHandled;
				}
				this.CancelIncrementalSearch();
			}
			if (!this.searchControl.IsKeyboardFocusWithin)
			{
				return CommandTargetStatus.NotHandled;
			}
			return CommandTargetStatus.LetWpfHandleCommand;
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x000A38AC File Offset: 0x000A1AAC
		private void SetIncrementalSearchString(string newSearchString)
		{
			this.isIncrementalSearchCaretMove = true;
			try
			{
				this.SetSearchString(newSearchString, false);
				this.RestartSearch();
			}
			finally
			{
				this.isIncrementalSearchCaretMove = false;
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x060026F0 RID: 9968 RVA: 0x000A38E8 File Offset: 0x000A1AE8
		private bool IsSearchControlVisible
		{
			get
			{
				return this.layer != null && !this.layer.IsEmpty;
			}
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x000A3902 File Offset: 0x000A1B02
		private void UseGlobalSettingsIfUiIsHidden(bool canOverwriteSearchString)
		{
			if (!this.IsSearchControlVisible)
			{
				this.UseGlobalSettings(canOverwriteSearchString);
			}
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x000A3914 File Offset: 0x000A1B14
		private void UseGlobalSettings(bool canOverwriteSearchString)
		{
			if (!this.disableSaveSettings)
			{
				this.disableSaveSettings = true;
				if (canOverwriteSearchString)
				{
					this.SearchString = this.searchSettings.SearchString;
				}
				this.ReplaceString = this.searchSettings.ReplaceString;
				this.MatchCase = this.searchSettings.MatchCase;
				this.IsBigEndian = this.searchSettings.BigEndian;
				this.DataKind = this.searchSettings.DataKind;
				this.disableSaveSettings = false;
			}
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x000A398F File Offset: 0x000A1B8F
		private void SaveSettings()
		{
			if (!this.disableSaveSettings)
			{
				this.searchSettings.SaveSettings(this.SearchString, this.ReplaceString, this.MatchCase, this.IsBigEndian, this.DataKind);
			}
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x000A39C4 File Offset: 0x000A1BC4
		private void ShowSearchControl(HexViewSearchServiceImpl.SearchKind searchKind, bool canOverwriteSearchString)
		{
			this.UseGlobalSettingsIfUiIsHidden(canOverwriteSearchString);
			bool isSearchControlVisible = this.IsSearchControlVisible;
			if (this.searchControl == null)
			{
				this.searchControl = new SearchControl
				{
					DataContext = this
				};
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.CloseSearchControl();
				}, null), new KeyGesture(Key.Escape, ModifierKeys.None)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.ShowFind();
				}, null), new KeyGesture(Key.F, ModifierKeys.Control)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.ShowReplace();
				}, null), new KeyGesture(Key.H, ModifierKeys.Control)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.FindNext(true);
				}, null), new KeyGesture(Key.F, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.FindNext(true);
				}, null), new KeyGesture(Key.Return, ModifierKeys.None)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.FindNext(false);
				}, null), new KeyGesture(Key.Return, ModifierKeys.Shift)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.FindNext(true);
				}, null), new KeyGesture(Key.F3, ModifierKeys.None)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.FindNext(false);
				}, null), new KeyGesture(Key.F3, ModifierKeys.Shift)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.FindNextSelected(true);
				}, null), new KeyGesture(Key.F3, ModifierKeys.Control)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.FindNextSelected(false);
				}, null), new KeyGesture(Key.F3, ModifierKeys.Control | ModifierKeys.Shift)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.FocusSearchStringTextBox();
				}, null), new KeyGesture(Key.N, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.FocusReplaceStringTextBox();
				}, (object a) => this.IsReplaceMode), new KeyGesture(Key.P, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.MatchCase = !this.MatchCase;
				}, null), new KeyGesture(Key.C, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.IsBigEndian = !this.IsBigEndian;
				}, null), new KeyGesture(Key.B, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.DataKind = HexDataKind.Bytes;
				}, null), new KeyGesture(Key.H, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.DataKind = HexDataKind.Utf16String;
				}, null), new KeyGesture(Key.U, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.DataKind = HexDataKind.Utf8String;
				}, null), new KeyGesture(Key.D8, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(this.ReplaceNextCommand, new KeyGesture(Key.R, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(this.ReplaceAllCommand, new KeyGesture(Key.A, ModifierKeys.Alt)));
				this.searchControl.AddHandler(UIElement.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.SearchControl_GotKeyboardFocus), true);
				this.searchControl.AddHandler(UIElement.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.SearchControl_LostKeyboardFocus), true);
				this.searchControl.AddHandler(UIElement.MouseDownEvent, new MouseButtonEventHandler(this.SearchControl_MouseDown), true);
				HexViewSearchServiceImpl.SelectAllWhenFocused(this.searchControl.searchStringTextBox);
				HexViewSearchServiceImpl.SelectAllWhenFocused(this.searchControl.replaceStringTextBox);
				this.searchControl.SizeChanged += this.SearchControl_SizeChanged;
				this.searchControl.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			}
			if (this.layer == null)
			{
				this.layer = this.wpfHexView.GetAdornmentLayer("hex-Search");
			}
			if (this.layer.IsEmpty)
			{
				this.layer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, this.searchControl, null);
				this.wpfHexView.LayoutChanged += this.WpfHexView_LayoutChanged;
				this.wpfHexView.BufferLinesChanged += this.WpfHexView_BufferLinesChanged;
				this.wpfHexView.Buffer.BufferSpanInvalidated += this.Buffer_BufferSpanInvalidated;
			}
			this.SetSearchKind(searchKind);
			this.RepositionControl(false);
			if (!isSearchControlVisible)
			{
				this.UpdateHexMarkerSearch();
			}
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x000A3ED8 File Offset: 0x000A20D8
		private static void SelectAllWhenFocused(TextBox textBox)
		{
			Action <>9__1;
			textBox.GotKeyboardFocus += delegate(object s, KeyboardFocusChangedEventArgs e)
			{
				Dispatcher dispatcher = textBox.Dispatcher;
				DispatcherPriority priority = DispatcherPriority.Background;
				Action method;
				if ((method = <>9__1) == null)
				{
					method = (<>9__1 = delegate()
					{
						textBox.SelectAll();
					});
				}
				dispatcher.BeginInvoke(priority, method);
			};
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x060026F6 RID: 9974 RVA: 0x000A3F09 File Offset: 0x000A2109
		public bool HasSearchControlFocus
		{
			get
			{
				return this.searchControl != null && this.searchControl.IsKeyboardFocusWithin;
			}
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x000A3F20 File Offset: 0x000A2120
		private void SearchControl_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.OnPropertyChanged("HasSearchControlFocus");
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x000A3F2D File Offset: 0x000A212D
		private void SearchControl_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.CloseSearchControlIfIncrementalSearch();
			this.OnPropertyChanged("HasSearchControlFocus");
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x000A3F40 File Offset: 0x000A2140
		private void SearchControl_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.CloseSearchControlIfIncrementalSearch();
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x000A3F48 File Offset: 0x000A2148
		private void CloseSearchControlIfIncrementalSearch()
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			if (this.inIncrementalSearch)
			{
				this.CloseSearchControl();
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x060026FB RID: 9979 RVA: 0x000A3F66 File Offset: 0x000A2166
		public bool ShowReplaceRow
		{
			get
			{
				return this.searchKind == HexViewSearchServiceImpl.SearchKind.Replace;
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x060026FC RID: 9980 RVA: 0x000A3F71 File Offset: 0x000A2171
		public bool ShowOptionsRow
		{
			get
			{
				return this.searchKind == HexViewSearchServiceImpl.SearchKind.Find || this.searchKind == HexViewSearchServiceImpl.SearchKind.Replace;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x060026FD RID: 9981 RVA: 0x000A3F87 File Offset: 0x000A2187
		public bool IsReplaceMode
		{
			get
			{
				return this.searchKind == HexViewSearchServiceImpl.SearchKind.Replace;
			}
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x000A3F94 File Offset: 0x000A2194
		private void SetSearchKind(HexViewSearchServiceImpl.SearchKind value)
		{
			if (this.IsSearchControlVisible && this.searchKind == value)
			{
				return;
			}
			this.searchKind = value;
			if (this.searchKind == HexViewSearchServiceImpl.SearchKind.IncrementalSearchForward || this.searchKind == HexViewSearchServiceImpl.SearchKind.IncrementalSearchBackward)
			{
				this.wpfHexView.VisualElement.Focus();
				if (!this.inIncrementalSearch)
				{
					this.wpfHexView.Caret.PositionChanged += this.Caret_PositionChanged;
				}
				this.inIncrementalSearch = true;
			}
			else
			{
				this.CleanUpIncrementalSearch();
			}
			this.OnPropertyChanged("ShowReplaceRow");
			this.OnPropertyChanged("ShowOptionsRow");
			this.OnPropertyChanged("IsReplaceMode");
			this.OnPropertyChanged("CanReplace");
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x000A403C File Offset: 0x000A223C
		private void CancelIncrementalSearch()
		{
			if (!this.inIncrementalSearch)
			{
				return;
			}
			this.CloseSearchControl();
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x000A404D File Offset: 0x000A224D
		private void CleanUpIncrementalSearch()
		{
			if (!this.inIncrementalSearch)
			{
				return;
			}
			this.wpfHexView.Caret.PositionChanged -= this.Caret_PositionChanged;
			this.inIncrementalSearch = false;
			this.incrementalStartPosition = null;
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x000A4087 File Offset: 0x000A2287
		private void Caret_PositionChanged(object sender, HexCaretPositionChangedEventArgs e)
		{
			if (!this.isIncrementalSearchCaretMove)
			{
				this.CancelIncrementalSearch();
			}
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x000A4098 File Offset: 0x000A2298
		private void FocusSearchStringTextBox()
		{
			Action callback = null;
			if (this.searchControl.searchStringTextBox.Text.Length == 0 && this.SearchString.Length != 0)
			{
				callback = delegate()
				{
					this.searchControl.searchStringTextBox.SelectAll();
				};
			}
			else
			{
				this.searchControl.searchStringTextBox.SelectAll();
			}
			UIUtilities.Focus(this.searchControl.searchStringTextBox, callback);
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x000A40FC File Offset: 0x000A22FC
		private void FocusReplaceStringTextBox()
		{
			Action callback = null;
			if (this.searchControl.replaceStringTextBox.Text.Length == 0 && this.ReplaceString.Length != 0)
			{
				callback = delegate()
				{
					this.searchControl.replaceStringTextBox.SelectAll();
				};
			}
			else
			{
				this.searchControl.replaceStringTextBox.SelectAll();
			}
			UIUtilities.Focus(this.searchControl.replaceStringTextBox, callback);
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x000A415F File Offset: 0x000A235F
		private void RepositionControl(bool recalcSize = false)
		{
			if (recalcSize)
			{
				this.searchControl.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			}
			this.PositionSearchControl(HexViewSearchServiceImpl.SearchControlPosition.TopRight);
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002705 RID: 9989 RVA: 0x000A4190 File Offset: 0x000A2390
		private Rect TopRightRect
		{
			get
			{
				return new Rect(this.wpfHexView.ViewportWidth - this.searchControl.DesiredSize.Width, 0.0, this.searchControl.DesiredSize.Width, this.searchControl.DesiredSize.Height);
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002706 RID: 9990 RVA: 0x000A41F0 File Offset: 0x000A23F0
		private Rect BottomRightRect
		{
			get
			{
				return new Rect(this.wpfHexView.ViewportWidth - this.searchControl.DesiredSize.Width, this.wpfHexView.ViewportHeight - this.searchControl.DesiredSize.Height, this.searchControl.DesiredSize.Width, this.searchControl.DesiredSize.Height);
			}
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x000A4266 File Offset: 0x000A2466
		private void PositionSearchControl(Rect rect)
		{
			this.PositionSearchControl(rect.Left, rect.Top);
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x000A427C File Offset: 0x000A247C
		private void PositionSearchControl(double left, double top)
		{
			if (Canvas.GetLeft(this.searchControl) == left && Canvas.GetTop(this.searchControl) == top)
			{
				return;
			}
			Canvas.SetLeft(this.searchControl, left);
			Canvas.SetTop(this.searchControl, top);
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x000A42B3 File Offset: 0x000A24B3
		private void PositionWithoutCoveringSpan(HexBufferSpan span)
		{
			this.PositionSearchControl(this.GetsearchControlPosition(span));
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x000A42C2 File Offset: 0x000A24C2
		private void PositionSearchControl(HexViewSearchServiceImpl.SearchControlPosition position)
		{
			if (position == HexViewSearchServiceImpl.SearchControlPosition.TopRight)
			{
				this.searchControlPosition = position;
				this.PositionSearchControl(this.TopRightRect);
				return;
			}
			if (position != HexViewSearchServiceImpl.SearchControlPosition.BottomRight)
			{
				throw new InvalidOperationException();
			}
			this.searchControlPosition = position;
			this.PositionSearchControl(this.BottomRightRect);
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x000A42FA File Offset: 0x000A24FA
		private void SearchControl_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			this.PositionSearchControl(this.searchControlPosition);
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x000A4308 File Offset: 0x000A2508
		private HexViewSearchServiceImpl.SearchControlPosition GetsearchControlPosition(HexBufferSpan span)
		{
			if (!this.IsSearchControlVisible)
			{
				return HexViewSearchServiceImpl.SearchControlPosition.TopRight;
			}
			HexViewSearchServiceImpl.PositionInfo[] infos = new HexViewSearchServiceImpl.PositionInfo[]
			{
				new HexViewSearchServiceImpl.PositionInfo(HexViewSearchServiceImpl.SearchControlPosition.TopRight, this.TopRightRect),
				new HexViewSearchServiceImpl.PositionInfo(HexViewSearchServiceImpl.SearchControlPosition.BottomRight, this.BottomRightRect)
			};
			foreach (HexViewLine line in this.wpfHexView.HexViewLines.GetHexViewLinesIntersectingSpan(span))
			{
				foreach (HexViewSearchServiceImpl.PositionInfo info in infos)
				{
					if (this.Intersects(span, line, info.Rect))
					{
						info.IntersectsSpan = true;
					}
				}
			}
			HexViewSearchServiceImpl.PositionInfo positionInfo;
			if ((positionInfo = infos.FirstOrDefault((HexViewSearchServiceImpl.PositionInfo a) => !a.IntersectsSpan)) == null)
			{
				positionInfo = infos.First((HexViewSearchServiceImpl.PositionInfo a) => a.Position == HexViewSearchServiceImpl.SearchControlPosition.TopRight);
			}
			return positionInfo.Position;
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x000A4410 File Offset: 0x000A2610
		private bool Intersects(HexBufferSpan fullSpan, HexViewLine line, Rect rect)
		{
			HexBufferSpan? span = fullSpan.Intersection(line.BufferSpan);
			if (span == null || span.Value.Length == 0)
			{
				return false;
			}
			Collection<TextBounds> allBounds = line.GetNormalizedTextBounds(span.Value, HexSpanSelectionFlags.Selection);
			if (allBounds.Count == 0)
			{
				return false;
			}
			double left = double.MaxValue;
			double right = double.MinValue;
			double top = double.MaxValue;
			double bottom = double.MinValue;
			foreach (TextBounds bounds in allBounds)
			{
				left = Math.Min(left, bounds.Left);
				right = Math.Max(right, bounds.Right);
				top = Math.Min(top, bounds.TextTop);
				bottom = Math.Max(bottom, bounds.TextBottom);
			}
			left -= this.wpfHexView.ViewportLeft;
			top -= this.wpfHexView.ViewportTop;
			right -= this.wpfHexView.ViewportLeft;
			bottom -= this.wpfHexView.ViewportTop;
			if (left > right || top > bottom)
			{
				return false;
			}
			Rect r = new Rect(left, top, right - left, bottom - top);
			return r.IntersectsWith(rect);
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x000A4578 File Offset: 0x000A2778
		private void CloseSearchControl()
		{
			if (this.layer == null || this.layer.IsEmpty)
			{
				return;
			}
			this.CancelAsyncSearch();
			this.CleanUpIncrementalSearch();
			this.layer.RemoveAllAdornments();
			this.wpfHexView.LayoutChanged -= this.WpfHexView_LayoutChanged;
			this.wpfHexView.BufferLinesChanged -= this.WpfHexView_BufferLinesChanged;
			this.wpfHexView.Buffer.BufferSpanInvalidated -= this.Buffer_BufferSpanInvalidated;
			this.hexMarkerSearchService = null;
			this.RefreshAllTags();
			this.wpfHexView.VisualElement.Focus();
			this.searchKind = HexViewSearchServiceImpl.SearchKind.None;
			this.searchControlPosition = HexViewSearchServiceImpl.SearchControlPosition.TopRight;
			this.SaveSettings();
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x000A462E File Offset: 0x000A282E
		private string TryGetSearchStringAtPoint(HexBufferPoint point)
		{
			return null;
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x000A4634 File Offset: 0x000A2834
		private string TryGetSearchStringFromSelection()
		{
			if (this.wpfHexView.Selection.IsEmpty)
			{
				return null;
			}
			HexBufferSpan span = this.wpfHexView.Selection.StreamSelectionSpan;
			HexPosition start = span.Start.Position;
			int byteCount = (int)(HexPosition.Min(start + 1024, span.End.Position) - start).ToUInt64();
			char[] chars = new char[byteCount * 2];
			HexBuffer buffer = span.Buffer;
			HexPosition pos = start;
			int i = 0;
			int j = 0;
			while (i < byteCount)
			{
				byte b = buffer.ReadByte(pos);
				chars[j++] = HexViewSearchServiceImpl.ToHexChar(b >> 4, true);
				chars[j++] = HexViewSearchServiceImpl.ToHexChar((int)(b & 15), true);
				pos = ++pos;
				i++;
			}
			return new string(chars);
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x000A4716 File Offset: 0x000A2916
		private static char ToHexChar(int val, bool upper)
		{
			if (0 <= val && val <= 9)
			{
				return (char)(val + 48);
			}
			return (char)(val - 10 + (upper ? 65 : 97));
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x000A4738 File Offset: 0x000A2938
		private string TryGetSearchStringAtCaret()
		{
			string s;
			if (!this.wpfHexView.Selection.IsEmpty)
			{
				s = this.TryGetSearchStringFromSelection();
			}
			else
			{
				s = this.TryGetSearchStringAtPoint(this.wpfHexView.Caret.Position.Position.ActivePosition.BufferPosition);
			}
			if (string2.IsNullOrEmpty(s) || s.IndexOfAny(LineConstants.newLineChars) >= 0)
			{
				return null;
			}
			return s;
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x000A47A8 File Offset: 0x000A29A8
		private void UpdateSearchStringFromCaretPosition(bool canSearch)
		{
			string newSearchString = this.TryGetSearchStringAtCaret();
			if (newSearchString != null)
			{
				this.SetSearchString(newSearchString, canSearch);
			}
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x000A47C7 File Offset: 0x000A29C7
		public override void ShowFind()
		{
			if (this.IsSearchControlVisible && this.searchControl.IsKeyboardFocusWithin)
			{
				this.SetSearchKind(HexViewSearchServiceImpl.SearchKind.Find);
				this.FocusSearchStringTextBox();
				return;
			}
			this.UpdateSearchStringFromCaretPosition(false);
			this.ShowSearchControl(HexViewSearchServiceImpl.SearchKind.Find, false);
			this.FocusSearchStringTextBox();
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x000A4801 File Offset: 0x000A2A01
		public override void ShowReplace()
		{
			if (this.IsSearchControlVisible && this.searchControl.IsKeyboardFocusWithin)
			{
				this.SetSearchKind(HexViewSearchServiceImpl.SearchKind.Replace);
				this.FocusSearchStringTextBox();
				return;
			}
			this.UpdateSearchStringFromCaretPosition(false);
			this.ShowSearchControl(HexViewSearchServiceImpl.SearchKind.Replace, false);
			this.FocusSearchStringTextBox();
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x000A483C File Offset: 0x000A2A3C
		public override void ShowIncrementalSearch(bool forward)
		{
			HexViewSearchServiceImpl.SearchKind searchKind = forward ? HexViewSearchServiceImpl.SearchKind.IncrementalSearchForward : HexViewSearchServiceImpl.SearchKind.IncrementalSearchBackward;
			if (this.IsSearchControlVisible && this.inIncrementalSearch && !this.wpfHexView.Selection.IsEmpty)
			{
				HexViewSearchServiceImpl.OurFindOptions options = this.GetFindOptions(searchKind, new bool?(forward));
				HexBufferPoint startingPosition = this.GetNextSearchPosition(this.wpfHexView.Selection.StreamSelectionSpan, forward);
				this.incrementalStartPosition = new HexBufferPoint?(startingPosition);
				this.ShowSearchControl(searchKind, false);
				this.FindNextCore(options, new HexBufferPoint?(startingPosition), true);
				return;
			}
			this.SearchString = string.Empty;
			this.wpfHexView.VisualElement.Focus();
			this.incrementalStartPosition = new HexBufferPoint?(this.wpfHexView.Caret.Position.Position.ActivePosition.BufferPosition);
			this.ShowSearchControl(searchKind, false);
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x000A4918 File Offset: 0x000A2B18
		private HexBufferPoint GetNextSearchPosition(HexBufferSpan span, bool forward)
		{
			HexBufferSpan validSpan = this.wpfHexView.BufferLines.BufferSpan;
			if (validSpan.IsEmpty)
			{
				return validSpan.Start;
			}
			if (forward)
			{
				if (span.Start >= validSpan.End)
				{
					return validSpan.Start;
				}
				return span.Start + 1;
			}
			else
			{
				HexBufferPoint end = (span.End == HexPosition.Zero) ? span.End : (span.End - 1);
				if (end <= validSpan.Start)
				{
					return validSpan.End;
				}
				return end - 1;
			}
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x000A49D1 File Offset: 0x000A2BD1
		private bool IsReplaceStringValid()
		{
			return DataParser.TryParseData(this.ReplaceString, this.DataKind, this.IsBigEndian) != null;
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x000A49F0 File Offset: 0x000A2BF0
		private byte[] TryGetReplaceStringData(HexBufferSpan replaceSpan)
		{
			byte[] data = DataParser.TryParseData(this.ReplaceString, this.DataKind, this.IsBigEndian);
			if (data == null)
			{
				return null;
			}
			if ((long)data.Length == replaceSpan.Length)
			{
				return data;
			}
			byte[] newData = new byte[(replaceSpan.Length >= ulong.MaxValue) ? ulong.MaxValue : replaceSpan.Length.ToUInt64()];
			Array.Copy(data, 0L, newData, 0L, Math.Min((long)data.Length, (long)newData.Length));
			return newData;
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x0600271A RID: 10010 RVA: 0x000A4A78 File Offset: 0x000A2C78
		public bool CanReplace
		{
			get
			{
				return this.IsReplaceMode && !this.wpfHexView.Buffer.IsReadOnly && !this.wpfHexView.Options.DoesViewProhibitUserInput();
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x0600271B RID: 10011 RVA: 0x000A4AAC File Offset: 0x000A2CAC
		private bool CanReplaceNext
		{
			get
			{
				return this.CanReplace && this.hexSearchServiceFactory.IsSearchDataValid(this.DataKind, this.SearchString, (this.GetFindOptions(HexViewSearchServiceImpl.SearchKind.Replace, new bool?(true)) & HexViewSearchServiceImpl.OurFindOptions.MatchCase) > HexViewSearchServiceImpl.OurFindOptions.None, this.IsBigEndian) && this.IsReplaceStringValid();
			}
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x000A4B00 File Offset: 0x000A2D00
		private void ReplaceNext()
		{
			if (!this.CanReplaceNext)
			{
				return;
			}
			HexBufferSpan? res = this.ReplaceFindNextCore();
			if (res == null)
			{
				return;
			}
			HexBufferSpan vres = res.Value;
			if (!this.wpfHexView.Selection.IsEmpty && this.wpfHexView.Selection.StreamSelectionSpan == vres)
			{
				try
				{
					byte[] newData = this.TryGetReplaceStringData(res.Value);
					if (newData == null || newData.Length != res.Value.Length)
					{
						return;
					}
					using (HexEdit ed = this.wpfHexView.Buffer.CreateEdit())
					{
						if (ed.Replace(res.Value.Span.Start, newData))
						{
							ed.Apply();
						}
					}
				}
				catch (ArithmeticException)
				{
					this.messageBoxService.Show("Out of memory", MsgBoxButton.OK, null);
					return;
				}
				catch (OutOfMemoryException)
				{
					this.messageBoxService.Show("Out of memory", MsgBoxButton.OK, null);
					return;
				}
				this.wpfHexView.Selection.Clear();
				this.wpfHexView.Caret.MoveTo(res.Value.IsEmpty ? res.Value.Start : (res.Value.End - 1));
				res = this.ReplaceFindNextCore();
				if (res == null)
				{
					return;
				}
				this.ShowSearchResult(res.Value);
				return;
			}
			else
			{
				this.ShowSearchResult(res.Value);
			}
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x000A4CC4 File Offset: 0x000A2EC4
		private HexBufferSpan? ReplaceFindNextCore()
		{
			if (this.SearchString.Length == 0)
			{
				return null;
			}
			HexViewSearchServiceImpl.OurFindOptions options = this.GetFindOptions(HexViewSearchServiceImpl.SearchKind.Replace, new bool?(true));
			HexSearchService hexSearchService = this.hexSearchServiceFactory.TryCreateHexSearchService(this.DataKind, this.SearchString, (options & HexViewSearchServiceImpl.OurFindOptions.MatchCase) > HexViewSearchServiceImpl.OurFindOptions.None, this.IsBigEndian);
			if (hexSearchService == null)
			{
				return null;
			}
			HexBufferPoint? startingPosition = this.GetStartingPosition(HexViewSearchServiceImpl.SearchKind.Replace, options, true);
			if (startingPosition == null)
			{
				return null;
			}
			HexBufferSpan searchRange = this.wpfHexView.BufferLines.BufferSpan;
			return hexSearchService.Find(searchRange, startingPosition.Value, HexViewSearchServiceImpl.ToHexFindOptions(options), CancellationToken.None);
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x000A4D78 File Offset: 0x000A2F78
		private static HexFindOptions ToHexFindOptions(HexViewSearchServiceImpl.OurFindOptions options)
		{
			HexFindOptions res = HexFindOptions.None;
			if ((options & HexViewSearchServiceImpl.OurFindOptions.SearchReverse) != HexViewSearchServiceImpl.OurFindOptions.None)
			{
				res |= HexFindOptions.SearchReverse;
			}
			if ((options & HexViewSearchServiceImpl.OurFindOptions.Wrap) != HexViewSearchServiceImpl.OurFindOptions.None)
			{
				res |= HexFindOptions.Wrap;
			}
			if ((options & HexViewSearchServiceImpl.OurFindOptions.NoOverlaps) != HexViewSearchServiceImpl.OurFindOptions.None)
			{
				res |= HexFindOptions.NoOverlaps;
			}
			return res;
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x0600271F RID: 10015 RVA: 0x000A4DA8 File Offset: 0x000A2FA8
		private bool CanReplaceAll
		{
			get
			{
				return this.CanReplace && this.hexSearchServiceFactory.IsSearchDataValid(this.DataKind, this.SearchString, (this.GetFindOptions(HexViewSearchServiceImpl.SearchKind.Replace, new bool?(true)) & HexViewSearchServiceImpl.OurFindOptions.MatchCase) > HexViewSearchServiceImpl.OurFindOptions.None, this.IsBigEndian) && this.IsReplaceStringValid();
			}
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x000A4DFC File Offset: 0x000A2FFC
		private void ReplaceAll()
		{
			if (!this.CanReplaceAll)
			{
				return;
			}
			HexVersion oldVersion = this.wpfHexView.Buffer.Version;
			try
			{
				byte[] newData = null;
				using (HexEdit ed = this.wpfHexView.Buffer.CreateEdit())
				{
					foreach (HexBufferSpan res in this.GetAllResultsForReplaceAll())
					{
						if (newData == null)
						{
							newData = this.TryGetReplaceStringData(res);
						}
						if (newData == null || newData.Length != res.Length)
						{
							return;
						}
						ed.Replace(res.Span.Start, newData);
					}
					ed.Apply();
					if (ed.Canceled)
					{
						return;
					}
				}
			}
			catch (ArithmeticException)
			{
				this.messageBoxService.Show("Out of memory", MsgBoxButton.OK, null);
				return;
			}
			catch (OutOfMemoryException)
			{
				this.messageBoxService.Show("Out of memory", MsgBoxButton.OK, null);
				return;
			}
			if (oldVersion != this.wpfHexView.Buffer.Version)
			{
				this.wpfHexView.Selection.Clear();
			}
			this.wpfHexView.Caret.EnsureVisible();
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x000A4F54 File Offset: 0x000A3154
		private IEnumerable<HexBufferSpan> GetAllResultsForReplaceAll()
		{
			HexBufferSpan searchRange = this.wpfHexView.BufferLines.BufferSpan;
			HexViewSearchServiceImpl.OurFindOptions options = this.GetFindOptions(HexViewSearchServiceImpl.SearchKind.Replace, new bool?(true)) & ~HexViewSearchServiceImpl.OurFindOptions.Wrap;
			options |= HexViewSearchServiceImpl.OurFindOptions.NoOverlaps;
			HexBufferPoint startingPosition = searchRange.Start;
			HexSearchService hexSearchService = this.hexSearchServiceFactory.TryCreateHexSearchService(this.DataKind, this.SearchString, (options & HexViewSearchServiceImpl.OurFindOptions.MatchCase) > HexViewSearchServiceImpl.OurFindOptions.None, this.IsBigEndian);
			if (hexSearchService == null)
			{
				return Array.Empty<HexBufferSpan>();
			}
			return hexSearchService.FindAll(searchRange, startingPosition, HexViewSearchServiceImpl.ToHexFindOptions(options), CancellationToken.None);
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002722 RID: 10018 RVA: 0x000A4FD7 File Offset: 0x000A31D7
		private bool CanToggleFindReplace
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x000A4FDA File Offset: 0x000A31DA
		private void ToggleFindReplace()
		{
			if (this.searchKind != HexViewSearchServiceImpl.SearchKind.Replace)
			{
				this.SetSearchKind(HexViewSearchServiceImpl.SearchKind.Replace);
				return;
			}
			this.SetSearchKind(HexViewSearchServiceImpl.SearchKind.Find);
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x000A4FF4 File Offset: 0x000A31F4
		private HexViewSearchServiceImpl.OurFindOptions GetFindOptions(HexViewSearchServiceImpl.SearchKind searchKind, bool? forward)
		{
			HexViewSearchServiceImpl.OurFindOptions options = HexViewSearchServiceImpl.OurFindOptions.None;
			if (searchKind - HexViewSearchServiceImpl.SearchKind.Find > 1)
			{
				if (searchKind - HexViewSearchServiceImpl.SearchKind.IncrementalSearchForward > 1)
				{
					throw new ArgumentOutOfRangeException("searchKind");
				}
				if (this.SearchString.Any((char c) => char.IsUpper(c)))
				{
					options |= HexViewSearchServiceImpl.OurFindOptions.MatchCase;
				}
				if (forward == null)
				{
					forward = new bool?(searchKind == HexViewSearchServiceImpl.SearchKind.IncrementalSearchForward);
				}
			}
			else if (this.MatchCase)
			{
				options |= HexViewSearchServiceImpl.OurFindOptions.MatchCase;
			}
			bool? flag = forward;
			bool flag2 = false;
			if (flag.GetValueOrDefault() == flag2 & flag != null)
			{
				options |= HexViewSearchServiceImpl.OurFindOptions.SearchReverse;
			}
			return options | HexViewSearchServiceImpl.OurFindOptions.Wrap;
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x000A5099 File Offset: 0x000A3299
		private static bool IsMultiLineRegexPattern(string s)
		{
			return s.Contains("\\r") || s.Contains("\\n") || s.Contains("$");
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x000A50C2 File Offset: 0x000A32C2
		private HexBufferPoint? GetStartingPosition(HexViewSearchServiceImpl.SearchKind searchKind, HexViewSearchServiceImpl.OurFindOptions options, bool restart)
		{
			if (searchKind - HexViewSearchServiceImpl.SearchKind.Find <= 1)
			{
				return this.GetStartingPosition(options, restart);
			}
			if (searchKind - HexViewSearchServiceImpl.SearchKind.IncrementalSearchForward > 1)
			{
				throw new ArgumentOutOfRangeException("searchKind");
			}
			return this.incrementalStartPosition;
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x000A50EC File Offset: 0x000A32EC
		private HexBufferPoint? GetStartingPosition(HexViewSearchServiceImpl.OurFindOptions options, bool restart)
		{
			if (this.wpfHexView.Selection.IsEmpty)
			{
				return new HexBufferPoint?(this.wpfHexView.Caret.Position.Position.ActivePosition.BufferPosition);
			}
			if (restart)
			{
				if ((options & HexViewSearchServiceImpl.OurFindOptions.SearchReverse) == HexViewSearchServiceImpl.OurFindOptions.None)
				{
					return new HexBufferPoint?(this.wpfHexView.Selection.Start);
				}
				return new HexBufferPoint?(this.wpfHexView.Selection.End);
			}
			else
			{
				HexBufferSpan validSpan = this.wpfHexView.BufferLines.BufferSpan;
				if ((options & HexViewSearchServiceImpl.OurFindOptions.SearchReverse) != HexViewSearchServiceImpl.OurFindOptions.None)
				{
					if (this.wpfHexView.Selection.End.Position >= validSpan.Start.Position + 2)
					{
						return new HexBufferPoint?(this.wpfHexView.Selection.End - 2);
					}
					if ((options & HexViewSearchServiceImpl.OurFindOptions.Wrap) != HexViewSearchServiceImpl.OurFindOptions.None)
					{
						return new HexBufferPoint?(validSpan.End);
					}
					return null;
				}
				else
				{
					if (this.wpfHexView.Selection.Start < validSpan.End)
					{
						return new HexBufferPoint?(this.wpfHexView.Selection.Start + 1);
					}
					if ((options & HexViewSearchServiceImpl.OurFindOptions.Wrap) != HexViewSearchServiceImpl.OurFindOptions.None)
					{
						return new HexBufferPoint?(validSpan.Start);
					}
					return null;
				}
			}
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x000A5258 File Offset: 0x000A3458
		public override void FindNext(bool forward)
		{
			this.UseGlobalSettingsIfUiIsHidden(true);
			HexViewSearchServiceImpl.OurFindOptions options = this.GetFindOptions(HexViewSearchServiceImpl.SearchKind.Find, new bool?(forward));
			HexBufferPoint? startingPosition = this.GetStartingPosition(HexViewSearchServiceImpl.SearchKind.Find, options, false);
			this.FindNextCore(options, startingPosition, false);
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x000A5290 File Offset: 0x000A3490
		private void FindNextCore(HexViewSearchServiceImpl.OurFindOptions options, HexBufferPoint? startingPosition, bool isIncrementalSearch)
		{
			this.CancelFindAsyncSearcher();
			if (startingPosition == null)
			{
				return;
			}
			HexViewSearchServiceImpl.SearchOptions searchOptions = new HexViewSearchServiceImpl.SearchOptions(this.wpfHexView.BufferLines.BufferSpan, startingPosition.Value, this.DataKind, this.SearchString, options, this.IsBigEndian);
			HexViewSearchServiceImpl.IAsyncSearcher findAsyncSearcherTmp = null;
			findAsyncSearcherTmp = this.FindAsync(searchOptions, delegate(HexViewSearchServiceImpl.FindAsyncResult result, HexBufferSpan? foundSpan)
			{
				if (this.findAsyncSearcher != findAsyncSearcherTmp)
				{
					return;
				}
				this.CancelFindAsyncSearcher();
				if (foundSpan != null)
				{
					try
					{
						this.isIncrementalSearchCaretMove = isIncrementalSearch;
						this.ShowSearchResult(foundSpan.Value);
					}
					finally
					{
						this.isIncrementalSearchCaretMove = false;
					}
				}
			});
			this.findAsyncSearcher = findAsyncSearcherTmp;
		}

		// Token: 0x0600272A RID: 10026 RVA: 0x000A531D File Offset: 0x000A351D
		private void CancelFindAsyncSearcher()
		{
			HexViewSearchServiceImpl.IAsyncSearcher asyncSearcher = this.findAsyncSearcher;
			if (asyncSearcher != null)
			{
				asyncSearcher.CancelAndDispose();
			}
			this.findAsyncSearcher = null;
		}

		// Token: 0x0600272B RID: 10027 RVA: 0x000A5338 File Offset: 0x000A3538
		private HexViewSearchServiceImpl.IAsyncSearcher FindAsync(HexViewSearchServiceImpl.SearchOptions searchOptions, Action<HexViewSearchServiceImpl.FindAsyncResult, HexBufferSpan?> onCompleted)
		{
			HexSearchService hexSearchService = this.hexSearchServiceFactory.TryCreateHexSearchService(searchOptions.DataKind, searchOptions.SearchString, (searchOptions.FindOptions & HexViewSearchServiceImpl.OurFindOptions.MatchCase) > HexViewSearchServiceImpl.OurFindOptions.None, searchOptions.IsBigEndian);
			if (hexSearchService == null)
			{
				onCompleted(HexViewSearchServiceImpl.FindAsyncResult.InvalidSearchOptions, null);
				return null;
			}
			HexViewSearchServiceImpl.AsyncSearcher searcher = new HexViewSearchServiceImpl.AsyncSearcher(hexSearchService, searchOptions);
			searcher.OnCompleted += onCompleted;
			this.asyncSearchers.Add(searcher);
			this.Searching = (this.asyncSearchers.Count != 0);
			this.StartSearchAsync(searcher).ContinueWith(delegate(Task<HexBufferSpan?> t)
			{
				bool searcherWasCanceled = searcher.Canceled;
				searcher.CancelAndDispose();
				bool flag = this.asyncSearchers.Remove(searcher);
				this.Searching = (this.asyncSearchers.Count != 0);
				AggregateException exception = t.Exception;
				if (flag && !searcherWasCanceled && !t.IsCanceled && !t.IsFaulted)
				{
					searcher.RaiseCompleted(HexViewSearchServiceImpl.FindAsyncResult.HasResult, t.Result);
					return;
				}
				searcher.RaiseCompleted(HexViewSearchServiceImpl.FindAsyncResult.Other, null);
			}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.FromCurrentSynchronizationContext());
			return searcher;
		}

		// Token: 0x0600272C RID: 10028 RVA: 0x000A5404 File Offset: 0x000A3604
		private Task<HexBufferSpan?> StartSearchAsync(HexViewSearchServiceImpl.AsyncSearcher asyncSearcher)
		{
			return Task.Run<HexBufferSpan?>(() => asyncSearcher.Find(), asyncSearcher.CancellationToken);
		}

		// Token: 0x0600272D RID: 10029 RVA: 0x000A543C File Offset: 0x000A363C
		private void CancelAllAsyncSearches()
		{
			foreach (HexViewSearchServiceImpl.AsyncSearcher asyncSearcher in this.asyncSearchers)
			{
				asyncSearcher.CancelAndDispose();
			}
			this.asyncSearchers.Clear();
			this.Searching = (this.asyncSearchers.Count != 0);
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x000A54AC File Offset: 0x000A36AC
		private void ShowSearchResult(HexBufferSpan span)
		{
			this.editorOperations.SelectAndMoveCaret(this.wpfHexView.Caret.Position.Position.ActiveColumn, span.Start, span.End, false);
			if (this.IsSearchControlVisible)
			{
				this.PositionWithoutCoveringSpan(span);
			}
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x000A5502 File Offset: 0x000A3702
		public override void FindNextSelected(bool forward)
		{
			this.FindNextSelectedCore(forward, false);
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x000A550C File Offset: 0x000A370C
		private void FindNextSelectedCore(bool forward, bool restart)
		{
			string newSearchString = this.TryGetSearchStringAtCaret();
			if (newSearchString == null)
			{
				return;
			}
			this.ShowSearchControl(HexViewSearchServiceImpl.SearchKind.Find, false);
			HexViewSearchServiceImpl.OurFindOptions options = HexViewSearchServiceImpl.OurFindOptions.Wrap | HexViewSearchServiceImpl.OurFindOptions.MatchCase;
			if (!forward)
			{
				options |= HexViewSearchServiceImpl.OurFindOptions.SearchReverse;
			}
			HexBufferPoint? startingPosition = this.GetStartingPosition(HexViewSearchServiceImpl.SearchKind.Find, options, restart);
			this.SetSearchString(newSearchString, false);
			this.FindNextCore(options, startingPosition, false);
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x000A5554 File Offset: 0x000A3754
		public override IEnumerable<HexBufferSpan> GetSpans(NormalizedHexBufferSpanCollection spans)
		{
			HexSearchService searchService = this.hexMarkerSearchService;
			if (searchService == null)
			{
				yield break;
			}
			HexBufferSpan validSpan = this.wpfHexView.BufferLines.BufferSpan;
			int lengthLessOne = searchService.ByteCount - 1;
			foreach (HexBufferSpan span in spans)
			{
				HexBufferSpan? overlap = validSpan.Overlap(span);
				if (overlap != null)
				{
					HexBufferPoint start = (validSpan.Start.Position + lengthLessOne <= overlap.Value.Start.Position) ? (overlap.Value.Start - lengthLessOne) : validSpan.Start;
					HexBufferPoint end = new HexBufferPoint(validSpan.Buffer, HexPosition.Min(overlap.Value.End.Position + lengthLessOne, validSpan.End));
					foreach (HexBufferSpan res in searchService.FindAll(HexBufferSpan.FromBounds(start, end), start, HexFindOptions.None, CancellationToken.None))
					{
						yield return res;
					}
					IEnumerator<HexBufferSpan> enumerator2 = null;
				}
			}
			IEnumerator<HexBufferSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x000A556B File Offset: 0x000A376B
		public override void RegisterHexMarkerListener(IHexMarkerListener listener)
		{
			this.listeners.Add(listener);
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x000A5579 File Offset: 0x000A3779
		private void RestartSearchAndUpdateMarkers()
		{
			if (!this.IsSearchControlVisible)
			{
				return;
			}
			this.UpdateHexMarkerSearch();
			this.RestartSearch();
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x000A5590 File Offset: 0x000A3790
		private void RestartSearch()
		{
			if (!this.IsSearchControlVisible)
			{
				return;
			}
			if (this.SearchString.Length == 0)
			{
				return;
			}
			HexViewSearchServiceImpl.OurFindOptions options = this.GetFindOptions(this.searchKind, null);
			HexBufferPoint? startingPosition = this.GetStartingPosition(this.searchKind, options, true);
			this.FindNextCore(options, startingPosition, this.searchKind == HexViewSearchServiceImpl.SearchKind.IncrementalSearchBackward || this.searchKind == HexViewSearchServiceImpl.SearchKind.IncrementalSearchForward);
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x000A55F8 File Offset: 0x000A37F8
		private void UpdateHexMarkerSearch()
		{
			this.CancelAsyncSearch();
			if (!this.IsSearchControlVisible)
			{
				return;
			}
			HexViewSearchServiceImpl.OurFindOptions options = this.GetFindOptions(HexViewSearchServiceImpl.SearchKind.Find, new bool?(true));
			HexBufferSpan searchRange = this.wpfHexView.BufferLines.BufferSpan;
			HexBufferPoint startingPosition = searchRange.Start;
			if (searchRange.Span.Contains(this.lastMatch))
			{
				startingPosition = new HexBufferPoint(searchRange.Buffer, this.lastMatch);
				options |= HexViewSearchServiceImpl.OurFindOptions.Wrap;
			}
			HexViewSearchServiceImpl.SearchOptions searchOptions = new HexViewSearchServiceImpl.SearchOptions(searchRange, startingPosition, this.DataKind, this.SearchString, options, this.IsBigEndian);
			HexViewSearchServiceImpl.IAsyncSearcher searcher = null;
			searcher = this.FindAsync(searchOptions, delegate(HexViewSearchServiceImpl.FindAsyncResult result, HexBufferSpan? foundSpan)
			{
				if (result == HexViewSearchServiceImpl.FindAsyncResult.InvalidSearchOptions)
				{
					bool flag = this.hexMarkerSearchService != null;
					this.hexMarkerSearchService = null;
					if (flag)
					{
						this.RefreshAllTags();
					}
					this.FoundMatch = (this.SearchString.Length == 0);
					return;
				}
				if (result == HexViewSearchServiceImpl.FindAsyncResult.HasResult && searcher != null && searcher.HexSearchService == this.hexMarkerSearchService)
				{
					this.FoundMatch = (foundSpan != null);
					this.lastMatch = ((foundSpan == null) ? HexPosition.Zero : foundSpan.Value.Span.Start);
				}
			});
			HexViewSearchServiceImpl.IAsyncSearcher searcher2 = searcher;
			this.hexMarkerSearchService = ((searcher2 != null) ? searcher2.HexSearchService : null);
			this.RefreshAllTags();
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x000A56D3 File Offset: 0x000A38D3
		private void CancelAsyncSearch()
		{
			HexViewSearchServiceImpl.IAsyncSearcher asyncSearcher = this.hexMarkerAsyncSearcher;
			if (asyncSearcher != null)
			{
				asyncSearcher.CancelAndDispose();
			}
			this.hexMarkerAsyncSearcher = null;
			this.hexMarkerSearchService = null;
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x000A56F4 File Offset: 0x000A38F4
		private void RefreshAllTags()
		{
			HexBufferSpan span = new HexBufferSpan(this.wpfHexView.Buffer, HexSpan.FromBounds(HexPosition.Zero, HexPosition.MaxEndPosition));
			foreach (IHexMarkerListener hexMarkerListener in this.listeners)
			{
				hexMarkerListener.RaiseTagsChanged(span);
			}
		}

		// Token: 0x06002738 RID: 10040 RVA: 0x000A5768 File Offset: 0x000A3968
		private void WpfHexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			if (!this.IsSearchControlVisible)
			{
				return;
			}
			if (e.OldViewState.ViewportWidth != e.NewViewState.ViewportWidth)
			{
				this.RepositionControl(true);
			}
			else if (e.OldViewState.ViewportHeight != e.NewViewState.ViewportHeight)
			{
				this.RepositionControl(true);
			}
			if (e.OldVersion != e.NewVersion)
			{
				this.CancelIncrementalSearchAndUpdateMarkers();
			}
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x000A57D2 File Offset: 0x000A39D2
		private void WpfHexView_BufferLinesChanged(object sender, BufferLinesChangedEventArgs e)
		{
			this.CancelIncrementalSearchAndUpdateMarkers();
		}

		// Token: 0x0600273A RID: 10042 RVA: 0x000A57DA File Offset: 0x000A39DA
		private void Buffer_BufferSpanInvalidated(object sender, HexBufferSpanInvalidatedEventArgs e)
		{
			this.CancelIncrementalSearchAndUpdateMarkers();
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x000A57E2 File Offset: 0x000A39E2
		private void CancelIncrementalSearchAndUpdateMarkers()
		{
			this.CancelIncrementalSearch();
			this.UpdateHexMarkerSearch();
		}

		// Token: 0x0600273C RID: 10044 RVA: 0x000A57F0 File Offset: 0x000A39F0
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.CloseSearchControl();
			this.CancelAllAsyncSearches();
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.LayoutChanged -= this.WpfHexView_LayoutChanged;
			this.wpfHexView.BufferLinesChanged -= this.WpfHexView_BufferLinesChanged;
			this.wpfHexView.Buffer.BufferSpanInvalidated -= this.Buffer_BufferSpanInvalidated;
		}

		// Token: 0x04000F14 RID: 3860
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-Search")]
		[HexLayerKind(HexLayerKind.Overlay)]
		private static HexAdornmentLayerDefinition searchServiceAdornmentLayerDefinition;

		// Token: 0x04000F15 RID: 3861
		private bool foundMatch;

		// Token: 0x04000F16 RID: 3862
		private bool searching;

		// Token: 0x04000F17 RID: 3863
		private string searchString;

		// Token: 0x04000F18 RID: 3864
		private string replaceString;

		// Token: 0x04000F19 RID: 3865
		private bool matchCase;

		// Token: 0x04000F1A RID: 3866
		private bool isBigEndian;

		// Token: 0x04000F1B RID: 3867
		private readonly ObservableCollection<DataKindVM> dataKinds;

		// Token: 0x04000F1C RID: 3868
		private DataKindVM selectedDataKindVM;

		// Token: 0x04000F1D RID: 3869
		private static readonly DataKindVM[] dataKindVMList = new DataKindVM[]
		{
			new DataKindVM(HexDataKind.Bytes, "Hex", dnSpy_Resources.ShortCutKeyAltH),
			new DataKindVM(HexDataKind.Utf8String, HexViewSearchServiceImpl.GetStringDataKind("UTF-8"), dnSpy_Resources.ShortCutKeyAlt8),
			new DataKindVM(HexDataKind.Utf16String, HexViewSearchServiceImpl.GetStringDataKind("Unicode"), dnSpy_Resources.ShortCutKeyAltU),
			new DataKindVM(HexDataKind.Byte, "Byte", null),
			new DataKindVM(HexDataKind.SByte, "SByte", null),
			new DataKindVM(HexDataKind.Int16, "Int16", null),
			new DataKindVM(HexDataKind.UInt16, "UInt16", null),
			new DataKindVM(HexDataKind.Int32, "Int32", null),
			new DataKindVM(HexDataKind.UInt32, "UInt32", null),
			new DataKindVM(HexDataKind.Int64, "Int64", null),
			new DataKindVM(HexDataKind.UInt64, "UInt64", null),
			new DataKindVM(HexDataKind.Single, "Single", null),
			new DataKindVM(HexDataKind.Double, "Double", null)
		};

		// Token: 0x04000F1E RID: 3870
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000F1F RID: 3871
		private readonly HexEditorOperations editorOperations;

		// Token: 0x04000F20 RID: 3872
		private readonly HexSearchServiceFactory hexSearchServiceFactory;

		// Token: 0x04000F21 RID: 3873
		private readonly SearchSettings searchSettings;

		// Token: 0x04000F22 RID: 3874
		private readonly IMessageBoxService messageBoxService;

		// Token: 0x04000F23 RID: 3875
		private readonly List<IHexMarkerListener> listeners;

		// Token: 0x04000F24 RID: 3876
		private SearchControl searchControl;

		// Token: 0x04000F25 RID: 3877
		private HexViewSearchServiceImpl.SearchControlPosition searchControlPosition;

		// Token: 0x04000F26 RID: 3878
		private HexAdornmentLayer layer;

		// Token: 0x04000F27 RID: 3879
		private bool isIncrementalSearchCaretMove;

		// Token: 0x04000F28 RID: 3880
		private bool disableSaveSettings;

		// Token: 0x04000F29 RID: 3881
		private HexViewSearchServiceImpl.SearchKind searchKind;

		// Token: 0x04000F2A RID: 3882
		private bool inIncrementalSearch;

		// Token: 0x04000F2B RID: 3883
		private HexBufferPoint? incrementalStartPosition;

		// Token: 0x04000F2C RID: 3884
		private HexViewSearchServiceImpl.IAsyncSearcher findAsyncSearcher;

		// Token: 0x04000F2D RID: 3885
		private readonly List<HexViewSearchServiceImpl.AsyncSearcher> asyncSearchers = new List<HexViewSearchServiceImpl.AsyncSearcher>();

		// Token: 0x04000F2E RID: 3886
		private HexPosition lastMatch;

		// Token: 0x04000F2F RID: 3887
		private HexSearchService hexMarkerSearchService;

		// Token: 0x04000F30 RID: 3888
		private HexViewSearchServiceImpl.IAsyncSearcher hexMarkerAsyncSearcher;

		// Token: 0x02000ABE RID: 2750
		private enum SearchKind
		{
			// Token: 0x04001E8E RID: 7822
			None,
			// Token: 0x04001E8F RID: 7823
			Find,
			// Token: 0x04001E90 RID: 7824
			Replace,
			// Token: 0x04001E91 RID: 7825
			IncrementalSearchForward,
			// Token: 0x04001E92 RID: 7826
			IncrementalSearchBackward
		}

		// Token: 0x02000ABF RID: 2751
		private enum SearchControlPosition
		{
			// Token: 0x04001E94 RID: 7828
			TopRight,
			// Token: 0x04001E95 RID: 7829
			BottomRight,
			// Token: 0x04001E96 RID: 7830
			Default = 0
		}

		// Token: 0x02000AC0 RID: 2752
		[Flags]
		private enum OurFindOptions
		{
			// Token: 0x04001E98 RID: 7832
			None = 0,
			// Token: 0x04001E99 RID: 7833
			SearchReverse = 1,
			// Token: 0x04001E9A RID: 7834
			Wrap = 2,
			// Token: 0x04001E9B RID: 7835
			NoOverlaps = 1073741824,
			// Token: 0x04001E9C RID: 7836
			MatchCase = -2147483648
		}

		// Token: 0x02000AC1 RID: 2753
		private sealed class PositionInfo
		{
			// Token: 0x170011F2 RID: 4594
			// (get) Token: 0x060044CB RID: 17611 RVA: 0x0010023B File Offset: 0x000FE43B
			public HexViewSearchServiceImpl.SearchControlPosition Position { get; }

			// Token: 0x170011F3 RID: 4595
			// (get) Token: 0x060044CC RID: 17612 RVA: 0x00100243 File Offset: 0x000FE443
			public Rect Rect { get; }

			// Token: 0x170011F4 RID: 4596
			// (get) Token: 0x060044CD RID: 17613 RVA: 0x0010024B File Offset: 0x000FE44B
			// (set) Token: 0x060044CE RID: 17614 RVA: 0x00100253 File Offset: 0x000FE453
			public bool IntersectsSpan { get; set; }

			// Token: 0x060044CF RID: 17615 RVA: 0x0010025C File Offset: 0x000FE45C
			public PositionInfo(HexViewSearchServiceImpl.SearchControlPosition position, Rect rect)
			{
				this.Position = position;
				this.Rect = rect;
				this.IntersectsSpan = false;
			}
		}

		// Token: 0x02000AC2 RID: 2754
		private enum FindAsyncResult
		{
			// Token: 0x04001EA1 RID: 7841
			InvalidSearchOptions,
			// Token: 0x04001EA2 RID: 7842
			HasResult,
			// Token: 0x04001EA3 RID: 7843
			Other
		}

		// Token: 0x02000AC3 RID: 2755
		private sealed class SearchOptions
		{
			// Token: 0x170011F5 RID: 4597
			// (get) Token: 0x060044D0 RID: 17616 RVA: 0x00100279 File Offset: 0x000FE479
			public HexBufferSpan SearchRange { get; }

			// Token: 0x170011F6 RID: 4598
			// (get) Token: 0x060044D1 RID: 17617 RVA: 0x00100281 File Offset: 0x000FE481
			public HexBufferPoint StartingPosition { get; }

			// Token: 0x170011F7 RID: 4599
			// (get) Token: 0x060044D2 RID: 17618 RVA: 0x00100289 File Offset: 0x000FE489
			public HexDataKind DataKind { get; }

			// Token: 0x170011F8 RID: 4600
			// (get) Token: 0x060044D3 RID: 17619 RVA: 0x00100291 File Offset: 0x000FE491
			public string SearchString { get; }

			// Token: 0x170011F9 RID: 4601
			// (get) Token: 0x060044D4 RID: 17620 RVA: 0x00100299 File Offset: 0x000FE499
			public HexViewSearchServiceImpl.OurFindOptions FindOptions { get; }

			// Token: 0x170011FA RID: 4602
			// (get) Token: 0x060044D5 RID: 17621 RVA: 0x001002A1 File Offset: 0x000FE4A1
			public bool IsBigEndian { get; }

			// Token: 0x060044D6 RID: 17622 RVA: 0x001002A9 File Offset: 0x000FE4A9
			public SearchOptions(HexBufferSpan searchRange, HexBufferPoint startingPosition, HexDataKind dataKind, string searchString, HexViewSearchServiceImpl.OurFindOptions findOptions, bool isBigEndian)
			{
				this.SearchRange = searchRange;
				this.StartingPosition = startingPosition;
				this.DataKind = dataKind;
				this.SearchString = searchString;
				this.FindOptions = findOptions;
				this.IsBigEndian = isBigEndian;
			}
		}

		// Token: 0x02000AC4 RID: 2756
		private interface IAsyncSearcher
		{
			// Token: 0x170011FB RID: 4603
			// (get) Token: 0x060044D7 RID: 17623
			HexSearchService HexSearchService { get; }

			// Token: 0x060044D8 RID: 17624
			void CancelAndDispose();
		}

		// Token: 0x02000AC5 RID: 2757
		private sealed class AsyncSearcher : HexViewSearchServiceImpl.IAsyncSearcher
		{
			// Token: 0x170011FC RID: 4604
			// (get) Token: 0x060044D9 RID: 17625 RVA: 0x001002DE File Offset: 0x000FE4DE
			public HexSearchService HexSearchService { get; }

			// Token: 0x170011FD RID: 4605
			// (get) Token: 0x060044DA RID: 17626 RVA: 0x001002E6 File Offset: 0x000FE4E6
			public HexViewSearchServiceImpl.SearchOptions SearchOptions { get; }

			// Token: 0x170011FE RID: 4606
			// (get) Token: 0x060044DB RID: 17627 RVA: 0x001002EE File Offset: 0x000FE4EE
			public CancellationToken CancellationToken { get; }

			// Token: 0x170011FF RID: 4607
			// (get) Token: 0x060044DC RID: 17628 RVA: 0x001002F6 File Offset: 0x000FE4F6
			// (set) Token: 0x060044DD RID: 17629 RVA: 0x001002FE File Offset: 0x000FE4FE
			public bool Canceled { get; private set; }

			// Token: 0x140000F5 RID: 245
			// (add) Token: 0x060044DE RID: 17630 RVA: 0x00100308 File Offset: 0x000FE508
			// (remove) Token: 0x060044DF RID: 17631 RVA: 0x00100340 File Offset: 0x000FE540
			public event Action<HexViewSearchServiceImpl.FindAsyncResult, HexBufferSpan?> OnCompleted;

			// Token: 0x060044E0 RID: 17632 RVA: 0x00100375 File Offset: 0x000FE575
			public AsyncSearcher(HexSearchService hexSearchService, HexViewSearchServiceImpl.SearchOptions searchOptions)
			{
				this.HexSearchService = hexSearchService;
				this.SearchOptions = searchOptions;
				this.cancellationTokenSource = new CancellationTokenSource();
				this.CancellationToken = this.cancellationTokenSource.Token;
			}

			// Token: 0x060044E1 RID: 17633 RVA: 0x001003A7 File Offset: 0x000FE5A7
			public HexBufferSpan? Find()
			{
				return this.HexSearchService.Find(this.SearchOptions.SearchRange, this.SearchOptions.StartingPosition, HexViewSearchServiceImpl.ToHexFindOptions(this.SearchOptions.FindOptions), this.CancellationToken);
			}

			// Token: 0x060044E2 RID: 17634 RVA: 0x001003E0 File Offset: 0x000FE5E0
			public void RaiseCompleted(HexViewSearchServiceImpl.FindAsyncResult result, HexBufferSpan? span)
			{
				Action<HexViewSearchServiceImpl.FindAsyncResult, HexBufferSpan?> onCompleted = this.OnCompleted;
				if (onCompleted == null)
				{
					return;
				}
				onCompleted(result, span);
			}

			// Token: 0x060044E3 RID: 17635 RVA: 0x001003F4 File Offset: 0x000FE5F4
			public void CancelAndDispose()
			{
				this.Canceled = true;
				this.Cancel();
				this.Dispose();
			}

			// Token: 0x060044E4 RID: 17636 RVA: 0x00100409 File Offset: 0x000FE609
			private void Cancel()
			{
				if (!this.disposed)
				{
					this.cancellationTokenSource.Cancel();
				}
			}

			// Token: 0x060044E5 RID: 17637 RVA: 0x0010041E File Offset: 0x000FE61E
			private void Dispose()
			{
				this.disposed = true;
				this.cancellationTokenSource.Dispose();
			}

			// Token: 0x04001EAC RID: 7852
			private readonly CancellationTokenSource cancellationTokenSource;

			// Token: 0x04001EAE RID: 7854
			private bool disposed;
		}
	}
}
