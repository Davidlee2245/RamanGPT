using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Operations;

namespace dnSpy.Hex.Operations
{
	// Token: 0x0200034C RID: 844
	internal sealed class ByteHexSearchService : HexSearchServiceImpl
	{
		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001D3D RID: 7485 RVA: 0x0007173E File Offset: 0x0006F93E
		public override int ByteCount
		{
			get
			{
				return this.pattern.Length;
			}
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00071748 File Offset: 0x0006F948
		public ByteHexSearchService(byte[] pattern, byte[] mask)
		{
			if (pattern == null)
			{
				throw new ArgumentNullException("pattern");
			}
			if (mask == null)
			{
				throw new ArgumentNullException("mask");
			}
			if (pattern.Length != mask.Length)
			{
				throw new ArgumentOutOfRangeException("mask");
			}
			if (pattern.Length == 0)
			{
				throw new ArgumentOutOfRangeException("pattern");
			}
			this.pattern = pattern;
			this.mask = mask;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x000717A8 File Offset: 0x0006F9A8
		public override IEnumerable<HexBufferSpan> FindAll(HexBufferSpan searchRange, HexBufferPoint startingPosition, HexFindOptions options, CancellationToken cancellationToken)
		{
			if (searchRange.IsDefault)
			{
				throw new ArgumentException();
			}
			if (searchRange.Buffer != startingPosition.Buffer)
			{
				throw new ArgumentException();
			}
			if (startingPosition < searchRange.Start || startingPosition > searchRange.End)
			{
				throw new ArgumentException();
			}
			if (searchRange.IsEmpty)
			{
				return Array.Empty<HexBufferSpan>();
			}
			return new ByteHexSearchService.FindAllCoreEnumerable(this, searchRange, startingPosition, options, cancellationToken);
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x00071818 File Offset: 0x0006FA18
		private IEnumerable<HexBufferSpan> FindAllCore(ByteHexSearchService.SearchState state, HexBufferSpan searchRange, HexBufferPoint startingPosition, HexFindOptions options, CancellationToken cancellationToken)
		{
			HexBufferSpan? firstBlockResult = null;
			foreach (HexSpan span in base.GetValidSpans(startingPosition.Buffer, startingPosition, searchRange.End))
			{
				cancellationToken.ThrowIfCancellationRequested();
				foreach (HexBufferSpan span2 in this.FindAllCore(state, span, options))
				{
					if (firstBlockResult == null)
					{
						firstBlockResult = new HexBufferSpan?(span2);
					}
					yield return span2;
				}
				IEnumerator<HexBufferSpan> enumerator2 = null;
			}
			IEnumerator<HexSpan> enumerator = null;
			if ((options & HexFindOptions.Wrap) != HexFindOptions.None)
			{
				HexPosition upperBounds = HexPosition.Min(searchRange.Span.End, startingPosition.Position + (long)this.pattern.Length - 1);
				if ((options & HexFindOptions.NoOverlaps) != HexFindOptions.None && firstBlockResult != null && upperBounds > firstBlockResult.Value.Start)
				{
					upperBounds = firstBlockResult.Value.Start;
				}
				foreach (HexSpan span3 in base.GetValidSpans(startingPosition.Buffer, searchRange.Start, upperBounds))
				{
					cancellationToken.ThrowIfCancellationRequested();
					foreach (HexBufferSpan span4 in this.FindAllCore(state, span3, options))
					{
						yield return span4;
					}
					IEnumerator<HexBufferSpan> enumerator2 = null;
				}
				enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x0007184D File Offset: 0x0006FA4D
		private IEnumerable<HexBufferSpan> FindAllCore(ByteHexSearchService.SearchState state, HexSpan span, HexFindOptions options)
		{
			HexPosition pos = span.Start;
			if (pos + (long)this.pattern.Length > span.End)
			{
				yield break;
			}
			HexPosition endPos = span.End - (long)this.pattern.Length + 1;
			while (pos < endPos)
			{
				state.CancellationToken.ThrowIfCancellationRequested();
				HexPosition? result = this.FindCore(state, pos, span.End);
				if (result == null)
				{
					break;
				}
				yield return new HexBufferSpan(state.Buffer, new HexSpan(result.Value, (ulong)((long)this.pattern.Length)));
				if ((options & HexFindOptions.NoOverlaps) != HexFindOptions.None)
				{
					pos = result.Value + (ulong)((long)this.pattern.Length);
				}
				else
				{
					pos = result.Value + 1;
				}
				result = null;
			}
			yield break;
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x00071874 File Offset: 0x0006FA74
		private HexPosition? FindCore(ByteHexSearchService.SearchState state, HexPosition start, HexPosition upperBounds)
		{
			byte[] patternLocal = this.pattern;
			byte[] maskLocal = this.mask;
			HexPosition pos = start;
			if (pos + (long)patternLocal.Length > upperBounds)
			{
				return null;
			}
			HexPosition endPos = upperBounds - (long)patternLocal.Length + 1;
			state.SetPosition(pos);
			byte patternLocal2 = patternLocal[0];
			byte maskLocal2 = maskLocal[0];
			int patternLocal3 = (int)((patternLocal.Length <= 1) ? 0 : patternLocal[1]);
			int maskLocal3 = (int)((maskLocal.Length <= 1) ? 0 : maskLocal[1]);
			bool maskLocalLengthIsAtLeast2 = maskLocal.Length >= 2;
			IL_83:
			while (!(pos >= endPos))
			{
				int skip;
				HexPosition? afterPos;
				if (maskLocalLengthIsAtLeast2)
				{
					skip = 2;
					afterPos = ((maskLocal2 == byte.MaxValue) ? state.PositionAfter2((int)patternLocal2, patternLocal3, maskLocal3, endPos) : state.PositionAfterWithMask2((int)patternLocal2, patternLocal3, (int)maskLocal2, maskLocal3, endPos));
				}
				else if (maskLocal2 == 255)
				{
					skip = 1;
					afterPos = state.PositionAfter1((int)patternLocal2, endPos);
				}
				else
				{
					skip = 1;
					afterPos = state.PositionAfterWithMask1((int)patternLocal2, (int)maskLocal2, endPos);
				}
				if (afterPos == null)
				{
					return null;
				}
				pos = afterPos.Value;
				for (int i = skip; i < patternLocal.Length; i++)
				{
					byte nextByte = state.GetNextByte();
					byte j = maskLocal[i];
					if ((nextByte & j) != patternLocal[i])
					{
						pos -= skip - 1;
						state.SetPosition(pos);
						goto IL_83;
					}
				}
				return new HexPosition?(pos - skip);
			}
			return null;
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x000719E5 File Offset: 0x0006FBE5
		private IEnumerable<HexBufferSpan> FindAllCoreReverse(ByteHexSearchService.SearchState state, HexBufferSpan searchRange, HexBufferPoint startingPosition, HexFindOptions options, CancellationToken cancellationToken)
		{
			HexBufferSpan? firstBlockResult = null;
			foreach (HexSpan span in base.GetValidSpansReverse(startingPosition.Buffer, startingPosition, searchRange.Start))
			{
				cancellationToken.ThrowIfCancellationRequested();
				foreach (HexBufferSpan span2 in this.FindAllCoreReverse(state, span, options))
				{
					if (firstBlockResult == null)
					{
						firstBlockResult = new HexBufferSpan?(span2);
					}
					yield return span2;
				}
				IEnumerator<HexBufferSpan> enumerator2 = null;
			}
			IEnumerator<HexSpan> enumerator = null;
			if ((options & HexFindOptions.Wrap) != HexFindOptions.None)
			{
				HexPosition lowerBounds = (startingPosition.Position >= (long)this.pattern.Length - 1L) ? (startingPosition.Position - ((long)this.pattern.Length - 1L)) : HexPosition.Zero;
				if (lowerBounds < searchRange.Span.Start)
				{
					lowerBounds = searchRange.Span.Start;
				}
				if ((options & HexFindOptions.NoOverlaps) != HexFindOptions.None && firstBlockResult != null && lowerBounds < firstBlockResult.Value.End)
				{
					lowerBounds = firstBlockResult.Value.End;
				}
				foreach (HexSpan span3 in base.GetValidSpansReverse(startingPosition.Buffer, searchRange.End - 1, lowerBounds))
				{
					cancellationToken.ThrowIfCancellationRequested();
					foreach (HexBufferSpan span4 in this.FindAllCoreReverse(state, span3, options))
					{
						yield return span4;
					}
					IEnumerator<HexBufferSpan> enumerator2 = null;
				}
				enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x00071A1A File Offset: 0x0006FC1A
		private IEnumerable<HexBufferSpan> FindAllCoreReverse(ByteHexSearchService.SearchState state, HexSpan span, HexFindOptions options)
		{
			if (span.Length < (long)this.pattern.Length)
			{
				yield break;
			}
			HexPosition lowerBounds = span.Start + (long)this.pattern.Length - 1;
			HexPosition pos = span.End - 1;
			while (pos >= lowerBounds)
			{
				state.CancellationToken.ThrowIfCancellationRequested();
				HexPosition? result = this.FindCoreReverse(state, pos, lowerBounds);
				if (result == null)
				{
					break;
				}
				yield return new HexBufferSpan(state.Buffer, new HexSpan(result.Value, (ulong)((long)this.pattern.Length)));
				if ((options & HexFindOptions.NoOverlaps) != HexFindOptions.None)
				{
					if (result.Value == HexPosition.Zero)
					{
						break;
					}
					pos = result.Value - 1;
				}
				else
				{
					pos = result.Value + ((long)this.pattern.Length - 1L);
					if (pos == HexPosition.Zero)
					{
						break;
					}
					pos -= 1;
				}
				result = null;
			}
			yield break;
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x00071A40 File Offset: 0x0006FC40
		private HexPosition? FindCoreReverse(ByteHexSearchService.SearchState state, HexPosition start, HexPosition lowerBounds)
		{
			byte[] patternLocal = this.pattern;
			byte[] maskLocal = this.mask;
			HexPosition pos = start;
			state.SetPreviousPosition(pos);
			byte patternLocal2 = patternLocal[patternLocal.Length - 1];
			byte maskLocal2 = maskLocal[maskLocal.Length - 1];
			int patternLocal3 = (int)((patternLocal.Length <= 1) ? 0 : patternLocal[patternLocal.Length - 2]);
			int maskLocal3 = (int)((maskLocal.Length <= 1) ? 0 : maskLocal[maskLocal.Length - 2]);
			bool maskLocalLengthIsAtLeast2 = maskLocal.Length >= 2;
			IL_57:
			while (!(pos < lowerBounds))
			{
				int skip;
				HexPosition? beforePos;
				if (maskLocalLengthIsAtLeast2)
				{
					skip = 2;
					beforePos = ((maskLocal2 == byte.MaxValue) ? state.PositionBefore2((int)patternLocal2, patternLocal3, maskLocal3, lowerBounds) : state.PositionBeforeWithMask2((int)patternLocal2, patternLocal3, (int)maskLocal2, maskLocal3, lowerBounds));
				}
				else if (maskLocal2 == 255)
				{
					skip = 1;
					beforePos = state.PositionBefore1((int)patternLocal2, lowerBounds);
				}
				else
				{
					skip = 1;
					beforePos = state.PositionBeforeWithMask1((int)patternLocal2, (int)maskLocal2, lowerBounds);
				}
				if (beforePos == null)
				{
					return null;
				}
				pos = beforePos.Value;
				for (int i = patternLocal.Length - 1 - skip; i >= 0; i--)
				{
					byte previousByte = state.GetPreviousByte();
					byte j = maskLocal[i];
					if ((previousByte & j) != patternLocal[i])
					{
						pos += skip - 1;
						state.SetPreviousPosition(pos);
						goto IL_57;
					}
				}
				return new HexPosition?(pos - ((long)patternLocal.Length - (long)skip - 1L));
			}
			return null;
		}

		// Token: 0x04000AD0 RID: 2768
		private readonly byte[] pattern;

		// Token: 0x04000AD1 RID: 2769
		private readonly byte[] mask;

		// Token: 0x02000A21 RID: 2593
		private sealed class FindAllCoreEnumerable : IEnumerable<HexBufferSpan>, IEnumerable
		{
			// Token: 0x060041BD RID: 16829 RVA: 0x000F50A7 File Offset: 0x000F32A7
			public FindAllCoreEnumerable(ByteHexSearchService owner, HexBufferSpan searchRange, HexBufferPoint startingPosition, HexFindOptions options, CancellationToken cancellationToken)
			{
				this.owner = owner;
				this.searchRange = searchRange;
				this.startingPosition = startingPosition;
				this.options = options;
				this.cancellationToken = cancellationToken;
			}

			// Token: 0x060041BE RID: 16830 RVA: 0x000F50D4 File Offset: 0x000F32D4
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x060041BF RID: 16831 RVA: 0x000F50DC File Offset: 0x000F32DC
			public IEnumerator<HexBufferSpan> GetEnumerator()
			{
				return new ByteHexSearchService.FindAllCoreEnumerable.Enumerator(this);
			}

			// Token: 0x04001C06 RID: 7174
			private readonly ByteHexSearchService owner;

			// Token: 0x04001C07 RID: 7175
			private HexBufferSpan searchRange;

			// Token: 0x04001C08 RID: 7176
			private readonly HexBufferPoint startingPosition;

			// Token: 0x04001C09 RID: 7177
			private readonly HexFindOptions options;

			// Token: 0x04001C0A RID: 7178
			private CancellationToken cancellationToken;

			// Token: 0x02000C7F RID: 3199
			private sealed class Enumerator : IEnumerator<HexBufferSpan>, IEnumerator, IDisposable
			{
				// Token: 0x06004D0F RID: 19727 RVA: 0x00115178 File Offset: 0x00113378
				public Enumerator(ByteHexSearchService.FindAllCoreEnumerable ownerEnumerable)
				{
					this.state = new ByteHexSearchService.SearchState(ownerEnumerable.searchRange.Buffer, ownerEnumerable.cancellationToken);
					if ((ownerEnumerable.options & HexFindOptions.SearchReverse) != HexFindOptions.None)
					{
						this.realEnumerator = ownerEnumerable.owner.FindAllCoreReverse(this.state, ownerEnumerable.searchRange, ownerEnumerable.startingPosition, ownerEnumerable.options, ownerEnumerable.cancellationToken).GetEnumerator();
						return;
					}
					this.realEnumerator = ownerEnumerable.owner.FindAllCore(this.state, ownerEnumerable.searchRange, ownerEnumerable.startingPosition, ownerEnumerable.options, ownerEnumerable.cancellationToken).GetEnumerator();
				}

				// Token: 0x1700135E RID: 4958
				// (get) Token: 0x06004D10 RID: 19728 RVA: 0x0011521A File Offset: 0x0011341A
				object IEnumerator.Current
				{
					get
					{
						return this.Current;
					}
				}

				// Token: 0x1700135F RID: 4959
				// (get) Token: 0x06004D11 RID: 19729 RVA: 0x00115227 File Offset: 0x00113427
				public HexBufferSpan Current
				{
					get
					{
						return this.realEnumerator.Current;
					}
				}

				// Token: 0x06004D12 RID: 19730 RVA: 0x00115234 File Offset: 0x00113434
				public bool MoveNext()
				{
					return this.realEnumerator.MoveNext();
				}

				// Token: 0x06004D13 RID: 19731 RVA: 0x00115241 File Offset: 0x00113441
				public void Dispose()
				{
					ByteHexSearchService.SearchState searchState = this.state;
					if (searchState != null)
					{
						searchState.Dispose();
					}
					this.state = null;
					this.realEnumerator.Dispose();
				}

				// Token: 0x06004D14 RID: 19732 RVA: 0x00115266 File Offset: 0x00113466
				public void Reset()
				{
					throw new NotSupportedException();
				}

				// Token: 0x04002444 RID: 9284
				private readonly IEnumerator<HexBufferSpan> realEnumerator;

				// Token: 0x04002445 RID: 9285
				private ByteHexSearchService.SearchState state;
			}
		}

		// Token: 0x02000A22 RID: 2594
		private sealed class SearchState : HexSearchServiceImpl.SearchStateBase
		{
			// Token: 0x060041C0 RID: 16832 RVA: 0x000F50E4 File Offset: 0x000F32E4
			public SearchState(HexBuffer buffer, CancellationToken cancellationToken) : base(buffer, cancellationToken)
			{
			}

			// Token: 0x060041C1 RID: 16833 RVA: 0x000F50F0 File Offset: 0x000F32F0
			public HexPosition? PositionAfter1(int value, HexPosition end)
			{
				if (end < this.dataPosition)
				{
					return null;
				}
				byte[] dataLocal = this.Data;
				int index;
				for (;;)
				{
					if (this.dataIndex >= this.dataLength)
					{
						base.FillNextData();
					}
					int len = (int)HexPosition.Min(end - (this.dataPosition + this.dataIndex), this.dataLength - this.dataIndex).ToUInt64();
					index = Array.IndexOf<byte>(dataLocal, (byte)value, this.dataIndex, len);
					if (index >= 0)
					{
						break;
					}
					this.dataIndex = this.dataLength;
					if (this.dataPosition + this.dataLength >= end)
					{
						goto Block_4;
					}
				}
				this.dataIndex = index + 1;
				return new HexPosition?(this.dataPosition + index + 1);
				Block_4:
				return null;
			}

			// Token: 0x060041C2 RID: 16834 RVA: 0x000F51E4 File Offset: 0x000F33E4
			public HexPosition? PositionAfter2(int value1, int value2, int mask2, HexPosition end)
			{
				if (end < this.dataPosition)
				{
					return null;
				}
				byte[] dataLocal = this.Data;
				int index;
				for (;;)
				{
					if (this.dataIndex >= this.dataLength)
					{
						base.FillNextData();
					}
					int len = (int)HexPosition.Min(end - (this.dataPosition + this.dataIndex), this.dataLength - this.dataIndex).ToUInt64();
					index = Array.IndexOf<byte>(dataLocal, (byte)value1, this.dataIndex, len);
					if (index >= 0)
					{
						index++;
						this.dataIndex = index;
						if (index >= this.dataLength)
						{
							if (this.dataPosition + this.dataLength >= end)
							{
								break;
							}
							base.FillNextData();
							index = 0;
						}
						if (((int)dataLocal[index] & mask2) == value2)
						{
							goto Block_6;
						}
					}
					else
					{
						this.dataIndex = this.dataLength;
						if (this.dataPosition + this.dataLength >= end)
						{
							goto Block_7;
						}
					}
				}
				return null;
				Block_6:
				this.dataIndex = index + 1;
				return new HexPosition?(this.dataPosition + index + 1);
				Block_7:
				return null;
			}

			// Token: 0x060041C3 RID: 16835 RVA: 0x000F532C File Offset: 0x000F352C
			public HexPosition? PositionAfterWithMask1(int value, int mask, HexPosition end)
			{
				if (end < this.dataPosition)
				{
					return null;
				}
				byte[] dataLocal = this.Data;
				int index;
				for (;;)
				{
					if (this.dataIndex >= this.dataLength)
					{
						base.FillNextData();
					}
					int len = (int)HexPosition.Min(end - (this.dataPosition + this.dataIndex), this.dataLength - this.dataIndex).ToUInt64();
					index = -1;
					int dataEnd = this.dataIndex + len;
					for (int i = this.dataIndex; i < dataEnd; i++)
					{
						if (((int)dataLocal[i] & mask) == value)
						{
							index = i;
							break;
						}
					}
					if (index >= 0)
					{
						break;
					}
					this.dataIndex = this.dataLength;
					if (this.dataPosition + this.dataLength >= end)
					{
						goto Block_5;
					}
				}
				this.dataIndex = index + 1;
				return new HexPosition?(this.dataPosition + index + 1);
				Block_5:
				return null;
			}

			// Token: 0x060041C4 RID: 16836 RVA: 0x000F5440 File Offset: 0x000F3640
			public HexPosition? PositionAfterWithMask2(int value1, int value2, int mask1, int mask2, HexPosition end)
			{
				if (end < this.dataPosition)
				{
					return null;
				}
				byte[] dataLocal = this.Data;
				int index;
				for (;;)
				{
					if (this.dataIndex >= this.dataLength)
					{
						base.FillNextData();
					}
					int len = (int)HexPosition.Min(end - (this.dataPosition + this.dataIndex), this.dataLength - this.dataIndex).ToUInt64();
					index = -1;
					int dataEnd = this.dataIndex + len;
					for (int i = this.dataIndex; i < dataEnd; i++)
					{
						if (((int)dataLocal[i] & mask1) == value1)
						{
							index = i;
							break;
						}
					}
					if (index >= 0)
					{
						index++;
						this.dataIndex = index;
						if (index >= this.dataLength)
						{
							if (this.dataPosition + this.dataLength >= end)
							{
								break;
							}
							base.FillNextData();
							index = 0;
						}
						if (((int)dataLocal[index] & mask2) == value2)
						{
							goto Block_7;
						}
					}
					else
					{
						this.dataIndex = this.dataLength;
						if (this.dataPosition + this.dataLength >= end)
						{
							goto Block_8;
						}
					}
				}
				return null;
				Block_7:
				this.dataIndex = index + 1;
				return new HexPosition?(this.dataPosition + index + 1);
				Block_8:
				return null;
			}

			// Token: 0x060041C5 RID: 16837 RVA: 0x000F55A8 File Offset: 0x000F37A8
			public HexPosition? PositionBefore1(int value, HexPosition lowerBounds)
			{
				if (this.dataPosition == HexPosition.Zero && this.dataIndex < 0)
				{
					return null;
				}
				byte[] dataLocal = this.Data;
				int index;
				for (;;)
				{
					HexPosition currPos = this.dataPosition + this.dataIndex;
					if (lowerBounds > currPos)
					{
						break;
					}
					if (this.dataIndex < 0)
					{
						base.FillPreviousData();
					}
					int len = (int)HexPosition.Min(currPos - lowerBounds + 1, this.dataIndex + 1).ToUInt64();
					index = Array.LastIndexOf<byte>(dataLocal, (byte)value, this.dataIndex, len);
					if (index >= 0)
					{
						goto Block_5;
					}
					if (this.dataPosition == HexPosition.Zero)
					{
						goto Block_6;
					}
					this.dataIndex = -1;
				}
				return null;
				Block_5:
				this.dataIndex = index - 1;
				return new HexPosition?(this.dataPosition + (index - 1));
				Block_6:
				return null;
			}

			// Token: 0x060041C6 RID: 16838 RVA: 0x000F56AC File Offset: 0x000F38AC
			public HexPosition? PositionBefore2(int value1, int value2, int mask2, HexPosition lowerBounds)
			{
				if (this.dataPosition == HexPosition.Zero && this.dataIndex < 0)
				{
					return null;
				}
				byte[] dataLocal = this.Data;
				int index;
				for (;;)
				{
					HexPosition currPos = this.dataPosition + this.dataIndex;
					if (lowerBounds > currPos)
					{
						break;
					}
					if (this.dataIndex < 0)
					{
						base.FillPreviousData();
					}
					int len = (int)HexPosition.Min(currPos - lowerBounds + 1, this.dataIndex + 1).ToUInt64();
					index = Array.LastIndexOf<byte>(dataLocal, (byte)value1, this.dataIndex, len);
					if (index >= 0)
					{
						index--;
						this.dataIndex = index;
						if (this.dataIndex < 0)
						{
							if (this.dataPosition <= lowerBounds)
							{
								goto Block_7;
							}
							base.FillPreviousData();
							index = this.dataIndex;
						}
						if (((int)dataLocal[index] & mask2) == value2)
						{
							goto Block_8;
						}
					}
					else
					{
						if (this.dataPosition == HexPosition.Zero)
						{
							goto Block_9;
						}
						this.dataIndex = -1;
					}
				}
				return null;
				Block_7:
				return null;
				Block_8:
				this.dataIndex = index - 1;
				return new HexPosition?(this.dataPosition + (index - 1));
				Block_9:
				return null;
			}

			// Token: 0x060041C7 RID: 16839 RVA: 0x000F57FC File Offset: 0x000F39FC
			public HexPosition? PositionBeforeWithMask1(int value, int mask, HexPosition lowerBounds)
			{
				if (this.dataPosition == HexPosition.Zero && this.dataIndex < 0)
				{
					return null;
				}
				byte[] dataLocal = this.Data;
				int index;
				for (;;)
				{
					HexPosition currPos = this.dataPosition + this.dataIndex;
					if (lowerBounds > currPos)
					{
						break;
					}
					if (this.dataIndex < 0)
					{
						base.FillPreviousData();
					}
					int len = (int)HexPosition.Min(currPos - lowerBounds + 1, this.dataIndex + 1).ToUInt64();
					index = -1;
					int dataEnd = this.dataIndex + 1 - len;
					for (int i = this.dataIndex; i >= dataEnd; i--)
					{
						if (((int)dataLocal[i] & mask) == value)
						{
							index = i;
							break;
						}
					}
					if (index >= 0)
					{
						goto Block_6;
					}
					if (this.dataPosition == HexPosition.Zero)
					{
						goto Block_7;
					}
					this.dataIndex = -1;
				}
				return null;
				Block_6:
				this.dataIndex = index - 1;
				return new HexPosition?(this.dataPosition + (index - 1));
				Block_7:
				return null;
			}

			// Token: 0x060041C8 RID: 16840 RVA: 0x000F5924 File Offset: 0x000F3B24
			public HexPosition? PositionBeforeWithMask2(int value1, int value2, int mask1, int mask2, HexPosition lowerBounds)
			{
				if (this.dataPosition == HexPosition.Zero && this.dataIndex < 0)
				{
					return null;
				}
				byte[] dataLocal = this.Data;
				int index;
				for (;;)
				{
					HexPosition currPos = this.dataPosition + this.dataIndex;
					if (lowerBounds > currPos)
					{
						break;
					}
					if (this.dataIndex < 0)
					{
						base.FillPreviousData();
					}
					int len = (int)HexPosition.Min(currPos - lowerBounds + 1, this.dataIndex + 1).ToUInt64();
					index = -1;
					int dataEnd = this.dataIndex + 1 - len;
					for (int i = this.dataIndex; i >= dataEnd; i--)
					{
						if (((int)dataLocal[i] & mask1) == value1)
						{
							index = i;
							break;
						}
					}
					if (index >= 0)
					{
						index--;
						this.dataIndex = index;
						if (this.dataIndex < 0)
						{
							if (this.dataPosition <= lowerBounds)
							{
								goto Block_8;
							}
							base.FillPreviousData();
							index = this.dataIndex;
						}
						if (((int)dataLocal[index] & mask2) == value2)
						{
							goto Block_9;
						}
					}
					else
					{
						if (this.dataPosition == HexPosition.Zero)
						{
							goto Block_10;
						}
						this.dataIndex = -1;
					}
				}
				return null;
				Block_8:
				return null;
				Block_9:
				this.dataIndex = index - 1;
				return new HexPosition?(this.dataPosition + (index - 1));
				Block_10:
				return null;
			}
		}
	}
}
