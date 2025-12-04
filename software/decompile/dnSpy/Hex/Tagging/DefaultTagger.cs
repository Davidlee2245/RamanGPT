using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Hex.Tagging
{
	// Token: 0x02000341 RID: 833
	internal sealed class DefaultTagger : HexTagger<HexClassificationTag>
	{
		// Token: 0x1400008C RID: 140
		// (add) Token: 0x06001C9F RID: 7327 RVA: 0x00070362 File Offset: 0x0006E562
		// (remove) Token: 0x06001CA0 RID: 7328 RVA: 0x00070364 File Offset: 0x0006E564
		public override event EventHandler<HexBufferSpanEventArgs> TagsChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x00070366 File Offset: 0x0006E566
		public DefaultTagger(HexClassificationTags hexClassificationTags)
		{
			if (hexClassificationTags == null)
			{
				throw new ArgumentNullException("hexClassificationTags");
			}
			this.hexClassificationTags = hexClassificationTags;
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x00070384 File Offset: 0x0006E584
		private static bool IsValid(HexCell cell, HexBufferLine line)
		{
			long len;
			long b;
			checked
			{
				len = (long)cell.BufferSpan.Length.ToUInt64();
				b = (long)(cell.BufferStart - line.BufferStart).ToUInt64();
			}
			for (long i = 0L; i < len; i += 1L)
			{
				if (!line.HexBytes.IsValid(b + i))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x000703EE File Offset: 0x0006E5EE
		public override IEnumerable<IHexTextTagSpan<HexClassificationTag>> GetTags(HexTaggerContext context)
		{
			ReadOnlyCollection<HexColumnType> columnOrder = context.Line.ColumnOrder;
			HexColumnType prevColumnType = (HexColumnType)(-1);
			int num;
			for (int i = 0; i < columnOrder.Count; i = num + 1)
			{
				HexColumnType columnType = columnOrder[i];
				if (context.Line.IsColumnPresent(columnType))
				{
					if (prevColumnType != (HexColumnType)(-1))
					{
						HexClassificationTag tag;
						switch ((prevColumnType != HexColumnType.Values) ? prevColumnType : columnType)
						{
						case HexColumnType.Offset:
							tag = this.hexClassificationTags.HexOffsetTag;
							break;
						case HexColumnType.Values:
							tag = this.hexClassificationTags.HexValue0Tag;
							break;
						case HexColumnType.Ascii:
							tag = this.hexClassificationTags.HexAsciiTag;
							break;
						default:
							throw new InvalidOperationException();
						}
						int start = context.Line.GetSpan(prevColumnType, false).End;
						int end = context.Line.GetSpan(columnType, false).Start;
						if (start < end)
						{
							yield return new HexTextTagSpan<HexClassificationTag>(Span.FromBounds(start, end), tag);
						}
					}
					prevColumnType = columnType;
				}
				num = i;
			}
			bool? allValid = context.Line.HexBytes.AllValid;
			if (allValid == null)
			{
				foreach (HexCell cell in context.Line.ValueCells.GetVisibleCells())
				{
					if (!DefaultTagger.IsValid(cell, context.Line))
					{
						yield return new HexTextTagSpan<HexClassificationTag>(cell.FullSpan, this.hexClassificationTags.HexErrorTag);
					}
				}
				IEnumerator<HexCell> enumerator = null;
				foreach (HexCell cell2 in context.Line.AsciiCells.GetVisibleCells())
				{
					if (!DefaultTagger.IsValid(cell2, context.Line))
					{
						yield return new HexTextTagSpan<HexClassificationTag>(cell2.FullSpan, this.hexClassificationTags.HexErrorTag);
					}
				}
				enumerator = null;
			}
			else if (!allValid.Value)
			{
				yield return new HexTextTagSpan<HexClassificationTag>(context.Line.GetValuesSpan(true), this.hexClassificationTags.HexErrorTag);
				yield return new HexTextTagSpan<HexClassificationTag>(context.Line.GetAsciiSpan(true), this.hexClassificationTags.HexErrorTag);
			}
			yield break;
			yield break;
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x00070405 File Offset: 0x0006E605
		public override IEnumerable<IHexTagSpan<HexClassificationTag>> GetTags(NormalizedHexBufferSpanCollection spans)
		{
			foreach (HexBufferSpan span in spans)
			{
				yield return new HexTagSpan<HexClassificationTag>(span, HexSpanSelectionFlags.Offset, this.hexClassificationTags.HexOffsetTag);
				yield return new HexTagSpan<HexClassificationTag>(span, HexSpanSelectionFlags.Ascii | HexSpanSelectionFlags.AllCells, this.hexClassificationTags.HexAsciiTag);
				yield return new HexTagSpan<HexClassificationTag>(span, HexSpanSelectionFlags.Values | HexSpanSelectionFlags.Group0 | HexSpanSelectionFlags.AllCells, this.hexClassificationTags.HexValue0Tag);
				yield return new HexTagSpan<HexClassificationTag>(span, HexSpanSelectionFlags.Values | HexSpanSelectionFlags.Group1 | HexSpanSelectionFlags.AllCells, this.hexClassificationTags.HexValue1Tag);
				span = default(HexBufferSpan);
			}
			IEnumerator<HexBufferSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x04000AA4 RID: 2724
		private readonly HexClassificationTags hexClassificationTags;
	}
}
