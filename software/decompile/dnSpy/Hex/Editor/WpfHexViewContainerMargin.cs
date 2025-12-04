using System;
using System.Windows;
using System.Windows.Controls;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000470 RID: 1136
	internal class WpfHexViewContainerMargin : WpfHexViewMargin
	{
		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x0009E868 File Offset: 0x0009CA68
		public override bool Enabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x060025AC RID: 9644 RVA: 0x0009E86B File Offset: 0x0009CA6B
		public override double MarginSize
		{
			get
			{
				if (!this.isHorizontal)
				{
					return this.grid.ActualWidth;
				}
				return this.grid.ActualHeight;
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x0009E88C File Offset: 0x0009CA8C
		public override FrameworkElement VisualElement
		{
			get
			{
				return this.grid;
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x060025AE RID: 9646 RVA: 0x0009E894 File Offset: 0x0009CA94
		protected Grid Grid
		{
			get
			{
				return this.grid;
			}
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x0009E89C File Offset: 0x0009CA9C
		public WpfHexViewContainerMargin(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider, WpfHexViewHost wpfHexViewHost, string name, bool isHorizontal)
		{
			if (wpfHexViewMarginProviderCollectionProvider == null)
			{
				throw new ArgumentNullException("wpfHexViewMarginProviderCollectionProvider");
			}
			if (wpfHexViewHost == null)
			{
				throw new ArgumentNullException("wpfHexViewHost");
			}
			this.grid = new Grid();
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.name = name;
			this.isHorizontal = isHorizontal;
			this.margins = Array.Empty<WpfHexViewMarginInfo>();
			this.wpfHexViewMarginProviderCollection = wpfHexViewMarginProviderCollectionProvider.Create(wpfHexViewHost, this, name);
			this.wpfHexViewMarginProviderCollection.MarginsChanged += this.WpfHexViewMarginProviderCollection_MarginsChanged;
			this.UpdateMarginChildren();
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x0009E92B File Offset: 0x0009CB2B
		private void WpfHexViewMarginProviderCollection_MarginsChanged(object sender, EventArgs e)
		{
			this.UpdateMarginChildren();
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x0009E934 File Offset: 0x0009CB34
		private void UpdateMarginChildren()
		{
			this.margins = this.wpfHexViewMarginProviderCollection.Margins;
			if (!this.isHorizontal)
			{
				this.grid.ColumnDefinitions.Clear();
				this.grid.Children.Clear();
				for (int i = 0; i < this.margins.Length; i++)
				{
					WpfHexViewMarginInfo info = this.margins[i];
					FrameworkElement elem = info.Margin.VisualElement;
					Grid.SetRow(elem, 0);
					Grid.SetRowSpan(elem, 1);
					Grid.SetColumn(elem, i);
					Grid.SetColumnSpan(elem, 1);
					this.grid.Children.Add(elem);
					this.grid.ColumnDefinitions.Add(new ColumnDefinition
					{
						Width = new GridLength(info.Metadata.GridCellLength, info.Metadata.GridUnitType)
					});
				}
				return;
			}
			this.grid.RowDefinitions.Clear();
			this.grid.Children.Clear();
			for (int j = 0; j < this.margins.Length; j++)
			{
				WpfHexViewMarginInfo info2 = this.margins[j];
				FrameworkElement elem2 = info2.Margin.VisualElement;
				Grid.SetRow(elem2, j);
				Grid.SetRowSpan(elem2, 1);
				Grid.SetColumn(elem2, 0);
				Grid.SetColumnSpan(elem2, 1);
				this.grid.Children.Add(elem2);
				this.grid.RowDefinitions.Add(new RowDefinition
				{
					Height = new GridLength(info2.Metadata.GridCellLength, info2.Metadata.GridUnitType)
				});
			}
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x0009EAD8 File Offset: 0x0009CCD8
		public override HexViewMargin GetHexViewMargin(string marginName)
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(marginName, this.name))
			{
				return this;
			}
			foreach (WpfHexViewMarginInfo info in this.margins)
			{
				HexViewMargin margin = info.Margin.GetHexViewMargin(marginName);
				if (margin != null)
				{
					return margin;
				}
			}
			return null;
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x0009EB2C File Offset: 0x0009CD2C
		protected override void DisposeCore()
		{
			this.wpfHexViewMarginProviderCollection.Dispose();
			foreach (WpfHexViewMarginInfo info in this.margins)
			{
				info.Margin.Dispose();
			}
			this.margins = Array.Empty<WpfHexViewMarginInfo>();
			this.grid.ColumnDefinitions.Clear();
			this.grid.RowDefinitions.Clear();
			this.grid.Children.Clear();
		}

		// Token: 0x04000E97 RID: 3735
		private readonly Grid grid;

		// Token: 0x04000E98 RID: 3736
		private readonly WpfHexViewMarginProviderCollection wpfHexViewMarginProviderCollection;

		// Token: 0x04000E99 RID: 3737
		private readonly string name;

		// Token: 0x04000E9A RID: 3738
		private readonly bool isHorizontal;

		// Token: 0x04000E9B RID: 3739
		private WpfHexViewMarginInfo[] margins;
	}
}
