using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003C6 RID: 966
	internal sealed class DotNetMethodProviderImpl : DotNetMethodProvider
	{
		// Token: 0x06002130 RID: 8496 RVA: 0x000847AC File Offset: 0x000829AC
		public DotNetMethodProviderImpl(HexBufferFile file, PeHeaders peHeaders, TablesHeap tablesHeap) : base(file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (peHeaders == null)
			{
				throw new ArgumentNullException("peHeaders");
			}
			this.peHeaders = peHeaders;
			this.methodBodyRvas = this.CreateMethodBodyRvas((tablesHeap != null) ? tablesHeap.MDTables[6] : null);
			this.methodBodiesSpan = this.GetMethodBodiesSpan(this.methodBodyRvas);
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x00084814 File Offset: 0x00082A14
		private HexSpan GetMethodBodiesSpan(DotNetMethodProviderImpl.MethodBodyRvaAndRid[] methodBodyRvas)
		{
			if (methodBodyRvas.Length == 0)
			{
				return default(HexSpan);
			}
			int index = methodBodyRvas.Length - 1;
			DotNetMethodProviderImpl.MethodBodyRvaAndRid last = methodBodyRvas[index];
			MethodBodyInfo info = this.ParseMethodBody(index + 1, new uint[]
			{
				last.Rid
			}, this.peHeaders.RvaToBufferPosition(last.Rva));
			return HexSpan.FromBounds(this.peHeaders.RvaToBufferPosition(methodBodyRvas[0].Rva), info.Span.End);
		}

		// Token: 0x06002132 RID: 8498 RVA: 0x00084894 File Offset: 0x00082A94
		private DotNetMethodProviderImpl.MethodBodyRvaAndRid[] CreateMethodBodyRvas(MDTable methodTable)
		{
			if (methodTable == null)
			{
				return Array.Empty<DotNetMethodProviderImpl.MethodBodyRvaAndRid>();
			}
			List<DotNetMethodProviderImpl.MethodBodyRvaAndRid> list = new List<DotNetMethodProviderImpl.MethodBodyRvaAndRid>((int)methodTable.Rows);
			HexPosition recordPos = methodTable.Span.Start;
			HexBuffer buffer = base.File.Buffer;
			uint rid = 1U;
			while (rid <= methodTable.Rows)
			{
				uint rva = buffer.ReadUInt32(recordPos);
				if (rva != 0U && (buffer.ReadUInt16(recordPos + 4) & 3) == 0)
				{
					list.Add(new DotNetMethodProviderImpl.MethodBodyRvaAndRid(rva, rid));
				}
				rid += 1U;
				recordPos += methodTable.RowSize;
			}
			list.Sort(DotNetMethodProviderImpl.MethodBodyPositionAndRidComparer.Instance);
			return list.ToArray();
		}

		// Token: 0x06002133 RID: 8499 RVA: 0x0008493C File Offset: 0x00082B3C
		private MethodBodyInfo ParseMethodBody(int nextMethodIndex, IList<uint> tokens, HexPosition methodBodyPosition)
		{
			uint maxMethodBodyEndRva;
			HexPosition endPos;
			if (nextMethodIndex >= this.methodBodyRvas.Length)
			{
				maxMethodBodyEndRva = (uint)Math.Min((ulong)-1, (ulong)this.methodBodyRvas[this.methodBodyRvas.Length - 1].Rva + 1UL);
				endPos = base.File.Span.End;
			}
			else
			{
				maxMethodBodyEndRva = this.methodBodyRvas[nextMethodIndex].Rva;
				endPos = HexPosition.Min(base.File.Span.End, this.peHeaders.RvaToBufferPosition(maxMethodBodyEndRva));
			}
			if (endPos < methodBodyPosition)
			{
				endPos = methodBodyPosition;
			}
			MethodBodyInfo? info = new MethodBodyReader(base.File, tokens, methodBodyPosition, endPos).Read();
			if (info != null)
			{
				return info.Value;
			}
			endPos = HexPosition.Min(base.File.Span.End, this.peHeaders.RvaToBufferPosition(maxMethodBodyEndRva));
			if (endPos < methodBodyPosition)
			{
				endPos = methodBodyPosition;
			}
			return new MethodBodyInfo(tokens, HexSpan.FromBounds(methodBodyPosition, endPos), HexSpan.FromBounds(endPos, endPos), default(HexSpan), MethodBodyInfoFlags.Invalid);
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x00084A46 File Offset: 0x00082C46
		public override bool IsMethodPosition(HexPosition position)
		{
			return this.methodBodiesSpan.Contains(position);
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x00084A54 File Offset: 0x00082C54
		public override DotNetMethodBody GetMethodBody(HexPosition position)
		{
			if (!this.IsMethodPosition(position))
			{
				return null;
			}
			int index = this.GetStartIndex(position);
			if (index < 0)
			{
				return null;
			}
			DotNetMethodProviderImpl.MethodBodyRvaAndRid info = this.methodBodyRvas[index];
			List<uint> tokens = new List<uint>();
			tokens.Add(100663296U + info.Rid);
			index++;
			while (index < this.methodBodyRvas.Length && this.methodBodyRvas[index].Rva == info.Rva)
			{
				tokens.Add(100663296U + this.methodBodyRvas[index++].Rid);
			}
			MethodBodyInfo methodInfo = this.ParseMethodBody(index, tokens, this.peHeaders.RvaToBufferPosition(info.Rva));
			if (!methodInfo.Span.Contains(position))
			{
				return null;
			}
			HexBufferSpan methodSpan = new HexBufferSpan(base.File.Buffer, methodInfo.Span);
			ReadOnlyCollection<uint> roTokens = new ReadOnlyCollection<uint>(tokens);
			if (methodInfo.IsInvalid)
			{
				return new InvalidMethodBodyImpl(this, methodSpan, roTokens);
			}
			if (methodInfo.HeaderSpan.Length == 1)
			{
				return new TinyMethodBodyImpl(this, methodSpan, roTokens);
			}
			return new FatMethodBodyImpl(this, methodSpan, roTokens, methodInfo.InstructionsSpan, methodInfo.ExceptionsSpan, !methodInfo.IsSmallExceptionClauses);
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x00084B9C File Offset: 0x00082D9C
		private int GetStartIndex(HexPosition position)
		{
			int index = this.GetStartIndexCore(this.peHeaders.BufferPositionToRva(position));
			while (index > 0 && this.methodBodyRvas[index - 1].Rva == this.methodBodyRvas[index].Rva)
			{
				index--;
			}
			return index;
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x00084BF0 File Offset: 0x00082DF0
		private int GetStartIndexCore(uint rva)
		{
			DotNetMethodProviderImpl.MethodBodyRvaAndRid[] array = this.methodBodyRvas;
			int lo = 0;
			int hi = array.Length - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				ref DotNetMethodProviderImpl.MethodBodyRvaAndRid info = ref array[index];
				if (rva < info.Rva)
				{
					hi = index - 1;
				}
				else
				{
					if (rva <= info.Rva)
					{
						return index;
					}
					lo = index + 1;
				}
			}
			if (lo > array.Length)
			{
				return -1;
			}
			return lo - 1;
		}

		// Token: 0x04000C9F RID: 3231
		private readonly PeHeaders peHeaders;

		// Token: 0x04000CA0 RID: 3232
		private readonly DotNetMethodProviderImpl.MethodBodyRvaAndRid[] methodBodyRvas;

		// Token: 0x04000CA1 RID: 3233
		private readonly HexSpan methodBodiesSpan;

		// Token: 0x02000A5E RID: 2654
		private readonly struct MethodBodyRvaAndRid
		{
			// Token: 0x17001189 RID: 4489
			// (get) Token: 0x0600430D RID: 17165 RVA: 0x000FA4B3 File Offset: 0x000F86B3
			public uint Rva { get; }

			// Token: 0x1700118A RID: 4490
			// (get) Token: 0x0600430E RID: 17166 RVA: 0x000FA4BB File Offset: 0x000F86BB
			public uint Rid { get; }

			// Token: 0x0600430F RID: 17167 RVA: 0x000FA4C3 File Offset: 0x000F86C3
			public MethodBodyRvaAndRid(uint rva, uint rid)
			{
				this.Rva = rva;
				this.Rid = rid;
			}
		}

		// Token: 0x02000A5F RID: 2655
		private sealed class MethodBodyPositionAndRidComparer : IComparer<DotNetMethodProviderImpl.MethodBodyRvaAndRid>
		{
			// Token: 0x06004310 RID: 17168 RVA: 0x000FA4D4 File Offset: 0x000F86D4
			public int Compare([AllowNull] DotNetMethodProviderImpl.MethodBodyRvaAndRid x, [AllowNull] DotNetMethodProviderImpl.MethodBodyRvaAndRid y)
			{
				int c = x.Rva.CompareTo(y.Rva);
				if (c != 0)
				{
					return c;
				}
				return (int)(x.Rid - y.Rid);
			}

			// Token: 0x04001D42 RID: 7490
			public static readonly DotNetMethodProviderImpl.MethodBodyPositionAndRidComparer Instance = new DotNetMethodProviderImpl.MethodBodyPositionAndRidComparer();
		}
	}
}
