using System;

namespace dnlib.IO
{
	// Token: 0x02000038 RID: 56
	public sealed class ByteArrayDataReaderFactory : DataReaderFactory
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00005114 File Offset: 0x00003314
		public override string Filename
		{
			get
			{
				return this.filename;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000511C File Offset: 0x0000331C
		public override uint Length
		{
			get
			{
				return this.length;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00005124 File Offset: 0x00003324
		internal byte[] DataArray
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0000512C File Offset: 0x0000332C
		internal uint DataOffset
		{
			get
			{
				return 0U;
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000512F File Offset: 0x0000332F
		private ByteArrayDataReaderFactory(byte[] data, string filename)
		{
			this.filename = filename;
			this.length = (uint)data.Length;
			this.stream = DataStreamFactory.Create(data);
			this.data = data;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000515A File Offset: 0x0000335A
		public static ByteArrayDataReaderFactory Create(byte[] data, string filename)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			return new ByteArrayDataReaderFactory(data, filename);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00005171 File Offset: 0x00003371
		public static DataReader CreateReader(byte[] data)
		{
			return ByteArrayDataReaderFactory.Create(data, null).CreateReader();
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000517F File Offset: 0x0000337F
		public override DataReader CreateReader(uint offset, uint length)
		{
			return base.CreateReader(this.stream, offset, length);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000518F File Offset: 0x0000338F
		public override void Dispose()
		{
			this.stream = EmptyDataStream.Instance;
			this.length = 0U;
			this.filename = null;
			this.data = null;
		}

		// Token: 0x04000118 RID: 280
		private DataStream stream;

		// Token: 0x04000119 RID: 281
		private string filename;

		// Token: 0x0400011A RID: 282
		private uint length;

		// Token: 0x0400011B RID: 283
		private byte[] data;
	}
}
