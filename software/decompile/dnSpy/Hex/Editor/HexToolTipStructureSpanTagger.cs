using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000452 RID: 1106
	internal sealed class HexToolTipStructureSpanTagger : HexTagger<HexToolTipStructureSpanTag>
	{
		// Token: 0x0600252F RID: 9519 RVA: 0x0009C827 File Offset: 0x0009AA27
		public HexToolTipStructureSpanTagger(HexStructureInfoAggregator hexStructureInfoAggregator)
		{
			if (hexStructureInfoAggregator == null)
			{
				throw new ArgumentNullException("hexStructureInfoAggregator");
			}
			this.hexStructureInfoAggregator = hexStructureInfoAggregator;
		}

		// Token: 0x140000AE RID: 174
		// (add) Token: 0x06002530 RID: 9520 RVA: 0x0009C845 File Offset: 0x0009AA45
		// (remove) Token: 0x06002531 RID: 9521 RVA: 0x0009C847 File Offset: 0x0009AA47
		public override event EventHandler<HexBufferSpanEventArgs> TagsChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x0009C849 File Offset: 0x0009AA49
		public override IEnumerable<IHexTextTagSpan<HexToolTipStructureSpanTag>> GetTags(HexTaggerContext context)
		{
			yield break;
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x0009C852 File Offset: 0x0009AA52
		public override IEnumerable<IHexTagSpan<HexToolTipStructureSpanTag>> GetTags(NormalizedHexBufferSpanCollection spans)
		{
			foreach (HexBufferSpan span in spans)
			{
				HexBufferPoint position = span.Start;
				foreach (HexStructureInfoProviderAndData<HexStructureField> info in this.hexStructureInfoAggregator.GetFields(position))
				{
					object toolTip = null;
					object reference = null;
					if (info.Value.IsCurrentField)
					{
						toolTip = info.Provider.GetToolTip(position);
						reference = info.Provider.GetReference(position);
					}
					yield return new HexTagSpan<HexToolTipStructureSpanTag>(span, HexSpanSelectionFlags.Selection, new HexToolTipStructureSpanTag(info.Value.BufferSpan, toolTip, reference));
				}
				IEnumerator<HexStructureInfoProviderAndData<HexStructureField>> enumerator2 = null;
				position = default(HexBufferPoint);
				span = default(HexBufferSpan);
			}
			IEnumerator<HexBufferSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x04000E69 RID: 3689
		private readonly HexStructureInfoAggregator hexStructureInfoAggregator;
	}
}
