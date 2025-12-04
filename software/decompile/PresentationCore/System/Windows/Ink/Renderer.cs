using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Media;
using MS.Internal.Ink;
using MS.Internal.PresentationCore;

namespace System.Windows.Ink
{
	// Token: 0x020005B4 RID: 1460
	[FriendAccessAllowed]
	internal class Renderer
	{
		// Token: 0x06003A66 RID: 14950 RVA: 0x00150F98 File Offset: 0x0014F598
		internal Renderer()
		{
			this._rootVisual = new ContainerVisual();
			this._highlightersRoot = new ContainerVisual();
			this._regularInkVisuals = new ContainerVisual();
			this._incrementalRenderingVisuals = new ContainerVisual();
			VisualCollection children = this._rootVisual.Children;
			children.Add(this._highlightersRoot);
			children.Add(this._regularInkVisuals);
			children.Add(this._incrementalRenderingVisuals);
			this._highContrast = false;
			this._visuals = new Dictionary<Stroke, Renderer.StrokeVisual>();
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06003A67 RID: 14951 RVA: 0x00151025 File Offset: 0x0014F625
		internal Visual RootVisual
		{
			get
			{
				return this._rootVisual;
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06003A68 RID: 14952 RVA: 0x0015102D File Offset: 0x0014F62D
		// (set) Token: 0x06003A69 RID: 14953 RVA: 0x00151060 File Offset: 0x0014F660
		internal StrokeCollection Strokes
		{
			get
			{
				if (this._strokes == null)
				{
					this._strokes = new StrokeCollection();
					this._strokes.StrokesChangedInternal += this.OnStrokesChanged;
				}
				return this._strokes;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value == this._strokes)
				{
					return;
				}
				if (this._strokes != null)
				{
					this._strokes.StrokesChangedInternal -= this.OnStrokesChanged;
					foreach (Renderer.StrokeVisual strokeVisual in this._visuals.Values)
					{
						this.StopListeningOnStrokeEvents(strokeVisual.Stroke);
						this.DetachVisual(strokeVisual);
					}
					this._visuals.Clear();
				}
				this._strokes = value;
				foreach (Stroke stroke in this._strokes)
				{
					Renderer.StrokeVisual strokeVisual2 = new Renderer.StrokeVisual(stroke, this);
					this._visuals.Add(stroke, strokeVisual2);
					this.StartListeningOnStrokeEvents(strokeVisual2.Stroke);
					this.AttachVisual(strokeVisual2, true);
				}
				this._strokes.StrokesChangedInternal += this.OnStrokesChanged;
			}
		}

		// Token: 0x06003A6A RID: 14954 RVA: 0x00151188 File Offset: 0x0014F788
		internal void AttachIncrementalRendering(Visual visual, DrawingAttributes drawingAttributes)
		{
			if (visual == null)
			{
				throw new ArgumentNullException("visual");
			}
			if (drawingAttributes == null)
			{
				throw new ArgumentNullException("drawingAttributes");
			}
			bool flag = false;
			if (this._attachedVisuals != null)
			{
				using (List<Visual>.Enumerator enumerator = this._attachedVisuals.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Visual visual2 = enumerator.Current;
						if (visual == visual2)
						{
							flag = true;
							throw new InvalidOperationException(SR.Get("CannotAttachVisualTwice"));
						}
					}
					goto IL_7C;
				}
			}
			this._attachedVisuals = new List<Visual>();
			IL_7C:
			if (!flag)
			{
				(drawingAttributes.IsHighlighter ? this.GetContainerVisual(drawingAttributes) : this._incrementalRenderingVisuals).Children.Add(visual);
				this._attachedVisuals.Add(visual);
			}
		}

		// Token: 0x06003A6B RID: 14955 RVA: 0x00151254 File Offset: 0x0014F854
		internal void DetachIncrementalRendering(Visual visual)
		{
			if (visual == null)
			{
				throw new ArgumentNullException("visual");
			}
			if (this._attachedVisuals == null || !this._attachedVisuals.Remove(visual))
			{
				throw new InvalidOperationException(SR.Get("VisualCannotBeDetached"));
			}
			this.DetachVisual(visual);
		}

		// Token: 0x06003A6C RID: 14956 RVA: 0x00151291 File Offset: 0x0014F891
		internal bool ContainsAttachedIncrementalRenderingVisual(Visual visual)
		{
			return visual != null && this._attachedVisuals != null && this._attachedVisuals.Contains(visual);
		}

		// Token: 0x06003A6D RID: 14957 RVA: 0x001512AC File Offset: 0x0014F8AC
		internal bool AttachedVisualIsPositionedCorrectly(Visual visual, DrawingAttributes drawingAttributes)
		{
			if (visual == null || drawingAttributes == null || this._attachedVisuals == null || !this._attachedVisuals.Contains(visual))
			{
				return false;
			}
			ContainerVisual containerVisual = drawingAttributes.IsHighlighter ? this.GetContainerVisual(drawingAttributes) : this._incrementalRenderingVisuals;
			ContainerVisual containerVisual2 = VisualTreeHelper.GetParent(visual) as ContainerVisual;
			return containerVisual2 != null && containerVisual == containerVisual2;
		}

		// Token: 0x06003A6E RID: 14958 RVA: 0x0015130B File Offset: 0x0014F90B
		internal void TurnHighContrastOn(Color strokeColor)
		{
			if (!this._highContrast || strokeColor != this._highContrastColor)
			{
				this._highContrast = true;
				this._highContrastColor = strokeColor;
				this.UpdateStrokeVisuals();
			}
		}

		// Token: 0x06003A6F RID: 14959 RVA: 0x00151337 File Offset: 0x0014F937
		internal void TurnHighContrastOff()
		{
			if (this._highContrast)
			{
				this._highContrast = false;
				this.UpdateStrokeVisuals();
			}
		}

		// Token: 0x06003A70 RID: 14960 RVA: 0x0015134E File Offset: 0x0014F94E
		internal bool IsHighContrast()
		{
			return this._highContrast;
		}

		// Token: 0x06003A71 RID: 14961 RVA: 0x00151356 File Offset: 0x0014F956
		public Color GetHighContrastColor()
		{
			return this._highContrastColor;
		}

		// Token: 0x06003A72 RID: 14962 RVA: 0x00151360 File Offset: 0x0014F960
		private void OnStrokesChanged(object sender, StrokeCollectionChangedEventArgs eventArgs)
		{
			Collection<Stroke> added = eventArgs.Added;
			StrokeCollection removed = eventArgs.Removed;
			foreach (Stroke stroke in added)
			{
				if (this._visuals.ContainsKey(stroke))
				{
					throw new ArgumentException(SR.Get("DuplicateStrokeAdded"));
				}
				Renderer.StrokeVisual strokeVisual = new Renderer.StrokeVisual(stroke, this);
				this._visuals.Add(stroke, strokeVisual);
				this.StartListeningOnStrokeEvents(strokeVisual.Stroke);
				this.AttachVisual(strokeVisual, false);
			}
			foreach (Stroke key in removed)
			{
				Renderer.StrokeVisual strokeVisual2 = null;
				if (!this._visuals.TryGetValue(key, out strokeVisual2))
				{
					throw new ArgumentException(SR.Get("UnknownStroke3"));
				}
				this.DetachVisual(strokeVisual2);
				this.StopListeningOnStrokeEvents(strokeVisual2.Stroke);
				this._visuals.Remove(key);
			}
		}

		// Token: 0x06003A73 RID: 14963 RVA: 0x00151470 File Offset: 0x0014FA70
		private void OnStrokeInvalidated(object sender, EventArgs eventArgs)
		{
			Stroke stroke = (Stroke)sender;
			Renderer.StrokeVisual strokeVisual;
			if (!this._visuals.TryGetValue(stroke, out strokeVisual))
			{
				throw new ArgumentException(SR.Get("UnknownStroke1"));
			}
			if (strokeVisual.CachedIsHighlighter != stroke.DrawingAttributes.IsHighlighter || (stroke.DrawingAttributes.IsHighlighter && StrokeRenderer.GetHighlighterColor(strokeVisual.CachedColor) != StrokeRenderer.GetHighlighterColor(stroke.DrawingAttributes.Color)))
			{
				this.DetachVisual(strokeVisual);
				this.AttachVisual(strokeVisual, false);
				strokeVisual.CachedIsHighlighter = stroke.DrawingAttributes.IsHighlighter;
				strokeVisual.CachedColor = stroke.DrawingAttributes.Color;
			}
			strokeVisual.Update();
		}

		// Token: 0x06003A74 RID: 14964 RVA: 0x00151520 File Offset: 0x0014FB20
		private void UpdateStrokeVisuals()
		{
			foreach (Renderer.StrokeVisual strokeVisual in this._visuals.Values)
			{
				strokeVisual.Update();
			}
		}

		// Token: 0x06003A75 RID: 14965 RVA: 0x00151578 File Offset: 0x0014FB78
		private void AttachVisual(Renderer.StrokeVisual visual, bool buildingStrokeCollection)
		{
			if (visual.Stroke.DrawingAttributes.IsHighlighter)
			{
				ContainerVisual containerVisual = this.GetContainerVisual(visual.Stroke.DrawingAttributes);
				int index = 0;
				for (int i = containerVisual.Children.Count - 1; i >= 0; i--)
				{
					if (containerVisual.Children[i] is Renderer.StrokeVisual)
					{
						index = i + 1;
						break;
					}
				}
				containerVisual.Children.Insert(index, visual);
				return;
			}
			Renderer.StrokeVisual strokeVisual = null;
			int num;
			if (buildingStrokeCollection)
			{
				Stroke stroke = visual.Stroke;
				num = Math.Min(this._visuals.Count, this._strokes.Count);
				while (--num >= 0)
				{
					if (this._strokes[num] == stroke)
					{
						break;
					}
				}
			}
			else
			{
				num = this._strokes.IndexOf(visual.Stroke);
			}
			while (--num >= 0)
			{
				Stroke stroke2 = this._strokes[num];
				if (!stroke2.DrawingAttributes.IsHighlighter && this._visuals.TryGetValue(stroke2, out strokeVisual) && VisualTreeHelper.GetParent(strokeVisual) != null)
				{
					VisualCollection children = ((ContainerVisual)VisualTreeHelper.GetParent(strokeVisual)).Children;
					int num2 = children.IndexOf(strokeVisual);
					children.Insert(num2 + 1, visual);
					break;
				}
			}
			if (num < 0)
			{
				this.GetContainerVisual(visual.Stroke.DrawingAttributes).Children.Insert(0, visual);
			}
		}

		// Token: 0x06003A76 RID: 14966 RVA: 0x001516D4 File Offset: 0x0014FCD4
		private void DetachVisual(Visual visual)
		{
			ContainerVisual containerVisual = (ContainerVisual)VisualTreeHelper.GetParent(visual);
			if (containerVisual != null)
			{
				containerVisual.Children.Remove(visual);
				Renderer.HighlighterContainerVisual highlighterContainerVisual = containerVisual as Renderer.HighlighterContainerVisual;
				if (highlighterContainerVisual != null && highlighterContainerVisual.Children.Count == 0 && this._highlighters != null && this._highlighters.ContainsValue(highlighterContainerVisual))
				{
					this.DetachVisual(highlighterContainerVisual);
					this._highlighters.Remove(highlighterContainerVisual.Color);
				}
			}
		}

		// Token: 0x06003A77 RID: 14967 RVA: 0x00151742 File Offset: 0x0014FD42
		private void StartListeningOnStrokeEvents(Stroke stroke)
		{
			stroke.Invalidated += this.OnStrokeInvalidated;
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x00151756 File Offset: 0x0014FD56
		private void StopListeningOnStrokeEvents(Stroke stroke)
		{
			stroke.Invalidated -= this.OnStrokeInvalidated;
		}

		// Token: 0x06003A79 RID: 14969 RVA: 0x0015176C File Offset: 0x0014FD6C
		private ContainerVisual GetContainerVisual(DrawingAttributes drawingAttributes)
		{
			if (drawingAttributes.IsHighlighter)
			{
				Color highlighterColor = StrokeRenderer.GetHighlighterColor(drawingAttributes.Color);
				Renderer.HighlighterContainerVisual highlighterContainerVisual;
				if (this._highlighters == null || !this._highlighters.TryGetValue(highlighterColor, out highlighterContainerVisual))
				{
					if (this._highlighters == null)
					{
						this._highlighters = new Dictionary<Color, Renderer.HighlighterContainerVisual>();
					}
					highlighterContainerVisual = new Renderer.HighlighterContainerVisual(highlighterColor);
					highlighterContainerVisual.Opacity = StrokeRenderer.HighlighterOpacity;
					this._highlightersRoot.Children.Add(highlighterContainerVisual);
					this._highlighters.Add(highlighterColor, highlighterContainerVisual);
				}
				else if (VisualTreeHelper.GetParent(highlighterContainerVisual) == null)
				{
					this._highlightersRoot.Children.Add(highlighterContainerVisual);
				}
				return highlighterContainerVisual;
			}
			return this._regularInkVisuals;
		}

		// Token: 0x04002662 RID: 9826
		private ContainerVisual _rootVisual;

		// Token: 0x04002663 RID: 9827
		private ContainerVisual _highlightersRoot;

		// Token: 0x04002664 RID: 9828
		private ContainerVisual _incrementalRenderingVisuals;

		// Token: 0x04002665 RID: 9829
		private ContainerVisual _regularInkVisuals;

		// Token: 0x04002666 RID: 9830
		private Dictionary<Stroke, Renderer.StrokeVisual> _visuals;

		// Token: 0x04002667 RID: 9831
		private Dictionary<Color, Renderer.HighlighterContainerVisual> _highlighters;

		// Token: 0x04002668 RID: 9832
		private StrokeCollection _strokes;

		// Token: 0x04002669 RID: 9833
		private List<Visual> _attachedVisuals;

		// Token: 0x0400266A RID: 9834
		private bool _highContrast;

		// Token: 0x0400266B RID: 9835
		private Color _highContrastColor = Colors.White;

		// Token: 0x020005B5 RID: 1461
		private class StrokeVisual : DrawingVisual
		{
			// Token: 0x06003A7A RID: 14970 RVA: 0x00151810 File Offset: 0x0014FE10
			internal StrokeVisual(Stroke stroke, Renderer renderer)
			{
				if (stroke == null)
				{
					throw new ArgumentNullException("stroke");
				}
				this._stroke = stroke;
				this._renderer = renderer;
				this._cachedColor = stroke.DrawingAttributes.Color;
				this._cachedIsHighlighter = stroke.DrawingAttributes.IsHighlighter;
				this.Update();
			}

			// Token: 0x17000C72 RID: 3186
			// (get) Token: 0x06003A7B RID: 14971 RVA: 0x00151867 File Offset: 0x0014FE67
			internal Stroke Stroke
			{
				get
				{
					return this._stroke;
				}
			}

			// Token: 0x06003A7C RID: 14972 RVA: 0x00151870 File Offset: 0x0014FE70
			internal void Update()
			{
				using (DrawingContext drawingContext = base.RenderOpen())
				{
					bool flag = this._renderer.IsHighContrast();
					if (!flag || !this._stroke.DrawingAttributes.IsHighlighter)
					{
						DrawingAttributes drawingAttributes;
						if (flag)
						{
							drawingAttributes = this._stroke.DrawingAttributes.Clone();
							drawingAttributes.Color = this._renderer.GetHighContrastColor();
						}
						else if (this._stroke.DrawingAttributes.IsHighlighter)
						{
							drawingAttributes = StrokeRenderer.GetHighlighterAttributes(this._stroke, this._stroke.DrawingAttributes);
						}
						else
						{
							drawingAttributes = this._stroke.DrawingAttributes;
						}
						this._stroke.DrawInternal(drawingContext, drawingAttributes, this._stroke.IsSelected);
					}
				}
			}

			// Token: 0x06003A7D RID: 14973 RVA: 0x000884F9 File Offset: 0x00086AF9
			protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParams)
			{
				return null;
			}

			// Token: 0x17000C73 RID: 3187
			// (get) Token: 0x06003A7E RID: 14974 RVA: 0x0015193C File Offset: 0x0014FF3C
			// (set) Token: 0x06003A7F RID: 14975 RVA: 0x00151944 File Offset: 0x0014FF44
			internal bool CachedIsHighlighter
			{
				get
				{
					return this._cachedIsHighlighter;
				}
				set
				{
					this._cachedIsHighlighter = value;
				}
			}

			// Token: 0x17000C74 RID: 3188
			// (get) Token: 0x06003A80 RID: 14976 RVA: 0x0015194D File Offset: 0x0014FF4D
			// (set) Token: 0x06003A81 RID: 14977 RVA: 0x00151955 File Offset: 0x0014FF55
			internal Color CachedColor
			{
				get
				{
					return this._cachedColor;
				}
				set
				{
					this._cachedColor = value;
				}
			}

			// Token: 0x0400266C RID: 9836
			private Stroke _stroke;

			// Token: 0x0400266D RID: 9837
			private bool _cachedIsHighlighter;

			// Token: 0x0400266E RID: 9838
			private Color _cachedColor;

			// Token: 0x0400266F RID: 9839
			private Renderer _renderer;
		}

		// Token: 0x020005B6 RID: 1462
		private class HighlighterContainerVisual : ContainerVisual
		{
			// Token: 0x06003A82 RID: 14978 RVA: 0x0015195E File Offset: 0x0014FF5E
			internal HighlighterContainerVisual(Color color)
			{
				this._color = color;
			}

			// Token: 0x17000C75 RID: 3189
			// (get) Token: 0x06003A83 RID: 14979 RVA: 0x0015196D File Offset: 0x0014FF6D
			internal Color Color
			{
				get
				{
					return this._color;
				}
			}

			// Token: 0x04002670 RID: 9840
			private Color _color;
		}
	}
}
