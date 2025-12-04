using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200017C RID: 380
	internal class WpfTextViewContainerMargin : Grid, IWpfTextViewMargin, ITextViewMargin, IDisposable
	{
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x0003B38C File Offset: 0x0003958C
		public bool Enabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0003B38F File Offset: 0x0003958F
		public double MarginSize
		{
			get
			{
				if (!this.isHorizontal)
				{
					return base.ActualWidth;
				}
				return base.ActualHeight;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x0003B3A6 File Offset: 0x000395A6
		public FrameworkElement VisualElement
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0003B3AC File Offset: 0x000395AC
		public WpfTextViewContainerMargin(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, IWpfTextViewHost wpfTextViewHost, string name, bool isHorizontal)
		{
			if (wpfTextViewMarginProviderCollectionProvider == null)
			{
				throw new ArgumentNullException("wpfTextViewMarginProviderCollectionProvider");
			}
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.name = name;
			this.isHorizontal = isHorizontal;
			this.margins = Array.Empty<WpfTextViewMarginInfo>();
			this.wpfTextViewMarginProviderCollection = wpfTextViewMarginProviderCollectionProvider.Create(wpfTextViewHost, this, name);
			this.wpfTextViewMarginProviderCollection.MarginsChanged += this.WpfTextViewMarginProviderCollection_MarginsChanged;
			this.UpdateMarginChildren();
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0003B430 File Offset: 0x00039630
		private void WpfTextViewMarginProviderCollection_MarginsChanged(object sender, EventArgs e)
		{
			this.UpdateMarginChildren();
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0003B438 File Offset: 0x00039638
		private void UpdateMarginChildren()
		{
			this.margins = this.wpfTextViewMarginProviderCollection.Margins;
			if (!this.isHorizontal)
			{
				base.ColumnDefinitions.Clear();
				base.Children.Clear();
				for (int i = 0; i < this.margins.Length; i++)
				{
					WpfTextViewMarginInfo info = this.margins[i];
					FrameworkElement elem = info.Margin.VisualElement;
					Grid.SetRow(elem, 0);
					Grid.SetRowSpan(elem, 1);
					Grid.SetColumn(elem, i);
					Grid.SetColumnSpan(elem, 1);
					base.Children.Add(elem);
					base.ColumnDefinitions.Add(new ColumnDefinition
					{
						Width = new GridLength(info.Metadata.GridCellLength, info.Metadata.GridUnitType)
					});
				}
				return;
			}
			base.RowDefinitions.Clear();
			base.Children.Clear();
			for (int j = 0; j < this.margins.Length; j++)
			{
				WpfTextViewMarginInfo info2 = this.margins[j];
				FrameworkElement elem2 = info2.Margin.VisualElement;
				Grid.SetRow(elem2, j);
				Grid.SetRowSpan(elem2, 1);
				Grid.SetColumn(elem2, 0);
				Grid.SetColumnSpan(elem2, 1);
				base.Children.Add(elem2);
				base.RowDefinitions.Add(new RowDefinition
				{
					Height = new GridLength(info2.Metadata.GridCellLength, info2.Metadata.GridUnitType)
				});
			}
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0003B5B0 File Offset: 0x000397B0
		public ITextViewMargin GetTextViewMargin(string marginName)
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(marginName, this.name))
			{
				return this;
			}
			foreach (WpfTextViewMarginInfo info in this.margins)
			{
				ITextViewMargin margin = info.Margin.GetTextViewMargin(marginName);
				if (margin != null)
				{
					return margin;
				}
			}
			return null;
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0003B603 File Offset: 0x00039803
		protected virtual void DisposeInternal()
		{
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0003B608 File Offset: 0x00039808
		public void Dispose()
		{
			this.DisposeInternal();
			this.wpfTextViewMarginProviderCollection.Dispose();
			foreach (WpfTextViewMarginInfo info in this.margins)
			{
				info.Margin.Dispose();
			}
			this.margins = Array.Empty<WpfTextViewMarginInfo>();
			base.ColumnDefinitions.Clear();
			base.RowDefinitions.Clear();
			base.Children.Clear();
		}

		// Token: 0x04000483 RID: 1155
		private readonly IWpfTextViewMarginProviderCollection wpfTextViewMarginProviderCollection;

		// Token: 0x04000484 RID: 1156
		private readonly string name;

		// Token: 0x04000485 RID: 1157
		private readonly bool isHorizontal;

		// Token: 0x04000486 RID: 1158
		private WpfTextViewMarginInfo[] margins;
	}
}
