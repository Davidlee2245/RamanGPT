using System;
using System.Diagnostics;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200025F RID: 607
	[DebuggerDisplay("{dataReader.Length} {streamHeader.Name}")]
	public abstract class DotNetStream : IFileSection, IDisposable
	{
		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x00059B14 File Offset: 0x00057D14
		public FileOffset StartOffset
		{
			get
			{
				return (FileOffset)this.dataReader.StartOffset;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001D6D RID: 7533 RVA: 0x00059B21 File Offset: 0x00057D21
		public FileOffset EndOffset
		{
			get
			{
				return (FileOffset)this.dataReader.EndOffset;
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001D6E RID: 7534 RVA: 0x00059B2E File Offset: 0x00057D2E
		public uint StreamLength
		{
			get
			{
				return this.dataReader.Length;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001D6F RID: 7535 RVA: 0x00059B3B File Offset: 0x00057D3B
		public StreamHeader StreamHeader
		{
			get
			{
				return this.streamHeader;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001D70 RID: 7536 RVA: 0x00059B43 File Offset: 0x00057D43
		public string Name
		{
			get
			{
				if (this.streamHeader != null)
				{
					return this.streamHeader.Name;
				}
				return string.Empty;
			}
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x00059B5E File Offset: 0x00057D5E
		public DataReader CreateReader()
		{
			return this.dataReader;
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x00059B66 File Offset: 0x00057D66
		protected DotNetStream()
		{
			this.streamHeader = null;
			this.dataReader = default(DataReader);
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x00059B81 File Offset: 0x00057D81
		protected DotNetStream(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader)
		{
			this.mdReaderFactory = mdReaderFactory;
			mdReaderFactory.DataReaderInvalidated += this.DataReaderFactory_DataReaderInvalidated;
			this.mdReaderFactory = mdReaderFactory;
			this.metadataBaseOffset = metadataBaseOffset;
			this.streamHeader = streamHeader;
			this.RecreateReader(mdReaderFactory, metadataBaseOffset, streamHeader, false);
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x00059BC1 File Offset: 0x00057DC1
		private void DataReaderFactory_DataReaderInvalidated(object sender, EventArgs e)
		{
			this.RecreateReader(this.mdReaderFactory, this.metadataBaseOffset, this.streamHeader, true);
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x00059BDC File Offset: 0x00057DDC
		private void RecreateReader(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader, bool notifyThisClass)
		{
			if (mdReaderFactory == null || streamHeader == null)
			{
				this.dataReader = default(DataReader);
			}
			else
			{
				this.dataReader = mdReaderFactory.CreateReader(metadataBaseOffset + streamHeader.Offset, streamHeader.StreamSize);
			}
			if (notifyThisClass)
			{
				this.OnReaderRecreated();
			}
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x00059C16 File Offset: 0x00057E16
		protected virtual void OnReaderRecreated()
		{
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x00059C18 File Offset: 0x00057E18
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x00059C28 File Offset: 0x00057E28
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				DataReaderFactory dataReaderFactory = this.mdReaderFactory;
				if (dataReaderFactory != null)
				{
					dataReaderFactory.DataReaderInvalidated -= this.DataReaderFactory_DataReaderInvalidated;
				}
				this.streamHeader = null;
				this.mdReaderFactory = null;
			}
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x00059C62 File Offset: 0x00057E62
		public virtual bool IsValidIndex(uint index)
		{
			return this.IsValidOffset(index);
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x00059C6B File Offset: 0x00057E6B
		public bool IsValidOffset(uint offset)
		{
			return offset == 0U || offset < this.dataReader.Length;
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x00059C80 File Offset: 0x00057E80
		public bool IsValidOffset(uint offset, int size)
		{
			if (size == 0)
			{
				return this.IsValidOffset(offset);
			}
			return size > 0 && (ulong)offset + (ulong)size <= (ulong)this.dataReader.Length;
		}

		// Token: 0x04000B80 RID: 2944
		protected DataReader dataReader;

		// Token: 0x04000B81 RID: 2945
		private StreamHeader streamHeader;

		// Token: 0x04000B82 RID: 2946
		private DataReaderFactory mdReaderFactory;

		// Token: 0x04000B83 RID: 2947
		private uint metadataBaseOffset;
	}
}
