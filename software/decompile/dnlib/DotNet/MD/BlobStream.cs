using System;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000258 RID: 600
	public sealed class BlobStream : HeapStream
	{
		// Token: 0x06001D40 RID: 7488 RVA: 0x000591F2 File Offset: 0x000573F2
		public BlobStream()
		{
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x000591FA File Offset: 0x000573FA
		public BlobStream(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader) : base(mdReaderFactory, metadataBaseOffset, streamHeader)
		{
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x00059208 File Offset: 0x00057408
		public byte[] Read(uint offset)
		{
			if (offset == 0U)
			{
				return Array2.Empty<byte>();
			}
			DataReader dataReader;
			if (!this.TryCreateReader(offset, out dataReader))
			{
				return null;
			}
			return dataReader.ToArray();
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x00059232 File Offset: 0x00057432
		public byte[] ReadNoNull(uint offset)
		{
			return this.Read(offset) ?? Array2.Empty<byte>();
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x00059244 File Offset: 0x00057444
		public DataReader CreateReader(uint offset)
		{
			DataReader result;
			this.TryCreateReader(offset, out result);
			return result;
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x0005925C File Offset: 0x0005745C
		public bool TryCreateReader(uint offset, out DataReader reader)
		{
			reader = this.dataReader;
			if (!base.IsValidOffset(offset))
			{
				return false;
			}
			reader.Position = offset;
			uint length;
			if (!reader.TryReadCompressedUInt32(out length))
			{
				return false;
			}
			if (!reader.CanRead(length))
			{
				return false;
			}
			reader = reader.Slice(reader.Position, length);
			return true;
		}
	}
}
