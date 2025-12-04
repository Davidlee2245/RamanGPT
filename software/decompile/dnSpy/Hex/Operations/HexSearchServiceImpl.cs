using System;
using System.Collections.Generic;
using System.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Operations;

namespace dnSpy.Hex.Operations
{
	// Token: 0x02000350 RID: 848
	internal abstract class HexSearchServiceImpl : HexSearchService
	{
		// Token: 0x06001DD1 RID: 7633 RVA: 0x00074BDE File Offset: 0x00072DDE
		protected IEnumerable<HexSpan> GetValidSpans(HexBuffer buffer, HexPosition start, HexPosition upperBounds)
		{
			HexPosition pos = start;
			bool fullSpan = true;
			while (pos < HexPosition.MaxEndPosition)
			{
				HexSpan? span = buffer.GetNextValidSpan(pos, upperBounds, fullSpan);
				if (span == null)
				{
					break;
				}
				HexPosition newStart = HexPosition.Max(pos, span.Value.Start);
				HexPosition newEnd = HexPosition.Min(upperBounds, span.Value.End);
				if (newStart < newEnd)
				{
					yield return HexSpan.FromBounds(newStart, newEnd);
				}
				pos = span.Value.End;
				fullSpan = false;
				span = null;
			}
			yield break;
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x00074BFC File Offset: 0x00072DFC
		protected IEnumerable<HexSpan> GetValidSpansReverse(HexBuffer buffer, HexPosition start, HexPosition lowerBounds)
		{
			HexPosition pos = start;
			bool fullSpan = true;
			for (;;)
			{
				HexSpan? span = buffer.GetPreviousValidSpan(pos, lowerBounds, fullSpan);
				if (span == null)
				{
					break;
				}
				HexPosition newStart = HexPosition.Max(lowerBounds, span.Value.Start);
				HexPosition newEnd = HexPosition.Min(pos + 1, span.Value.End);
				if (newStart < newEnd)
				{
					yield return HexSpan.FromBounds(newStart, newEnd);
				}
				if (span.Value.Start == 0)
				{
					break;
				}
				pos = span.Value.Start - 1;
				fullSpan = false;
				span = null;
			}
			yield break;
		}

		// Token: 0x02000A2A RID: 2602
		protected abstract class SearchStateBase : IDisposable
		{
			// Token: 0x060041FD RID: 16893 RVA: 0x000F69AA File Offset: 0x000F4BAA
			protected SearchStateBase(HexBuffer buffer, CancellationToken cancellationToken)
			{
				this.Buffer = buffer;
				this.Data = HexSearchServiceImpl.SearchStateBase.Cache.GetBuffer();
				this.CancellationToken = cancellationToken;
			}

			// Token: 0x060041FE RID: 16894 RVA: 0x000F69CC File Offset: 0x000F4BCC
			public void SetPosition(HexPosition position)
			{
				if (this.dataPosition <= position && position <= this.dataPosition + this.dataLength)
				{
					this.dataIndex = (int)(position - this.dataPosition).ToUInt64();
					return;
				}
				this.dataPosition = position;
				this.dataIndex = 0;
				this.dataLength = 0;
			}

			// Token: 0x060041FF RID: 16895 RVA: 0x000F6A38 File Offset: 0x000F4C38
			public void SetPreviousPosition(HexPosition position)
			{
				if (this.dataPosition <= position && position < this.dataPosition + this.dataLength)
				{
					this.dataIndex = (int)(position - this.dataPosition).ToUInt64();
					return;
				}
				this.dataPosition = position + 1;
				this.dataIndex = -1;
				this.dataLength = 0;
			}

			// Token: 0x06004200 RID: 16896 RVA: 0x000F6AB0 File Offset: 0x000F4CB0
			public byte GetNextByte()
			{
				if (this.dataIndex >= this.dataLength)
				{
					this.FillNextData();
				}
				byte[] data = this.Data;
				int num = this.dataIndex;
				this.dataIndex = num + 1;
				return data[num];
			}

			// Token: 0x06004201 RID: 16897 RVA: 0x000F6AEC File Offset: 0x000F4CEC
			public byte GetPreviousByte()
			{
				if (this.dataIndex < 0)
				{
					this.FillPreviousData();
				}
				byte[] data = this.Data;
				int num = this.dataIndex;
				this.dataIndex = num - 1;
				return data[num];
			}

			// Token: 0x06004202 RID: 16898 RVA: 0x000F6B20 File Offset: 0x000F4D20
			protected void FillPreviousData()
			{
				this.CancellationToken.ThrowIfCancellationRequested();
				this.dataLength = (int)HexPosition.Min(this.dataPosition, this.Data.Length).ToUInt64();
				this.dataPosition -= this.dataLength;
				this.dataIndex = this.dataLength - 1;
				this.Buffer.ReadBytes(this.dataPosition, this.Data, 0L, (long)this.dataLength);
			}

			// Token: 0x06004203 RID: 16899 RVA: 0x000F6BAC File Offset: 0x000F4DAC
			protected void FillNextData()
			{
				this.CancellationToken.ThrowIfCancellationRequested();
				this.dataPosition += this.dataLength;
				this.dataLength = (int)HexPosition.Min(HexPosition.MaxEndPosition - this.dataPosition, this.Data.Length).ToUInt64();
				this.dataIndex = 0;
				this.Buffer.ReadBytes(this.dataPosition, this.Data, 0L, (long)this.dataLength);
			}

			// Token: 0x06004204 RID: 16900 RVA: 0x000F6C38 File Offset: 0x000F4E38
			public void Dispose()
			{
				HexSearchServiceImpl.SearchStateBase.Cache.ReturnBuffer(ref this.Data);
			}

			// Token: 0x04001C4F RID: 7247
			public readonly HexBuffer Buffer;

			// Token: 0x04001C50 RID: 7248
			protected byte[] Data;

			// Token: 0x04001C51 RID: 7249
			public CancellationToken CancellationToken;

			// Token: 0x04001C52 RID: 7250
			protected int dataIndex;

			// Token: 0x04001C53 RID: 7251
			protected int dataLength;

			// Token: 0x04001C54 RID: 7252
			protected HexPosition dataPosition;

			// Token: 0x02000C80 RID: 3200
			private static class Cache
			{
				// Token: 0x06004D15 RID: 19733 RVA: 0x0011526D File Offset: 0x0011346D
				public static byte[] GetBuffer()
				{
					WeakReference weakReference = Interlocked.Exchange<WeakReference>(ref HexSearchServiceImpl.SearchStateBase.Cache.weakBuffer, null);
					return (((weakReference != null) ? weakReference.Target : null) as byte[]) ?? new byte[4096];
				}

				// Token: 0x06004D16 RID: 19734 RVA: 0x0011529C File Offset: 0x0011349C
				public static void ReturnBuffer(ref byte[] buffer)
				{
					byte[] tmp = buffer;
					if (tmp != null)
					{
						buffer = null;
						HexSearchServiceImpl.SearchStateBase.Cache.weakBuffer = new WeakReference(tmp);
					}
				}

				// Token: 0x04002446 RID: 9286
				private const int BUFFER_LENGTH = 4096;

				// Token: 0x04002447 RID: 9287
				private static WeakReference weakBuffer;
			}
		}
	}
}
