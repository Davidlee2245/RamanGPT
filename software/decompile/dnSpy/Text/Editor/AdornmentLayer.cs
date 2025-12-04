using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000BC RID: 188
	internal sealed class AdornmentLayer : Canvas, IAdornmentLayer
	{
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x0001F8B9 File Offset: 0x0001DAB9
		public IWpfTextView TextView { get; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x0001F8C1 File Offset: 0x0001DAC1
		public MetadataAndOrder<IAdornmentLayersMetadata> Info { get; }

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x0001F8C9 File Offset: 0x0001DAC9
		public bool IsEmpty
		{
			get
			{
				return this.adornmentLayerElements.Count == 0;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x0001F8D9 File Offset: 0x0001DAD9
		public ReadOnlyCollection<IAdornmentLayerElement> Elements
		{
			get
			{
				return new ReadOnlyCollection<IAdornmentLayerElement>(this.adornmentLayerElements.ToArray());
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0001F8EB File Offset: 0x0001DAEB
		public AdornmentLayer(IWpfTextView textView, LayerKind layerKind, MetadataAndOrder<IAdornmentLayersMetadata> info)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.TextView = textView;
			this.layerKind = layerKind;
			this.Info = info;
			this.adornmentLayerElements = new List<AdornmentLayerElement>();
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0001F922 File Offset: 0x0001DB22
		public bool AddAdornment(SnapshotSpan visualSpan, object tag, UIElement adornment)
		{
			return this.AddAdornment(AdornmentPositioningBehavior.TextRelative, new SnapshotSpan?(visualSpan), tag, adornment, null);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0001F934 File Offset: 0x0001DB34
		public bool AddAdornment(AdornmentPositioningBehavior behavior, SnapshotSpan? visualSpan, object tag, UIElement adornment, AdornmentRemovedCallback removedCallback)
		{
			if (adornment == null)
			{
				throw new ArgumentNullException("adornment");
			}
			if (visualSpan == null && behavior == AdornmentPositioningBehavior.TextRelative)
			{
				throw new ArgumentNullException("visualSpan");
			}
			if (behavior > AdornmentPositioningBehavior.TextRelative)
			{
				throw new ArgumentOutOfRangeException("behavior");
			}
			if (this.layerKind != LayerKind.Normal)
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
			bool flag = visualSpan == null || this.TextView.TextViewLines.IntersectsBufferSpan(visualSpan.Value);
			if (flag)
			{
				AdornmentLayerElement layerElem = new AdornmentLayerElement(behavior, visualSpan, tag, adornment, removedCallback);
				layerElem.OnLayoutChanged(this.TextView.TextSnapshot);
				base.Children.Add(layerElem.Adornment);
				this.adornmentLayerElements.Add(layerElem);
			}
			return flag;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0001FA10 File Offset: 0x0001DC10
		public void RemoveAdornment(UIElement adornment)
		{
			if (adornment == null)
			{
				throw new ArgumentNullException("adornment");
			}
			int i = 0;
			while (i < this.adornmentLayerElements.Count)
			{
				AdornmentLayerElement elem = this.adornmentLayerElements[i];
				if (elem.Adornment == adornment)
				{
					this.adornmentLayerElements.RemoveAt(i);
					base.Children.RemoveAt(i);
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

		// Token: 0x060006F0 RID: 1776 RVA: 0x0001FA8C File Offset: 0x0001DC8C
		internal bool IsMouseOverOverlayLayerElement(MouseEventArgs e)
		{
			using (IEnumerator enumerator = base.Children.GetEnumerator())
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

		// Token: 0x060006F1 RID: 1777 RVA: 0x0001FAEC File Offset: 0x0001DCEC
		public void RemoveAdornmentsByTag(object tag)
		{
			if (tag == null)
			{
				throw new ArgumentNullException("tag");
			}
			for (int i = this.adornmentLayerElements.Count - 1; i >= 0; i--)
			{
				AdornmentLayerElement elem = this.adornmentLayerElements[i];
				if (tag.Equals(elem.Tag))
				{
					this.adornmentLayerElements.RemoveAt(i);
					base.Children.RemoveAt(i);
					AdornmentRemovedCallback removedCallback = elem.RemovedCallback;
					if (removedCallback != null)
					{
						removedCallback(elem.Tag, elem.Adornment);
					}
				}
			}
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0001FB70 File Offset: 0x0001DD70
		public void RemoveAdornmentsByVisualSpan(SnapshotSpan visualSpan)
		{
			if (visualSpan.Snapshot == null)
			{
				throw new ArgumentException();
			}
			for (int i = this.adornmentLayerElements.Count - 1; i >= 0; i--)
			{
				AdornmentLayerElement elem = this.adornmentLayerElements[i];
				if (elem.VisualSpan != null && visualSpan.OverlapsWith(AdornmentLayer.GetOverlapsWithSpan(elem.VisualSpan.Value)))
				{
					this.adornmentLayerElements.RemoveAt(i);
					base.Children.RemoveAt(i);
					AdornmentRemovedCallback removedCallback = elem.RemovedCallback;
					if (removedCallback != null)
					{
						removedCallback(elem.Tag, elem.Adornment);
					}
				}
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0001FC14 File Offset: 0x0001DE14
		public void RemoveAllAdornments()
		{
			foreach (AdornmentLayerElement elem in this.adornmentLayerElements)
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
				base.Children.Clear();
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0001FCA0 File Offset: 0x0001DEA0
		public void RemoveMatchingAdornments(Predicate<IAdornmentLayerElement> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			for (int i = this.adornmentLayerElements.Count - 1; i >= 0; i--)
			{
				AdornmentLayerElement elem = this.adornmentLayerElements[i];
				if (match(elem))
				{
					this.adornmentLayerElements.RemoveAt(i);
					base.Children.RemoveAt(i);
					AdornmentRemovedCallback removedCallback = elem.RemovedCallback;
					if (removedCallback != null)
					{
						removedCallback(elem.Tag, elem.Adornment);
					}
				}
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0001FD20 File Offset: 0x0001DF20
		public void RemoveMatchingAdornments(SnapshotSpan visualSpan, Predicate<IAdornmentLayerElement> match)
		{
			if (visualSpan.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			for (int i = this.adornmentLayerElements.Count - 1; i >= 0; i--)
			{
				AdornmentLayerElement elem = this.adornmentLayerElements[i];
				if (elem.VisualSpan != null && visualSpan.OverlapsWith(AdornmentLayer.GetOverlapsWithSpan(elem.VisualSpan.Value)) && match(elem))
				{
					this.adornmentLayerElements.RemoveAt(i);
					base.Children.RemoveAt(i);
					AdornmentRemovedCallback removedCallback = elem.RemovedCallback;
					if (removedCallback != null)
					{
						removedCallback(elem.Tag, elem.Adornment);
					}
				}
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0001FDDC File Offset: 0x0001DFDC
		private static SnapshotSpan GetOverlapsWithSpan(SnapshotSpan span)
		{
			if (span.Length != 0)
			{
				return span;
			}
			if (span.Start.Position == span.Snapshot.Length)
			{
				return span;
			}
			return new SnapshotSpan(span.Start, span.Start + 1);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001FE2C File Offset: 0x0001E02C
		internal void OnLayoutChanged(TextViewLayoutChangedEventArgs e)
		{
			for (int i = this.adornmentLayerElements.Count - 1; i >= 0; i--)
			{
				AdornmentLayerElement elem = this.adornmentLayerElements[i];
				elem.OnLayoutChanged(e.NewSnapshot);
				if (elem.VisualSpan != null && (!this.TextView.TextViewLines.IntersectsBufferSpan(elem.VisualSpan.Value) || AdornmentLayer.GetLine(e.NewOrReformattedLines, AdornmentLayer.GetOverlapsWithSpan(elem.VisualSpan.Value)) != null))
				{
					this.adornmentLayerElements.RemoveAt(i);
					base.Children.RemoveAt(i);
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
						Canvas.SetTop(elem.Adornment, AdornmentLayer.ToDefault(Canvas.GetTop(elem.Adornment), 0.0) + e.NewViewState.ViewportTop - e.OldViewState.ViewportTop);
						Canvas.SetLeft(elem.Adornment, AdornmentLayer.ToDefault(Canvas.GetLeft(elem.Adornment), 0.0) + e.NewViewState.ViewportLeft - e.OldViewState.ViewportLeft);
						break;
					case AdornmentPositioningBehavior.TextRelative:
					{
						ITextViewLine translatedLine = AdornmentLayer.GetLine(e.TranslatedLines, AdornmentLayer.GetOverlapsWithSpan(elem.VisualSpan.Value));
						if (translatedLine != null)
						{
							Canvas.SetTop(elem.Adornment, AdornmentLayer.ToDefault(Canvas.GetTop(elem.Adornment), 0.0) + translatedLine.DeltaY);
						}
						break;
					}
					default:
						throw new InvalidOperationException();
					}
				}
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001FFEC File Offset: 0x0001E1EC
		private static double ToDefault(double value, double defaultValue)
		{
			if (!double.IsNaN(value))
			{
				return value;
			}
			return defaultValue;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001FFFC File Offset: 0x0001E1FC
		private static ITextViewLine GetLine(IList<ITextViewLine> lines, SnapshotSpan span)
		{
			foreach (ITextViewLine line in lines)
			{
				if (line.ExtentIncludingLineBreak.OverlapsWith(span))
				{
					return line;
				}
				if (span.End == line.End && line.IsLastDocumentLine())
				{
					return line;
				}
			}
			return null;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00020078 File Offset: 0x0001E278
		public override string ToString()
		{
			return "Layer " + this.Info.Metadata.Name;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x000200A2 File Offset: 0x0001E2A2
		double IAdornmentLayer.get_Opacity()
		{
			return base.Opacity;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000200AA File Offset: 0x0001E2AA
		void IAdornmentLayer.set_Opacity(double value)
		{
			base.Opacity = value;
		}

		// Token: 0x04000245 RID: 581
		private readonly List<AdornmentLayerElement> adornmentLayerElements;

		// Token: 0x04000246 RID: 582
		private readonly LayerKind layerKind;
	}
}
