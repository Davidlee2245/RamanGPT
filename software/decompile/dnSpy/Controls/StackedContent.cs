using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace dnSpy.Controls
{
	// Token: 0x020006C3 RID: 1731
	internal sealed class StackedContent<TChild> : IStackedContentChild where TChild : class, IStackedContentChild
	{
		// Token: 0x17000E3A RID: 3642
		public TChild this[int index]
		{
			get
			{
				return this.children[index].Child;
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x000D16B6 File Offset: 0x000CF8B6
		public int Count
		{
			get
			{
				return this.children.Count;
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06003458 RID: 13400 RVA: 0x000D16C3 File Offset: 0x000CF8C3
		// (set) Token: 0x06003459 RID: 13401 RVA: 0x000D16CB File Offset: 0x000CF8CB
		public double SplitterLength
		{
			get
			{
				return this.splitterLength;
			}
			set
			{
				if (this.splitterLength != value)
				{
					this.splitterLength = value;
					this.UpdateGrid();
				}
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x0600345A RID: 13402 RVA: 0x000D16E3 File Offset: 0x000CF8E3
		public TChild[] Children
		{
			get
			{
				return (from a in this.children
				select a.Child).ToArray<TChild>();
			}
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x0600345B RID: 13403 RVA: 0x000D1714 File Offset: 0x000CF914
		// (set) Token: 0x0600345C RID: 13404 RVA: 0x000D171C File Offset: 0x000CF91C
		public bool IsHorizontal
		{
			get
			{
				return this.isHorizontal;
			}
			set
			{
				if (this.isHorizontal != value)
				{
					this.isHorizontal = value;
					this.UpdateGrid();
				}
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x0600345D RID: 13405 RVA: 0x000D1734 File Offset: 0x000CF934
		public object UIObject
		{
			get
			{
				return this.grid;
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x0600345E RID: 13406 RVA: 0x000D173C File Offset: 0x000CF93C
		// (set) Token: 0x0600345F RID: 13407 RVA: 0x000D17DC File Offset: 0x000CF9DC
		public StackedContentState State
		{
			get
			{
				StackedContentState state = new StackedContentState();
				state.IsHorizontal = this.IsHorizontal;
				if (!this.IsHorizontal)
				{
					state.RowsCols.AddRange(from a in this.grid.RowDefinitions
					select a.Height);
				}
				else
				{
					state.RowsCols.AddRange(from a in this.grid.ColumnDefinitions
					select a.Width);
				}
				return state;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.IsHorizontal != value.IsHorizontal)
				{
					return;
				}
				if (!this.IsHorizontal)
				{
					if (this.grid.RowDefinitions.Count != value.RowsCols.Count)
					{
						return;
					}
					for (int i = 0; i < value.RowsCols.Count; i++)
					{
						this.grid.RowDefinitions[i].Height = value.RowsCols[i];
					}
					return;
				}
				else
				{
					if (this.grid.ColumnDefinitions.Count != value.RowsCols.Count)
					{
						return;
					}
					for (int j = 0; j < value.RowsCols.Count; j++)
					{
						this.grid.ColumnDefinitions[j].Width = value.RowsCols[j];
					}
					return;
				}
			}
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x000D18BC File Offset: 0x000CFABC
		public StackedContent(bool isHorizontal = true, double splitterLength = 6.0, Thickness? margin = null)
		{
			this.children = new List<StackedContent<TChild>.ChildInfo>();
			this.grid = new Grid();
			this.grid.SetResourceReference(FrameworkElement.StyleProperty, "StackedContentGridStyle");
			if (margin != null)
			{
				this.grid.Margin = margin.Value;
			}
			this.isHorizontal = isHorizontal;
			this.splitterLength = splitterLength;
			this.UpdateGrid();
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000D1929 File Offset: 0x000CFB29
		public void Clear()
		{
			this.children.Clear();
			this.UpdateGrid();
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x000D193C File Offset: 0x000CFB3C
		public void AddChild(TChild child, StackedContentChildInfo lengthInfo = null, int index = -1)
		{
			if (index <= this.children.Count)
			{
				this.children.Insert(index, new StackedContent<TChild>.ChildInfo(child, lengthInfo));
			}
			else
			{
				this.children.Add(new StackedContent<TChild>.ChildInfo(child, lengthInfo));
			}
			this.UpdateGrid();
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x000D197C File Offset: 0x000CFB7C
		public void Remove(TChild child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			int index = this.IndexOf(child);
			if (index >= 0)
			{
				StackedContent<TChild>.ChildInfo childInfo = this.children[index];
				this.children.RemoveAt(index);
				this.UpdateGrid();
			}
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x000D19C7 File Offset: 0x000CFBC7
		private void UpdateGrid()
		{
			this.UpdateGrid(this.IsHorizontal);
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x000D19D8 File Offset: 0x000CFBD8
		private void UpdateGrid(bool horizontal)
		{
			this.grid.Children.Clear();
			this.grid.ColumnDefinitions.Clear();
			this.grid.RowDefinitions.Clear();
			double d = 0.05;
			bool needSplitter = false;
			if (!horizontal)
			{
				this.grid.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				});
				int rowCol = 0;
				using (List<StackedContent<TChild>.ChildInfo>.Enumerator enumerator = this.children.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						StackedContent<TChild>.ChildInfo info = enumerator.Current;
						if (needSplitter && !info.LengthInfo.Vertical.GridLength.Value.IsAuto)
						{
							GridSplitter gridSplitter = new GridSplitter();
							Panel.SetZIndex(gridSplitter, 1);
							this.grid.RowDefinitions.Add(new RowDefinition
							{
								Height = new GridLength(this.splitterLength, GridUnitType.Pixel)
							});
							gridSplitter.SetValue(Grid.RowProperty, rowCol);
							gridSplitter.Margin = new Thickness(0.0, -5.0, 0.0, -5.0);
							gridSplitter.BorderThickness = new Thickness(0.0, 5.0, 0.0, 5.0);
							gridSplitter.HorizontalAlignment = HorizontalAlignment.Stretch;
							gridSplitter.VerticalAlignment = VerticalAlignment.Center;
							gridSplitter.Focusable = false;
							gridSplitter.BorderBrush = Brushes.Transparent;
							this.grid.Children.Add(gridSplitter);
							rowCol++;
						}
						RowDefinition rowDef = new RowDefinition
						{
							Height = StackedContent<TChild>.GetGridLength(info.LengthInfo.Vertical.GridLength.Value, -d)
						};
						double? num = info.LengthInfo.Vertical.MaxLength;
						if (num != null)
						{
							rowDef.MaxHeight = info.LengthInfo.Vertical.MaxLength.Value;
						}
						num = info.LengthInfo.Vertical.MinLength;
						if (num != null)
						{
							rowDef.MinHeight = info.LengthInfo.Vertical.MinLength.Value;
						}
						this.grid.RowDefinitions.Add(rowDef);
						UIElement uiel = StackedContent<TChild>.GetUIElement(info.Child);
						uiel.SetValue(Grid.RowProperty, rowCol);
						uiel.ClearValue(Grid.ColumnProperty);
						this.grid.Children.Add(uiel);
						rowCol++;
						d = -d;
						needSplitter = !info.LengthInfo.Vertical.GridLength.Value.IsAuto;
					}
					return;
				}
			}
			this.grid.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, GridUnitType.Star)
			});
			int rowCol2 = 0;
			foreach (StackedContent<TChild>.ChildInfo info2 in this.children)
			{
				if (needSplitter && !info2.LengthInfo.Horizontal.GridLength.Value.IsAuto)
				{
					GridSplitter gridSplitter2 = new GridSplitter();
					Panel.SetZIndex(gridSplitter2, 1);
					this.grid.ColumnDefinitions.Add(new ColumnDefinition
					{
						Width = new GridLength(this.splitterLength, GridUnitType.Pixel)
					});
					gridSplitter2.SetValue(Grid.ColumnProperty, rowCol2);
					gridSplitter2.Margin = new Thickness(-5.0, 0.0, -5.0, 0.0);
					gridSplitter2.BorderThickness = new Thickness(5.0, 0.0, 5.0, 0.0);
					gridSplitter2.HorizontalAlignment = HorizontalAlignment.Center;
					gridSplitter2.VerticalAlignment = VerticalAlignment.Stretch;
					gridSplitter2.Focusable = false;
					gridSplitter2.BorderBrush = Brushes.Transparent;
					this.grid.Children.Add(gridSplitter2);
					rowCol2++;
				}
				ColumnDefinition colDef = new ColumnDefinition
				{
					Width = StackedContent<TChild>.GetGridLength(info2.LengthInfo.Horizontal.GridLength.Value, -d)
				};
				double? num = info2.LengthInfo.Horizontal.MaxLength;
				if (num != null)
				{
					colDef.MaxWidth = info2.LengthInfo.Horizontal.MaxLength.Value;
				}
				num = info2.LengthInfo.Horizontal.MinLength;
				if (num != null)
				{
					colDef.MinWidth = info2.LengthInfo.Horizontal.MinLength.Value;
				}
				this.grid.ColumnDefinitions.Add(colDef);
				UIElement uiel2 = StackedContent<TChild>.GetUIElement(info2.Child);
				uiel2.ClearValue(Grid.RowProperty);
				uiel2.SetValue(Grid.ColumnProperty, rowCol2);
				this.grid.Children.Add(uiel2);
				rowCol2++;
				d = -d;
				needSplitter = !info2.LengthInfo.Horizontal.GridLength.Value.IsAuto;
			}
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x000D1F74 File Offset: 0x000D0174
		public GridLength GetLength(TChild child)
		{
			int index = Array.IndexOf<TChild>(this.Children, child);
			if (index < 0)
			{
				throw new InvalidOperationException();
			}
			if (!this.IsHorizontal)
			{
				int i = 0;
				int j = 0;
				while (i < this.grid.RowDefinitions.Count)
				{
					if (this.grid.Children[i] is GridSplitter)
					{
						UIElement uielement = this.grid.Children[++i];
					}
					if (j == index)
					{
						return this.grid.RowDefinitions[i].Height;
					}
					i++;
					j++;
				}
			}
			else
			{
				int k = 0;
				int l = 0;
				while (k < this.grid.ColumnDefinitions.Count)
				{
					if (this.grid.Children[k] is GridSplitter)
					{
						UIElement uielement2 = this.grid.Children[++k];
					}
					if (l == index)
					{
						return this.grid.ColumnDefinitions[k].Width;
					}
					k++;
					l++;
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x000D207F File Offset: 0x000D027F
		private static GridLength GetGridLength(GridLength len, double d)
		{
			if (len.IsStar && len.Value == 1.0)
			{
				return new GridLength(1.0 + d, GridUnitType.Star);
			}
			return len;
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x000D20B0 File Offset: 0x000D02B0
		private static UIElement GetUIElement(TChild child)
		{
			object obj = child.UIObject;
			UIElement uiel = obj as UIElement;
			if (uiel == null)
			{
				uiel = new ContentPresenter
				{
					Content = obj
				};
			}
			return uiel;
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x000D20E4 File Offset: 0x000D02E4
		public int IndexOf(TChild child)
		{
			for (int i = 0; i < this.children.Count; i++)
			{
				if (this.children[i].Child == child)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x000D2128 File Offset: 0x000D0328
		public bool Contains(TChild child)
		{
			return this.IndexOf(child) >= 0;
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x000D2138 File Offset: 0x000D0338
		public void SwapChildren(int index1, int index2)
		{
			StackedContent<TChild>.ChildInfo tmp = this.children[index1];
			this.children[index1] = this.children[index2];
			this.children[index2] = tmp;
			this.UpdateGrid();
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x000D2180 File Offset: 0x000D0380
		public void UpdateSize(TChild child, StackedContentChildInfo info)
		{
			foreach (StackedContent<TChild>.ChildInfo c in this.children)
			{
				if (c.Child == child)
				{
					c.LengthInfo = info;
					break;
				}
			}
		}

		// Token: 0x04001457 RID: 5207
		public const double DEFAULT_SPLITTER_LENGTH = 6.0;

		// Token: 0x04001458 RID: 5208
		private double splitterLength;

		// Token: 0x04001459 RID: 5209
		private readonly List<StackedContent<TChild>.ChildInfo> children;

		// Token: 0x0400145A RID: 5210
		private bool isHorizontal;

		// Token: 0x0400145B RID: 5211
		private readonly Grid grid;

		// Token: 0x02000C0D RID: 3085
		private sealed class ChildInfo
		{
			// Token: 0x06004AD6 RID: 19158 RVA: 0x00110DA8 File Offset: 0x0010EFA8
			public ChildInfo(TChild child, StackedContentChildInfo lengthInfo)
			{
				this.Child = child;
				this.LengthInfo = (((lengthInfo != null) ? lengthInfo.Clone() : null) ?? new StackedContentChildInfo());
				GridLength? gridLength = this.LengthInfo.Horizontal.GridLength;
				if (gridLength == null)
				{
					this.LengthInfo.Horizontal.GridLength = new GridLength?(new GridLength(1.0, GridUnitType.Star));
				}
				gridLength = this.LengthInfo.Vertical.GridLength;
				if (gridLength == null)
				{
					this.LengthInfo.Vertical.GridLength = new GridLength?(new GridLength(1.0, GridUnitType.Star));
				}
			}

			// Token: 0x0400231A RID: 8986
			public TChild Child;

			// Token: 0x0400231B RID: 8987
			public StackedContentChildInfo LengthInfo;
		}
	}
}
