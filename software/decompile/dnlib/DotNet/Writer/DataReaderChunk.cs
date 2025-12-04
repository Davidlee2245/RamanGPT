using System;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200016B RID: 363
	public class DataReaderChunk : IChunk
	{
		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x00034EA3 File Offset: 0x000330A3
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x00034EAB File Offset: 0x000330AB
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00034EB3 File Offset: 0x000330B3
		public DataReaderChunk(DataReader data) : this(ref data)
		{
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x00034EBD File Offset: 0x000330BD
		public DataReaderChunk(DataReader data, uint virtualSize) : this(ref data, virtualSize)
		{
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x00034EC8 File Offset: 0x000330C8
		internal DataReaderChunk(ref DataReader data) : this(ref data, data.Length)
		{
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x00034ED7 File Offset: 0x000330D7
		internal DataReaderChunk(ref DataReader data, uint virtualSize)
		{
			this.data = data;
			this.virtualSize = virtualSize;
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x00034EF2 File Offset: 0x000330F2
		public DataReader CreateReader()
		{
			return this.data;
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x00034EFA File Offset: 0x000330FA
		public void SetData(DataReader newData)
		{
			if (this.setOffsetCalled && newData.Length != this.data.Length)
			{
				throw new InvalidOperationException("New data must be the same size as the old data after SetOffset() has been called");
			}
			this.data = newData;
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x00034F2A File Offset: 0x0003312A
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
			this.setOffsetCalled = true;
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x00034F41 File Offset: 0x00033141
		public uint GetFileLength()
		{
			return this.data.Length;
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00034F4E File Offset: 0x0003314E
		public uint GetVirtualSize()
		{
			return this.virtualSize;
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x00034F56 File Offset: 0x00033156
		public void WriteTo(DataWriter writer)
		{
			this.data.Position = 0U;
			this.data.CopyTo(writer);
		}

		// Token: 0x040005FC RID: 1532
		private FileOffset offset;

		// Token: 0x040005FD RID: 1533
		private RVA rva;

		// Token: 0x040005FE RID: 1534
		private DataReader data;

		// Token: 0x040005FF RID: 1535
		private readonly uint virtualSize;

		// Token: 0x04000600 RID: 1536
		private bool setOffsetCalled;
	}
}
