using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x0200018E RID: 398
	internal sealed class SearchService : ViewModelBase, ISearchService
	{
		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x0003D20D File Offset: 0x0003B40D
		public bool FoundMatch
		{
			get
			{
				return this.foundSomething;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x0003D215 File Offset: 0x0003B415
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x0003D21D File Offset: 0x0003B41D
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

		// Token: 0x06000D5E RID: 3422 RVA: 0x0003D228 File Offset: 0x0003B428
		private void SetSearchString(string newSearchString, bool canSearch = true)
		{
			bool restartSearch = false;
			bool updateMarkers = false;
			if (this.searchString != newSearchString)
			{
				this.searchString = (newSearchString ?? string.Empty);
				this.SaveSettings();
				base.OnPropertyChanged("SearchString");
				restartSearch = true;
				updateMarkers = true;
			}
			if (updateMarkers)
			{
				this.UpdateTextMarkerSearch();
			}
			if (restartSearch && canSearch)
			{
				this.RestartSearch();
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0003D280 File Offset: 0x0003B480
		public string ToggleReplaceModeToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_ToggleReplaceModeToolTip, null);
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x0003D28D File Offset: 0x0003B48D
		public string FindPreviousToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_FindPreviousToolTip, dnSpy_Resources.ShortCutKeyShiftF3);
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0003D29E File Offset: 0x0003B49E
		public string FindNextToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_FindNextToolTip, dnSpy_Resources.ShortCutKeyF3);
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x0003D2AF File Offset: 0x0003B4AF
		public string CloseToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_CloseToolTip, dnSpy_Resources.ShortCutKeyEsc);
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0003D2C0 File Offset: 0x0003B4C0
		public string ReplaceNextToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_ReplaceNextToolTip, dnSpy_Resources.ShortCutKeyAltR);
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0003D2D1 File Offset: 0x0003B4D1
		public string ReplaceAllToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_ReplaceAllToolTip, dnSpy_Resources.ShortCutKeyAltA);
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x0003D2E2 File Offset: 0x0003B4E2
		public string MatchCaseToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_MatchCaseToolTip, dnSpy_Resources.ShortCutKeyAltC);
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x0003D2F3 File Offset: 0x0003B4F3
		public string MatchWholeWordToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_MatchWholeWordToolTip, dnSpy_Resources.ShortCutKeyAltW);
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x0003D304 File Offset: 0x0003B504
		public string UseRegularExpressionsToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Search_UseRegularExpressionsToolTip, dnSpy_Resources.ShortCutKeyAltE);
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x0003D315 File Offset: 0x0003B515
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

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x0003D329 File Offset: 0x0003B529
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

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x0003D33D File Offset: 0x0003B53D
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

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x0003D351 File Offset: 0x0003B551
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

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x0003D370 File Offset: 0x0003B570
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

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x0003D38F File Offset: 0x0003B58F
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

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x0003D3AE File Offset: 0x0003B5AE
		// (set) Token: 0x06000D6F RID: 3439 RVA: 0x0003D3B6 File Offset: 0x0003B5B6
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
					base.OnPropertyChanged("ReplaceString");
				}
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x0003D3E7 File Offset: 0x0003B5E7
		// (set) Token: 0x06000D71 RID: 3441 RVA: 0x0003D3EF File Offset: 0x0003B5EF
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
					base.OnPropertyChanged("MatchCase");
					this.RestartSearchAndUpdateMarkers();
				}
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x0003D418 File Offset: 0x0003B618
		// (set) Token: 0x06000D73 RID: 3443 RVA: 0x0003D420 File Offset: 0x0003B620
		public bool MatchWholeWords
		{
			get
			{
				return this.matchWholeWords;
			}
			set
			{
				if (this.matchWholeWords != value)
				{
					this.matchWholeWords = value;
					this.SaveSettings();
					base.OnPropertyChanged("MatchWholeWords");
					this.RestartSearchAndUpdateMarkers();
				}
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x0003D449 File Offset: 0x0003B649
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x0003D451 File Offset: 0x0003B651
		public bool UseRegularExpressions
		{
			get
			{
				return this.useRegularExpressions;
			}
			set
			{
				if (this.useRegularExpressions != value)
				{
					this.useRegularExpressions = value;
					this.SaveSettings();
					base.OnPropertyChanged("UseRegularExpressions");
					this.RestartSearchAndUpdateMarkers();
				}
			}
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0003D47C File Offset: 0x0003B67C
		public SearchService(IWpfTextView wpfTextView, ITextSearchService2 textSearchService2, ISearchSettings searchSettings, IMessageBoxService messageBoxService, ITextStructureNavigator textStructureNavigator, Lazy<IReplaceListenerProvider>[] replaceListenerProviders, IEditorOperationsFactoryService editorOperationsFactoryService)
		{
			if (editorOperationsFactoryService == null)
			{
				throw new ArgumentNullException("editorOperationsFactoryService");
			}
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			this.editorOperations = editorOperationsFactoryService.GetEditorOperations(wpfTextView);
			if (textSearchService2 == null)
			{
				throw new ArgumentNullException("textSearchService2");
			}
			this.textSearchService2 = textSearchService2;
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
			if (textStructureNavigator == null)
			{
				throw new ArgumentNullException("textStructureNavigator");
			}
			this.textStructureNavigator = textStructureNavigator;
			if (replaceListenerProviders == null)
			{
				throw new ArgumentNullException("replaceListenerProviders");
			}
			this.replaceListenerProviders = replaceListenerProviders;
			this.listeners = new List<ITextMarkerListener>();
			this.searchString = string.Empty;
			this.replaceString = string.Empty;
			this.searchKind = SearchService.SearchKind.None;
			this.searchControlPosition = SearchService.SearchControlPosition.TopRight;
			wpfTextView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.Find, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.ShowFind();
			}));
			wpfTextView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.Replace, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.ShowReplace();
			}));
			wpfTextView.Closed += this.WpfTextView_Closed;
			this.UseGlobalSettings(true);
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0003D5CC File Offset: 0x0003B7CC
		public CommandTargetStatus CanExecuteSearchControl(Guid group, int cmdId)
		{
			if (this.wpfTextView.IsClosed)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (!this.IsSearchControlVisible)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (this.inIncrementalSearch && group == CommandConstants.TextEditorGroup && (cmdId <= 3 || cmdId - 34 <= 8))
			{
				return CommandTargetStatus.Handled;
			}
			if (group == CommandConstants.TextEditorGroup && cmdId == 75)
			{
				return CommandTargetStatus.Handled;
			}
			if (!this.searchControl.IsKeyboardFocusWithin)
			{
				return CommandTargetStatus.NotHandled;
			}
			return CommandTargetStatus.LetWpfHandleCommand;
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0003D63C File Offset: 0x0003B83C
		public CommandTargetStatus ExecuteSearchControl(Guid group, int cmdId, object args, ref object result)
		{
			if (this.wpfTextView.IsClosed)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (!this.IsSearchControlVisible)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.TextEditorGroup && cmdId == 75)
			{
				if (this.inIncrementalSearch)
				{
					this.wpfTextView.Selection.Clear();
				}
				this.CloseSearchControl();
				return CommandTargetStatus.Handled;
			}
			if (this.inIncrementalSearch)
			{
				if (group == CommandConstants.TextEditorGroup)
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
						if (cmdId - 34 <= 8)
						{
							return CommandTargetStatus.NotHandled;
						}
						break;
					}
				}
				else
				{
					if (group == CommandConstants.TextReferenceGroup && (cmdId == 4 || cmdId == 0))
					{
						this.CancelIncrementalSearch();
						return CommandTargetStatus.Handled;
					}
					if (group == CommandConstants.StandardGroup && cmdId - 8 <= 1)
					{
						return CommandTargetStatus.NotHandled;
					}
				}
				this.CancelIncrementalSearch();
			}
			if (!this.searchControl.IsKeyboardFocusWithin)
			{
				return CommandTargetStatus.NotHandled;
			}
			return CommandTargetStatus.LetWpfHandleCommand;
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0003D7A4 File Offset: 0x0003B9A4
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

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x0003D7E0 File Offset: 0x0003B9E0
		private bool IsSearchControlVisible
		{
			get
			{
				return this.layer != null && !this.layer.IsEmpty;
			}
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0003D7FA File Offset: 0x0003B9FA
		private void UseGlobalSettingsIfUiIsHidden(bool canOverwriteSearchString)
		{
			if (!this.IsSearchControlVisible)
			{
				this.UseGlobalSettings(canOverwriteSearchString);
			}
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0003D80C File Offset: 0x0003BA0C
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
				this.MatchWholeWords = this.searchSettings.MatchWholeWords;
				this.UseRegularExpressions = this.searchSettings.UseRegularExpressions;
				this.disableSaveSettings = false;
			}
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0003D887 File Offset: 0x0003BA87
		private void SaveSettings()
		{
			if (!this.disableSaveSettings)
			{
				this.searchSettings.SaveSettings(this.SearchString, this.ReplaceString, this.MatchCase, this.MatchWholeWords, this.UseRegularExpressions);
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0003D8BC File Offset: 0x0003BABC
		private void ShowSearchControl(SearchService.SearchKind searchKind, bool canOverwriteSearchString)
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
					this.MatchWholeWords = !this.MatchWholeWords;
				}, null), new KeyGesture(Key.W, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
				{
					this.UseRegularExpressions = !this.UseRegularExpressions;
				}, null), new KeyGesture(Key.E, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(this.ReplaceNextCommand, new KeyGesture(Key.R, ModifierKeys.Alt)));
				this.searchControl.InputBindings.Add(new KeyBinding(this.ReplaceAllCommand, new KeyGesture(Key.A, ModifierKeys.Alt)));
				this.searchControl.AddHandler(UIElement.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.SearchControl_GotKeyboardFocus), true);
				this.searchControl.AddHandler(UIElement.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.SearchControl_LostKeyboardFocus), true);
				this.searchControl.AddHandler(UIElement.MouseDownEvent, new MouseButtonEventHandler(this.SearchControl_MouseDown), true);
				SearchService.SelectAllWhenFocused(this.searchControl.searchStringTextBox);
				SearchService.SelectAllWhenFocused(this.searchControl.replaceStringTextBox);
				this.searchControl.SizeChanged += this.SearchControl_SizeChanged;
				this.searchControl.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			}
			if (this.layer == null)
			{
				this.layer = this.wpfTextView.GetAdornmentLayer("dnSpy-Search");
			}
			if (this.layer.IsEmpty)
			{
				this.layer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, this.searchControl, null);
				this.wpfTextView.LayoutChanged += this.WpfTextView_LayoutChanged;
			}
			this.SetSearchKind(searchKind);
			this.RepositionControl(false);
			if (!isSearchControlVisible)
			{
				this.UpdateTextMarkerSearch();
			}
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0003DD3C File Offset: 0x0003BF3C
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

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0003DD6D File Offset: 0x0003BF6D
		public bool HasSearchControlFocus
		{
			get
			{
				return this.searchControl != null && this.searchControl.IsKeyboardFocusWithin;
			}
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0003DD84 File Offset: 0x0003BF84
		private void SearchControl_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			base.OnPropertyChanged("HasSearchControlFocus");
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0003DD91 File Offset: 0x0003BF91
		private void SearchControl_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.CloseSearchControlIfIncrementalSearch();
			base.OnPropertyChanged("HasSearchControlFocus");
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0003DDA4 File Offset: 0x0003BFA4
		private void SearchControl_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.CloseSearchControlIfIncrementalSearch();
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0003DDAC File Offset: 0x0003BFAC
		private void CloseSearchControlIfIncrementalSearch()
		{
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			if (this.inIncrementalSearch)
			{
				this.CloseSearchControl();
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x0003DDCA File Offset: 0x0003BFCA
		public bool ShowReplaceRow
		{
			get
			{
				return this.searchKind == SearchService.SearchKind.Replace;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x0003DDD5 File Offset: 0x0003BFD5
		public bool ShowOptionsRow
		{
			get
			{
				return this.searchKind == SearchService.SearchKind.Find || this.searchKind == SearchService.SearchKind.Replace;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0003DDEB File Offset: 0x0003BFEB
		public bool IsReplaceMode
		{
			get
			{
				return this.searchKind == SearchService.SearchKind.Replace;
			}
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0003DDF8 File Offset: 0x0003BFF8
		private void SetSearchKind(SearchService.SearchKind value)
		{
			if (this.IsSearchControlVisible && this.searchKind == value)
			{
				return;
			}
			this.searchKind = value;
			if (this.searchKind == SearchService.SearchKind.IncrementalSearchForward || this.searchKind == SearchService.SearchKind.IncrementalSearchBackward)
			{
				this.wpfTextView.VisualElement.Focus();
				if (!this.inIncrementalSearch)
				{
					this.wpfTextView.Caret.PositionChanged += this.Caret_PositionChanged;
				}
				this.inIncrementalSearch = true;
			}
			else
			{
				this.CleanUpIncrementalSearch();
			}
			base.OnPropertyChanged("ShowReplaceRow");
			base.OnPropertyChanged("ShowOptionsRow");
			base.OnPropertyChanged("IsReplaceMode");
			base.OnPropertyChanged("CanReplace");
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0003DEA0 File Offset: 0x0003C0A0
		private void CancelIncrementalSearch()
		{
			if (!this.inIncrementalSearch)
			{
				return;
			}
			this.CloseSearchControl();
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0003DEB1 File Offset: 0x0003C0B1
		private void CleanUpIncrementalSearch()
		{
			if (!this.inIncrementalSearch)
			{
				return;
			}
			this.wpfTextView.Caret.PositionChanged -= this.Caret_PositionChanged;
			this.inIncrementalSearch = false;
			this.incrementalStartPosition = null;
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0003DEEB File Offset: 0x0003C0EB
		private void Caret_PositionChanged(object sender, CaretPositionChangedEventArgs e)
		{
			if (!this.isIncrementalSearchCaretMove)
			{
				this.CancelIncrementalSearch();
			}
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0003DEFC File Offset: 0x0003C0FC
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

		// Token: 0x06000D8D RID: 3469 RVA: 0x0003DF60 File Offset: 0x0003C160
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

		// Token: 0x06000D8E RID: 3470 RVA: 0x0003DFC3 File Offset: 0x0003C1C3
		private void RepositionControl(bool recalcSize = false)
		{
			if (recalcSize)
			{
				this.searchControl.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			}
			this.PositionSearchControl(SearchService.SearchControlPosition.TopRight);
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x0003DFF4 File Offset: 0x0003C1F4
		private Rect TopRightRect
		{
			get
			{
				return new Rect(this.wpfTextView.ViewportWidth - this.searchControl.DesiredSize.Width, 0.0, this.searchControl.DesiredSize.Width, this.searchControl.DesiredSize.Height);
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x0003E054 File Offset: 0x0003C254
		private Rect BottomRightRect
		{
			get
			{
				return new Rect(this.wpfTextView.ViewportWidth - this.searchControl.DesiredSize.Width, this.wpfTextView.ViewportHeight - this.searchControl.DesiredSize.Height, this.searchControl.DesiredSize.Width, this.searchControl.DesiredSize.Height);
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0003E0CA File Offset: 0x0003C2CA
		private void PositionSearchControl(Rect rect)
		{
			this.PositionSearchControl(rect.Left, rect.Top);
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0003E0E0 File Offset: 0x0003C2E0
		private void PositionSearchControl(double left, double top)
		{
			if (Canvas.GetLeft(this.searchControl) == left && Canvas.GetTop(this.searchControl) == top)
			{
				return;
			}
			Canvas.SetLeft(this.searchControl, left);
			Canvas.SetTop(this.searchControl, top);
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0003E117 File Offset: 0x0003C317
		private void PositionWithoutCoveringSpan(SnapshotSpan span)
		{
			this.PositionSearchControl(this.GetsearchControlPosition(span));
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0003E126 File Offset: 0x0003C326
		private void PositionSearchControl(SearchService.SearchControlPosition position)
		{
			if (position == SearchService.SearchControlPosition.TopRight)
			{
				this.searchControlPosition = position;
				this.PositionSearchControl(this.TopRightRect);
				return;
			}
			if (position != SearchService.SearchControlPosition.BottomRight)
			{
				throw new InvalidOperationException();
			}
			this.searchControlPosition = position;
			this.PositionSearchControl(this.BottomRightRect);
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0003E15E File Offset: 0x0003C35E
		private void SearchControl_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			this.PositionSearchControl(this.searchControlPosition);
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x0003E16C File Offset: 0x0003C36C
		private SearchService.SearchControlPosition GetsearchControlPosition(SnapshotSpan span)
		{
			if (!this.IsSearchControlVisible)
			{
				return SearchService.SearchControlPosition.TopRight;
			}
			SearchService.PositionInfo[] infos = new SearchService.PositionInfo[]
			{
				new SearchService.PositionInfo(SearchService.SearchControlPosition.TopRight, this.TopRightRect),
				new SearchService.PositionInfo(SearchService.SearchControlPosition.BottomRight, this.BottomRightRect)
			};
			foreach (ITextViewLine line in this.wpfTextView.TextViewLines.GetTextViewLinesIntersectingSpan(span))
			{
				foreach (SearchService.PositionInfo info in infos)
				{
					if (this.Intersects(span, line, info.Rect))
					{
						info.IntersectsSpan = true;
					}
				}
			}
			SearchService.PositionInfo positionInfo;
			if ((positionInfo = infos.FirstOrDefault((SearchService.PositionInfo a) => !a.IntersectsSpan)) == null)
			{
				positionInfo = infos.First((SearchService.PositionInfo a) => a.Position == SearchService.SearchControlPosition.TopRight);
			}
			return positionInfo.Position;
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0003E274 File Offset: 0x0003C474
		private bool Intersects(SnapshotSpan fullSpan, ITextViewLine line, Rect rect)
		{
			SnapshotSpan? span = fullSpan.Intersection(line.ExtentIncludingLineBreak);
			if (span == null || span.Value.Length == 0)
			{
				return false;
			}
			TextBounds start = line.GetExtendedCharacterBounds(span.Value.Start);
			TextBounds end = line.GetExtendedCharacterBounds(span.Value.End - 1);
			double left = Math.Min(start.Left, end.Left) - this.wpfTextView.ViewportLeft;
			double top = Math.Min(start.Top, end.Top) - this.wpfTextView.ViewportTop;
			double right = Math.Max(start.Right, end.Right) - this.wpfTextView.ViewportLeft;
			double bottom = Math.Max(start.Bottom, end.Bottom) - this.wpfTextView.ViewportTop;
			if (left > right || top > bottom)
			{
				return false;
			}
			Rect r = new Rect(left, top, right - left, bottom - top);
			return r.IntersectsWith(rect);
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x0003E394 File Offset: 0x0003C594
		private void CloseSearchControl()
		{
			if (this.layer == null || this.layer.IsEmpty)
			{
				return;
			}
			this.CleanUpIncrementalSearch();
			this.layer.RemoveAllAdornments();
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
			this.findResultCollection = null;
			this.RefreshAllTags();
			this.wpfTextView.VisualElement.Focus();
			this.searchKind = SearchService.SearchKind.None;
			this.searchControlPosition = SearchService.SearchControlPosition.TopRight;
			this.SaveSettings();
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0003E414 File Offset: 0x0003C614
		private string TryGetSearchStringAtPoint(VirtualSnapshotPoint point)
		{
			if (point.IsInVirtualSpace)
			{
				return null;
			}
			TextExtent extent = this.textStructureNavigator.GetExtentOfWord(point.Position);
			if (extent.IsSignificant)
			{
				return extent.Span.GetText();
			}
			if (point.Position.GetContainingLine().Start == point.Position)
			{
				return null;
			}
			extent = this.textStructureNavigator.GetExtentOfWord(point.Position - 1);
			if (extent.IsSignificant)
			{
				return extent.Span.GetText();
			}
			return null;
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0003E4B0 File Offset: 0x0003C6B0
		private string TryGetSearchStringFromSelection()
		{
			if (this.wpfTextView.Selection.IsEmpty)
			{
				return null;
			}
			if (this.wpfTextView.Selection.Start.IsInVirtualSpace)
			{
				return null;
			}
			SnapshotPoint start = this.wpfTextView.Selection.Start.Position;
			ITextSnapshotLine line = start.GetContainingLine();
			SnapshotPoint end = this.wpfTextView.Selection.End.Position;
			if (end > line.EndIncludingLineBreak)
			{
				return null;
			}
			if (end > line.End)
			{
				end = line.End;
			}
			if (start >= end)
			{
				return null;
			}
			return new SnapshotSpan(start, end).GetText();
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x0003E56C File Offset: 0x0003C76C
		private string TryGetSearchStringAtCaret()
		{
			string s;
			if (!this.wpfTextView.Selection.IsEmpty)
			{
				s = this.TryGetSearchStringFromSelection();
			}
			else
			{
				s = this.TryGetSearchStringAtPoint(this.wpfTextView.Caret.Position.VirtualBufferPosition);
			}
			if (string2.IsNullOrEmpty(s) || s.IndexOfAny(LineConstants.newLineChars) >= 0)
			{
				return null;
			}
			return s;
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0003E5CC File Offset: 0x0003C7CC
		private void UpdateSearchStringFromCaretPosition(bool canSearch)
		{
			string newSearchString = this.TryGetSearchStringAtCaret();
			if (newSearchString != null)
			{
				this.SetSearchString(newSearchString, canSearch);
			}
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0003E5EB File Offset: 0x0003C7EB
		public void ShowFind()
		{
			if (this.IsSearchControlVisible && this.searchControl.IsKeyboardFocusWithin)
			{
				this.SetSearchKind(SearchService.SearchKind.Find);
				this.FocusSearchStringTextBox();
				return;
			}
			this.UpdateSearchStringFromCaretPosition(false);
			this.ShowSearchControl(SearchService.SearchKind.Find, false);
			this.FocusSearchStringTextBox();
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x0003E625 File Offset: 0x0003C825
		public void ShowReplace()
		{
			if (this.IsSearchControlVisible && this.searchControl.IsKeyboardFocusWithin)
			{
				this.SetSearchKind(SearchService.SearchKind.Replace);
				this.FocusSearchStringTextBox();
				return;
			}
			this.UpdateSearchStringFromCaretPosition(false);
			this.ShowSearchControl(SearchService.SearchKind.Replace, false);
			this.FocusSearchStringTextBox();
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x0003E660 File Offset: 0x0003C860
		public void ShowIncrementalSearch(bool forward)
		{
			SearchService.SearchKind searchKind = forward ? SearchService.SearchKind.IncrementalSearchForward : SearchService.SearchKind.IncrementalSearchBackward;
			if (this.IsSearchControlVisible && this.inIncrementalSearch && !this.wpfTextView.Selection.IsEmpty)
			{
				FindOptions options = this.GetFindOptions(searchKind, new bool?(forward));
				SnapshotPoint startingPosition = this.GetNextSearchPosition(this.wpfTextView.Selection.StreamSelectionSpan.SnapshotSpan, forward);
				this.incrementalStartPosition = new SnapshotPoint?(startingPosition);
				this.ShowSearchControl(searchKind, false);
				this.isIncrementalSearchCaretMove = true;
				try
				{
					this.FindNextCore(options, new SnapshotPoint?(startingPosition));
				}
				finally
				{
					this.isIncrementalSearchCaretMove = false;
				}
				return;
			}
			this.SearchString = string.Empty;
			this.wpfTextView.VisualElement.Focus();
			this.incrementalStartPosition = new SnapshotPoint?(this.wpfTextView.Caret.Position.BufferPosition);
			this.ShowSearchControl(searchKind, false);
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0003E750 File Offset: 0x0003C950
		private SnapshotPoint GetNextSearchPosition(SnapshotSpan span, bool forward)
		{
			ITextSnapshot snapshot = span.Snapshot;
			if (forward)
			{
				if (span.Start.Position == snapshot.Length)
				{
					return new SnapshotPoint(snapshot, 0);
				}
				return span.Start + 1;
			}
			else
			{
				if (span.End.Position == 0)
				{
					return new SnapshotPoint(snapshot, snapshot.Length);
				}
				return span.End - 1;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x0003E7C0 File Offset: 0x0003C9C0
		public bool CanReplace
		{
			get
			{
				return this.IsReplaceMode && !this.wpfTextView.Options.DoesViewProhibitUserInput();
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0003E7DF File Offset: 0x0003C9DF
		private bool CanReplaceNext
		{
			get
			{
				return this.CanReplace && this.SearchString.Length > 0;
			}
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x0003E7FC File Offset: 0x0003C9FC
		private void ReplaceNext()
		{
			if (!this.CanReplaceNext)
			{
				return;
			}
			string expandedReplacePattern;
			SnapshotSpan? res = this.ReplaceFindNextCore(out expandedReplacePattern);
			if (res == null)
			{
				return;
			}
			VirtualSnapshotSpan vres = new VirtualSnapshotSpan(res.Value);
			if (this.wpfTextView.Selection.IsEmpty || !(this.wpfTextView.Selection.StreamSelectionSpan == vres))
			{
				this.ShowSearchResult(res.Value);
				return;
			}
			if (this.CanReplaceSpan(res.Value, expandedReplacePattern))
			{
				using (ITextEdit ed = this.wpfTextView.TextBuffer.CreateEdit())
				{
					if (ed.Replace(res.Value.Span, expandedReplacePattern))
					{
						ed.Apply();
					}
				}
			}
			this.wpfTextView.Selection.Clear();
			SnapshotPoint newPos = res.Value.End.TranslateTo(this.wpfTextView.TextSnapshot, PointTrackingMode.Positive);
			this.wpfTextView.Caret.MoveTo(newPos);
			res = this.ReplaceFindNextCore(out expandedReplacePattern);
			if (res == null)
			{
				return;
			}
			this.ShowSearchResult(res.Value);
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0003E93C File Offset: 0x0003CB3C
		private static string Unescape(string s, FindOptions options)
		{
			if ((options & FindOptions.UseRegularExpressions) == FindOptions.None)
			{
				return s;
			}
			if (s.IndexOf('\\') < 0)
			{
				return s;
			}
			StringBuilder sb = new StringBuilder(s.Length);
			for (int i = 0; i < s.Length; i++)
			{
				char c = s[i];
				if (c == '\\' && i + 1 < s.Length)
				{
					i++;
					c = s[i];
					if (c != 'n')
					{
						if (c != 'r')
						{
							if (c == 't')
							{
								sb.Append('\t');
							}
							else
							{
								sb.Append('\\');
								sb.Append(c);
							}
						}
						else
						{
							sb.Append('\r');
						}
					}
					else
					{
						sb.Append('\n');
					}
				}
				else
				{
					sb.Append(c);
				}
			}
			return sb.ToString();
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0003E9F0 File Offset: 0x0003CBF0
		private SnapshotSpan? ReplaceFindNextCore(out string expandedReplacePattern)
		{
			SnapshotSpan? result;
			if (this.SearchString.Length == 0)
			{
				expandedReplacePattern = null;
				result = null;
				return result;
			}
			ITextSnapshot snapshot = this.wpfTextView.TextSnapshot;
			FindOptions options = this.GetFindOptions(SearchService.SearchKind.Replace, new bool?(true));
			SnapshotPoint? startingPosition = this.GetStartingPosition(SearchService.SearchKind.Replace, options, true);
			if (startingPosition == null)
			{
				expandedReplacePattern = null;
				result = null;
				return result;
			}
			startingPosition = new SnapshotPoint?(startingPosition.Value.TranslateTo(snapshot, PointTrackingMode.Negative));
			try
			{
				result = this.textSearchService2.FindForReplace(startingPosition.Value, this.SearchString, SearchService.Unescape(this.ReplaceString, options), options, out expandedReplacePattern);
			}
			catch (ArgumentException obj) when ((options & FindOptions.UseRegularExpressions) > FindOptions.None)
			{
				expandedReplacePattern = null;
				result = null;
			}
			return result;
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x0003EAD0 File Offset: 0x0003CCD0
		private bool CanReplaceSpan(SnapshotSpan span, string newText)
		{
			if (this.replaceListeners == null)
			{
				List<IReplaceListener> list = new List<IReplaceListener>(this.replaceListenerProviders.Length);
				Lazy<IReplaceListenerProvider>[] array = this.replaceListenerProviders;
				for (int i = 0; i < array.Length; i++)
				{
					IReplaceListener listener = array[i].Value.Create(this.wpfTextView);
					if (listener != null)
					{
						list.Add(listener);
					}
				}
				this.replaceListeners = ((list.Count == 0) ? Array.Empty<IReplaceListener>() : list.ToArray());
			}
			IReplaceListener[] array2 = this.replaceListeners;
			for (int i = 0; i < array2.Length; i++)
			{
				if (!array2[i].CanReplace(span, newText))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0003EB68 File Offset: 0x0003CD68
		private bool CanReplaceAll
		{
			get
			{
				return this.CanReplace && this.SearchString.Length > 0;
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0003EB84 File Offset: 0x0003CD84
		private void ReplaceAll()
		{
			if (!this.CanReplaceAll)
			{
				return;
			}
			ITextSnapshot oldSnapshot = this.wpfTextView.TextSnapshot;
			try
			{
				using (ITextEdit ed = this.wpfTextView.TextBuffer.CreateEdit())
				{
					foreach (ValueTuple<SnapshotSpan, string> res in this.GetAllResultsForReplaceAll())
					{
						if (this.CanReplaceSpan(res.Item1, res.Item2))
						{
							ITextEdit textEdit = ed;
							SnapshotSpan item = res.Item1;
							textEdit.Replace(item.Span, res.Item2);
						}
					}
					ed.Apply();
					if (ed.Canceled)
					{
						return;
					}
				}
			}
			catch (OutOfMemoryException)
			{
				this.messageBoxService.Show("Out of memory", MsgBoxButton.OK, null);
				return;
			}
			if (oldSnapshot != this.wpfTextView.TextSnapshot)
			{
				this.wpfTextView.Selection.Clear();
			}
			this.wpfTextView.Caret.EnsureVisible();
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0003EC9C File Offset: 0x0003CE9C
		[return: TupleElementNames(new string[]
		{
			"span",
			"expandedReplacePattern"
		})]
		private IEnumerable<ValueTuple<SnapshotSpan, string>> GetAllResultsForReplaceAll()
		{
			ITextSnapshot snapshot = this.wpfTextView.TextSnapshot;
			FindOptions options = this.GetFindOptions(SearchService.SearchKind.Replace, new bool?(true)) & ~FindOptions.Wrap;
			SnapshotPoint startingPosition = new SnapshotPoint(snapshot, 0);
			string searchString = this.SearchString;
			string replaceString = SearchService.Unescape(this.ReplaceString, options);
			for (;;)
			{
				string expandedReplacePattern;
				SnapshotSpan? res;
				try
				{
					res = this.textSearchService2.FindForReplace(startingPosition, searchString, replaceString, options, out expandedReplacePattern);
				}
				catch (ArgumentException obj) when ((options & FindOptions.UseRegularExpressions) > FindOptions.None)
				{
					res = null;
					expandedReplacePattern = null;
				}
				if (res == null)
				{
					break;
				}
				yield return new ValueTuple<SnapshotSpan, string>(res.Value, expandedReplacePattern);
				if (startingPosition.Position == snapshot.Length)
				{
					break;
				}
				if (res.Value.Length != 0)
				{
					startingPosition = res.Value.End;
				}
				else
				{
					startingPosition = res.Value.End + 1;
				}
				res = null;
			}
			yield break;
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x0003ECAC File Offset: 0x0003CEAC
		private bool CanToggleFindReplace
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x0003ECAF File Offset: 0x0003CEAF
		private void ToggleFindReplace()
		{
			if (this.searchKind != SearchService.SearchKind.Replace)
			{
				this.SetSearchKind(SearchService.SearchKind.Replace);
				return;
			}
			this.SetSearchKind(SearchService.SearchKind.Find);
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0003ECCC File Offset: 0x0003CECC
		private FindOptions GetFindOptions(SearchService.SearchKind searchKind, bool? forward)
		{
			FindOptions options = FindOptions.None;
			if (searchKind - SearchService.SearchKind.Find > 1)
			{
				if (searchKind - SearchService.SearchKind.IncrementalSearchForward > 1)
				{
					throw new ArgumentOutOfRangeException("searchKind");
				}
				if (this.SearchString.Any((char c) => char.IsUpper(c)))
				{
					options |= FindOptions.MatchCase;
				}
				if (forward == null)
				{
					forward = new bool?(searchKind == SearchService.SearchKind.IncrementalSearchForward);
				}
			}
			else
			{
				if (this.MatchCase)
				{
					options |= FindOptions.MatchCase;
				}
				if (this.UseRegularExpressions)
				{
					options |= FindOptions.UseRegularExpressions;
				}
				if (this.MatchWholeWords)
				{
					options |= FindOptions.WholeWord;
				}
			}
			bool? flag = forward;
			bool flag2 = false;
			if (flag.GetValueOrDefault() == flag2 & flag != null)
			{
				options |= FindOptions.SearchReverse;
			}
			if ((options & FindOptions.UseRegularExpressions) != FindOptions.None)
			{
				if (SearchService.IsMultiLineRegexPattern(this.SearchString))
				{
					options |= FindOptions.Multiline;
				}
				else
				{
					options |= FindOptions.SingleLine;
				}
			}
			return options | (FindOptions.Wrap | FindOptions.OrdinalComparison);
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x0003EDA3 File Offset: 0x0003CFA3
		private static bool IsMultiLineRegexPattern(string s)
		{
			return s.Contains("\\r") || s.Contains("\\n") || s.Contains("$");
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x0003EDCC File Offset: 0x0003CFCC
		private SnapshotPoint? GetStartingPosition(SearchService.SearchKind searchKind, FindOptions options, bool restart)
		{
			if (searchKind - SearchService.SearchKind.Find <= 1)
			{
				return this.GetStartingPosition(options, restart);
			}
			if (searchKind - SearchService.SearchKind.IncrementalSearchForward > 1)
			{
				throw new ArgumentOutOfRangeException("searchKind");
			}
			return this.incrementalStartPosition;
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0003EDF8 File Offset: 0x0003CFF8
		private SnapshotPoint? GetStartingPosition(FindOptions options, bool restart)
		{
			if (this.wpfTextView.Selection.IsEmpty)
			{
				return new SnapshotPoint?(this.wpfTextView.Caret.Position.BufferPosition);
			}
			if (restart)
			{
				if ((options & FindOptions.SearchReverse) == FindOptions.None)
				{
					return new SnapshotPoint?(this.wpfTextView.Selection.Start.Position);
				}
				return new SnapshotPoint?(this.wpfTextView.Selection.End.Position);
			}
			else if ((options & FindOptions.SearchReverse) != FindOptions.None)
			{
				if (this.wpfTextView.Selection.End.Position.Position > 0)
				{
					return new SnapshotPoint?(this.wpfTextView.Selection.End.Position - 1);
				}
				if ((options & FindOptions.Wrap) != FindOptions.None)
				{
					return new SnapshotPoint?(new SnapshotPoint(this.wpfTextView.TextSnapshot, this.wpfTextView.TextSnapshot.Length));
				}
				return null;
			}
			else
			{
				if (this.wpfTextView.Selection.Start.Position.Position != this.wpfTextView.Selection.Start.Position.Snapshot.Length)
				{
					return new SnapshotPoint?(this.wpfTextView.Selection.Start.Position + 1);
				}
				if ((options & FindOptions.Wrap) != FindOptions.None)
				{
					return new SnapshotPoint?(new SnapshotPoint(this.wpfTextView.TextSnapshot, 0));
				}
				return null;
			}
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0003EF8C File Offset: 0x0003D18C
		public void FindNext(bool forward)
		{
			this.UseGlobalSettingsIfUiIsHidden(true);
			FindOptions options = this.GetFindOptions(SearchService.SearchKind.Find, new bool?(forward));
			SnapshotPoint? startingPosition = this.GetStartingPosition(SearchService.SearchKind.Find, options, false);
			this.FindNextCore(options, startingPosition);
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x0003EFC0 File Offset: 0x0003D1C0
		private void FindNextCore(FindOptions options, SnapshotPoint? startingPosition)
		{
			if (startingPosition == null)
			{
				return;
			}
			SnapshotSpan? res = this.FindNextResultCore(options, startingPosition.Value);
			if (res == null)
			{
				return;
			}
			this.ShowSearchResult(res.Value);
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x0003F000 File Offset: 0x0003D200
		private SnapshotSpan? FindNextResultCore(FindOptions options, SnapshotPoint startingPosition)
		{
			SnapshotSpan? result;
			if (this.SearchString.Length == 0)
			{
				result = null;
				return result;
			}
			ITextSnapshot snapshot = this.wpfTextView.TextSnapshot;
			startingPosition = startingPosition.TranslateTo(snapshot, PointTrackingMode.Negative);
			SnapshotSpan searchRange = new SnapshotSpan(snapshot, 0, snapshot.Length);
			try
			{
				result = this.textSearchService2.Find(searchRange, startingPosition, this.SearchString, options);
			}
			catch (ArgumentException obj) when ((options & FindOptions.UseRegularExpressions) > FindOptions.None)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0003F098 File Offset: 0x0003D298
		private void ShowSearchResult(SnapshotSpan span)
		{
			this.editorOperations.SelectAndMoveCaret(new VirtualSnapshotPoint(span.Start), new VirtualSnapshotPoint(span.End));
			if (this.IsSearchControlVisible)
			{
				this.PositionWithoutCoveringSpan(span);
			}
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x0003F0CC File Offset: 0x0003D2CC
		private void SetFoundResult(bool found)
		{
			if (this.foundSomething == found)
			{
				return;
			}
			this.foundSomething = found;
			base.OnPropertyChanged("FoundMatch");
			base.OnPropertyChanged("SearchString");
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x0003F0F5 File Offset: 0x0003D2F5
		public void FindNextSelected(bool forward)
		{
			this.FindNextSelectedCore(forward, false);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x0003F100 File Offset: 0x0003D300
		private void FindNextSelectedCore(bool forward, bool restart)
		{
			string newSearchString = this.TryGetSearchStringAtCaret();
			if (newSearchString == null)
			{
				return;
			}
			this.ShowSearchControl(SearchService.SearchKind.Find, false);
			FindOptions options = FindOptions.MatchCase | FindOptions.Wrap | FindOptions.OrdinalComparison;
			if (!forward)
			{
				options |= FindOptions.SearchReverse;
			}
			SnapshotPoint? startingPosition = this.GetStartingPosition(SearchService.SearchKind.Find, options, restart);
			this.SetSearchString(newSearchString, false);
			this.FindNextCore(options, startingPosition);
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x0003F144 File Offset: 0x0003D344
		public IEnumerable<SnapshotSpan> GetSpans(NormalizedSnapshotSpanCollection spans)
		{
			if (!this.IsSearchControlVisible)
			{
				yield break;
			}
			if (this.findResultCollection == null)
			{
				yield break;
			}
			if (this.findResultCollection.Count == 0)
			{
				yield break;
			}
			if (spans.Count == 0)
			{
				yield break;
			}
			if (this.findResultCollection[0].Snapshot != spans[0].Snapshot)
			{
				yield break;
			}
			foreach (SnapshotSpan snapshotSpan in spans)
			{
				int index = this.GetFindResultStartIndex(snapshotSpan.Span.Start);
				if (index >= 0)
				{
					int num;
					for (int i = index; i < this.findResultCollection.Count; i = num + 1)
					{
						SnapshotSpan resSpan = this.findResultCollection[i];
						if (resSpan.Start > snapshotSpan.End)
						{
							break;
						}
						yield return resSpan;
						num = i;
					}
					snapshotSpan = default(SnapshotSpan);
				}
			}
			IEnumerator<SnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x0003F15C File Offset: 0x0003D35C
		private int GetFindResultStartIndex(int position)
		{
			if (this.findResultCollection == null)
			{
				return -1;
			}
			NormalizedSnapshotSpanCollection array = this.findResultCollection;
			int lo = 0;
			int hi = array.Count - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				SnapshotSpan span = array[index];
				if (position < span.Span.Start)
				{
					hi = index - 1;
				}
				else if (position >= span.Span.End)
				{
					lo = index + 1;
				}
				else
				{
					if (index > 0 && array[index - 1].End == position)
					{
						return index - 1;
					}
					return index;
				}
			}
			if (hi < array.Count && array[hi].End == position)
			{
				return hi;
			}
			if (lo >= array.Count)
			{
				return -1;
			}
			return lo;
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x0003F21F File Offset: 0x0003D41F
		public void RegisterTextMarkerListener(ITextMarkerListener listener)
		{
			this.listeners.Add(listener);
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x0003F22D File Offset: 0x0003D42D
		private void RestartSearchAndUpdateMarkers()
		{
			if (!this.IsSearchControlVisible)
			{
				return;
			}
			this.UpdateTextMarkerSearch();
			this.RestartSearch();
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x0003F244 File Offset: 0x0003D444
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
			FindOptions options = this.GetFindOptions(this.searchKind, null);
			SnapshotPoint? startingPosition = this.GetStartingPosition(this.searchKind, options, true);
			this.FindNextCore(options, startingPosition);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x0003F298 File Offset: 0x0003D498
		private void UpdateTextMarkerSearch()
		{
			if (!this.IsSearchControlVisible)
			{
				return;
			}
			if (this.SearchString.Length == 0)
			{
				NormalizedSnapshotSpanCollection oldColl = this.findResultCollection;
				this.findResultCollection = NormalizedSnapshotSpanCollection.Empty;
				if (oldColl != null && oldColl.Count != 0)
				{
					this.RefreshAllTags();
				}
				this.SetFoundResult(true);
				return;
			}
			ITextSnapshot snapshot = this.wpfTextView.TextSnapshot;
			SnapshotSpan searchRange = new SnapshotSpan(snapshot, 0, snapshot.Length);
			FindOptions options = this.GetFindOptions(this.searchKind, new bool?(true));
			int count = 0;
			try
			{
				List<SnapshotSpan> list = new List<SnapshotSpan>();
				foreach (SnapshotSpan res in this.textSearchService2.FindAll(searchRange, this.SearchString, options))
				{
					if (res.Length != 0)
					{
						list.Add(res);
					}
					count++;
					if (count == 5000)
					{
						break;
					}
				}
				this.findResultCollection = new NormalizedSnapshotSpanCollection(list);
			}
			catch (ArgumentException obj) when ((options & FindOptions.UseRegularExpressions) > FindOptions.None)
			{
				this.findResultCollection = NormalizedSnapshotSpanCollection.Empty;
				count = 0;
			}
			this.RefreshAllTags();
			this.SetFoundResult(count != 0);
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x0003F3E0 File Offset: 0x0003D5E0
		private void RefreshAllTags()
		{
			ITextSnapshot snapshot = this.wpfTextView.TextSnapshot;
			SnapshotSpan span = new SnapshotSpan(snapshot, 0, snapshot.Length);
			foreach (ITextMarkerListener textMarkerListener in this.listeners)
			{
				textMarkerListener.RaiseTagsChanged(span);
			}
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x0003F44C File Offset: 0x0003D64C
		private void WpfTextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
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
			if (e.OldSnapshot != e.NewSnapshot)
			{
				this.CancelIncrementalSearch();
				this.UpdateTextMarkerSearch();
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x0003F4BC File Offset: 0x0003D6BC
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.CloseSearchControl();
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
		}

		// Token: 0x040004AB RID: 1195
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("dnSpy-Search")]
		[LayerKind(LayerKind.Overlay)]
		private static AdornmentLayerDefinition searchServiceAdornmentLayerDefinition;

		// Token: 0x040004AC RID: 1196
		private const int MAX_SEARCH_RESULTS = 5000;

		// Token: 0x040004AD RID: 1197
		private string searchString;

		// Token: 0x040004AE RID: 1198
		private string replaceString;

		// Token: 0x040004AF RID: 1199
		private bool matchCase;

		// Token: 0x040004B0 RID: 1200
		private bool matchWholeWords;

		// Token: 0x040004B1 RID: 1201
		private bool useRegularExpressions;

		// Token: 0x040004B2 RID: 1202
		private readonly IWpfTextView wpfTextView;

		// Token: 0x040004B3 RID: 1203
		private readonly IEditorOperations editorOperations;

		// Token: 0x040004B4 RID: 1204
		private readonly ITextSearchService2 textSearchService2;

		// Token: 0x040004B5 RID: 1205
		private readonly ISearchSettings searchSettings;

		// Token: 0x040004B6 RID: 1206
		private readonly IMessageBoxService messageBoxService;

		// Token: 0x040004B7 RID: 1207
		private readonly ITextStructureNavigator textStructureNavigator;

		// Token: 0x040004B8 RID: 1208
		private readonly Lazy<IReplaceListenerProvider>[] replaceListenerProviders;

		// Token: 0x040004B9 RID: 1209
		private readonly List<ITextMarkerListener> listeners;

		// Token: 0x040004BA RID: 1210
		private SearchControl searchControl;

		// Token: 0x040004BB RID: 1211
		private SearchService.SearchControlPosition searchControlPosition;

		// Token: 0x040004BC RID: 1212
		private IAdornmentLayer layer;

		// Token: 0x040004BD RID: 1213
		private NormalizedSnapshotSpanCollection findResultCollection;

		// Token: 0x040004BE RID: 1214
		private IReplaceListener[] replaceListeners;

		// Token: 0x040004BF RID: 1215
		private bool isIncrementalSearchCaretMove;

		// Token: 0x040004C0 RID: 1216
		private bool disableSaveSettings;

		// Token: 0x040004C1 RID: 1217
		private SearchService.SearchKind searchKind;

		// Token: 0x040004C2 RID: 1218
		private bool inIncrementalSearch;

		// Token: 0x040004C3 RID: 1219
		private SnapshotPoint? incrementalStartPosition;

		// Token: 0x040004C4 RID: 1220
		private bool foundSomething;

		// Token: 0x02000826 RID: 2086
		private enum SearchKind
		{
			// Token: 0x0400197D RID: 6525
			None,
			// Token: 0x0400197E RID: 6526
			Find,
			// Token: 0x0400197F RID: 6527
			Replace,
			// Token: 0x04001980 RID: 6528
			IncrementalSearchForward,
			// Token: 0x04001981 RID: 6529
			IncrementalSearchBackward
		}

		// Token: 0x02000827 RID: 2087
		private enum SearchControlPosition
		{
			// Token: 0x04001983 RID: 6531
			TopRight,
			// Token: 0x04001984 RID: 6532
			BottomRight,
			// Token: 0x04001985 RID: 6533
			Default = 0
		}

		// Token: 0x02000828 RID: 2088
		private sealed class PositionInfo
		{
			// Token: 0x170010A1 RID: 4257
			// (get) Token: 0x06003D40 RID: 15680 RVA: 0x000EBC68 File Offset: 0x000E9E68
			public SearchService.SearchControlPosition Position { get; }

			// Token: 0x170010A2 RID: 4258
			// (get) Token: 0x06003D41 RID: 15681 RVA: 0x000EBC70 File Offset: 0x000E9E70
			public Rect Rect { get; }

			// Token: 0x170010A3 RID: 4259
			// (get) Token: 0x06003D42 RID: 15682 RVA: 0x000EBC78 File Offset: 0x000E9E78
			// (set) Token: 0x06003D43 RID: 15683 RVA: 0x000EBC80 File Offset: 0x000E9E80
			public bool IntersectsSpan { get; set; }

			// Token: 0x06003D44 RID: 15684 RVA: 0x000EBC89 File Offset: 0x000E9E89
			public PositionInfo(SearchService.SearchControlPosition position, Rect rect)
			{
				this.Position = position;
				this.Rect = rect;
				this.IntersectsSpan = false;
			}
		}
	}
}
