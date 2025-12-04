using System;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200016C RID: 364
	public sealed class DataReaderHeap : HeapBase
	{
		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x00034F70 File Offset: 0x00033170
		public override string Name { get; }

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001394 RID: 5012 RVA: 0x00034F78 File Offset: 0x00033178
		internal DotNetStream OptionalOriginalStream { get; }

		// Token: 0x06001395 RID: 5013 RVA: 0x00034F80 File Offset: 0x00033180
		public DataReaderHeap(DotNetStream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.OptionalOriginalStream = stream;
			this.heapReader = stream.CreateReader();
			this.Name = stream.Name;
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x00034FB6 File Offset: 0x000331B6
		public DataReaderHeap(string name, DataReader heapReader)
		{
			this.heapReader = heapReader;
			this.heapReader.Position = 0U;
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.Name = name;
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x00034FE7 File Offset: 0x000331E7
		public override uint GetRawLength()
		{
			return this.heapReader.Length;
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x00034FF4 File Offset: 0x000331F4
		protected override void WriteToImpl(DataWriter writer)
		{
			this.heapReader.CopyTo(writer);
		}

		// Token: 0x04000603 RID: 1539
		private readonly DataReader heapReader;
	}
}
