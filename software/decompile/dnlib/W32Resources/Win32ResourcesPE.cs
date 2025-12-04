using System;
using dnlib.IO;
using dnlib.PE;
using dnlib.Threading;
using dnlib.Utils;

namespace dnlib.W32Resources
{
	// Token: 0x0200000E RID: 14
	public sealed class Win32ResourcesPE : Win32Resources
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000027D6 File Offset: 0x000009D6
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000027E3 File Offset: 0x000009E3
		public override ResourceDirectory Root
		{
			get
			{
				return this.root.Value;
			}
			set
			{
				if (this.root.IsValueInitialized && this.root.Value == value)
				{
					return;
				}
				this.root.Value = value;
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000280D File Offset: 0x00000A0D
		internal DataReader GetResourceReader()
		{
			return this.rsrcReader_factory.CreateReader(this.rsrcReader_offset, this.rsrcReader_length);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002828 File Offset: 0x00000A28
		public Win32ResourcesPE(IRvaFileOffsetConverter rvaConverter, DataReaderFactory rsrcReader_factory, uint rsrcReader_offset, uint rsrcReader_length, bool owns_rsrcReader_factory, DataReaderFactory dataReader_factory, uint dataReader_offset, uint dataReader_length, bool owns_dataReader_factory)
		{
			if (rvaConverter == null)
			{
				throw new ArgumentNullException("rvaConverter");
			}
			this.rvaConverter = rvaConverter;
			if (rsrcReader_factory == null)
			{
				throw new ArgumentNullException("rsrcReader_factory");
			}
			this.rsrcReader_factory = rsrcReader_factory;
			this.rsrcReader_offset = rsrcReader_offset;
			this.rsrcReader_length = rsrcReader_length;
			this.owns_rsrcReader_factory = owns_rsrcReader_factory;
			if (dataReader_factory == null)
			{
				throw new ArgumentNullException("dataReader_factory");
			}
			this.dataReader_factory = dataReader_factory;
			this.dataReader_offset = dataReader_offset;
			this.dataReader_length = dataReader_length;
			this.owns_dataReader_factory = owns_dataReader_factory;
			this.Initialize();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000028BE File Offset: 0x00000ABE
		public Win32ResourcesPE(IPEImage peImage) : this(peImage, null, 0U, 0U, false)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000028CC File Offset: 0x00000ACC
		public Win32ResourcesPE(IPEImage peImage, DataReaderFactory rsrcReader_factory, uint rsrcReader_offset, uint rsrcReader_length, bool owns_rsrcReader_factory)
		{
			if (peImage == null)
			{
				throw new ArgumentNullException("peImage");
			}
			this.rvaConverter = peImage;
			this.dataReader_factory = peImage.DataReaderFactory;
			this.dataReader_offset = 0U;
			this.dataReader_length = this.dataReader_factory.Length;
			if (rsrcReader_factory != null)
			{
				this.rsrcReader_factory = rsrcReader_factory;
				this.rsrcReader_offset = rsrcReader_offset;
				this.rsrcReader_length = rsrcReader_length;
				this.owns_rsrcReader_factory = owns_rsrcReader_factory;
			}
			else
			{
				ImageDataDirectory imageDataDirectory = peImage.ImageNTHeaders.OptionalHeader.DataDirectories[2];
				if (imageDataDirectory.VirtualAddress != (RVA)0U && imageDataDirectory.Size != 0U)
				{
					DataReader dataReader = peImage.CreateReader(imageDataDirectory.VirtualAddress, imageDataDirectory.Size);
					this.rsrcReader_factory = peImage.DataReaderFactory;
					this.rsrcReader_offset = dataReader.StartOffset;
					this.rsrcReader_length = dataReader.Length;
				}
				else
				{
					this.rsrcReader_factory = ByteArrayDataReaderFactory.Create(Array2.Empty<byte>(), null);
					this.rsrcReader_offset = 0U;
					this.rsrcReader_length = 0U;
				}
			}
			this.Initialize();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000029CA File Offset: 0x00000BCA
		private void Initialize()
		{
			this.root.ReadOriginalValue = delegate()
			{
				DataReaderFactory dataReaderFactory = this.rsrcReader_factory;
				if (dataReaderFactory == null)
				{
					return null;
				}
				DataReader dataReader = dataReaderFactory.CreateReader(this.rsrcReader_offset, this.rsrcReader_length);
				return new ResourceDirectoryPE(0U, new ResourceName("root"), this, ref dataReader);
			};
			this.root.Lock = this.theLock;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000029F4 File Offset: 0x00000BF4
		public DataReader CreateReader(RVA rva, uint size)
		{
			DataReaderFactory dataReaderFactory;
			uint offset;
			uint length;
			this.GetDataReaderInfo(rva, size, out dataReaderFactory, out offset, out length);
			return dataReaderFactory.CreateReader(offset, length);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002A18 File Offset: 0x00000C18
		internal void GetDataReaderInfo(RVA rva, uint size, out DataReaderFactory dataReaderFactory, out uint dataOffset, out uint dataLength)
		{
			dataOffset = (uint)this.rvaConverter.ToFileOffset(rva);
			if ((ulong)dataOffset + (ulong)size <= (ulong)this.dataReader_factory.Length)
			{
				dataReaderFactory = this.dataReader_factory;
				dataLength = size;
				return;
			}
			dataReaderFactory = ByteArrayDataReaderFactory.Create(Array2.Empty<byte>(), null);
			dataOffset = 0U;
			dataLength = 0U;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002A6C File Offset: 0x00000C6C
		protected override void Dispose(bool disposing)
		{
			if (!disposing)
			{
				return;
			}
			if (this.owns_dataReader_factory)
			{
				DataReaderFactory dataReaderFactory = this.dataReader_factory;
				if (dataReaderFactory != null)
				{
					dataReaderFactory.Dispose();
				}
			}
			if (this.owns_rsrcReader_factory)
			{
				DataReaderFactory dataReaderFactory2 = this.rsrcReader_factory;
				if (dataReaderFactory2 != null)
				{
					dataReaderFactory2.Dispose();
				}
			}
			this.dataReader_factory = null;
			this.rsrcReader_factory = null;
			base.Dispose(disposing);
		}

		// Token: 0x04000015 RID: 21
		private readonly IRvaFileOffsetConverter rvaConverter;

		// Token: 0x04000016 RID: 22
		private DataReaderFactory dataReader_factory;

		// Token: 0x04000017 RID: 23
		private uint dataReader_offset;

		// Token: 0x04000018 RID: 24
		private uint dataReader_length;

		// Token: 0x04000019 RID: 25
		private bool owns_dataReader_factory;

		// Token: 0x0400001A RID: 26
		private DataReaderFactory rsrcReader_factory;

		// Token: 0x0400001B RID: 27
		private uint rsrcReader_offset;

		// Token: 0x0400001C RID: 28
		private uint rsrcReader_length;

		// Token: 0x0400001D RID: 29
		private bool owns_rsrcReader_factory;

		// Token: 0x0400001E RID: 30
		private UserValue<ResourceDirectory> root;

		// Token: 0x0400001F RID: 31
		private readonly Lock theLock = Lock.Create();
	}
}
