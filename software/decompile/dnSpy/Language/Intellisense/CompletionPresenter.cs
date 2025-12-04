using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.Language.Intellisense;
using dnSpy.Contracts.Language.Intellisense.Classification;
using dnSpy.Controls;
using dnSpy.Properties;
using dnSpy.Text;
using dnSpy.Text.Editor;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002D2 RID: 722
	internal sealed class CompletionPresenter : IPopupIntellisensePresenter, IIntellisensePresenter, IIntellisenseCommandTarget, IMouseProcessor, INotifyPropertyChanged
	{
		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x00061B92 File Offset: 0x0005FD92
		UIElement IPopupIntellisensePresenter.SurfaceElement
		{
			get
			{
				return this.control;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x00061B9A File Offset: 0x0005FD9A
		PopupStyles IPopupIntellisensePresenter.PopupStyles
		{
			get
			{
				return PopupStyles.None;
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x00061B9D File Offset: 0x0005FD9D
		string IPopupIntellisensePresenter.SpaceReservationManagerName
		{
			get
			{
				return "completion";
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x060018B1 RID: 6321 RVA: 0x00061BA4 File Offset: 0x0005FDA4
		IIntellisenseSession IIntellisensePresenter.Session
		{
			get
			{
				return this.session;
			}
		}

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x060018B2 RID: 6322 RVA: 0x00061BAC File Offset: 0x0005FDAC
		// (remove) Token: 0x060018B3 RID: 6323 RVA: 0x00061BAE File Offset: 0x0005FDAE
		event EventHandler IPopupIntellisensePresenter.SurfaceElementChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x060018B4 RID: 6324 RVA: 0x00061BB0 File Offset: 0x0005FDB0
		// (remove) Token: 0x060018B5 RID: 6325 RVA: 0x00061BB2 File Offset: 0x0005FDB2
		event EventHandler<ValueChangedEventArgs<PopupStyles>> IPopupIntellisensePresenter.PopupStylesChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x060018B6 RID: 6326 RVA: 0x00061BB4 File Offset: 0x0005FDB4
		// (remove) Token: 0x060018B7 RID: 6327 RVA: 0x00061BEC File Offset: 0x0005FDEC
		public event EventHandler PresentationSpanChanged;

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x00061C21 File Offset: 0x0005FE21
		// (set) Token: 0x060018B9 RID: 6329 RVA: 0x00061C29 File Offset: 0x0005FE29
		public ITrackingSpan PresentationSpan
		{
			get
			{
				return this.presentationSpan;
			}
			private set
			{
				if (!TrackingSpanHelpers.IsSameTrackingSpan(this.presentationSpan, value))
				{
					this.presentationSpan = value;
					EventHandler presentationSpanChanged = this.PresentationSpanChanged;
					if (presentationSpanChanged == null)
					{
						return;
					}
					presentationSpanChanged(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x00061C56 File Offset: 0x0005FE56
		// (set) Token: 0x060018BB RID: 6331 RVA: 0x00061C63 File Offset: 0x0005FE63
		double IPopupIntellisensePresenter.Opacity
		{
			get
			{
				return this.control.Opacity;
			}
			set
			{
				this.control.Opacity = value;
				if (value != 1.0)
				{
					this.HideToolTip();
					return;
				}
				if (!this.toolTipTimer.IsEnabled)
				{
					this.DelayShowToolTip();
				}
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x00061C97 File Offset: 0x0005FE97
		public object Filters
		{
			get
			{
				return this.filters;
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x00061C9F File Offset: 0x0005FE9F
		public bool HasFilters
		{
			get
			{
				return this.filters.Count > 1;
			}
		}

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x060018BE RID: 6334 RVA: 0x00061CB0 File Offset: 0x0005FEB0
		// (remove) Token: 0x060018BF RID: 6335 RVA: 0x00061CE8 File Offset: 0x0005FEE8
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x060018C0 RID: 6336 RVA: 0x00061D20 File Offset: 0x0005FF20
		public CompletionPresenter(ICompletionSession session, ICompletionTextElementProvider completionTextElementProvider, Lazy<IUIElementProvider<Completion, ICompletionSession>, IOrderableContentTypeMetadata>[] completionUIElementProviders)
		{
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			this.session = session;
			if (completionTextElementProvider == null)
			{
				throw new ArgumentNullException("completionTextElementProvider");
			}
			this.completionTextElementProvider = completionTextElementProvider;
			if (completionUIElementProviders == null)
			{
				throw new ArgumentNullException("completionUIElementProviders");
			}
			this.completionUIElementProviders = completionUIElementProviders;
			this.control = new CompletionPresenterControl
			{
				DataContext = this
			};
			this.filters = new List<FilterVM>();
			this.control.MinWidth = 150.0;
			this.control.completionsListBox.MaxHeight = 200.0;
			session.SelectedCompletionSetChanged += this.CompletionSession_SelectedCompletionSetChanged;
			session.Dismissed += this.CompletionSession_Dismissed;
			session.TextView.LostAggregateFocus += this.TextView_LostAggregateFocus;
			session.TextView.TextBuffer.ChangedLowPriority += this.TextBuffer_ChangedLowPriority;
			this.wpfTextView = (session.TextView as IWpfTextView);
			if (this.wpfTextView != null)
			{
				this.wpfTextView.VisualElement.PreviewKeyDown += this.VisualElement_PreviewKeyDown;
			}
			session.TextView.LayoutChanged += this.TextView_LayoutChanged;
			this.control.completionsListBox.SelectionChanged += this.CompletionsListBox_SelectionChanged;
			this.control.completionsListBox.Loaded += this.CompletionsListBox_Loaded;
			this.control.completionsListBox.PreviewMouseDown += this.CompletionsListBox_PreviewMouseDown;
			this.control.completionsListBox.PreviewMouseUp += this.CompletionsListBox_PreviewMouseUp;
			this.control.completionsListBox.MouseLeave += this.CompletionsListBox_MouseLeave;
			this.control.completionsListBox.MouseDoubleClick += this.CompletionsListBox_MouseDoubleClick;
			this.control.SizeChanged += this.Control_SizeChanged;
			this.control.AddHandler(UIElement.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.Control_GotKeyboardFocus), true);
			this.toolTipTimer = new DispatcherTimer(DispatcherPriority.Background, this.control.Dispatcher);
			this.toolTipTimer.Tick += this.ToolTipTimer_Tick;
			this.toolTipTimer.Interval = TimeSpan.FromMilliseconds(250.0);
			this.UpdateSelectedCompletion();
			this.UpdateFilterCollection();
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x00061FA0 File Offset: 0x000601A0
		private void CompletionsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			CompletionVM item = this.control.completionsListBox.SelectedItem as CompletionVM;
			if (item == null)
			{
				return;
			}
			ListBoxItem listboxItem = this.control.completionsListBox.ItemContainerGenerator.ContainerFromItem(item) as ListBoxItem;
			if (listboxItem == null || !listboxItem.IsVisible)
			{
				return;
			}
			if (!listboxItem.IsMouseOver)
			{
				return;
			}
			Completion completion = item.Completion;
			CompletionSet selectedCompletionSet = this.session.SelectedCompletionSet;
			if (completion != ((selectedCompletionSet != null) ? selectedCompletionSet.SelectionStatus.Completion : null))
			{
				return;
			}
			this.session.Commit();
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x00062028 File Offset: 0x00060228
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			if (this.wpfTextView != null && this.oldZoomLevel != this.wpfTextView.ZoomLevel)
			{
				this.oldZoomLevel = this.wpfTextView.ZoomLevel;
				this.HideToolTip();
			}
			if (e.HorizontalTranslation || e.VerticalTranslation)
			{
				this.HideToolTip();
			}
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x0006207D File Offset: 0x0006027D
		private void ToolTipTimer_Tick(object sender, EventArgs e)
		{
			this.toolTipTimer.Stop();
			if (this.session.IsDismissed)
			{
				return;
			}
			this.ShowToolTip();
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x0006209E File Offset: 0x0006029E
		private void DelayShowToolTip()
		{
			this.toolTipTimer.Stop();
			this.HideToolTip();
			if (this.session.IsDismissed)
			{
				return;
			}
			this.toolTipTimer.Start();
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x000620CC File Offset: 0x000602CC
		private void ShowToolTip()
		{
			if (this.session.IsDismissed)
			{
				return;
			}
			CompletionVM completionVM = this.control.completionsListBox.SelectedItem as CompletionVM;
			if (completionVM == this.toolTipCompletionVM)
			{
				return;
			}
			this.HideToolTip();
			if (completionVM == null)
			{
				return;
			}
			ListBoxItem container = this.control.completionsListBox.ItemContainerGenerator.ContainerFromItem(completionVM) as ListBoxItem;
			if (container == null || !container.IsVisible)
			{
				return;
			}
			UIElement toolTipElem = this.TryGetToolTipUIElement(completionVM);
			if (toolTipElem == null)
			{
				return;
			}
			this.toolTip = new ToolTip
			{
				Placement = PlacementMode.Right,
				Visibility = Visibility.Collapsed,
				IsOpen = false
			};
			this.toolTip.SetResourceReference(FrameworkElement.StyleProperty, "CompletionToolTipStyle");
			Point pointRelativeToControl = container.TranslatePoint(new Point(0.0, 0.0), this.control);
			this.toolTip.VerticalOffset = pointRelativeToControl.Y;
			this.toolTip.PlacementTarget = this.control;
			this.toolTip.Content = toolTipElem;
			this.toolTip.Visibility = Visibility.Visible;
			PopupHelper.SetScaleTransform(this.wpfTextView, this.toolTip);
			this.toolTipCompletionVM = completionVM;
			this.toolTip.IsOpen = true;
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x00062200 File Offset: 0x00060400
		private UIElement TryGetToolTipUIElement(CompletionVM completionVM)
		{
			if (completionVM == null)
			{
				return null;
			}
			string description = completionVM.Completion.Description;
			if (string2.IsNullOrEmpty(description))
			{
				return null;
			}
			IContentType contentType = this.session.TextView.TextDataModel.ContentType;
			foreach (Lazy<IUIElementProvider<Completion, ICompletionSession>, IOrderableContentTypeMetadata> provider in this.completionUIElementProviders)
			{
				if (contentType.IsOfAnyType(provider.Metadata.ContentTypes))
				{
					UIElement elem = provider.Value.GetUIElement(completionVM.Completion, this.session, UIElementType.Tooltip);
					if (elem != null)
					{
						return elem;
					}
				}
			}
			return this.CreateDefaultToolTipUIElement(description);
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x00062298 File Offset: 0x00060498
		private UIElement CreateDefaultToolTipUIElement(string description)
		{
			if (string2.IsNullOrEmpty(description))
			{
				return null;
			}
			IWpfTextView wpfTextView = this.wpfTextView;
			Screen screen = new Screen((wpfTextView != null) ? wpfTextView.VisualElement : null);
			double maxWidth = (screen.IsValid ? screen.DisplayRect.Width : SystemParameters.WorkArea.Width) * 0.4;
			return new TextBlock
			{
				Text = description,
				MaxWidth = maxWidth,
				TextWrapping = TextWrapping.Wrap
			};
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x00062314 File Offset: 0x00060514
		private void HideToolTip()
		{
			if (this.toolTip == null)
			{
				return;
			}
			this.toolTip.IsOpen = false;
			this.toolTip.Visibility = Visibility.Collapsed;
			this.toolTip.Content = null;
			this.toolTip.PlacementTarget = null;
			this.toolTip = null;
			this.toolTipCompletionVM = null;
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x00062368 File Offset: 0x00060568
		private void CompletionsListBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			this.isMouseSelection = true;
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x00062371 File Offset: 0x00060571
		private void CompletionsListBox_PreviewMouseUp(object sender, MouseButtonEventArgs e)
		{
			this.isMouseSelection = false;
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x0006237A File Offset: 0x0006057A
		private void CompletionsListBox_MouseLeave(object sender, MouseEventArgs e)
		{
			this.isMouseSelection = false;
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00062384 File Offset: 0x00060584
		private void CompletionsListBox_Loaded(object sender, RoutedEventArgs e)
		{
			this.control.completionsListBox.Loaded -= this.CompletionsListBox_Loaded;
			if (this.control.completionsListBox.ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
			{
				this.InitializeLoaded();
				return;
			}
			this.control.completionsListBox.ItemContainerGenerator.StatusChanged += this.ItemContainerGenerator_StatusChanged;
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x000623F0 File Offset: 0x000605F0
		private void ItemContainerGenerator_StatusChanged(object sender, EventArgs e)
		{
			if (this.control.completionsListBox.ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
			{
				this.control.completionsListBox.ItemContainerGenerator.StatusChanged -= this.ItemContainerGenerator_StatusChanged;
				this.InitializeLoaded();
			}
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x0006243C File Offset: 0x0006063C
		private void InitializeLoaded()
		{
			this.UpdateSelectedItem(null);
			object item = this.control.completionsListBox.SelectedItem;
			if (item == null && this.control.completionsListBox.Items.Count > 0)
			{
				item = this.control.completionsListBox.Items[0];
			}
			ScrollViewer scrollViewer = WpfUtils.TryGetScrollViewer(this.control.completionsListBox);
			if (item != null && scrollViewer != null)
			{
				ListBoxItem listBoxItem = this.control.completionsListBox.ItemContainerGenerator.ContainerFromItem(item) as ListBoxItem;
				listBoxItem.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				double maxHeight = listBoxItem.DesiredSize.Height * 9.0;
				Thickness borderThickness = this.control.completionsListBox.BorderThickness;
				maxHeight += borderThickness.Top + borderThickness.Bottom;
				if (maxHeight > 50.0)
				{
					this.control.completionsListBox.MaxHeight = maxHeight;
				}
			}
			if (scrollViewer != null)
			{
				if (scrollViewer.ViewportHeight != 0.0)
				{
					this.UpdateSelectedItem(null);
					return;
				}
				this.control.completionsListBox.Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(delegate()
				{
					this.UpdateSelectedItem(new bool?(true));
				}));
			}
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x00062594 File Offset: 0x00060794
		private void Control_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			if (this.isMouseSelection)
			{
				this.control.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
				{
					IWpfTextView wpfTextView2 = this.session.TextView as IWpfTextView;
					if (wpfTextView2 == null)
					{
						return;
					}
					wpfTextView2.VisualElement.Focus();
				}));
				return;
			}
			IWpfTextView wpfTextView = this.session.TextView as IWpfTextView;
			if (wpfTextView == null)
			{
				return;
			}
			wpfTextView.VisualElement.Focus();
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x000625E8 File Offset: 0x000607E8
		private void Control_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			if (this.control.MinWidth != e.NewSize.Width)
			{
				this.control.MinWidth = e.NewSize.Width;
			}
			this.HideToolTip();
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x00062630 File Offset: 0x00060830
		private void VisualElement_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			if (e.Handled)
			{
				return;
			}
			if (e.KeyboardDevice.Modifiers != ModifierKeys.Alt)
			{
				return;
			}
			string accessKey = CompletionPresenter.GetAccessKey(e.SystemKey);
			if (accessKey == null)
			{
				return;
			}
			foreach (FilterVM filter in this.filters)
			{
				if (StringComparer.OrdinalIgnoreCase.Equals(filter.AccessKey, accessKey))
				{
					filter.IsChecked = !filter.IsChecked;
					e.Handled = true;
					break;
				}
			}
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x000626D0 File Offset: 0x000608D0
		private static string GetAccessKey(Key key)
		{
			switch (key)
			{
			case Key.A:
				return "A";
			case Key.B:
				return "B";
			case Key.C:
				return "C";
			case Key.D:
				return "D";
			case Key.E:
				return "E";
			case Key.F:
				return "F";
			case Key.G:
				return "G";
			case Key.H:
				return "H";
			case Key.I:
				return "I";
			case Key.J:
				return "J";
			case Key.K:
				return "K";
			case Key.L:
				return "L";
			case Key.M:
				return "M";
			case Key.N:
				return "N";
			case Key.O:
				return "O";
			case Key.P:
				return "P";
			case Key.Q:
				return "Q";
			case Key.R:
				return "R";
			case Key.S:
				return "S";
			case Key.T:
				return "T";
			case Key.U:
				return "U";
			case Key.V:
				return "V";
			case Key.W:
				return "W";
			case Key.X:
				return "X";
			case Key.Y:
				return "Y";
			case Key.Z:
				return "Z";
			default:
				return null;
			}
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x000627F0 File Offset: 0x000609F0
		private void TextBuffer_ChangedLowPriority(object sender, TextContentChangedEventArgs e)
		{
			this.Refilter();
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x000627F8 File Offset: 0x000609F8
		private void Refilter()
		{
			if (!this.session.IsDismissed)
			{
				this.session.Filter();
				this.session.Match();
				this.UpdateSelectedItem(null);
			}
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x00062838 File Offset: 0x00060A38
		private void CompletionsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (e.AddedItems == null || e.AddedItems.Count < 1)
			{
				return;
			}
			CompletionSet completionSet = this.session.SelectedCompletionSet;
			if (completionSet == null)
			{
				return;
			}
			CompletionVM newCompletion = e.AddedItems[0] as CompletionVM;
			if (newCompletion == null)
			{
				return;
			}
			if (completionSet.SelectionStatus.Completion == newCompletion.Completion)
			{
				return;
			}
			if (!completionSet.Completions.Contains(newCompletion.Completion))
			{
				return;
			}
			completionSet.SelectionStatus = new CompletionSelectionStatus(newCompletion.Completion, true, true);
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x000628C0 File Offset: 0x00060AC0
		bool IIntellisenseCommandTarget.ExecuteKeyboardCommand(IntellisenseKeyboardCommand command)
		{
			switch (command)
			{
			case IntellisenseKeyboardCommand.Up:
				this.MoveUpDown(true);
				return true;
			case IntellisenseKeyboardCommand.Down:
				this.MoveUpDown(false);
				return true;
			case IntellisenseKeyboardCommand.PageUp:
				this.PageUpDown(true);
				return true;
			case IntellisenseKeyboardCommand.PageDown:
				this.PageUpDown(false);
				return true;
			case IntellisenseKeyboardCommand.TopLine:
				WpfUtils.ScrollToTop(this.control.completionsListBox);
				return true;
			case IntellisenseKeyboardCommand.BottomLine:
				WpfUtils.ScrollToBottom(this.control.completionsListBox);
				return true;
			case IntellisenseKeyboardCommand.Enter:
			{
				CompletionSet selectedCompletionSet = this.session.SelectedCompletionSet;
				if (selectedCompletionSet != null && selectedCompletionSet.SelectionStatus.IsSelected)
				{
					this.session.Commit();
					return true;
				}
				return false;
			}
			case IntellisenseKeyboardCommand.Escape:
				this.session.Dismiss();
				return true;
			}
			return false;
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x0006298B File Offset: 0x00060B8B
		private void MoveUpDown(bool up)
		{
			this.MoveUpDown(up ? -1 : 1, true);
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x0006299C File Offset: 0x00060B9C
		private void PageUpDown(bool up)
		{
			int items = WpfUtils.GetItemsPerPage(this.control.completionsListBox, 9);
			this.MoveUpDown(up ? (-items) : items, false);
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x000629CC File Offset: 0x00060BCC
		private void MoveUpDown(int count, bool mustBeSelected)
		{
			CompletionSet selectedCompletionSet = this.session.SelectedCompletionSet;
			IList<Completion> coll = (selectedCompletionSet != null) ? selectedCompletionSet.Completions : null;
			if (coll == null)
			{
				return;
			}
			int index = coll.IndexOf(this.session.SelectedCompletionSet.SelectionStatus.Completion);
			if (index < 0)
			{
				index = 0;
			}
			if (!mustBeSelected || this.session.SelectedCompletionSet.SelectionStatus.IsSelected)
			{
				index += count;
			}
			if (index < 0)
			{
				index = 0;
			}
			else if (index >= coll.Count)
			{
				index = coll.Count - 1;
			}
			Completion newItem = (index >= coll.Count) ? null : coll[index];
			this.ignoreScrollIntoView = true;
			try
			{
				this.control.completionsListBox.SelectedItem = this.GetExistingCompletionVM(newItem);
			}
			finally
			{
				this.ignoreScrollIntoView = false;
			}
			this.session.SelectedCompletionSet.SelectionStatus = new CompletionSelectionStatus(newItem, true, true);
			this.ScrollSelectedItemIntoView(false);
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x00062ABC File Offset: 0x00060CBC
		private void ScrollSelectedItemIntoView(bool center)
		{
			if (!this.ignoreScrollIntoView)
			{
				WpfUtils.ScrollSelectedItemIntoView(this.control.completionsListBox, center);
			}
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x00062AD7 File Offset: 0x00060CD7
		private void TextView_LostAggregateFocus(object sender, EventArgs e)
		{
			this.session.Dismiss();
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x00062AE4 File Offset: 0x00060CE4
		private void CompletionSession_SelectedCompletionSetChanged(object sender, ValueChangedEventArgs<CompletionSet> e)
		{
			this.UpdateSelectedCompletion();
			this.UpdateFilterCollection();
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x00062AF4 File Offset: 0x00060CF4
		private void UpdateFilterCollection()
		{
			DsCompletionSet filterCompletionSet = this.session.SelectedCompletionSet as DsCompletionSet;
			this.DisposeFilters();
			if (filterCompletionSet != null)
			{
				IReadOnlyList<DsIntellisenseFilter> completionSetFilters = filterCompletionSet.Filters;
				if (completionSetFilters != null)
				{
					foreach (DsIntellisenseFilter filter in completionSetFilters)
					{
						this.filters.Add(new FilterVM(filter, this, filter.ImageReference));
					}
				}
			}
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs("Filters"));
			}
			PropertyChangedEventHandler propertyChanged2 = this.PropertyChanged;
			if (propertyChanged2 == null)
			{
				return;
			}
			propertyChanged2(this, new PropertyChangedEventArgs("HasFilters"));
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x00062BA8 File Offset: 0x00060DA8
		private void DisposeFilters()
		{
			foreach (FilterVM filterVM in this.filters)
			{
				filterVM.Dispose();
			}
			this.filters.Clear();
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x00062C04 File Offset: 0x00060E04
		internal void OnIsCheckedChanged(FilterVM filterVM)
		{
			if (this.filters.Any((FilterVM a) => a.IsChecked))
			{
				this.control.MinHeight = this.control.ActualHeight;
			}
			else
			{
				this.control.MinHeight = 0.0;
			}
			this.Refilter();
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x00062C70 File Offset: 0x00060E70
		private void UpdateSelectedCompletion()
		{
			CompletionSet completionSet = this.session.SelectedCompletionSet;
			this.RegisterCompletionSetEvents(completionSet);
			this.control.completionsListBox.ItemsSource = this.RecreateCompletionCollectionVM((completionSet != null) ? completionSet.Completions : null);
			this.UpdateSelectedItem(null);
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x00062CC1 File Offset: 0x00060EC1
		private CompletionCollectionVM RecreateCompletionCollectionVM(IList<Completion> completions)
		{
			CompletionCollectionVM completionCollectionVM = this.completionCollectionVM;
			if (completionCollectionVM != null)
			{
				completionCollectionVM.Dispose();
			}
			this.completionCollectionVM = null;
			if (completions == null)
			{
				return null;
			}
			this.completionCollectionVM = new CompletionCollectionVM(completions);
			return this.completionCollectionVM;
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x00062CF2 File Offset: 0x00060EF2
		private CompletionVM GetExistingCompletionVM(Completion completion)
		{
			if (completion == null)
			{
				return null;
			}
			return CompletionVM.TryGet(completion);
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x00062D00 File Offset: 0x00060F00
		private void UpdateSelectedItem(bool? forceCenter = null)
		{
			CompletionSet completionSet = this.currentCompletionSet;
			this.PresentationSpan = ((completionSet != null) ? completionSet.ApplicableTo : null);
			if (this.currentCompletionSet == null)
			{
				this.control.completionsListBox.SelectedItem = null;
			}
			else
			{
				this.control.completionsListBox.SelectedItem = this.GetExistingCompletionVM(this.currentCompletionSet.SelectionStatus.Completion);
				this.ScrollSelectedItemIntoView(forceCenter ?? (!this.control.IsKeyboardFocusWithin));
				if (!this.currentCompletionSet.SelectionStatus.IsSelected)
				{
					this.control.completionsListBox.SelectedItem = null;
				}
			}
			this.DelayShowToolTip();
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x00062DB8 File Offset: 0x00060FB8
		private void CompletionSet_SelectionStatusChanged(object sender, ValueChangedEventArgs<CompletionSelectionStatus> e)
		{
			this.UpdateSelectedItem(null);
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x00062DD4 File Offset: 0x00060FD4
		private void RegisterCompletionSetEvents(CompletionSet completionSet)
		{
			this.UnregisterCompletionSetEvents();
			this.currentCompletionSet = completionSet;
			if (completionSet != null)
			{
				completionSet.SelectionStatusChanged += this.CompletionSet_SelectionStatusChanged;
			}
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x00062DF8 File Offset: 0x00060FF8
		private void UnregisterCompletionSetEvents()
		{
			if (this.currentCompletionSet != null)
			{
				this.currentCompletionSet.SelectionStatusChanged -= this.CompletionSet_SelectionStatusChanged;
				this.currentCompletionSet = null;
			}
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x00062E20 File Offset: 0x00061020
		private void CompletionSession_Dismissed(object sender, EventArgs e)
		{
			this.UnregisterCompletionSetEvents();
			this.DisposeFilters();
			this.toolTipTimer.Stop();
			this.toolTipTimer.Tick -= this.ToolTipTimer_Tick;
			this.HideToolTip();
			this.session.SelectedCompletionSetChanged -= this.CompletionSession_SelectedCompletionSetChanged;
			this.session.Dismissed -= this.CompletionSession_Dismissed;
			this.session.TextView.LostAggregateFocus -= this.TextView_LostAggregateFocus;
			this.session.TextView.TextBuffer.ChangedLowPriority -= this.TextBuffer_ChangedLowPriority;
			this.control.completionsListBox.SelectionChanged -= this.CompletionsListBox_SelectionChanged;
			this.control.completionsListBox.Loaded -= this.CompletionsListBox_Loaded;
			this.control.completionsListBox.PreviewMouseDown -= this.CompletionsListBox_PreviewMouseDown;
			this.control.completionsListBox.PreviewMouseUp -= this.CompletionsListBox_PreviewMouseUp;
			this.control.completionsListBox.MouseLeave -= this.CompletionsListBox_MouseLeave;
			this.control.completionsListBox.MouseDoubleClick -= this.CompletionsListBox_MouseDoubleClick;
			this.control.completionsListBox.ItemContainerGenerator.StatusChanged -= this.ItemContainerGenerator_StatusChanged;
			this.control.SizeChanged -= this.Control_SizeChanged;
			this.control.GotKeyboardFocus -= this.Control_GotKeyboardFocus;
			if (this.wpfTextView != null)
			{
				this.wpfTextView.VisualElement.PreviewKeyDown -= this.VisualElement_PreviewKeyDown;
			}
			this.session.TextView.LayoutChanged -= this.TextView_LayoutChanged;
			this.completionTextElementProvider.Dispose();
			this.control.completionsListBox.ItemsSource = null;
			CompletionCollectionVM completionCollectionVM = this.completionCollectionVM;
			if (completionCollectionVM != null)
			{
				completionCollectionVM.Dispose();
			}
			this.completionCollectionVM = null;
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x00063037 File Offset: 0x00061237
		public FrameworkElement GetDisplayText(CompletionVM vm)
		{
			return this.CreateFrameworkElement(vm.Completion, CompletionClassifierKind.DisplayText);
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00063048 File Offset: 0x00061248
		public FrameworkElement GetSuffix(CompletionVM vm)
		{
			Completion completion = vm.Completion;
			DsCompletion dsCompletion = completion as DsCompletion;
			if (string2.IsNullOrEmpty((dsCompletion != null) ? dsCompletion.Suffix : null))
			{
				return null;
			}
			FrameworkElement elem = this.CreateFrameworkElement(completion, CompletionClassifierKind.Suffix);
			if (elem != null)
			{
				elem.Margin = new Thickness(5.0, 0.0, 2.0, 0.0);
			}
			return elem;
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x000630B4 File Offset: 0x000612B4
		private FrameworkElement CreateFrameworkElement(Completion completion, CompletionClassifierKind kind)
		{
			if (completion == null)
			{
				throw new ArgumentNullException("completion");
			}
			if (this.session.IsDismissed)
			{
				return null;
			}
			CompletionSet completionSet = this.session.SelectedCompletionSet;
			if (completionSet == null)
			{
				return null;
			}
			return this.completionTextElementProvider.Create(completionSet, completion, kind, true);
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x00063100 File Offset: 0x00061300
		public string GetToolTip(FilterVM filterVM)
		{
			if (filterVM == null)
			{
				throw new ArgumentNullException("filterVM");
			}
			if (this.session.IsDismissed)
			{
				return null;
			}
			string toolTip = filterVM.ToolTip;
			string accessKey = filterVM.AccessKey;
			if (string2.IsNullOrEmpty(toolTip))
			{
				return null;
			}
			if (!string2.IsNullOrEmpty(accessKey))
			{
				return toolTip + " (" + string.Format(dnSpy_Resources.ShortCutKeyAltPlusAnyKey, accessKey.ToUpper()) + ")";
			}
			return toolTip;
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x0006316C File Offset: 0x0006136C
		private static int GetScrollWheelLines()
		{
			if (!SystemParameters.IsMouseWheelPresent)
			{
				return 1;
			}
			return SystemParameters.WheelScrollLines;
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x0006317C File Offset: 0x0006137C
		void IMouseProcessor.PostprocessMouseWheel(MouseWheelEventArgs e)
		{
			if (e.Handled)
			{
				return;
			}
			if (Keyboard.Modifiers != ModifierKeys.None)
			{
				return;
			}
			if (e.Delta == 0)
			{
				return;
			}
			int lines = CompletionPresenter.GetScrollWheelLines();
			if (e.Delta < 0)
			{
				lines = -lines;
			}
			WpfUtils.Scroll(this.control.completionsListBox, lines);
			e.Handled = true;
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x000631CD File Offset: 0x000613CD
		void IMouseProcessor.PreprocessMouseLeftButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x000631CF File Offset: 0x000613CF
		void IMouseProcessor.PostprocessMouseLeftButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x000631D1 File Offset: 0x000613D1
		void IMouseProcessor.PreprocessMouseRightButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x000631D3 File Offset: 0x000613D3
		void IMouseProcessor.PostprocessMouseRightButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x000631D5 File Offset: 0x000613D5
		void IMouseProcessor.PreprocessMouseLeftButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x000631D7 File Offset: 0x000613D7
		void IMouseProcessor.PostprocessMouseLeftButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x000631D9 File Offset: 0x000613D9
		void IMouseProcessor.PreprocessMouseRightButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x000631DB File Offset: 0x000613DB
		void IMouseProcessor.PostprocessMouseRightButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018F6 RID: 6390 RVA: 0x000631DD File Offset: 0x000613DD
		void IMouseProcessor.PreprocessMouseUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x000631DF File Offset: 0x000613DF
		void IMouseProcessor.PostprocessMouseUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018F8 RID: 6392 RVA: 0x000631E1 File Offset: 0x000613E1
		void IMouseProcessor.PreprocessMouseDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x000631E3 File Offset: 0x000613E3
		void IMouseProcessor.PostprocessMouseDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x000631E5 File Offset: 0x000613E5
		void IMouseProcessor.PreprocessMouseMove(MouseEventArgs e)
		{
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x000631E7 File Offset: 0x000613E7
		void IMouseProcessor.PostprocessMouseMove(MouseEventArgs e)
		{
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x000631E9 File Offset: 0x000613E9
		void IMouseProcessor.PreprocessMouseWheel(MouseWheelEventArgs e)
		{
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x000631EB File Offset: 0x000613EB
		void IMouseProcessor.PreprocessMouseEnter(MouseEventArgs e)
		{
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x000631ED File Offset: 0x000613ED
		void IMouseProcessor.PostprocessMouseEnter(MouseEventArgs e)
		{
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x000631EF File Offset: 0x000613EF
		void IMouseProcessor.PreprocessMouseLeave(MouseEventArgs e)
		{
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x000631F1 File Offset: 0x000613F1
		void IMouseProcessor.PostprocessMouseLeave(MouseEventArgs e)
		{
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x000631F3 File Offset: 0x000613F3
		void IMouseProcessor.PreprocessDragLeave(DragEventArgs e)
		{
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x000631F5 File Offset: 0x000613F5
		void IMouseProcessor.PostprocessDragLeave(DragEventArgs e)
		{
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x000631F7 File Offset: 0x000613F7
		void IMouseProcessor.PreprocessDragOver(DragEventArgs e)
		{
		}

		// Token: 0x06001904 RID: 6404 RVA: 0x000631F9 File Offset: 0x000613F9
		void IMouseProcessor.PostprocessDragOver(DragEventArgs e)
		{
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x000631FB File Offset: 0x000613FB
		void IMouseProcessor.PreprocessDragEnter(DragEventArgs e)
		{
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x000631FD File Offset: 0x000613FD
		void IMouseProcessor.PostprocessDragEnter(DragEventArgs e)
		{
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x000631FF File Offset: 0x000613FF
		void IMouseProcessor.PreprocessDrop(DragEventArgs e)
		{
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x00063201 File Offset: 0x00061401
		void IMouseProcessor.PostprocessDrop(DragEventArgs e)
		{
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x00063203 File Offset: 0x00061403
		void IMouseProcessor.PreprocessQueryContinueDrag(QueryContinueDragEventArgs e)
		{
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x00063205 File Offset: 0x00061405
		void IMouseProcessor.PostprocessQueryContinueDrag(QueryContinueDragEventArgs e)
		{
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x00063207 File Offset: 0x00061407
		void IMouseProcessor.PreprocessGiveFeedback(GiveFeedbackEventArgs e)
		{
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x00063209 File Offset: 0x00061409
		void IMouseProcessor.PostprocessGiveFeedback(GiveFeedbackEventArgs e)
		{
		}

		// Token: 0x04000958 RID: 2392
		private ITrackingSpan presentationSpan;

		// Token: 0x04000959 RID: 2393
		private readonly ICompletionSession session;

		// Token: 0x0400095A RID: 2394
		private readonly ICompletionTextElementProvider completionTextElementProvider;

		// Token: 0x0400095B RID: 2395
		private readonly Lazy<IUIElementProvider<Completion, ICompletionSession>, IOrderableContentTypeMetadata>[] completionUIElementProviders;

		// Token: 0x0400095C RID: 2396
		private readonly CompletionPresenterControl control;

		// Token: 0x0400095D RID: 2397
		private readonly List<FilterVM> filters;

		// Token: 0x0400095E RID: 2398
		private readonly IWpfTextView wpfTextView;

		// Token: 0x0400095F RID: 2399
		private readonly DispatcherTimer toolTipTimer;

		// Token: 0x04000960 RID: 2400
		private ToolTip toolTip;

		// Token: 0x04000961 RID: 2401
		private CompletionVM toolTipCompletionVM;

		// Token: 0x04000962 RID: 2402
		private double oldZoomLevel = double.NaN;

		// Token: 0x04000964 RID: 2404
		private const double defaultMaxHeight = 200.0;

		// Token: 0x04000965 RID: 2405
		private const double defaultMinWidth = 150.0;

		// Token: 0x04000966 RID: 2406
		private const double toolTipDelayMilliSeconds = 250.0;

		// Token: 0x04000967 RID: 2407
		private bool isMouseSelection;

		// Token: 0x04000968 RID: 2408
		private bool ignoreScrollIntoView;

		// Token: 0x04000969 RID: 2409
		private CompletionCollectionVM completionCollectionVM;

		// Token: 0x0400096A RID: 2410
		private CompletionSet currentCompletionSet;
	}
}
