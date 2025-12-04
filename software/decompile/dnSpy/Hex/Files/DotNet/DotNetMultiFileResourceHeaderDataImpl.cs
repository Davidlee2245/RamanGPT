using System;
using System.Collections.Generic;
using System.Text;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003C7 RID: 967
	internal sealed class DotNetMultiFileResourceHeaderDataImpl : DotNetMultiFileResourceHeaderData
	{
		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x00084C4E File Offset: 0x00082E4E
		public override StructField<UInt32Data> MagicNum { get; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06002139 RID: 8505 RVA: 0x00084C56 File Offset: 0x00082E56
		public override StructField<UInt32Data> ResMgrHeaderVersion { get; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x00084C5E File Offset: 0x00082E5E
		public override StructField<UInt32Data> HeaderSize { get; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x0600213B RID: 8507 RVA: 0x00084C66 File Offset: 0x00082E66
		public override StructField<VirtualArrayData<ByteData>> UnknownHeader { get; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x00084C6E File Offset: 0x00082E6E
		public override StructField<Bit7EncodedStringData> ReaderType { get; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x0600213D RID: 8509 RVA: 0x00084C76 File Offset: 0x00082E76
		public override StructField<Bit7EncodedStringData> ResourceSetType { get; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x0600213E RID: 8510 RVA: 0x00084C7E File Offset: 0x00082E7E
		public override StructField<UInt32Data> Version { get; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x0600213F RID: 8511 RVA: 0x00084C86 File Offset: 0x00082E86
		public override StructField<UInt32Data> NumResources { get; }

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x00084C8E File Offset: 0x00082E8E
		public override StructField<UInt32Data> NumTypes { get; }

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06002141 RID: 8513 RVA: 0x00084C96 File Offset: 0x00082E96
		public override StructField<VariableLengthArrayData<Bit7EncodedStringData>> TypeNames { get; }

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x00084C9E File Offset: 0x00082E9E
		public override StructField<ArrayData<ByteData>> Alignment8 { get; }

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06002143 RID: 8515 RVA: 0x00084CA6 File Offset: 0x00082EA6
		public override StructField<VirtualArrayData<UInt32Data>> NameHashes { get; }

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x00084CAE File Offset: 0x00082EAE
		public override StructField<VirtualArrayData<UInt32Data>> NamePositions { get; }

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06002145 RID: 8517 RVA: 0x00084CB6 File Offset: 0x00082EB6
		public override StructField<FileOffsetData> DataSectionOffset { get; }

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x00084CBE File Offset: 0x00082EBE
		protected override BufferField[] Fields { get; }

		// Token: 0x06002147 RID: 8519 RVA: 0x00084CC8 File Offset: 0x00082EC8
		public DotNetMultiFileResourceHeaderDataImpl(HexBufferSpan span, Bit7String? resourceTypeSpan, Bit7String? resourceSetTypeSpan, HexPosition versionPosition, HexSpan paddingSpan, Bit7String[] typeNames, int numResources) : base(span)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.MagicNum = new StructField<UInt32Data>("MagicNum", new UInt32Data(buffer, pos));
			this.ResMgrHeaderVersion = new StructField<UInt32Data>("ResMgrHeaderVersion", new UInt32Data(buffer, pos + 4));
			this.HeaderSize = new StructField<UInt32Data>("HeaderSize", new UInt32Data(buffer, pos + 8));
			if (resourceTypeSpan == null)
			{
				if (resourceSetTypeSpan != null)
				{
					throw new ArgumentException();
				}
				this.UnknownHeader = new StructField<VirtualArrayData<ByteData>>("Header", ArrayData.CreateVirtualByteArray(new HexBufferSpan(buffer, HexSpan.FromBounds(pos + 12, versionPosition)), null));
			}
			else
			{
				if (resourceSetTypeSpan == null)
				{
					throw new ArgumentNullException("resourceSetTypeSpan");
				}
				this.ReaderType = new StructField<Bit7EncodedStringData>("ReaderType", new Bit7EncodedStringData(buffer, resourceTypeSpan.Value.LengthSpan, resourceTypeSpan.Value.StringSpan, Encoding.UTF8));
				this.ResourceSetType = new StructField<Bit7EncodedStringData>("ResourceSetType", new Bit7EncodedStringData(buffer, resourceSetTypeSpan.Value.LengthSpan, resourceSetTypeSpan.Value.StringSpan, Encoding.UTF8));
			}
			this.Version = new StructField<UInt32Data>("Version", new UInt32Data(buffer, versionPosition));
			this.NumResources = new StructField<UInt32Data>("NumResources", new UInt32Data(buffer, versionPosition + 4));
			this.NumTypes = new StructField<UInt32Data>("NumTypes", new UInt32Data(buffer, versionPosition + 8));
			pos = versionPosition + 12;
			ArrayField<Bit7EncodedStringData>[] fields = new ArrayField<Bit7EncodedStringData>[typeNames.Length];
			HexPosition currPos = pos;
			for (int i = 0; i < fields.Length; i++)
			{
				Bit7String info = typeNames[i];
				ArrayField<Bit7EncodedStringData> field = new ArrayField<Bit7EncodedStringData>(new Bit7EncodedStringData(buffer, info.LengthSpan, info.StringSpan, Encoding.UTF8), (uint)i);
				fields[i] = field;
				currPos = field.Data.Span.End;
			}
			this.TypeNames = new StructField<VariableLengthArrayData<Bit7EncodedStringData>>("TypeNames", new VariableLengthArrayData<Bit7EncodedStringData>(string.Empty, new HexBufferSpan(buffer, HexSpan.FromBounds(pos, currPos)), fields));
			this.Alignment8 = new StructField<ArrayData<ByteData>>("Padding", ArrayData.CreateByteArray(buffer, paddingSpan.Start, (int)paddingSpan.Length.ToUInt64(), null));
			pos = paddingSpan.End;
			this.NameHashes = new StructField<VirtualArrayData<UInt32Data>>("NameHashes", ArrayData.CreateVirtualUInt32Array(new HexBufferSpan(buffer, new HexSpan(pos, (ulong)((long)numResources * 4L))), null));
			pos += (ulong)((long)numResources * 4L);
			this.NamePositions = new StructField<VirtualArrayData<UInt32Data>>("NamePositions", ArrayData.CreateVirtualUInt32Array(new HexBufferSpan(buffer, new HexSpan(pos, (ulong)((long)numResources * 4L))), null));
			pos += (ulong)((long)numResources * 4L);
			this.DataSectionOffset = new StructField<FileOffsetData>("DataSectionOffset", new FileOffsetData(buffer, pos));
			pos += 4;
			if (pos != span.Span.End)
			{
				throw new ArgumentOutOfRangeException("span");
			}
			List<BufferField> list = new List<BufferField>(13);
			list.Add(this.MagicNum);
			list.Add(this.ResMgrHeaderVersion);
			list.Add(this.HeaderSize);
			if (this.UnknownHeader != null)
			{
				list.Add(this.UnknownHeader);
			}
			if (this.ReaderType != null)
			{
				list.Add(this.ReaderType);
			}
			if (this.ResourceSetType != null)
			{
				list.Add(this.ResourceSetType);
			}
			list.Add(this.Version);
			list.Add(this.NumResources);
			list.Add(this.NumTypes);
			list.Add(this.TypeNames);
			list.Add(this.Alignment8);
			list.Add(this.NameHashes);
			list.Add(this.NamePositions);
			list.Add(this.DataSectionOffset);
			this.Fields = list.ToArray();
		}
	}
}
