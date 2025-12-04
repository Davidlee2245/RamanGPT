using System;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002AD RID: 685
	public sealed class USStream : HeapStream
	{
		// Token: 0x06002004 RID: 8196 RVA: 0x000621FA File Offset: 0x000603FA
		public USStream()
		{
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x00062202 File Offset: 0x00060402
		public USStream(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader) : base(mdReaderFactory, metadataBaseOffset, streamHeader)
		{
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x00062210 File Offset: 0x00060410
		public string Read(uint offset)
		{
			if (offset == 0U)
			{
				return string.Empty;
			}
			if (!base.IsValidOffset(offset))
			{
				return null;
			}
			DataReader dataReader = this.dataReader;
			dataReader.Position = offset;
			uint num;
			if (!dataReader.TryReadCompressedUInt32(out num))
			{
				return null;
			}
			if (!dataReader.CanRead(num))
			{
				return null;
			}
			string result;
			try
			{
				result = dataReader.ReadUtf16String((int)(num / 2U));
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x00062290 File Offset: 0x00060490
		public string ReadNoNull(uint offset)
		{
			return this.Read(offset) ?? string.Empty;
		}
	}
}
