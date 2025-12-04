using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Hex.MEF;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000429 RID: 1065
	internal sealed class HexAdornmentLayerImpl : HexAdornmentLayer
	{
		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06002357 RID: 9047 RVA: 0x0009250D File Offset: 0x0009070D
		public override FrameworkElement VisualElement
		{
			get
			{
				return this.canvas;
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x00092515 File Offset: 0x00090715
		public override WpfHexView HexView { get; }

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06002359 RID: 9049 RVA: 0x0009251D File Offset: 0x0009071D
		public MetadataAndOrder<IAdornmentLayersMetadata> Info { get; }

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x00092525 File Offset: 0x00090725
		public override bool IsEmpty
		{
			get
			{
				return this.adornmentLayerElements.Count == 0;
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x0600235B RID: 9051 RVA: 0x00092535 File Offset: 0x00090735
		public override ReadOnlyCollection<HexAdornmentLayerElement> Elements
		{
			get
			{
				return new ReadOnlyCollection<HexAdornmentLayerElement>(this.adornmentLayerElements.ToArray());
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x00092548 File Offset: 0x00090748
		public HexAdornmentLayerImpl(WpfHexView hexView, HexLayerKind layerKind, MetadataAndOrder<IAdornmentLayersMetadata> info)
		{
			this.canvas = new Canvas();
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.HexView = hexView;
			this.layerKind = layerKind;
			this.Info = info;
			this.adornmentLayerElements = new List<HexAdornmentLayerElementImpl>();
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x00092598 File Offset: 0x00090798
		public override bool AddAdornment(AdornmentPositioningBehavior behavior, HexBufferSpan? visualSpan, object tag, UIElement adornment, AdornmentRemovedCallback removedCallback)
		{
			if (adornment == null)
			{
				throw new ArgumentNullException("adornment");
			}
			if (visualSpan != null && visualSpan.Value.IsDefault)
			{
				throw new ArgumentException();
			}
			if (visualSpan == null && behavior == AdornmentPositioningBehavior.TextRelative)
			{
				throw new ArgumentNullException("visualSpan");
			}
			if (behavior > AdornmentPositioningBehavior.TextRelative)
			{
				throw new ArgumentOutOfRangeException("behavior");
			}
			if (this.layerKind != HexLayerKind.Normal)
			{
				if (behavior != AdornmentPositioningBehavior.OwnerControlled)
				{
					throw new ArgumentOutOfRangeException("behavior", "Special layers must use AdornmentPositioningBehavior.OwnerControlled");
				}
				if (visualSpan != null)
				{
					throw new ArgumentOutOfRangeException("visualSpan", "Special layers must use a null visual span");
				}
			}
			bool flag = visualSpan == null || this.HexView.HexViewLines.IntersectsBufferSpan(visualSpan.Value);
			if (flag)
			{
				HexAdornmentLayerElementImpl layerElem = new HexAdornmentLayerElementImpl(behavior, visualSpan, tag, adornment, removedCallback);
				this.canvas.Children.Add(layerElem.Adornment);
				this.adornmentLayerElements.Add(layerElem);
			}
			return flag;
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x00092688 File Offset: 0x00090888
		public override void RemoveAdornment(UIElement adornment)
		{
			if (adornment == null)
			{
				throw new ArgumentNullException("adornment");
			}
			int i = 0;
			while (i < this.adornmentLayerElements.Count)
			{
				HexAdornmentLayerElementImpl elem = this.adornmentLayerElements[i];
				if (elem.Adornment == adornment)
				{
					this.adornmentLayerElements.RemoveAt(i);
					this.canvas.Children.RemoveAt(i);
					AdornmentRemovedCallback removedCallback = elem.RemovedCallback;
					if (removedCallback == null)
					{
						return;
					}
					removedCallback(elem.Tag, elem.Adornment);
					return;
				}
				else
				{
					i++;
				}
			}
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x0009270C File Offset: 0x0009090C
		internal bool IsMouseOverOverlayLayerElement(MouseEventArgs e)
		{
			using (IEnumerator enumerator = this.canvas.Children.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (((UIElement)enumerator.Current).IsMouseOver)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x00092770 File Offset: 0x00090970
		public override void RemoveAdornmentsByTag(object tag)
		{
			if (tag == null)
			{
				throw new ArgumentNullException("tag");
			}
			for (int i = this.adornmentLayerElements.Count - 1; i >= 0; i--)
			{
				HexAdornmentLayerElementImpl elem = this.adornmentLayerElements[i];
				if (tag.Equals(elem.Tag))
				{
					this.adornmentLayerElements.RemoveAt(i);
					this.canvas.Children.RemoveAt(i);
					AdornmentRemovedCallback removedCallback = elem.RemovedCallback;
					if (removedCallback != null)
					{
						removedCallback(elem.Tag, elem.Adornment);
					}
				}
			}
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x000927F8 File Offset: 0x000909F8
		public override void RemoveMatchingAdornments(Predicate<HexAdornmentLayerElement> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			for (int i = this.adornmentLayerElements.Count - 1; i >= 0; i--)
			{
				HexAdornmentLayerElementImpl elem = this.adornmentLayerElements[i];
				if (match(elem))
				{
					this.adornmentLayerElements.RemoveAt(i);
					this.canvas.Children.RemoveAt(i);
					AdornmentRemovedCallback removedCallback = elem.RemovedCallback;
					if (removedCallback != null)
					{
						removedCallback(elem.Tag, elem.Adornment);
					}
				}
			}
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x0009287C File Offset: 0x00090A7C
		public override void RemoveMatchingAdornments(HexBufferSpan visualSpan, Predicate<HexAdornmentLayerElement> match)
		{
			if (visualSpan.IsDefault)
			{
				throw new ArgumentException();
			}
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			for (int i = this.adornmentLayerElements.Count - 1; i >= 0; i--)
			{
				HexAdornmentLayerElementImpl elem = this.adornmentLayerElements[i];
				if (elem.VisualSpan != null && visualSpan.OverlapsWith(HexAdornmentLayerImpl.GetOverlapsWithSpan(elem.VisualSpan.Value)) && match(elem))
				{
					this.adornmentLayerElements.RemoveAt(i);
					this.canvas.Children.RemoveAt(i);
					AdornmentRemovedCallback removedCallback = elem.RemovedCallback;
					if (removedCallback != null)
					{
						removedCallback(elem.Tag, elem.Adornment);
					}
				}
			}
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x00092940 File Offset: 0x00090B40
		private static HexBufferSpan GetOverlapsWithSpan(HexBufferSpan span)
		{
			if (span.Length != 0)
			{
				return span;
			}
			if (span.Start.Position == HexPosition.MaxEndPosition)
			{
				return span;
			}
			return new HexBufferSpan(span.Start, 1UL);
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x00092990 File Offset: 0x00090B90
		public override void RemoveAllAdornments()
		{
			foreach (HexAdornmentLayerElementImpl elem in this.adornmentLayerElements)
			{
				AdornmentRemovedCallback removedCallback = elem.RemovedCallback;
				if (removedCallback != null)
				{
					removedCallback(elem.Tag, elem.Adornment);
				}
			}
			if (this.adornmentLayerElements.Count != 0)
			{
				this.adornmentLayerElements.Clear();
				this.canvas.Children.Clear();
			}
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x00092A24 File Offset: 0x00090C24
		internal void OnLayoutChanged(HexViewLayoutChangedEventArgs e)
		{
			for (int i = this.adornmentLayerElements.Count - 1; i >= 0; i--)
			{
				HexAdornmentLayerElementImpl elem = this.adornmentLayerElements[i];
				if (elem.VisualSpan != null && (!this.HexView.HexViewLines.IntersectsBufferSpan(elem.VisualSpan.Value) || HexAdornmentLayerImpl.GetLine(e.NewOrReformattedLines, HexAdornmentLayerImpl.GetOverlapsWithSpan(elem.VisualSpan.Value)) != null))
				{
					this.adornmentLayerElements.RemoveAt(i);
					this.canvas.Children.RemoveAt(i);
					AdornmentRemovedCallback removedCallback = elem.RemovedCallback;
					if (removedCallback != null)
					{
						removedCallback(elem.Tag, elem.Adornment);
					}
				}
				else
				{
					switch (elem.Behavior)
					{
					case AdornmentPositioningBehavior.OwnerControlled:
						break;
					case AdornmentPositioningBehavior.ViewportRelative:
						Canvas.SetTop(elem.Adornment, HexAdornmentLayerImpl.ToDefault(Canvas.GetTop(elem.Adornment), 0.0) + e.NewViewState.ViewportTop - e.OldViewState.ViewportTop);
						Canvas.SetLeft(elem.Adornment, HexAdornmentLayerImpl.ToDefault(Canvas.GetLeft(elem.Adornment), 0.0) + e.NewViewState.ViewportLeft - e.OldViewState.ViewportLeft);
						break;
					case AdornmentPositioningBehavior.TextRelative:
					{
						HexViewLine translatedLine = HexAdornmentLayerImpl.GetLine(e.TranslatedLines, HexAdornmentLayerImpl.GetOverlapsWithSpan(elem.VisualSpan.Value));
						if (translatedLine != null)
						{
							Canvas.SetTop(elem.Adornment, HexAdornmentLayerImpl.ToDefault(Canvas.GetTop(elem.Adornment), 0.0) + translatedLine.DeltaY);
						}
						break;
					}
					default:
						throw new InvalidOperationException();
					}
				}
			}
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x00092BE0 File Offset: 0x00090DE0
		private static double ToDefault(double value, double defaultValue)
		{
			if (!double.IsNaN(value))
			{
				return value;
			}
			return defaultValue;
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x00092BF0 File Offset: 0x00090DF0
		private static HexViewLine GetLine(IList<HexViewLine> lines, HexBufferSpan span)
		{
			foreach (HexViewLine line in lines)
			{
				if (line.BufferSpan.OverlapsWith(span))
				{
					return line;
				}
				if (span.End == line.BufferEnd && line.IsLastDocumentLine())
				{
					return line;
				}
			}
			return null;
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x00092C6C File Offset: 0x00090E6C
		public override string ToString()
		{
			return "Layer " + this.Info.Metadata.Name;
		}

		// Token: 0x04000DBA RID: 3514
		private readonly List<HexAdornmentLayerElementImpl> adornmentLayerElements;

		// Token: 0x04000DBB RID: 3515
		private readonly HexLayerKind layerKind;

		// Token: 0x04000DBC RID: 3516
		private readonly Canvas canvas;
	}
}
