using System;
using System.Text;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003CB RID: 971
	internal sealed class DotNetStorageStreamImpl : DotNetStorageStream
	{
		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x000862D1 File Offset: 0x000844D1
		public override StructField<UInt32Data> Offset { get; }

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x000862D9 File Offset: 0x000844D9
		public override StructField<UInt32Data> Size { get; }

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x000862E1 File Offset: 0x000844E1
		public override StructField<StringData> StreamName { get; }

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x000862E9 File Offset: 0x000844E9
		protected override BufferField[] Fields { get; }

		// Token: 0x06002166 RID: 8550 RVA: 0x000862F4 File Offset: 0x000844F4
		public DotNetStorageStreamImpl(HexBufferSpan span) : base(span)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.Offset = new StructField<UInt32Data>("iOffset", new UInt32Data(buffer, pos));
			this.Size = new StructField<UInt32Data>("iSize", new UInt32Data(buffer, pos + 4));
			this.StreamName = new StructField<StringData>("rcName", new StringData(buffer, pos + 8, (int)(span.Length.ToUInt64() - 8UL), Encoding.ASCII));
			this.Fields = new BufferField[]
			{
				this.Offset,
				this.Size,
				this.StreamName
			};
		}
	}
}
