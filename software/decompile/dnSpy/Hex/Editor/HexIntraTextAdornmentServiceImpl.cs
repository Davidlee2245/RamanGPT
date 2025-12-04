using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200043A RID: 1082
	internal sealed class HexIntraTextAdornmentServiceImpl : HexIntraTextAdornmentService
	{
		// Token: 0x06002437 RID: 9271 RVA: 0x00096F04 File Offset: 0x00095104
		public HexIntraTextAdornmentServiceImpl(WpfHexView wpfHexView, HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService)
		{
			if (viewTagAggregatorFactoryService == null)
			{
				throw new ArgumentNullException("viewTagAggregatorFactoryService");
			}
			this.adornmentTagInfos = new List<HexIntraTextAdornmentServiceImpl.AdornmentTagInfo>();
			this.currentLineIdentityTags = new HashSet<object>();
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			this.tagAggregator = viewTagAggregatorFactoryService.CreateTagAggregator<HexIntraTextAdornmentTag>(wpfHexView);
			this.tagAggregator.TagsChanged += this.TagAggregator_TagsChanged;
			wpfHexView.Closed += this.WpfHexView_Closed;
			wpfHexView.LayoutChanged += this.WpfHexView_LayoutChanged;
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x00096F99 File Offset: 0x00095199
		private void Selection_SelectionChanged(object sender, EventArgs e)
		{
			this.UpdateIsSelected();
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x00096FA4 File Offset: 0x000951A4
		private void UpdateIsSelected()
		{
			if (this.adornmentTagInfos.Count == 0)
			{
				return;
			}
			if (this.wpfHexView.Selection.IsEmpty)
			{
				using (List<HexIntraTextAdornmentServiceImpl.AdornmentTagInfo>.Enumerator enumerator = this.adornmentTagInfos.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						HexIntraTextAdornmentServiceImpl.AdornmentTagInfo adornmentTagInfo = enumerator.Current;
						IntraTextAdornment.SetIsSelected(adornmentTagInfo.UserUIElement, false);
					}
					return;
				}
			}
			foreach (HexIntraTextAdornmentServiceImpl.AdornmentTagInfo info in this.adornmentTagInfos)
			{
				this.UpdateIsSelected(info, null);
			}
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x00097060 File Offset: 0x00095260
		private void UpdateIsSelected(HexIntraTextAdornmentServiceImpl.AdornmentTagInfo adornmentInfo, HexViewLine line)
		{
			if (line == null)
			{
				line = this.wpfHexView.HexViewLines.GetHexViewLineContainingBufferPosition(adornmentInfo.BufferSpan.Start);
			}
			bool selected = this.IsSelected(adornmentInfo, line);
			IntraTextAdornment.SetIsSelected(adornmentInfo.UserUIElement, selected);
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x000970A4 File Offset: 0x000952A4
		private bool IsSelected(HexIntraTextAdornmentServiceImpl.AdornmentTagInfo adornmentInfo, HexViewLine line)
		{
			if (line == null)
			{
				return false;
			}
			if (this.wpfHexView.Selection.IsEmpty)
			{
				return false;
			}
			if (adornmentInfo.HexTagSpan != null)
			{
				using (IEnumerator<HexBufferSpan> enumerator = this.wpfHexView.Selection.SelectedSpans.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						HexBufferSpan span = enumerator.Current;
						if (span.Contains(adornmentInfo.BufferSpan))
						{
							return true;
						}
					}
					return false;
				}
			}
			foreach (Span span2 in this.wpfHexView.Selection.GetSelectionOnHexViewLine(line))
			{
				if (span2.Contains(adornmentInfo.HexTextTagSpan.Span))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x00097184 File Offset: 0x00095384
		private void WpfHexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			if (this.adornmentTagInfos.Count > 0)
			{
				this.currentLineIdentityTags.Clear();
				foreach (HexViewLine line in this.wpfHexView.HexViewLines)
				{
					this.currentLineIdentityTags.Add(line.IdentityTag);
				}
				foreach (HexViewLine line2 in e.NewOrReformattedLines)
				{
					this.currentLineIdentityTags.Remove(line2.IdentityTag);
				}
				for (int i = this.adornmentTagInfos.Count - 1; i >= 0; i--)
				{
					HexIntraTextAdornmentServiceImpl.AdornmentTagInfo adornmentInfo = this.adornmentTagInfos[i];
					if (!this.currentLineIdentityTags.Contains(adornmentInfo.LineIdentityTag))
					{
						this.layer.RemoveAdornmentsByTag(adornmentInfo);
					}
				}
				this.currentLineIdentityTags.Clear();
				foreach (HexViewLine line3 in e.TranslatedLines)
				{
					ReadOnlyCollection<object> tags = line3.GetAdornmentTags(HexIntraTextAdornmentServiceImpl.providerTag);
					if (tags.Count != 0)
					{
						foreach (object identityTag in tags)
						{
							HexIntraTextAdornmentServiceImpl.AdornmentTagInfo adornmentInfo2 = identityTag as HexIntraTextAdornmentServiceImpl.AdornmentTagInfo;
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
			foreach (HexViewLine line4 in e.NewOrReformattedLines)
			{
				ReadOnlyCollection<object> tags2 = line4.GetAdornmentTags(HexIntraTextAdornmentServiceImpl.providerTag);
				if (tags2.Count != 0)
				{
					foreach (object identityTag2 in tags2)
					{
						HexIntraTextAdornmentServiceImpl.AdornmentTagInfo adornmentInfo3 = identityTag2 as HexIntraTextAdornmentServiceImpl.AdornmentTagInfo;
						if (adornmentInfo3 != null)
						{
							TextBounds? bounds2 = line4.GetAdornmentBounds(identityTag2);
							if (bounds2 != null)
							{
								if (this.layer == null)
								{
									this.layer = this.wpfHexView.GetAdornmentLayer("hex-IntraTextAdornment");
									this.wpfHexView.Selection.SelectionChanged += this.Selection_SelectionChanged;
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

		// Token: 0x0600243D RID: 9277 RVA: 0x00097488 File Offset: 0x00095688
		private void UpdateAdornmentUIState(HexViewLine line, HexIntraTextAdornmentServiceImpl.AdornmentTagInfo adornmentInfo, TextBounds bounds)
		{
			double verticalScale = line.LineTransform.VerticalScale;
			adornmentInfo.TopUIElement.SetScale(verticalScale);
			Canvas.SetTop(adornmentInfo.TopUIElement, bounds.TextTop + line.Baseline - verticalScale * adornmentInfo.Tag.Baseline);
			Canvas.SetLeft(adornmentInfo.TopUIElement, bounds.Left);
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x000974EC File Offset: 0x000956EC
		private bool AddAdornment(HexIntraTextAdornmentServiceImpl.AdornmentTagInfo adornmentInfo, HexViewLine line)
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
				intraTextAdornmentServiceSpaceNegotiatingAdornmentTagger.RefreshSpans(new HexBufferSpanEventArgs(adornmentInfo.BufferSpan));
			};
			adornmentInfo.TopUIElement.SizeChanged += sizeChanged;
			AdornmentRemovedCallback removedCallback = delegate(object a, UIElement b)
			{
				this.adornmentTagInfos.Remove(adornmentInfo);
				adornmentInfo.TopUIElement.SizeChanged -= sizeChanged;
				adornmentInfo.TopUIElement.OnRemoved();
				if (adornmentInfo.HexTagSpan != null)
				{
					AdornmentRemovedCallback removalCallback = adornmentInfo.HexTagSpan.Tag.RemovalCallback;
					if (removalCallback == null)
					{
						return;
					}
					removalCallback(adornmentInfo.HexTagSpan, b);
					return;
				}
				else
				{
					AdornmentRemovedCallback removalCallback2 = adornmentInfo.HexTextTagSpan.Tag.RemovalCallback;
					if (removalCallback2 == null)
					{
						return;
					}
					removalCallback2(adornmentInfo.HexTextTagSpan, b);
					return;
				}
			};
			this.adornmentTagInfos.Add(adornmentInfo);
			bool flag = this.layer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, adornmentInfo, adornmentInfo.TopUIElement, removedCallback);
			if (!flag)
			{
				removedCallback(null, adornmentInfo.TopUIElement);
			}
			return flag;
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x00097596 File Offset: 0x00095796
		public override void RegisterTagger(IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger tagger)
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

		// Token: 0x06002440 RID: 9280 RVA: 0x000975BC File Offset: 0x000957BC
		public override IEnumerable<IHexTagSpan<HexSpaceNegotiatingAdornmentTag>> GetTags(NormalizedHexBufferSpanCollection spans)
		{
			if (this.wpfHexView.IsClosed)
			{
				yield break;
			}
			foreach (HexBufferSpan span in spans)
			{
				foreach (IHexTagSpan<HexIntraTextAdornmentTag> tagSpan in this.tagAggregator.GetTags(span))
				{
					UIElement uiElem = tagSpan.Tag.Adornment;
					double topSpace = tagSpan.Tag.TopSpace.GetValueOrDefault();
					double bottomSpace = tagSpan.Tag.BottomSpace.GetValueOrDefault();
					double textHeight = tagSpan.Tag.TextHeight ?? (this.Filter(uiElem.DesiredSize.Height) - (topSpace + bottomSpace));
					HexIntraTextAdornmentServiceImpl.AdornmentTagInfo adornmentInfo = new HexIntraTextAdornmentServiceImpl.AdornmentTagInfo(tagSpan.Span, uiElem, tagSpan);
					HexSpaceNegotiatingAdornmentTag tag = new HexSpaceNegotiatingAdornmentTag(this.Filter(uiElem.DesiredSize.Width), topSpace, tagSpan.Tag.Baseline ?? (textHeight * 0.75), textHeight, bottomSpace, tagSpan.Tag.Affinity.GetValueOrDefault(), adornmentInfo, HexIntraTextAdornmentServiceImpl.providerTag);
					adornmentInfo.Tag = tag;
					yield return new HexTagSpan<HexSpaceNegotiatingAdornmentTag>(tagSpan.Span, tagSpan.Flags, tag);
				}
				IEnumerator<IHexTagSpan<HexIntraTextAdornmentTag>> enumerator2 = null;
			}
			IEnumerator<HexBufferSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x000975D3 File Offset: 0x000957D3
		public override IEnumerable<IHexTextTagSpan<HexSpaceNegotiatingAdornmentTag>> GetLineTags(HexTaggerContext context)
		{
			if (this.wpfHexView.IsClosed)
			{
				yield break;
			}
			HexTaggerContext taggerContext = new HexTaggerContext(context.Line, context.LineSpan);
			foreach (IHexTextTagSpan<HexIntraTextAdornmentTag> tagSpan in this.tagAggregator.GetLineTags(taggerContext))
			{
				UIElement uiElem = tagSpan.Tag.Adornment;
				double topSpace = tagSpan.Tag.TopSpace.GetValueOrDefault();
				double bottomSpace = tagSpan.Tag.BottomSpace.GetValueOrDefault();
				double textHeight = tagSpan.Tag.TextHeight ?? (this.Filter(uiElem.DesiredSize.Height) - (topSpace + bottomSpace));
				HexIntraTextAdornmentServiceImpl.AdornmentTagInfo adornmentInfo = new HexIntraTextAdornmentServiceImpl.AdornmentTagInfo(context.Line.BufferSpan, uiElem, tagSpan);
				HexSpaceNegotiatingAdornmentTag tag = new HexSpaceNegotiatingAdornmentTag(this.Filter(uiElem.DesiredSize.Width), topSpace, tagSpan.Tag.Baseline ?? (textHeight * 0.75), textHeight, bottomSpace, tagSpan.Tag.Affinity.GetValueOrDefault(), adornmentInfo, HexIntraTextAdornmentServiceImpl.providerTag);
				adornmentInfo.Tag = tag;
				yield return new HexTextTagSpan<HexSpaceNegotiatingAdornmentTag>(tagSpan.Span, tag);
			}
			IEnumerator<IHexTextTagSpan<HexIntraTextAdornmentTag>> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x000975EA File Offset: 0x000957EA
		private double Filter(double value)
		{
			if (value >= 0.0 && value != double.PositiveInfinity && !double.IsNaN(value))
			{
				return value;
			}
			return 0.0;
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x00097617 File Offset: 0x00095817
		private void TagAggregator_TagsChanged(object sender, HexTagsChangedEventArgs e)
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger intraTextAdornmentServiceSpaceNegotiatingAdornmentTagger = this.tagger;
			if (intraTextAdornmentServiceSpaceNegotiatingAdornmentTagger == null)
			{
				return;
			}
			intraTextAdornmentServiceSpaceNegotiatingAdornmentTagger.RefreshSpans(new HexBufferSpanEventArgs(e.Span));
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x00097644 File Offset: 0x00095844
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.LayoutChanged -= this.WpfHexView_LayoutChanged;
			this.wpfHexView.Selection.SelectionChanged -= this.Selection_SelectionChanged;
			this.tagAggregator.TagsChanged -= this.TagAggregator_TagsChanged;
			this.tagAggregator.Dispose();
			this.adornmentTagInfos.Clear();
			HexAdornmentLayer hexAdornmentLayer = this.layer;
			if (hexAdornmentLayer == null)
			{
				return;
			}
			hexAdornmentLayer.RemoveAllAdornments();
		}

		// Token: 0x04000E15 RID: 3605
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-IntraTextAdornment")]
		[Order(After = "hex-BottomLayer", Before = "hex-TopLayer")]
		[Order(After = "hex-Text")]
		private static HexAdornmentLayerDefinition adornmentLayer;

		// Token: 0x04000E16 RID: 3606
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000E17 RID: 3607
		private readonly HexTagAggregator<HexIntraTextAdornmentTag> tagAggregator;

		// Token: 0x04000E18 RID: 3608
		private readonly List<HexIntraTextAdornmentServiceImpl.AdornmentTagInfo> adornmentTagInfos;

		// Token: 0x04000E19 RID: 3609
		private readonly HashSet<object> currentLineIdentityTags;

		// Token: 0x04000E1A RID: 3610
		private HexAdornmentLayer layer;

		// Token: 0x04000E1B RID: 3611
		private IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger tagger;

		// Token: 0x04000E1C RID: 3612
		private static readonly object providerTag = new object();

		// Token: 0x02000A98 RID: 2712
		private sealed class AdornmentTagInfo
		{
			// Token: 0x060043EF RID: 17391 RVA: 0x000FCEB4 File Offset: 0x000FB0B4
			public AdornmentTagInfo(HexBufferSpan span, UIElement element, IHexTagSpan<HexIntraTextAdornmentTag> tagSpan)
			{
				this.BufferSpan = span;
				this.UserUIElement = element;
				this.HexTagSpan = tagSpan;
			}

			// Token: 0x060043F0 RID: 17392 RVA: 0x000FCED1 File Offset: 0x000FB0D1
			public AdornmentTagInfo(HexBufferSpan span, UIElement element, IHexTextTagSpan<HexIntraTextAdornmentTag> textTagSpan)
			{
				this.BufferSpan = span;
				this.UserUIElement = element;
				this.HexTextTagSpan = textTagSpan;
			}

			// Token: 0x060043F1 RID: 17393 RVA: 0x000FCEF0 File Offset: 0x000FB0F0
			public void Initialize()
			{
				if (this.TopUIElement == null)
				{
					this.TopUIElement = new HexIntraTextAdornmentServiceImpl.ZoomingUIElement(this.UserUIElement);
				}
				this.TopUIElement.Initialize();
				this.TopUIElement.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			}

			// Token: 0x04001DE7 RID: 7655
			public HexSpaceNegotiatingAdornmentTag Tag;

			// Token: 0x04001DE8 RID: 7656
			public readonly UIElement UserUIElement;

			// Token: 0x04001DE9 RID: 7657
			public HexIntraTextAdornmentServiceImpl.ZoomingUIElement TopUIElement;

			// Token: 0x04001DEA RID: 7658
			public object LineIdentityTag;

			// Token: 0x04001DEB RID: 7659
			public readonly HexBufferSpan BufferSpan;

			// Token: 0x04001DEC RID: 7660
			public readonly IHexTagSpan<HexIntraTextAdornmentTag> HexTagSpan;

			// Token: 0x04001DED RID: 7661
			public readonly IHexTextTagSpan<HexIntraTextAdornmentTag> HexTextTagSpan;
		}

		// Token: 0x02000A99 RID: 2713
		private sealed class ZoomingUIElement : ContentControl
		{
			// Token: 0x060043F2 RID: 17394 RVA: 0x000FCF43 File Offset: 0x000FB143
			public ZoomingUIElement(UIElement uiElem)
			{
				this.uiElem = uiElem;
			}

			// Token: 0x060043F3 RID: 17395 RVA: 0x000FCF52 File Offset: 0x000FB152
			public void Initialize()
			{
				base.Content = this.uiElem;
			}

			// Token: 0x060043F4 RID: 17396 RVA: 0x000FCF60 File Offset: 0x000FB160
			public void SetScale(double value)
			{
				base.LayoutTransform = ((value == 1.0) ? Transform.Identity : new ScaleTransform(1.0, value));
			}

			// Token: 0x060043F5 RID: 17397 RVA: 0x000FCF8A File Offset: 0x000FB18A
			public void OnRemoved()
			{
				base.Content = null;
			}

			// Token: 0x04001DEE RID: 7662
			private readonly UIElement uiElem;
		}
	}
}
