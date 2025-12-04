using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Themes;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200017E RID: 382
	internal sealed class WpfTextViewHost : ContentControl, IDsWpfTextViewHost, IWpfTextViewHost
	{
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x0003B766 File Offset: 0x00039966
		// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x0003B76E File Offset: 0x0003996E
		public bool IsClosed { get; set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x0003B777 File Offset: 0x00039977
		IWpfTextView IWpfTextViewHost.TextView
		{
			get
			{
				return this.TextView;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0003B77F File Offset: 0x0003997F
		public IDsWpfTextView TextView { get; }

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06000CD5 RID: 3285 RVA: 0x0003B788 File Offset: 0x00039988
		// (remove) Token: 0x06000CD6 RID: 3286 RVA: 0x0003B7C0 File Offset: 0x000399C0
		public event EventHandler Closed;

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x0003B7F5 File Offset: 0x000399F5
		public Control HostControl
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0003B7F8 File Offset: 0x000399F8
		public WpfTextViewHost(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, IDsWpfTextView wpfTextView, IEditorOperationsFactoryService editorOperationsFactoryService, IThemeService themeService, bool setFocus)
		{
			if (wpfTextViewMarginProviderCollectionProvider == null)
			{
				throw new ArgumentNullException("wpfTextViewMarginProviderCollectionProvider");
			}
			if (editorOperationsFactoryService == null)
			{
				throw new ArgumentNullException("editorOperationsFactoryService");
			}
			this.editorOperationsFactoryService = editorOperationsFactoryService;
			this.themeService = themeService;
			this.grid = WpfTextViewHost.CreateGrid();
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.TextView = wpfTextView;
			base.Focusable = false;
			base.Content = this.grid;
			themeService.ThemeChanged += this.ThemeService_ThemeChanged;
			this.TextView.BackgroundBrushChanged += this.TextView_BackgroundBrushChanged;
			this.UpdateIsInContrastMode();
			this.UpdateBackground();
			this.containerMargins = new IWpfTextViewMargin[5];
			this.containerMargins[0] = this.CreateContainerMargin(wpfTextViewMarginProviderCollectionProvider, "Top", true, 0, 0, 3);
			this.containerMargins[1] = this.CreateContainerMargin(wpfTextViewMarginProviderCollectionProvider, "Bottom", true, 2, 0, 2);
			this.containerMargins[2] = this.CreateContainerMargin(wpfTextViewMarginProviderCollectionProvider, "BottomRightCorner", true, 2, 2, 1);
			this.containerMargins[3] = this.CreateContainerMargin(wpfTextViewMarginProviderCollectionProvider, "Left", false, 1, 0, 1);
			this.containerMargins[4] = this.CreateContainerMargin(wpfTextViewMarginProviderCollectionProvider, "Right", false, 1, 2, 1);
			this.Add(this.TextView.VisualElement, 1, 1, 1);
			if (setFocus)
			{
				base.Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(delegate()
				{
					if (!this.TextView.IsClosed)
					{
						this.TextView.VisualElement.Focus();
					}
				}));
			}
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0003B956 File Offset: 0x00039B56
		private void ThemeService_ThemeChanged(object sender, ThemeChangedEventArgs e)
		{
			this.UpdateIsInContrastMode();
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0003B95E File Offset: 0x00039B5E
		private void UpdateIsInContrastMode()
		{
			this.TextView.Options.GlobalOptions.SetOptionValue<bool>(DefaultTextViewHostOptions.IsInContrastModeId, this.themeService.Theme.IsHighContrast);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0003B98C File Offset: 0x00039B8C
		private IWpfTextViewMargin CreateContainerMargin(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, string name, bool isHorizontal, int row, int column, int columnSpan)
		{
			WpfTextViewContainerMargin margin = new WpfTextViewContainerMargin(wpfTextViewMarginProviderCollectionProvider, this, name, isHorizontal);
			this.Add(margin.VisualElement, row, column, columnSpan);
			margin.VisualElement.AddHandler(UIElement.MouseDownEvent, new MouseButtonEventHandler(this.Margin_VisualElement_MouseDown), true);
			return margin;
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0003B9D3 File Offset: 0x00039BD3
		private void Margin_VisualElement_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (!base.IsKeyboardFocusWithin)
			{
				this.TextView.VisualElement.Focus();
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0003B9EE File Offset: 0x00039BEE
		private void Add(UIElement elem, int row, int column, int columnSpan)
		{
			this.grid.Children.Add(elem);
			if (row != 0)
			{
				Grid.SetRow(elem, row);
			}
			if (column != 0)
			{
				Grid.SetColumn(elem, column);
			}
			if (columnSpan != 1)
			{
				Grid.SetColumnSpan(elem, columnSpan);
			}
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0003BA23 File Offset: 0x00039C23
		private void TextView_BackgroundBrushChanged(object sender, BackgroundBrushChangedEventArgs e)
		{
			this.UpdateBackground();
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0003BA2B File Offset: 0x00039C2B
		private void UpdateBackground()
		{
			this.grid.Background = this.TextView.Background;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0003BA44 File Offset: 0x00039C44
		private static Grid CreateGrid()
		{
			return new Grid
			{
				ColumnDefinitions = 
				{
					new ColumnDefinition
					{
						Width = default(GridLength)
					},
					new ColumnDefinition
					{
						Width = new GridLength(1.0, GridUnitType.Star)
					},
					new ColumnDefinition
					{
						Width = default(GridLength)
					}
				},
				RowDefinitions = 
				{
					new RowDefinition
					{
						Height = default(GridLength)
					},
					new RowDefinition
					{
						Height = new GridLength(1.0, GridUnitType.Star)
					},
					new RowDefinition
					{
						Height = default(GridLength)
					}
				}
			};
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0003BB1C File Offset: 0x00039D1C
		public void Close()
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException();
			}
			this.TextView.Close();
			this.IsClosed = true;
			EventHandler closed = this.Closed;
			if (closed != null)
			{
				closed(this, EventArgs.Empty);
			}
			this.themeService.ThemeChanged -= this.ThemeService_ThemeChanged;
			this.TextView.BackgroundBrushChanged -= this.TextView_BackgroundBrushChanged;
			foreach (IWpfTextViewMargin wpfTextViewMargin in this.containerMargins)
			{
				wpfTextViewMargin.VisualElement.MouseDown -= this.Margin_VisualElement_MouseDown;
				wpfTextViewMargin.Dispose();
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0003BBC4 File Offset: 0x00039DC4
		public IWpfTextViewMargin GetTextViewMargin(string marginName)
		{
			foreach (IWpfTextViewMargin margin in this.containerMargins)
			{
				if (margin != null)
				{
					IWpfTextViewMargin result = margin.GetTextViewMargin(marginName) as IWpfTextViewMargin;
					if (result != null)
					{
						return result;
					}
				}
			}
			return null;
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0003BC00 File Offset: 0x00039E00
		private static int GetScrollWheelLines()
		{
			if (!SystemParameters.IsMouseWheelPresent)
			{
				return 1;
			}
			return SystemParameters.WheelScrollLines;
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0003BC10 File Offset: 0x00039E10
		protected override void OnMouseWheel(MouseWheelEventArgs e)
		{
			if (this.IsClosed || e.Handled)
			{
				base.OnMouseWheel(e);
				return;
			}
			e.Handled = true;
			if (e.Delta == 0)
			{
				return;
			}
			if ((Keyboard.Modifiers & ModifierKeys.Control) != ModifierKeys.None && this.CanMouseWheelZoom)
			{
				IEditorOperations editorOperations = this.editorOperationsFactoryService.GetEditorOperations(this.TextView);
				if (e.Delta > 0)
				{
					editorOperations.ZoomIn();
					return;
				}
				editorOperations.ZoomOut();
				return;
			}
			else
			{
				int lines = WpfTextViewHost.GetScrollWheelLines();
				ScrollDirection direction = (e.Delta < 0) ? ScrollDirection.Down : ScrollDirection.Up;
				if (lines >= 0)
				{
					this.TextView.ViewScroller.ScrollViewportVerticallyByLines(direction, lines);
					return;
				}
				this.TextView.ViewScroller.ScrollViewportVerticallyByPage(direction);
				return;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x0003BCC4 File Offset: 0x00039EC4
		private bool CanMouseWheelZoom
		{
			get
			{
				return this.TextView.Options.IsMouseWheelZoomEnabled() && this.TextView.Roles.Contains("ZOOMABLE") && this.TextView.TextDataModel.ContentType.IsOfType("text");
			}
		}

		// Token: 0x0400048A RID: 1162
		private readonly IWpfTextViewMargin[] containerMargins;

		// Token: 0x0400048B RID: 1163
		private readonly Grid grid;

		// Token: 0x0400048C RID: 1164
		private readonly IEditorOperationsFactoryService editorOperationsFactoryService;

		// Token: 0x0400048D RID: 1165
		private readonly IThemeService themeService;
	}
}
