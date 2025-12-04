using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x0200037C RID: 892
	internal sealed class HexToolTipServiceImpl : HexToolTipService
	{
		// Token: 0x06001E9D RID: 7837 RVA: 0x00077544 File Offset: 0x00075744
		public HexToolTipServiceImpl(HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService, HexView hexView)
		{
			if (viewTagAggregatorFactoryService == null)
			{
				throw new ArgumentNullException("viewTagAggregatorFactoryService");
			}
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			this.tagAggregator = viewTagAggregatorFactoryService.CreateTagAggregator<HexToolTipStructureSpanTag>(hexView);
			hexView.Closed += this.HexView_Closed;
			hexView.Options.OptionChanged += this.Options_OptionChanged;
			this.UpdateHighlightStructureUnderMouseCursor();
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x000775B7 File Offset: 0x000757B7
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexView/HighlightStructureUnderMouseCursor")
			{
				this.UpdateHighlightStructureUnderMouseCursor();
			}
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x000775D4 File Offset: 0x000757D4
		private void UpdateHighlightStructureUnderMouseCursor()
		{
			bool newValue = this.hexView.Options.HighlightStructureUnderMouseCursor();
			if (newValue == this.highlightStructureUnderMouseCursor)
			{
				return;
			}
			this.highlightStructureUnderMouseCursor = newValue;
			if (this.activeToolTipInfoCollection != null)
			{
				IHexToolTipServiceTagger hexToolTipServiceTagger = this.tagger;
				if (hexToolTipServiceTagger == null)
				{
					return;
				}
				hexToolTipServiceTagger.RaiseTagsChanged(this.activeToolTipInfoCollection.FullBufferSpan);
			}
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x00077628 File Offset: 0x00075828
		public override HexToolTipInfoCollection GetToolTipInfo(HexBufferPoint position)
		{
			if (position.IsDefault)
			{
				throw new ArgumentException();
			}
			if (position > HexPosition.MaxEndPosition)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			if (this.hexView.IsClosed)
			{
				return null;
			}
			if (position >= HexPosition.MaxEndPosition)
			{
				return null;
			}
			return this.TryCreateToolTipInfoCollection(position, this.tagAggregator.GetTags(new HexBufferSpan(position, 1UL)).ToArray<IHexTagSpan<HexToolTipStructureSpanTag>>());
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x000776A4 File Offset: 0x000758A4
		private HexToolTipInfoCollection TryCreateToolTipInfoCollection(HexBufferPoint position, IHexTagSpan<HexToolTipStructureSpanTag>[] tagSpans)
		{
			if (tagSpans.Length == 0)
			{
				return null;
			}
			List<HexToolTipInfo> toolTipInfos = new List<HexToolTipInfo>(tagSpans.Length);
			int toolTips = 0;
			foreach (IHexTagSpan<HexToolTipStructureSpanTag> tagSpan in tagSpans)
			{
				if (tagSpan.Span.Contains(position))
				{
					if (tagSpan.Tag.ToolTip != null)
					{
						if (!tagSpan.Tag.BufferSpan.Contains(position))
						{
							goto IL_78;
						}
						toolTips++;
					}
					HexToolTipInfo info = new HexToolTipInfo(tagSpan.Tag.BufferSpan, tagSpan.Tag.ToolTip);
					toolTipInfos.Add(info);
				}
				IL_78:;
			}
			if (toolTips == 0)
			{
				return null;
			}
			return new HexToolTipInfoCollection(toolTipInfos.ToArray());
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x00077744 File Offset: 0x00075944
		public override void SetActiveToolTip(HexToolTipInfoCollection collection)
		{
			if (this.hexView.IsClosed)
			{
				return;
			}
			this.RemoveCurrentToolTip();
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.activeToolTipInfoCollection = collection;
			IHexToolTipServiceTagger hexToolTipServiceTagger = this.tagger;
			if (hexToolTipServiceTagger == null)
			{
				return;
			}
			hexToolTipServiceTagger.RaiseTagsChanged(this.activeToolTipInfoCollection.FullBufferSpan);
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x00077796 File Offset: 0x00075996
		public override void RemoveActiveToolTip(HexToolTipInfoCollection collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			if (this.hexView.IsClosed)
			{
				return;
			}
			if (this.activeToolTipInfoCollection != collection)
			{
				return;
			}
			this.RemoveCurrentToolTip();
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x000777C4 File Offset: 0x000759C4
		private void RemoveCurrentToolTip()
		{
			HexToolTipInfoCollection oldCollection = this.activeToolTipInfoCollection;
			if (oldCollection == null)
			{
				return;
			}
			this.activeToolTipInfoCollection = null;
			IHexToolTipServiceTagger hexToolTipServiceTagger = this.tagger;
			if (hexToolTipServiceTagger == null)
			{
				return;
			}
			hexToolTipServiceTagger.RaiseTagsChanged(oldCollection.FullBufferSpan);
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x000777F9 File Offset: 0x000759F9
		public override IEnumerable<IHexTagSpan<HexMarkerTag>> GetTags(NormalizedHexBufferSpanCollection spans)
		{
			if (!this.highlightStructureUnderMouseCursor)
			{
				yield break;
			}
			HexToolTipInfoCollection collection = this.activeToolTipInfoCollection;
			if (collection == null)
			{
				yield break;
			}
			foreach (HexBufferSpan span in spans)
			{
				if (collection.FullBufferSpan.IntersectsWith(span))
				{
					foreach (HexToolTipInfo info in collection)
					{
						yield return new HexTagSpan<HexMarkerTag>(info.BufferSpan, HexSpanSelectionFlags.Selection, new HexMarkerTag(info.ClassificationType));
					}
					IEnumerator<HexToolTipInfo> enumerator2 = null;
				}
			}
			IEnumerator<HexBufferSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x00077810 File Offset: 0x00075A10
		public override void RegisterTagger(IHexToolTipServiceTagger tagger)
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

		// Token: 0x06001EA7 RID: 7847 RVA: 0x00077836 File Offset: 0x00075A36
		private void HexView_Closed(object sender, EventArgs e)
		{
			this.hexView.Closed -= this.HexView_Closed;
			this.hexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.tagAggregator.Dispose();
		}

		// Token: 0x04000B1E RID: 2846
		private readonly HexView hexView;

		// Token: 0x04000B1F RID: 2847
		private readonly HexTagAggregator<HexToolTipStructureSpanTag> tagAggregator;

		// Token: 0x04000B20 RID: 2848
		private bool highlightStructureUnderMouseCursor;

		// Token: 0x04000B21 RID: 2849
		private HexToolTipInfoCollection activeToolTipInfoCollection;

		// Token: 0x04000B22 RID: 2850
		private IHexToolTipServiceTagger tagger;
	}
}
