using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Operations;

namespace dnSpy.Hex.Operations
{
	// Token: 0x02000353 RID: 851
	internal abstract class StringHexSearchService : HexSearchServiceImpl
	{
		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001DDC RID: 7644 RVA: 0x00074DA1 File Offset: 0x00072FA1
		public override int ByteCount
		{
			get
			{
				return this.lowerBytes.Length;
			}
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x00074DAB File Offset: 0x00072FAB
		protected StringHexSearchService(string pattern)
		{
			this.valid = this.Initialize(pattern, out this.lowerBytes, out this.upperBytes, out this.charLengths);
		}

		// Token: 0x06001DDE RID: 7646
		protected abstract bool Initialize(string pattern, [NotNullWhen(true)] out byte[] lowerBytes, [NotNullWhen(true)] out byte[] upperBytes, [NotNullWhen(true)] out byte[] charLengths);

		// Token: 0x06001DDF RID: 7647 RVA: 0x00074DD4 File Offset: 0x00072FD4
		protected bool Initialize(Encoding encoding, string pattern, [NotNullWhen(true)] out byte[] lowerBytes, [NotNullWhen(true)] out byte[] upperBytes, [NotNullWhen(true)] out byte[] charLengths)
		{
			lowerBytes = null;
			upperBytes = null;
			charLengths = null;
			string lower = pattern.ToLowerInvariant();
			string upper = pattern.ToUpperInvariant();
			if (lower.Length != upper.Length)
			{
				return false;
			}
			byte[] lowerCharLengths;
			byte[] lowerBytesTmp;
			if (!this.GetCharLengths(encoding, lower, out lowerCharLengths, out lowerBytesTmp))
			{
				return false;
			}
			byte[] upperCharLengths;
			byte[] upperBytesTmp;
			if (!this.GetCharLengths(encoding, upper, out upperCharLengths, out upperBytesTmp))
			{
				return false;
			}
			if (lowerBytesTmp.Length != upperBytesTmp.Length)
			{
				return false;
			}
			if (lowerCharLengths.Length != upperCharLengths.Length)
			{
				return false;
			}
			for (int i = 0; i < lowerCharLengths.Length; i++)
			{
				if (lowerCharLengths[i] != upperCharLengths[i])
				{
					return false;
				}
			}
			lowerBytes = lowerBytesTmp;
			upperBytes = upperBytesTmp;
			charLengths = lowerCharLengths;
			return true;
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x00074E6C File Offset: 0x0007306C
		private bool GetCharLengths(Encoding encoding, string s, [NotNullWhen(true)] out byte[] charLengths, [NotNullWhen(true)] out byte[] encodedBytes)
		{
			charLengths = null;
			encodedBytes = null;
			Decoder decoder = encoding.GetDecoder();
			byte[] encodedBytesTmp = encoding.GetBytes(s);
			byte[] bytes = new byte[1];
			char[] chars = new char[2];
			byte[] charLengthsTmp = new byte[s.Length];
			int charLengthsIndex = 0;
			int charStartByteIndex = 0;
			for (int encodedBytesIndex = 0; encodedBytesIndex < encodedBytesTmp.Length; encodedBytesIndex++)
			{
				bytes[0] = encodedBytesTmp[encodedBytesIndex];
				bool isLastByte = encodedBytesIndex + 1 == encodedBytesTmp.Length;
				int bytesUsed;
				int charsUsed;
				bool completed;
				decoder.Convert(bytes, 0, 1, chars, 0, 2, isLastByte, out bytesUsed, out charsUsed, out completed);
				if (isLastByte && charsUsed == 0)
				{
					return false;
				}
				if (charsUsed > 0)
				{
					if (charLengthsIndex >= charLengthsTmp.Length)
					{
						return false;
					}
					int bytesPerChar = encodedBytesIndex - charStartByteIndex + 1;
					if (bytesPerChar > 255)
					{
						return false;
					}
					charLengthsTmp[charLengthsIndex++] = (byte)bytesPerChar;
					charStartByteIndex = encodedBytesIndex + 1;
				}
			}
			if (charLengthsTmp.Length != charLengthsIndex)
			{
				Array sourceArray = charLengthsTmp;
				charLengthsTmp = new byte[charLengthsIndex];
				Array.Copy(sourceArray, 0, charLengthsTmp, 0, charLengthsTmp.Length);
			}
			charLengths = charLengthsTmp;
			encodedBytes = encodedBytesTmp;
			return true;
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x00074F54 File Offset: 0x00073154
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
			if (!this.valid)
			{
				return Array.Empty<HexBufferSpan>();
			}
			if (searchRange.IsEmpty)
			{
				return Array.Empty<HexBufferSpan>();
			}
			return new StringHexSearchService.FindAllCoreEnumerable(this, searchRange, startingPosition, options, cancellationToken);
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x00074FD2 File Offset: 0x000731D2
		private IEnumerable<HexBufferSpan> FindAllCore(StringHexSearchService.SearchState state, HexBufferSpan searchRange, HexBufferPoint startingPosition, HexFindOptions options, CancellationToken cancellationToken)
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
				HexPosition upperBounds = HexPosition.Min(searchRange.Span.End, startingPosition.Position + (long)this.lowerBytes.Length - 1);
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

		// Token: 0x06001DE3 RID: 7651 RVA: 0x00075007 File Offset: 0x00073207
		private IEnumerable<HexBufferSpan> FindAllCore(StringHexSearchService.SearchState state, HexSpan span, HexFindOptions options)
		{
			HexPosition pos = span.Start;
			if (pos + (long)this.lowerBytes.Length > span.End)
			{
				yield break;
			}
			HexPosition endPos = span.End - (long)this.lowerBytes.Length + 1;
			while (pos < endPos)
			{
				state.CancellationToken.ThrowIfCancellationRequested();
				HexPosition? result = this.FindCore(state, pos, span.End);
				if (result == null)
				{
					break;
				}
				yield return new HexBufferSpan(state.Buffer, new HexSpan(result.Value, (ulong)((long)this.lowerBytes.Length)));
				if ((options & HexFindOptions.NoOverlaps) != HexFindOptions.None)
				{
					pos = result.Value + (ulong)((long)this.lowerBytes.Length);
				}
				else
				{
					pos = result.Value + 1;
				}
				result = null;
			}
			yield break;
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x0007502C File Offset: 0x0007322C
		private HexPosition? FindCore(StringHexSearchService.SearchState state, HexPosition start, HexPosition upperBounds)
		{
			byte[] charLengthsLocal = this.charLengths;
			byte[] lowerBytesLocal = this.lowerBytes;
			byte[] upperBytesLocal = this.upperBytes;
			HexPosition pos = start;
			if (pos + (long)lowerBytesLocal.Length > upperBounds)
			{
				return null;
			}
			HexPosition endPos = upperBounds - (long)lowerBytesLocal.Length + 1;
			state.SetPosition(pos);
			byte lowerBytesLocal2 = lowerBytesLocal[0];
			byte upperBytesLocal2 = upperBytesLocal[0];
			int lowerBytesLocal3 = (int)((lowerBytesLocal.Length <= 1) ? 0 : lowerBytesLocal[1]);
			int upperBytesLocal3 = (int)((upperBytesLocal.Length <= 1) ? 0 : upperBytesLocal[1]);
			bool lowerBytesLocalLengthIsAtLeast2 = lowerBytesLocal.Length >= 2;
			IL_8B:
			while (!(pos >= endPos))
			{
				int skip;
				HexPosition? afterPos;
				if (lowerBytesLocalLengthIsAtLeast2)
				{
					skip = 2;
					afterPos = state.PositionAfter2((int)lowerBytesLocal2, (int)upperBytesLocal2, lowerBytesLocal3, upperBytesLocal3, endPos);
				}
				else
				{
					skip = 1;
					afterPos = state.PositionAfter1((int)lowerBytesLocal2, (int)upperBytesLocal2, endPos);
				}
				if (afterPos == null)
				{
					return null;
				}
				pos = afterPos.Value - skip;
				state.SetPosition(pos);
				int i = 0;
				int bi = 0;
				while (i < charLengthsLocal.Length)
				{
					int charByteLen = (int)charLengthsLocal[i];
					bool upperMatch = true;
					bool lowerMatch = true;
					int j = 0;
					while (j < charByteLen)
					{
						byte b = state.GetNextByte();
						upperMatch &= (b == upperBytesLocal[bi]);
						lowerMatch &= (b == lowerBytesLocal[bi]);
						j++;
						bi++;
					}
					if (!upperMatch && !lowerMatch)
					{
						pos += 1;
						state.SetPosition(pos);
						goto IL_8B;
					}
					i++;
				}
				return new HexPosition?(pos);
			}
			return null;
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x000751B5 File Offset: 0x000733B5
		private IEnumerable<HexBufferSpan> FindAllCoreReverse(StringHexSearchService.SearchState state, HexBufferSpan searchRange, HexBufferPoint startingPosition, HexFindOptions options, CancellationToken cancellationToken)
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
				HexPosition lowerBounds = (startingPosition.Position >= (long)this.lowerBytes.Length - 1L) ? (startingPosition.Position - ((long)this.lowerBytes.Length - 1L)) : HexPosition.Zero;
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

		// Token: 0x06001DE6 RID: 7654 RVA: 0x000751EA File Offset: 0x000733EA
		private IEnumerable<HexBufferSpan> FindAllCoreReverse(StringHexSearchService.SearchState state, HexSpan span, HexFindOptions options)
		{
			if (span.Length < (long)this.lowerBytes.Length)
			{
				yield break;
			}
			HexPosition lowerBounds = span.Start + (long)this.lowerBytes.Length - 1;
			HexPosition pos = span.End - 1;
			while (pos >= lowerBounds)
			{
				state.CancellationToken.ThrowIfCancellationRequested();
				HexPosition? result = this.FindCoreReverse(state, pos, lowerBounds);
				if (result == null)
				{
					break;
				}
				yield return new HexBufferSpan(state.Buffer, new HexSpan(result.Value, (ulong)((long)this.lowerBytes.Length)));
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
					pos = result.Value + ((long)this.lowerBytes.Length - 1L);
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

		// Token: 0x06001DE7 RID: 7655 RVA: 0x00075210 File Offset: 0x00073410
		private HexPosition? FindCoreReverse(StringHexSearchService.SearchState state, HexPosition start, HexPosition lowerBounds)
		{
			byte[] charLengthsLocal = this.charLengths;
			byte[] lowerBytesLocal = this.lowerBytes;
			byte[] upperBytesLocal = this.upperBytes;
			HexPosition pos = start;
			state.SetPreviousPosition(pos);
			byte lowerBytesLocal2 = lowerBytesLocal[lowerBytesLocal.Length - 1];
			byte upperBytesLocal2 = upperBytesLocal[upperBytesLocal.Length - 1];
			int lowerBytesLocal3 = (int)((lowerBytesLocal.Length <= 1) ? 0 : lowerBytesLocal[lowerBytesLocal.Length - 2]);
			int upperBytesLocal3 = (int)((upperBytesLocal.Length <= 1) ? 0 : upperBytesLocal[upperBytesLocal.Length - 2]);
			bool lowerBytesLocalLengthIsAtLeast2 = lowerBytesLocal.Length >= 2;
			IL_5F:
			while (!(pos < lowerBounds))
			{
				int skip;
				HexPosition? beforePos;
				if (lowerBytesLocalLengthIsAtLeast2)
				{
					skip = 2;
					beforePos = state.PositionBefore2((int)lowerBytesLocal2, (int)upperBytesLocal2, lowerBytesLocal3, upperBytesLocal3, lowerBounds);
				}
				else
				{
					skip = 1;
					beforePos = state.PositionBefore1((int)lowerBytesLocal2, (int)upperBytesLocal2, lowerBounds);
				}
				if (beforePos == null)
				{
					return null;
				}
				pos = beforePos.Value + skip;
				state.SetPreviousPosition(pos);
				int i = charLengthsLocal.Length - 1;
				int bi = lowerBytesLocal.Length - 1;
				while (i >= 0)
				{
					int charByteLen = (int)charLengthsLocal[i];
					bool upperMatch = true;
					bool lowerMatch = true;
					int j = 0;
					while (j < charByteLen)
					{
						byte b = state.GetPreviousByte();
						upperMatch &= (b == upperBytesLocal[bi]);
						lowerMatch &= (b == lowerBytesLocal[bi]);
						j++;
						bi--;
					}
					if (!upperMatch && !lowerMatch)
					{
						pos -= 1;
						state.SetPreviousPosition(pos);
						goto IL_5F;
					}
					i--;
				}
				return new HexPosition?(pos - ((long)lowerBytesLocal.Length - 1L));
			}
			return null;
		}

		// Token: 0x04000AE5 RID: 2789
		private readonly byte[] lowerBytes;

		// Token: 0x04000AE6 RID: 2790
		private readonly byte[] upperBytes;

		// Token: 0x04000AE7 RID: 2791
		private readonly byte[] charLengths;

		// Token: 0x04000AE8 RID: 2792
		private readonly bool valid;

		// Token: 0x02000A2D RID: 2605
		private sealed class FindAllCoreEnumerable : IEnumerable<HexBufferSpan>, IEnumerable
		{
			// Token: 0x06004215 RID: 16917 RVA: 0x000F6F97 File Offset: 0x000F5197
			public FindAllCoreEnumerable(StringHexSearchService owner, HexBufferSpan searchRange, HexBufferPoint startingPosition, HexFindOptions options, CancellationToken cancellationToken)
			{
				this.owner = owner;
				this.searchRange = searchRange;
				this.startingPosition = startingPosition;
				this.options = options;
				this.cancellationToken = cancellationToken;
			}

			// Token: 0x06004216 RID: 16918 RVA: 0x000F6FC4 File Offset: 0x000F51C4
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06004217 RID: 16919 RVA: 0x000F6FCC File Offset: 0x000F51CC
			public IEnumerator<HexBufferSpan> GetEnumerator()
			{
				return new StringHexSearchService.FindAllCoreEnumerable.Enumerator(this);
			}

			// Token: 0x04001C69 RID: 7273
			private readonly StringHexSearchService owner;

			// Token: 0x04001C6A RID: 7274
			private HexBufferSpan searchRange;

			// Token: 0x04001C6B RID: 7275
			private HexBufferPoint startingPosition;

			// Token: 0x04001C6C RID: 7276
			private readonly HexFindOptions options;

			// Token: 0x04001C6D RID: 7277
			private CancellationToken cancellationToken;

			// Token: 0x02000C81 RID: 3201
			private sealed class Enumerator : IEnumerator<HexBufferSpan>, IEnumerator, IDisposable
			{
				// Token: 0x06004D17 RID: 19735 RVA: 0x001152C0 File Offset: 0x001134C0
				public Enumerator(StringHexSearchService.FindAllCoreEnumerable ownerEnumerable)
				{
					this.state = new StringHexSearchService.SearchState(ownerEnumerable.searchRange.Buffer, ownerEnumerable.cancellationToken);
					if ((ownerEnumerable.options & HexFindOptions.SearchReverse) != HexFindOptions.None)
					{
						this.realEnumerator = ownerEnumerable.owner.FindAllCoreReverse(this.state, ownerEnumerable.searchRange, ownerEnumerable.startingPosition, ownerEnumerable.options, ownerEnumerable.cancellationToken).GetEnumerator();
						return;
					}
					this.realEnumerator = ownerEnumerable.owner.FindAllCore(this.state, ownerEnumerable.searchRange, ownerEnumerable.startingPosition, ownerEnumerable.options, ownerEnumerable.cancellationToken).GetEnumerator();
				}

				// Token: 0x17001360 RID: 4960
				// (get) Token: 0x06004D18 RID: 19736 RVA: 0x00115362 File Offset: 0x00113562
				object IEnumerator.Current
				{
					get
					{
						return this.Current;
					}
				}

				// Token: 0x17001361 RID: 4961
				// (get) Token: 0x06004D19 RID: 19737 RVA: 0x0011536F File Offset: 0x0011356F
				public HexBufferSpan Current
				{
					get
					{
						return this.realEnumerator.Current;
					}
				}

				// Token: 0x06004D1A RID: 19738 RVA: 0x0011537C File Offset: 0x0011357C
				public bool MoveNext()
				{
					return this.realEnumerator.MoveNext();
				}

				// Token: 0x06004D1B RID: 19739 RVA: 0x00115389 File Offset: 0x00113589
				public void Dispose()
				{
					StringHexSearchService.SearchState searchState = this.state;
					if (searchState != null)
					{
						searchState.Dispose();
					}
					this.state = null;
					this.realEnumerator.Dispose();
				}

				// Token: 0x06004D1C RID: 19740 RVA: 0x001153AE File Offset: 0x001135AE
				public void Reset()
				{
					throw new NotSupportedException();
				}

				// Token: 0x04002448 RID: 9288
				private readonly IEnumerator<HexBufferSpan> realEnumerator;

				// Token: 0x04002449 RID: 9289
				private StringHexSearchService.SearchState state;
			}
		}

		// Token: 0x02000A2E RID: 2606
		private sealed class SearchState : HexSearchServiceImpl.SearchStateBase
		{
			// Token: 0x06004218 RID: 16920 RVA: 0x000F6FD4 File Offset: 0x000F51D4
			public SearchState(HexBuffer buffer, CancellationToken cancellationToken) : base(buffer, cancellationToken)
			{
			}

			// Token: 0x06004219 RID: 16921 RVA: 0x000F6FE0 File Offset: 0x000F51E0
			public HexPosition? PositionAfter1(int value1a, int value1b, HexPosition end)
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
					int index1a = Array.IndexOf<byte>(dataLocal, (byte)value1a, this.dataIndex, len);
					int index1b = Array.IndexOf<byte>(dataLocal, (byte)value1b, this.dataIndex, len);
					index = (int)Math.Min((uint)index1a, (uint)index1b);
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

			// Token: 0x0600421A RID: 16922 RVA: 0x000F70F4 File Offset: 0x000F52F4
			public HexPosition? PositionAfter2(int value1a, int value1b, int value2a, int value2b, HexPosition end)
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
					uint val = (uint)Array.IndexOf<byte>(dataLocal, (byte)value1a, this.dataIndex, len);
					int index1b = Array.IndexOf<byte>(dataLocal, (byte)value1b, this.dataIndex, len);
					index = (int)Math.Min(val, (uint)index1b);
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
							index = this.dataIndex;
						}
						if ((int)dataLocal[index] == value2a || (int)dataLocal[index] == value2b)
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

			// Token: 0x0600421B RID: 16923 RVA: 0x000F7270 File Offset: 0x000F5470
			public HexPosition? PositionBefore1(int value1a, int value1b, HexPosition lowerBounds)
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
					int index1a = Array.LastIndexOf<byte>(dataLocal, (byte)value1a, this.dataIndex, len);
					int index1b = Array.LastIndexOf<byte>(dataLocal, (byte)value1b, this.dataIndex, len);
					index = Math.Max(index1a, index1b);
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

			// Token: 0x0600421C RID: 16924 RVA: 0x000F7390 File Offset: 0x000F5590
			public HexPosition? PositionBefore2(int value1a, int value1b, int value2a, int value2b, HexPosition lowerBounds)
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
					int val = Array.LastIndexOf<byte>(dataLocal, (byte)value1a, this.dataIndex, len);
					int index1b = Array.LastIndexOf<byte>(dataLocal, (byte)value1b, this.dataIndex, len);
					index = Math.Max(val, index1b);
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
						if ((int)dataLocal[index] == value2a || (int)dataLocal[index] == value2b)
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
				Block_7:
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
