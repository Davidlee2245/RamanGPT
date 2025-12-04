using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using dnSpy.Contracts.Images;
using ICSharpCode.TreeView;

namespace dnSpy.Controls
{
	// Token: 0x020006BD RID: 1725
	internal sealed class FastTreeNodeView : SharpTreeNodeView
	{
		// Token: 0x06003435 RID: 13365 RVA: 0x000D0C91 File Offset: 0x000CEE91
		static FastTreeNodeView()
		{
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FastTreeNodeView), new FrameworkPropertyMetadata(typeof(FastTreeNodeView)));
		}

		// Token: 0x06003436 RID: 13366 RVA: 0x000D0CC0 File Offset: 0x000CEEC0
		private void InitializeChildrens()
		{
			if (this.expander != null)
			{
				return;
			}
			base.ToolTip = FastTreeNodeView.toolTipDummy;
			this.expander = new ToggleButton
			{
				Style = (Style)base.FindResource("ExpandCollapseToggleStyle")
			};
			this.icon = new DsImage
			{
				Width = 16.0,
				Height = 16.0,
				Margin = new Thickness(0.0, 0.0, 5.0, 1.0),
				VerticalAlignment = VerticalAlignment.Center,
				Focusable = false
			};
			this.content = new ContentPresenter
			{
				Margin = new Thickness(2.0, 0.0, 6.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center,
				Focusable = false
			};
			this.expander.Checked += delegate(object sender, RoutedEventArgs e)
			{
				if (base.Node != null)
				{
					base.Node.IsExpanded = true;
				}
			};
			this.expander.Unchecked += delegate(object sender, RoutedEventArgs e)
			{
				if (base.Node != null)
				{
					base.Node.IsExpanded = false;
				}
			};
			base.AddVisualChild(this.expander);
			base.AddVisualChild(this.icon);
			base.AddVisualChild(this.content);
			this.UpdateChildren(base.Node);
		}

		// Token: 0x06003437 RID: 13367 RVA: 0x000D0E10 File Offset: 0x000CF010
		protected override void OnToolTipOpening(ToolTipEventArgs e)
		{
			if (base.ToolTip == FastTreeNodeView.toolTipDummy)
			{
				base.ToolTip = ((base.Node == null) ? null : base.Node.ToolTip);
				if (base.ToolTip == null)
				{
					e.Handled = true;
				}
			}
			base.OnToolTipOpening(e);
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06003438 RID: 13368 RVA: 0x000D0E5C File Offset: 0x000CF05C
		protected override int VisualChildrenCount
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06003439 RID: 13369 RVA: 0x000D0E5F File Offset: 0x000CF05F
		protected override Visual GetVisualChild(int index)
		{
			switch (index)
			{
			case 0:
				return this.expander;
			case 1:
				return this.icon;
			case 2:
				return this.content;
			default:
				return null;
			}
		}

		// Token: 0x0600343A RID: 13370 RVA: 0x000D0E8C File Offset: 0x000CF08C
		protected override Size ArrangeOverride(Size arrangeBounds)
		{
			this.InitializeChildrens();
			double x = this.indent;
			double width = arrangeBounds.Width;
			double h = arrangeBounds.Height;
			Size size = this.expander.DesiredSize;
			this.expander.Arrange(new Rect(x, (h - size.Height) / 2.0, size.Width, size.Height));
			x += size.Width;
			if (!this.icon.ImageReference.IsDefault)
			{
				size = this.icon.DesiredSize;
				this.icon.Arrange(new Rect(x, (h - size.Height) / 2.0, size.Width, size.Height));
				x += size.Width;
			}
			size = this.content.DesiredSize;
			this.content.Arrange(new Rect(x, (h - size.Height) / 2.0, size.Width, size.Height));
			x += size.Width;
			return new Size(x, h);
		}

		// Token: 0x0600343B RID: 13371 RVA: 0x000D0FAC File Offset: 0x000CF1AC
		protected override Size MeasureOverride(Size constraint)
		{
			this.InitializeChildrens();
			double width = constraint.Width - this.indent;
			double height = 0.0;
			this.expander.Measure(new Size(width, constraint.Height));
			width -= this.expander.DesiredSize.Width;
			height = Math.Max(height, this.expander.DesiredSize.Height);
			if (!this.icon.ImageReference.IsDefault)
			{
				this.icon.Measure(new Size(width, constraint.Height));
				width -= this.icon.DesiredSize.Width;
				height = Math.Max(height, this.icon.DesiredSize.Height);
			}
			this.content.Measure(new Size(width, constraint.Height));
			width -= this.content.DesiredSize.Width;
			height = Math.Max(height, this.content.DesiredSize.Height);
			double iconWidth = this.icon.ImageReference.IsDefault ? 0.0 : this.icon.DesiredSize.Width;
			return new Size(this.indent + this.expander.DesiredSize.Width + iconWidth + this.content.DesiredSize.Width, height);
		}

		// Token: 0x0600343C RID: 13372 RVA: 0x000D1134 File Offset: 0x000CF334
		protected override void OnRender(DrawingContext drawingContext)
		{
			double x = this.indent + this.expander.DesiredSize.Width;
			double w = this.content.DesiredSize.Width;
			if (!this.icon.ImageReference.IsDefault)
			{
				w += this.icon.DesiredSize.Width;
			}
			double h = base.RenderSize.Height;
			drawingContext.DrawRectangle(Brushes.Transparent, null, new Rect(x, 0.0, w, h));
			if (!this.icon.ImageReference.IsDefault)
			{
				x += this.icon.DesiredSize.Width;
				w -= this.icon.DesiredSize.Width;
			}
			drawingContext.DrawRectangle(base.TextBackground, null, new Rect(x, 0.0, w, h));
		}

		// Token: 0x0600343D RID: 13373 RVA: 0x000D1228 File Offset: 0x000CF428
		protected override void UpdateTemplate()
		{
			this.UpdateChildren(base.Node);
		}

		// Token: 0x0600343E RID: 13374 RVA: 0x000D1238 File Offset: 0x000CF438
		private void UpdateChildren(SharpTreeNode node)
		{
			this.InitializeChildrens();
			if (node == null || base.ParentItem == null)
			{
				return;
			}
			double newIndent = base.CalculateIndent(node);
			if (this.indent != newIndent)
			{
				this.indent = newIndent;
				base.InvalidateMeasure();
			}
			bool? isChecked = this.expander.IsChecked;
			bool isExpanded = node.IsExpanded;
			if (!(isChecked.GetValueOrDefault() == isExpanded & isChecked != null))
			{
				this.expander.IsChecked = new bool?(node.IsExpanded);
			}
			if (base.ToolTip != FastTreeNodeView.toolTipDummy)
			{
				base.ToolTip = FastTreeNodeView.toolTipDummy;
			}
			if (this.content.Content != node.Text)
			{
				this.content.Content = node.Text;
			}
			ImageReference newSrc = node.IsExpanded ? ((ImageReference)node.ExpandedIcon) : ((ImageReference)node.Icon);
			if (!FastTreeNodeView.ImageReference_Equals(this.icon.ImageReference, newSrc))
			{
				this.icon.ImageReference = newSrc;
			}
			Visibility newVis = (!this.icon.ImageReference.IsDefault && node.ShowIcon) ? Visibility.Visible : Visibility.Collapsed;
			if (this.icon.Visibility != newVis)
			{
				this.icon.Visibility = newVis;
			}
			if ((base.ParentTreeView.ShowRootExpander || base.ParentTreeView.Root != node) && node.ShowExpander)
			{
				newVis = Visibility.Visible;
			}
			else
			{
				newVis = Visibility.Hidden;
			}
			if (this.expander.Visibility != newVis)
			{
				this.expander.Visibility = newVis;
			}
		}

		// Token: 0x0600343F RID: 13375 RVA: 0x000D13B0 File Offset: 0x000CF5B0
		private static bool ImageReference_Equals(ImageReference a, ImageReference b)
		{
			return a.Assembly == b.Assembly && a.Name == b.Name;
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x000D13DC File Offset: 0x000CF5DC
		protected override void Node_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			base.Node_PropertyChanged(sender, e);
			this.UpdateChildren(sender as SharpTreeNode);
		}

		// Token: 0x04001446 RID: 5190
		private ToggleButton expander;

		// Token: 0x04001447 RID: 5191
		private DsImage icon;

		// Token: 0x04001448 RID: 5192
		private ContentPresenter content;

		// Token: 0x04001449 RID: 5193
		private static readonly object toolTipDummy = new object();

		// Token: 0x0400144A RID: 5194
		private double indent;
	}
}
