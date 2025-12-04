using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003B1 RID: 945
	internal sealed class PeDosHeaderDataImpl : PeDosHeaderData
	{
		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x0600201B RID: 8219 RVA: 0x0007E21C File Offset: 0x0007C41C
		public override StructField<UInt16Data> Magic { get; }

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x0600201C RID: 8220 RVA: 0x0007E224 File Offset: 0x0007C424
		public override StructField<UInt16Data> Cblp { get; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x0600201D RID: 8221 RVA: 0x0007E22C File Offset: 0x0007C42C
		public override StructField<UInt16Data> Cp { get; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x0600201E RID: 8222 RVA: 0x0007E234 File Offset: 0x0007C434
		public override StructField<UInt16Data> Crlc { get; }

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x0600201F RID: 8223 RVA: 0x0007E23C File Offset: 0x0007C43C
		public override StructField<UInt16Data> Cparhdr { get; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06002020 RID: 8224 RVA: 0x0007E244 File Offset: 0x0007C444
		public override StructField<UInt16Data> Minalloc { get; }

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06002021 RID: 8225 RVA: 0x0007E24C File Offset: 0x0007C44C
		public override StructField<UInt16Data> Maxalloc { get; }

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06002022 RID: 8226 RVA: 0x0007E254 File Offset: 0x0007C454
		public override StructField<UInt16Data> Ss { get; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06002023 RID: 8227 RVA: 0x0007E25C File Offset: 0x0007C45C
		public override StructField<UInt16Data> Sp { get; }

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06002024 RID: 8228 RVA: 0x0007E264 File Offset: 0x0007C464
		public override StructField<UInt16Data> Csum { get; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06002025 RID: 8229 RVA: 0x0007E26C File Offset: 0x0007C46C
		public override StructField<UInt16Data> Ip { get; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06002026 RID: 8230 RVA: 0x0007E274 File Offset: 0x0007C474
		public override StructField<UInt16Data> Cs { get; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06002027 RID: 8231 RVA: 0x0007E27C File Offset: 0x0007C47C
		public override StructField<UInt16Data> Lfarlc { get; }

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06002028 RID: 8232 RVA: 0x0007E284 File Offset: 0x0007C484
		public override StructField<UInt16Data> Ovno { get; }

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06002029 RID: 8233 RVA: 0x0007E28C File Offset: 0x0007C48C
		public override StructField<ArrayData<UInt16Data>> Res { get; }

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x0600202A RID: 8234 RVA: 0x0007E294 File Offset: 0x0007C494
		public override StructField<UInt16Data> Oemid { get; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600202B RID: 8235 RVA: 0x0007E29C File Offset: 0x0007C49C
		public override StructField<UInt16Data> Oeminfo { get; }

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x0600202C RID: 8236 RVA: 0x0007E2A4 File Offset: 0x0007C4A4
		public override StructField<ArrayData<UInt16Data>> Res2 { get; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x0600202D RID: 8237 RVA: 0x0007E2AC File Offset: 0x0007C4AC
		public override StructField<FileOffsetData> Lfanew { get; }

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x0600202E RID: 8238 RVA: 0x0007E2B4 File Offset: 0x0007C4B4
		protected override BufferField[] Fields { get; }

		// Token: 0x0600202F RID: 8239 RVA: 0x0007E2BC File Offset: 0x0007C4BC
		private PeDosHeaderDataImpl(HexBufferSpan span) : base(span)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.Magic = new StructField<UInt16Data>("e_magic", new UInt16Data(buffer, pos + 0));
			this.Cblp = new StructField<UInt16Data>("e_cblp", new UInt16Data(buffer, pos + 2));
			this.Cp = new StructField<UInt16Data>("e_cp", new UInt16Data(buffer, pos + 4));
			this.Crlc = new StructField<UInt16Data>("e_crlc", new UInt16Data(buffer, pos + 6));
			this.Cparhdr = new StructField<UInt16Data>("e_cparhdr", new UInt16Data(buffer, pos + 8));
			this.Minalloc = new StructField<UInt16Data>("e_minalloc", new UInt16Data(buffer, pos + 10));
			this.Maxalloc = new StructField<UInt16Data>("e_maxalloc", new UInt16Data(buffer, pos + 12));
			this.Ss = new StructField<UInt16Data>("e_ss", new UInt16Data(buffer, pos + 14));
			this.Sp = new StructField<UInt16Data>("e_sp", new UInt16Data(buffer, pos + 16));
			this.Csum = new StructField<UInt16Data>("e_csum", new UInt16Data(buffer, pos + 18));
			this.Ip = new StructField<UInt16Data>("e_ip", new UInt16Data(buffer, pos + 20));
			this.Cs = new StructField<UInt16Data>("e_cs", new UInt16Data(buffer, pos + 22));
			this.Lfarlc = new StructField<UInt16Data>("e_lfarlc", new UInt16Data(buffer, pos + 24));
			this.Ovno = new StructField<UInt16Data>("e_ovno", new UInt16Data(buffer, pos + 26));
			this.Res = new StructField<ArrayData<UInt16Data>>("e_res", ArrayData.CreateUInt16Array(buffer, pos + 28, 4, null));
			this.Oemid = new StructField<UInt16Data>("e_oemid", new UInt16Data(buffer, pos + 36));
			this.Oeminfo = new StructField<UInt16Data>("e_oeminfo", new UInt16Data(buffer, pos + 38));
			this.Res2 = new StructField<ArrayData<UInt16Data>>("e_res2", ArrayData.CreateUInt16Array(buffer, pos + 40, 10, null));
			this.Lfanew = new StructField<FileOffsetData>("e_lfanew", new FileOffsetData(buffer, pos + 60));
			BufferField[] array = new StructField[]
			{
				this.Magic,
				this.Cblp,
				this.Cp,
				this.Crlc,
				this.Cparhdr,
				this.Minalloc,
				this.Maxalloc,
				this.Ss,
				this.Sp,
				this.Csum,
				this.Ip,
				this.Cs,
				this.Lfarlc,
				this.Ovno,
				this.Res,
				this.Oemid,
				this.Oeminfo,
				this.Res2,
				this.Lfanew
			};
			this.Fields = array;
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x0007E648 File Offset: 0x0007C848
		public static PeDosHeaderData TryCreate(HexBufferFile file, HexPosition position)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (!file.Span.Contains(position) || !file.Span.Contains(position + 64 - 1))
			{
				return null;
			}
			if (file.Buffer.ReadUInt16(position) != 23117)
			{
				return null;
			}
			return new PeDosHeaderDataImpl(new HexBufferSpan(file.Buffer, new HexSpan(position, 64UL)));
		}
	}
}
