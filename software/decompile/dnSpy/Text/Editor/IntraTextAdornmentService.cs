using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000116 RID: 278
	internal sealed class IntraTextAdornmentService : IIntraTextAdornmentService
	{
		// Token: 0x06000908 RID: 2312 RVA: 0x00029244 File Offset: 0x00027444
		public IntraTextAdornmentService(IWpfTextView wpfTextView, IViewTagAggregatorFactoryService viewTagAggregatorFactoryService)
		{
			if (viewTagAggregatorFactoryService == null)
			{
				throw new ArgumentNullException("viewTagAggregatorFactoryService");
			}
			this.adornmentTagInfos = new List<IntraTextAdornmentService.AdornmentTagInfo>();
			this.currentLineIdentityTags = new HashSet<object>();
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			this.tagAggregator = viewTagAggregatorFactoryService.CreateTagAggregator<IntraTextAdornmentTag>(wpfTextView);
			this.tagAggregator.TagsChanged += this.TagAggregator_TagsChanged;
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.LayoutChanged += this.WpfTextView_LayoutChanged;
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x000292D9 File Offset: 0x000274D9
		private void Selection_SelectionChanged(object sender, EventArgs e)
		{
			this.UpdateIsSelected();
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x000292E4 File Offset: 0x000274E4
		private void UpdateIsSelected()
		{
			if (this.adornmentTagInfos.Count == 0)
			{
				return;
			}
			if (this.wpfTextView.Selection.IsEmpty)
			{
				using (List<IntraTextAdornmentService.AdornmentTagInfo>.Enumerator enumerator = this.adornmentTagInfos.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IntraTextAdornmentService.AdornmentTagInfo adornmentTagInfo = enumerator.Current;
						IntraTextAdornment.SetIsSelected(adornmentTagInfo.UserUIElement, false);
					}
					return;
				}
			}
			foreach (IntraTextAdornmentService.AdornmentTagInfo info in this.adornmentTagInfos)
			{
				this.UpdateIsSelected(info, null);
			}
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x000293A0 File Offset: 0x000275A0
		private void UpdateIsSelected(IntraTextAdornmentService.AdornmentTagInfo adornmentInfo, ITextViewLine line)
		{
			if (line == null)
			{
				line = this.wpfTextView.TextViewLines.GetTextViewLineContainingBufferPosition(adornmentInfo.Span.Start);
			}
			VirtualSnapshotSpan? selSpan = (line == null) ? null : this.wpfTextView.Selection.GetSelectionOnTextViewLine(line);
			bool selected = selSpan != null && selSpan.Value.Contains(new VirtualSnapshotSpan(adornmentInfo.Span));
			IntraTextAdornment.SetIsSelected(adornmentInfo.UserUIElement, selected);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00029424 File Offset: 0x00027624
		private void WpfTextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			if (this.adornmentTagInfos.Count > 0)
			{
				this.currentLineIdentityTags.Clear();
				foreach (ITextViewLine line in this.wpfTextView.TextViewLines)
				{
					this.currentLineIdentityTags.Add(line.IdentityTag);
				}
				foreach (ITextViewLine line2 in e.NewOrReformattedLines)
				{
					this.currentLineIdentityTags.Remove(line2.IdentityTag);
				}
				for (int i = this.adornmentTagInfos.Count - 1; i >= 0; i--)
				{
					IntraTextAdornmentService.AdornmentTagInfo adornmentInfo = this.adornmentTagInfos[i];
					if (!this.currentLineIdentityTags.Contains(adornmentInfo.LineIdentityTag))
					{
						this.layer.RemoveAdornmentsByTag(adornmentInfo);
					}
				}
				this.currentLineIdentityTags.Clear();
				foreach (ITextViewLine line3 in e.TranslatedLines)
				{
					ReadOnlyCollection<object> tags = line3.GetAdornmentTags(IntraTextAdornmentService.providerTag);
					if (tags.Count != 0)
					{
						foreach (object identityTag in tags)
						{
							IntraTextAdornmentService.AdornmentTagInfo adornmentInfo2 = identityTag as IntraTextAdornmentService.AdornmentTagInfo;
							if (adornmentInfo2 != null)
							{
								TextBounds? bounds = line3.GetAdornmentBounds(identityTag);
								if (bounds != null)
								{
									adornmentInfo2.Initialize();
									this.UpdateAdornmentUIState(line3, adornmentInfo2, bounds.Value);
								}
							}
						}
					}
				}
			}
			foreach (ITextViewLine line4 in e.NewOrReformattedLines)
			{
				ReadOnlyCollection<object> tags2 = line4.GetAdornmentTags(IntraTextAdornmentService.providerTag);
				if (tags2.Count != 0)
				{
					foreach (object identityTag2 in tags2)
					{
						IntraTextAdornmentService.AdornmentTagInfo adornmentInfo3 = identityTag2 as IntraTextAdornmentService.AdornmentTagInfo;
						if (adornmentInfo3 != null)
						{
							TextBounds? bounds2 = line4.GetAdornmentBounds(identityTag2);
							if (bounds2 != null)
							{
								if (this.layer == null)
								{
									this.layer = this.wpfTextView.GetAdornmentLayer("Intra Text Adornment");
									this.wpfTextView.Selection.SelectionChanged += this.Selection_SelectionChanged;
								}
								adornmentInfo3.Initialize();
								this.UpdateAdornmentUIState(line4, adornmentInfo3, bounds2.Value);
								if (this.AddAdornment(adornmentInfo3, line4))
								{
									adornmentInfo3.LineIdentityTag = line4.IdentityTag;
									this.UpdateIsSelected(adornmentInfo3, line4);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00029728 File Offset: 0x00027928
		private void UpdateAdornmentUIState(ITextViewLine line, IntraTextAdornmentService.AdornmentTagInfo adornmentInfo, TextBounds bounds)
		{
			double verticalScale = line.LineTransform.VerticalScale;
			adornmentInfo.TopUIElement.SetScale(verticalScale);
			Canvas.SetTop(adornmentInfo.TopUIElement, bounds.TextTop + line.Baseline - verticalScale * adornmentInfo.Tag.Baseline);
			Canvas.SetLeft(adornmentInfo.TopUIElement, bounds.Left);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0002978C File Offset: 0x0002798C
		private bool AddAdornment(IntraTextAdornmentService.AdornmentTagInfo adornmentInfo, ITextViewLine line)
		{
			SizeChangedEventHandler sizeChanged = delegate(object a, SizeChangedEventArgs e)
			{
				TextBounds? bounds = line.GetAdornmentBounds(adornmentInfo);
				if (bounds == null)
				{
					return;
				}
				if (e.NewSize.Height <= bounds.Value.Height + 0.5 && e.NewSize.Width <= bounds.Value.Width + 0.5)
				{
					return;
				}
				IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger intraTextAdornmentServiceSpaceNegotiatingAdornmentTagger = this.tagger;
				if (intraTextAdornmentServiceSpaceNegotiatingAdornmentTagger == null)
				{
					return;
				}
				intraTextAdornmentServiceSpaceNegotiatingAdornmentTagger.RefreshSpans(new SnapshotSpanEventArgs(adornmentInfo.Span));
			};
			adornmentInfo.TopUIElement.SizeChanged += sizeChanged;
			AdornmentRemovedCallback removedCallback = delegate(object a, UIElement b)
			{
				this.adornmentTagInfos.Remove(adornmentInfo);
				adornmentInfo.TopUIElement.SizeChanged -= sizeChanged;
				adornmentInfo.TopUIElement.OnRemoved();
				AdornmentRemovedCallback removalCallback = adornmentInfo.TagSpan.Tag.RemovalCallback;
				if (removalCallback == null)
				{
					return;
				}
				removalCallback(adornmentInfo.TagSpan, b);
			};
			this.adornmentTagInfos.Add(adornmentInfo);
			bool flag = this.layer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, adornmentInfo, adornmentInfo.TopUIElement, removedCallback);
			if (!flag)
			{
				removedCallback(null, adornmentInfo.TopUIElement);
			}
			return flag;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00029836 File Offset: 0x00027A36
		public void RegisterTagger(IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger tagger)
		{
			if (this.tagger != null)
			{
				throw new InvalidOperationException();
			}
			if (tagger == null)
			{
				throw new ArgumentNullException("tagger");
			}
			this.tagger = tagger;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0002985C File Offset: 0x00027A5C
		public IEnumerable<ITagSpan<SpaceNegotiatingAdornmentTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			if (this.wpfTextView.IsClosed)
			{
				yield break;
			}
			foreach (SnapshotSpan span in spans)
			{
				foreach (IMappingTagSpan<IntraTextAdornmentTag> tagSpan in this.tagAggregator.GetTags(span))
				{
					NormalizedSnapshotSpanCollection spanColl = tagSpan.Span.GetSpans(this.wpfTextView.TextSnapshot);
					if (spanColl.Count != 0)
					{
						SnapshotSpan fullSpan = new SnapshotSpan(spanColl[0].Snapshot, Span.FromBounds(spanColl[0].Span.Start, spanColl[spanColl.Count - 1].Span.End));
						UIElement uiElem = tagSpan.Tag.Adornment;
						double topSpace = tagSpan.Tag.TopSpace.GetValueOrDefault();
						double bottomSpace = tagSpan.Tag.BottomSpace.GetValueOrDefault();
						double textHeight = tagSpan.Tag.TextHeight ?? (this.Filter(uiElem.DesiredSize.Height) - (topSpace + bottomSpace));
						IntraTextAdornmentService.AdornmentTagInfo adornmentInfo = new IntraTextAdornmentService.AdornmentTagInfo(fullSpan, uiElem, tagSpan);
						SpaceNegotiatingAdornmentTag tag = new SpaceNegotiatingAdornmentTag(this.Filter(uiElem.DesiredSize.Width), topSpace, tagSpan.Tag.Baseline ?? (textHeight * 0.75), textHeight, bottomSpace, tagSpan.Tag.Affinity.GetValueOrDefault(), adornmentInfo, IntraTextAdornmentService.providerTag);
						adornmentInfo.Tag = tag;
						yield return new TagSpan<SpaceNegotiatingAdornmentTag>(fullSpan, tag);
					}
				}
				IEnumerator<IMappingTagSpan<IntraTextAdornmentTag>> enumerator2 = null;
			}
			IEnumerator<SnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00029873 File Offset: 0x00027A73
		private double Filter(double value)
		{
			if (value >= 0.0 && value != double.PositiveInfinity && !double.IsNaN(value))
			{
				return value;
			}
			return 0.0;
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x000298A0 File Offset: 0x00027AA0
		private void TagAggregator_TagsChanged(object sender, TagsChangedEventArgs e)
		{
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			foreach (SnapshotSpan span in e.Span.GetSpans(this.wpfTextView.TextBuffer.CurrentSnapshot))
			{
				IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger intraTextAdornmentServiceSpaceNegotiatingAdornmentTagger = this.tagger;
				if (intraTextAdornmentServiceSpaceNegotiatingAdornmentTagger != null)
				{
					intraTextAdornmentServiceSpaceNegotiatingAdornmentTagger.RefreshSpans(new SnapshotSpanEventArgs(span));
				}
			}
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00029920 File Offset: 0x00027B20
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
			this.wpfTextView.Selection.SelectionChanged -= this.Selection_SelectionChanged;
			this.tagAggregator.TagsChanged -= this.TagAggregator_TagsChanged;
			this.tagAggregator.Dispose();
			this.adornmentTagInfos.Clear();
			IAdornmentLayer adornmentLayer = this.layer;
			if (adornmentLayer == null)
			{
				return;
			}
			adornmentLayer.RemoveAllAdornments();
		}

		// Token: 0x040002FA RID: 762
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("Intra Text Adornment")]
		[Order(After = "dnSpy-BottomLayer", Before = "dnSpy-TopLayer")]
		[Order(After = "Text")]
		private static AdornmentLayerDefinition adornmentLayer;

		// Token: 0x040002FB RID: 763
		private readonly IWpfTextView wpfTextView;

		// Token: 0x040002FC RID: 764
		private readonly ITagAggregator<IntraTextAdornmentTag> tagAggregator;

		// Token: 0x040002FD RID: 765
		private readonly List<IntraTextAdornmentService.AdornmentTagInfo> adornmentTagInfos;

		// Token: 0x040002FE RID: 766
		private readonly HashSet<object> currentLineIdentityTags;

		// Token: 0x040002FF RID: 767
		private IAdornmentLayer layer;

		// Token: 0x04000300 RID: 768
		private IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger tagger;

		// Token: 0x04000301 RID: 769
		private static readonly object providerTag = new object();

		// Token: 0x020007E8 RID: 2024
		private sealed class AdornmentTagInfo
		{
			// Token: 0x06003C10 RID: 15376 RVA: 0x000E7FCF File Offset: 0x000E61CF
			public AdornmentTagInfo(SnapshotSpan span, UIElement element, IMappingTagSpan<IntraTextAdornmentTag> tagSpan)
			{
				this.Span = span;
				this.UserUIElement = element;
				this.TagSpan = tagSpan;
			}

			// Token: 0x06003C11 RID: 15377 RVA: 0x000E7FEC File Offset: 0x000E61EC
			public void Initialize()
			{
				if (this.TopUIElement == null)
				{
					this.TopUIElement = new IntraTextAdornmentService.ZoomingUIElement(this.UserUIElement);
				}
				this.TopUIElement.Initialize();
				this.TopUIElement.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			}

			// Token: 0x04001897 RID: 6295
			public SpaceNegotiatingAdornmentTag Tag;

			// Token: 0x04001898 RID: 6296
			public readonly SnapshotSpan Span;

			// Token: 0x04001899 RID: 6297
			public readonly UIElement UserUIElement;

			// Token: 0x0400189A RID: 6298
			public IntraTextAdornmentService.ZoomingUIElement TopUIElement;

			// Token: 0x0400189B RID: 6299
			public readonly IMappingTagSpan<IntraTextAdornmentTag> TagSpan;

			// Token: 0x0400189C RID: 6300
			public object LineIdentityTag;
		}

		// Token: 0x020007E9 RID: 2025
		private sealed class ZoomingUIElement : ContentControl
		{
			// Token: 0x06003C12 RID: 15378 RVA: 0x000E803F File Offset: 0x000E623F
			public ZoomingUIElement(UIElement uiElem)
			{
				this.uiElem = uiElem;
			}

			// Token: 0x06003C13 RID: 15379 RVA: 0x000E804E File Offset: 0x000E624E
			public void Initialize()
			{
				base.Content = this.uiElem;
			}

			// Token: 0x06003C14 RID: 15380 RVA: 0x000E805C File Offset: 0x000E625C
			public void SetScale(double value)
			{
				base.LayoutTransform = ((value == 1.0) ? Transform.Identity : new ScaleTransform(1.0, value));
			}

			// Token: 0x06003C15 RID: 15381 RVA: 0x000E8086 File Offset: 0x000E6286
			public void OnRemoved()
			{
				base.Content = null;
			}

			// Token: 0x0400189D RID: 6301
			private readonly UIElement uiElem;
		}
	}
}
