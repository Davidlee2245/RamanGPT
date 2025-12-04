using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Operations;
using dnSpy.Contracts.Themes;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000471 RID: 1137
	internal sealed class WpfHexViewHostImpl : WpfHexViewHost
	{
		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x060025B4 RID: 9652 RVA: 0x0009EBA8 File Offset: 0x0009CDA8
		public override bool IsClosed
		{
			get
			{
				return this.isClosed;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x0009EBB0 File Offset: 0x0009CDB0
		public override WpfHexView HexView { get; }

		// Token: 0x140000B1 RID: 177
		// (add) Token: 0x060025B6 RID: 9654 RVA: 0x0009EBB8 File Offset: 0x0009CDB8
		// (remove) Token: 0x060025B7 RID: 9655 RVA: 0x0009EBF0 File Offset: 0x0009CDF0
		public override event EventHandler Closed;

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x0009EC25 File Offset: 0x0009CE25
		public override Control HostControl
		{
			get
			{
				return this.contentControl;
			}
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x0009EC30 File Offset: 0x0009CE30
		public WpfHexViewHostImpl(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider, WpfHexView wpfHexView, HexEditorOperationsFactoryService editorOperationsFactoryService, IThemeService themeService, bool setFocus)
		{
			if (wpfHexViewMarginProviderCollectionProvider == null)
			{
				throw new ArgumentNullException("wpfHexViewMarginProviderCollectionProvider");
			}
			this.contentControl = new ContentControl();
			if (editorOperationsFactoryService == null)
			{
				throw new ArgumentNullException("editorOperationsFactoryService");
			}
			this.editorOperationsFactoryService = editorOperationsFactoryService;
			this.themeService = themeService;
			this.grid = WpfHexViewHostImpl.CreateGrid();
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.HexView = wpfHexView;
			this.contentControl.Focusable = false;
			this.contentControl.Content = this.grid;
			this.contentControl.MouseWheel += this.ContentControl_MouseWheel;
			themeService.ThemeChanged += this.ThemeService_ThemeChanged;
			this.HexView.BackgroundBrushChanged += this.HexView_BackgroundBrushChanged;
			this.UpdateIsInContrastMode();
			this.UpdateBackground();
			this.containerMargins = new WpfHexViewMargin[5];
			this.containerMargins[0] = this.CreateContainerMargin(wpfHexViewMarginProviderCollectionProvider, "hex-Top", true, 0, 0, 3);
			this.containerMargins[1] = this.CreateContainerMargin(wpfHexViewMarginProviderCollectionProvider, "hex-Bottom", true, 2, 0, 2);
			this.containerMargins[2] = this.CreateContainerMargin(wpfHexViewMarginProviderCollectionProvider, "hex-BottomRightCorner", true, 2, 2, 1);
			this.containerMargins[3] = this.CreateContainerMargin(wpfHexViewMarginProviderCollectionProvider, "hex-Left", false, 1, 0, 1);
			this.containerMargins[4] = this.CreateContainerMargin(wpfHexViewMarginProviderCollectionProvider, "hex-Right", false, 1, 2, 1);
			this.Add(this.HexView.VisualElement, 1, 1, 1);
			if (setFocus)
			{
				this.contentControl.Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(delegate()
				{
					if (!this.HexView.IsClosed)
					{
						this.HexView.VisualElement.Focus();
					}
				}));
			}
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x0009EDBF File Offset: 0x0009CFBF
		private void ThemeService_ThemeChanged(object sender, ThemeChangedEventArgs e)
		{
			this.UpdateIsInContrastMode();
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x0009EDC7 File Offset: 0x0009CFC7
		private void UpdateIsInContrastMode()
		{
			this.HexView.Options.GlobalOptions.SetOptionValue<bool>(DefaultHexViewHostOptions.IsInContrastModeId, this.themeService.Theme.IsHighContrast);
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x0009EDF4 File Offset: 0x0009CFF4
		private WpfHexViewMargin CreateContainerMargin(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider, string name, bool isHorizontal, int row, int column, int columnSpan)
		{
			WpfHexViewContainerMargin margin = new WpfHexViewContainerMargin(wpfHexViewMarginProviderCollectionProvider, this, name, isHorizontal);
			this.Add(margin.VisualElement, row, column, columnSpan);
			margin.VisualElement.AddHandler(UIElement.MouseDownEvent, new MouseButtonEventHandler(this.Margin_VisualElement_MouseDown), true);
			return margin;
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x0009EE3B File Offset: 0x0009D03B
		private void Margin_VisualElement_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.contentControl.IsKeyboardFocusWithin)
			{
				this.HexView.VisualElement.Focus();
			}
		}

		// Token: 0x060025BE RID: 9662 RVA: 0x0009EE5B File Offset: 0x0009D05B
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

		// Token: 0x060025BF RID: 9663 RVA: 0x0009EE90 File Offset: 0x0009D090
		private void HexView_BackgroundBrushChanged(object sender, BackgroundBrushChangedEventArgs e)
		{
			this.UpdateBackground();
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x0009EE98 File Offset: 0x0009D098
		private void UpdateBackground()
		{
			this.grid.Background = this.HexView.Background;
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x0009EEB0 File Offset: 0x0009D0B0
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

		// Token: 0x060025C2 RID: 9666 RVA: 0x0009EF88 File Offset: 0x0009D188
		public override void Close()
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException();
			}
			this.HexView.Close();
			this.isClosed = true;
			EventHandler closed = this.Closed;
			if (closed != null)
			{
				closed(this, EventArgs.Empty);
			}
			this.themeService.ThemeChanged -= this.ThemeService_ThemeChanged;
			this.HexView.BackgroundBrushChanged -= this.HexView_BackgroundBrushChanged;
			foreach (WpfHexViewMargin wpfHexViewMargin in this.containerMargins)
			{
				wpfHexViewMargin.VisualElement.MouseDown -= this.Margin_VisualElement_MouseDown;
				wpfHexViewMargin.Dispose();
			}
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x0009F030 File Offset: 0x0009D230
		public override WpfHexViewMargin GetHexViewMargin(string marginName)
		{
			foreach (WpfHexViewMargin margin in this.containerMargins)
			{
				if (margin != null)
				{
					WpfHexViewMargin result = margin.GetHexViewMargin(marginName) as WpfHexViewMargin;
					if (result != null)
					{
						return result;
					}
				}
			}
			return null;
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x0009F06C File Offset: 0x0009D26C
		private static int GetScrollWheelLines()
		{
			if (!SystemParameters.IsMouseWheelPresent)
			{
				return 1;
			}
			return SystemParameters.WheelScrollLines;
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x0009F07C File Offset: 0x0009D27C
		private void ContentControl_MouseWheel(object sender, MouseWheelEventArgs e)
		{
			if (!this.IsClosed && !e.Handled)
			{
				e.Handled = true;
				if (e.Delta == 0)
				{
					return;
				}
				if ((Keyboard.Modifiers & ModifierKeys.Control) != ModifierKeys.None && this.CanMouseWheelZoom)
				{
					HexEditorOperations editorOperations = this.editorOperationsFactoryService.GetEditorOperations(this.HexView);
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
					int lines = WpfHexViewHostImpl.GetScrollWheelLines();
					ScrollDirection direction = (e.Delta < 0) ? ScrollDirection.Down : ScrollDirection.Up;
					if (lines >= 0)
					{
						this.HexView.ViewScroller.ScrollViewportVerticallyByLines(direction, lines);
						return;
					}
					this.HexView.ViewScroller.ScrollViewportVerticallyByPage(direction);
				}
			}
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x060025C6 RID: 9670 RVA: 0x0009F126 File Offset: 0x0009D326
		private bool CanMouseWheelZoom
		{
			get
			{
				return this.HexView.Options.IsMouseWheelZoomEnabled() && this.HexView.Roles.Contains("hex-Zoomable");
			}
		}

		// Token: 0x04000E9C RID: 3740
		private bool isClosed;

		// Token: 0x04000E9F RID: 3743
		private readonly ContentControl contentControl;

		// Token: 0x04000EA0 RID: 3744
		private readonly WpfHexViewMargin[] containerMargins;

		// Token: 0x04000EA1 RID: 3745
		private readonly Grid grid;

		// Token: 0x04000EA2 RID: 3746
		private readonly HexEditorOperationsFactoryService editorOperationsFactoryService;

		// Token: 0x04000EA3 RID: 3747
		private readonly IThemeService themeService;
	}
}
