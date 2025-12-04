using System;

namespace dnlib.IO
{
	// Token: 0x02000046 RID: 70
	public sealed class NativeMemoryDataReaderFactory : DataReaderFactory
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00006542 File Offset: 0x00004742
		public override string Filename
		{
			get
			{
				return this.filename;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000654A File Offset: 0x0000474A
		public override uint Length
		{
			get
			{
				return this.length;
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00006552 File Offset: 0x00004752
		private unsafe NativeMemoryDataReaderFactory(byte* data, uint length, string filename)
		{
			this.filename = filename;
			this.length = length;
			this.stream = DataStreamFactory.Create(data);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00006574 File Offset: 0x00004774
		internal void SetLength(uint length)
		{
			this.length = length;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000657D File Offset: 0x0000477D
		public unsafe static NativeMemoryDataReaderFactory Create(byte* data, uint length, string filename)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			return new NativeMemoryDataReaderFactory(data, length, filename);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00006595 File Offset: 0x00004795
		public override DataReader CreateReader(uint offset, uint length)
		{
			return base.CreateReader(this.stream, offset, length);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000065A5 File Offset: 0x000047A5
		public override void Dispose()
		{
			this.stream = EmptyDataStream.Instance;
			this.length = 0U;
			this.filename = null;
		}

		// Token: 0x04000133 RID: 307
		private DataStream stream;

		// Token: 0x04000134 RID: 308
		private string filename;

		// Token: 0x04000135 RID: 309
		private uint length;
	}
}
