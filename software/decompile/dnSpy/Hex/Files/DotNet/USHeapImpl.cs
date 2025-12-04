using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003FD RID: 1021
	internal sealed class USHeapImpl : USHeap, IDotNetHeap
	{
		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06002255 RID: 8789 RVA: 0x0008CAD4 File Offset: 0x0008ACD4
		public override DotNetMetadataHeaders Metadata
		{
			get
			{
				return this.metadata;
			}
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x0008CADC File Offset: 0x0008ACDC
		public USHeapImpl(HexBufferSpan span) : base(span)
		{
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x0008CAE8 File Offset: 0x0008ACE8
		public override ComplexData GetStructure(HexPosition position)
		{
			USString? info = this.GetStringInfo(position);
			if (info != null)
			{
				return new USHeapRecordData(base.Span.Buffer, info.Value.LengthSpan, info.Value.StringSpan, info.Value.TerminalByteSpan, this);
			}
			return null;
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x0008CB4C File Offset: 0x0008AD4C
		private USString? GetStringInfo(HexPosition position)
		{
			if (!base.Span.Contains(position))
			{
				return null;
			}
			int index = this.GetIndex(position);
			if (index < 0)
			{
				return null;
			}
			return new USString?(this.usStringInfos[index]);
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x0008CB9B File Offset: 0x0008AD9B
		private void Initialize()
		{
			if (this.usStringInfos != null)
			{
				return;
			}
			this.usStringInfos = this.CreateUSStringInfos();
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x0008CBB4 File Offset: 0x0008ADB4
		private USString[] CreateUSStringInfos()
		{
			List<USString> list = new List<USString>();
			HexPosition pos = base.Span.Span.Start;
			HexPosition end = base.Span.Span.End;
			HexBuffer buffer = base.Span.Buffer;
			while (pos < end)
			{
				HexPosition start = pos;
				int len = base.ReadCompressedUInt32(ref pos) ?? -1;
				if (len < 0)
				{
					pos = ++pos;
				}
				else if (pos + len > end)
				{
					pos = ++pos;
				}
				else
				{
					int byteLen = len & -2;
					HexSpan stringSpan = new HexSpan(pos, (ulong)((long)byteLen));
					HexSpan terminalSpan = HexSpan.FromBounds(stringSpan.End, pos + len);
					list.Add(new USString(HexSpan.FromBounds(start, pos), stringSpan, terminalSpan));
					pos = terminalSpan.End;
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x0008CCB8 File Offset: 0x0008AEB8
		private int GetIndex(HexPosition position)
		{
			USString[] array = this.usStringInfos;
			if (array == null)
			{
				this.Initialize();
				array = this.usStringInfos;
			}
			int lo = 0;
			int hi = array.Length - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				HexSpan span = array[index].FullSpan;
				if (position < span.Start)
				{
					hi = index - 1;
				}
				else
				{
					if (!(position >= span.End))
					{
						return index;
					}
					lo = index + 1;
				}
			}
			return -1;
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x0008CD2B File Offset: 0x0008AF2B
		void IDotNetHeap.SetMetadata(DotNetMetadataHeaders metadata)
		{
			this.metadata = metadata;
		}

		// Token: 0x04000D57 RID: 3415
		private DotNetMetadataHeaders metadata;

		// Token: 0x04000D58 RID: 3416
		private USString[] usStringInfos;
	}
}
