using System;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002A9 RID: 681
	public sealed class StringsStream : HeapStream
	{
		// Token: 0x06001F39 RID: 7993 RVA: 0x0005FD91 File Offset: 0x0005DF91
		public StringsStream()
		{
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x0005FD99 File Offset: 0x0005DF99
		public StringsStream(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader) : base(mdReaderFactory, metadataBaseOffset, streamHeader)
		{
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x0005FDA4 File Offset: 0x0005DFA4
		public UTF8String Read(uint offset)
		{
			if (offset >= base.StreamLength)
			{
				return null;
			}
			DataReader dataReader = this.dataReader;
			dataReader.Position = offset;
			byte[] array = dataReader.TryReadBytesUntil(0);
			if (array == null)
			{
				return null;
			}
			return new UTF8String(array);
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x0005FDDF File Offset: 0x0005DFDF
		public UTF8String ReadNoNull(uint offset)
		{
			return this.Read(offset) ?? UTF8String.Empty;
		}
	}
}
