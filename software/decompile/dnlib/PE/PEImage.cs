using System;
using System.Collections.Generic;
using System.IO;
using dnlib.IO;
using dnlib.Threading;
using dnlib.Utils;
using dnlib.W32Resources;

namespace dnlib.PE
{
	// Token: 0x02000031 RID: 49
	public sealed class PEImage : IInternalPEImage, IPEImage, IRvaFileOffsetConverter, IDisposable
	{
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600013D RID: 317 RVA: 0x000042DA File Offset: 0x000024DA
		public bool IsFileImageLayout
		{
			get
			{
				return this.peType is PEImage.FilePEType;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600013E RID: 318 RVA: 0x000042EA File Offset: 0x000024EA
		public bool MayHaveInvalidAddresses
		{
			get
			{
				return !this.IsFileImageLayout;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600013F RID: 319 RVA: 0x000042F5 File Offset: 0x000024F5
		public string Filename
		{
			get
			{
				return this.dataReaderFactory.Filename;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00004302 File Offset: 0x00002502
		public ImageDosHeader ImageDosHeader
		{
			get
			{
				return this.peInfo.ImageDosHeader;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000430F File Offset: 0x0000250F
		public ImageNTHeaders ImageNTHeaders
		{
			get
			{
				return this.peInfo.ImageNTHeaders;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0000431C File Offset: 0x0000251C
		public IList<ImageSectionHeader> ImageSectionHeaders
		{
			get
			{
				return this.peInfo.ImageSectionHeaders;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00004329 File Offset: 0x00002529
		public IList<ImageDebugDirectory> ImageDebugDirectories
		{
			get
			{
				if (this.imageDebugDirectories == null)
				{
					this.imageDebugDirectories = this.ReadImageDebugDirectories();
				}
				return this.imageDebugDirectories;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00004345 File Offset: 0x00002545
		public DataReaderFactory DataReaderFactory
		{
			get
			{
				return this.dataReaderFactory;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000434D File Offset: 0x0000254D
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000435C File Offset: 0x0000255C
		public Win32Resources Win32Resources
		{
			get
			{
				return this.win32Resources.Value;
			}
			set
			{
				IDisposable disposable = null;
				if (this.win32Resources.IsValueInitialized)
				{
					disposable = this.win32Resources.Value;
					if (disposable == value)
					{
						return;
					}
				}
				this.win32Resources.Value = value;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000043A0 File Offset: 0x000025A0
		public PEImage(DataReaderFactory dataReaderFactory, ImageLayout imageLayout, bool verify)
		{
			try
			{
				this.dataReaderFactory = dataReaderFactory;
				this.peType = PEImage.ConvertImageLayout(imageLayout);
				DataReader dataReader = dataReaderFactory.CreateReader();
				this.peInfo = new PEInfo(ref dataReader, verify);
				this.Initialize();
			}
			catch
			{
				this.Dispose();
				throw;
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00004408 File Offset: 0x00002608
		private void Initialize()
		{
			this.win32Resources.ReadOriginalValue = delegate()
			{
				ImageDataDirectory imageDataDirectory = this.peInfo.ImageNTHeaders.OptionalHeader.DataDirectories[2];
				if (imageDataDirectory.VirtualAddress == (RVA)0U || imageDataDirectory.Size == 0U)
				{
					return null;
				}
				return new Win32ResourcesPE(this);
			};
			this.win32Resources.Lock = this.theLock;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00004434 File Offset: 0x00002634
		private static IPEType ConvertImageLayout(ImageLayout imageLayout)
		{
			IPEType result;
			if (imageLayout != ImageLayout.File)
			{
				if (imageLayout != ImageLayout.Memory)
				{
					throw new ArgumentException("imageLayout");
				}
				result = PEImage.MemoryLayout;
			}
			else
			{
				result = PEImage.FileLayout;
			}
			return result;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00004468 File Offset: 0x00002668
		internal PEImage(string filename, bool mapAsImage, bool verify) : this(DataReaderFactoryFactory.Create(filename, mapAsImage), mapAsImage ? ImageLayout.Memory : ImageLayout.File, verify)
		{
			try
			{
				if (mapAsImage && this.dataReaderFactory is MemoryMappedDataReaderFactory)
				{
					((MemoryMappedDataReaderFactory)this.dataReaderFactory).SetLength(this.peInfo.GetImageSize());
				}
			}
			catch
			{
				this.Dispose();
				throw;
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000044D0 File Offset: 0x000026D0
		public PEImage(string filename, bool verify) : this(filename, false, verify)
		{
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000044DB File Offset: 0x000026DB
		public PEImage(string filename) : this(filename, true)
		{
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000044E5 File Offset: 0x000026E5
		public PEImage(byte[] data, string filename, ImageLayout imageLayout, bool verify) : this(ByteArrayDataReaderFactory.Create(data, filename), imageLayout, verify)
		{
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000044F7 File Offset: 0x000026F7
		public PEImage(byte[] data, ImageLayout imageLayout, bool verify) : this(data, null, imageLayout, verify)
		{
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00004503 File Offset: 0x00002703
		public PEImage(byte[] data, bool verify) : this(data, null, ImageLayout.File, verify)
		{
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000450F File Offset: 0x0000270F
		public PEImage(byte[] data, string filename, bool verify) : this(data, filename, ImageLayout.File, verify)
		{
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000451B File Offset: 0x0000271B
		public PEImage(byte[] data) : this(data, null, true)
		{
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00004526 File Offset: 0x00002726
		public PEImage(byte[] data, string filename) : this(data, filename, true)
		{
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00004531 File Offset: 0x00002731
		public unsafe PEImage(IntPtr baseAddr, uint length, ImageLayout imageLayout, bool verify) : this(NativeMemoryDataReaderFactory.Create((byte*)((void*)baseAddr), length, null), imageLayout, verify)
		{
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00004549 File Offset: 0x00002749
		public PEImage(IntPtr baseAddr, uint length, bool verify) : this(baseAddr, length, ImageLayout.Memory, verify)
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00004555 File Offset: 0x00002755
		public PEImage(IntPtr baseAddr, uint length) : this(baseAddr, length, true)
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00004560 File Offset: 0x00002760
		public unsafe PEImage(IntPtr baseAddr, ImageLayout imageLayout, bool verify) : this(NativeMemoryDataReaderFactory.Create((byte*)((void*)baseAddr), 65536U, null), imageLayout, verify)
		{
			try
			{
				((NativeMemoryDataReaderFactory)this.dataReaderFactory).SetLength(this.peInfo.GetImageSize());
			}
			catch
			{
				this.Dispose();
				throw;
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000045BC File Offset: 0x000027BC
		public PEImage(IntPtr baseAddr, bool verify) : this(baseAddr, ImageLayout.Memory, verify)
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000045C7 File Offset: 0x000027C7
		public PEImage(IntPtr baseAddr) : this(baseAddr, true)
		{
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000045D1 File Offset: 0x000027D1
		public RVA ToRVA(FileOffset offset)
		{
			return this.peType.ToRVA(this.peInfo, offset);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x000045E5 File Offset: 0x000027E5
		public FileOffset ToFileOffset(RVA rva)
		{
			return this.peType.ToFileOffset(this.peInfo, rva);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000045FC File Offset: 0x000027FC
		public void Dispose()
		{
			IDisposable value;
			if (this.win32Resources.IsValueInitialized && (value = this.win32Resources.Value) != null)
			{
				value.Dispose();
			}
			DataReaderFactory dataReaderFactory = this.dataReaderFactory;
			if (dataReaderFactory != null)
			{
				dataReaderFactory.Dispose();
			}
			this.win32Resources.Value = null;
			this.dataReaderFactory = null;
			this.peType = null;
			this.peInfo = null;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000465D File Offset: 0x0000285D
		public DataReader CreateReader(FileOffset offset)
		{
			return this.DataReaderFactory.CreateReader((uint)offset, this.DataReaderFactory.Length - (uint)offset);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00004678 File Offset: 0x00002878
		public DataReader CreateReader(FileOffset offset, uint length)
		{
			return this.DataReaderFactory.CreateReader((uint)offset, length);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00004687 File Offset: 0x00002887
		public DataReader CreateReader(RVA rva)
		{
			return this.CreateReader(this.ToFileOffset(rva));
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00004696 File Offset: 0x00002896
		public DataReader CreateReader(RVA rva, uint length)
		{
			return this.CreateReader(this.ToFileOffset(rva), length);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000046A6 File Offset: 0x000028A6
		public DataReader CreateReader()
		{
			return this.DataReaderFactory.CreateReader();
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000046B4 File Offset: 0x000028B4
		void IInternalPEImage.UnsafeDisableMemoryMappedIO()
		{
			MemoryMappedDataReaderFactory memoryMappedDataReaderFactory = this.dataReaderFactory as MemoryMappedDataReaderFactory;
			if (memoryMappedDataReaderFactory != null)
			{
				memoryMappedDataReaderFactory.UnsafeDisableMemoryMappedIO();
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000162 RID: 354 RVA: 0x000046D8 File Offset: 0x000028D8
		bool IInternalPEImage.IsMemoryMappedIO
		{
			get
			{
				MemoryMappedDataReaderFactory memoryMappedDataReaderFactory = this.dataReaderFactory as MemoryMappedDataReaderFactory;
				return memoryMappedDataReaderFactory != null && memoryMappedDataReaderFactory.IsMemoryMappedIO;
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000046FC File Offset: 0x000028FC
		private ImageDebugDirectory[] ReadImageDebugDirectories()
		{
			try
			{
				ImageDataDirectory imageDataDirectory = this.ImageNTHeaders.OptionalHeader.DataDirectories[6];
				if (imageDataDirectory.VirtualAddress == (RVA)0U)
				{
					return Array2.Empty<ImageDebugDirectory>();
				}
				DataReader dataReader = this.DataReaderFactory.CreateReader();
				if (imageDataDirectory.Size > dataReader.Length)
				{
					return Array2.Empty<ImageDebugDirectory>();
				}
				int num = (int)(imageDataDirectory.Size / 28U);
				if (num == 0)
				{
					return Array2.Empty<ImageDebugDirectory>();
				}
				dataReader.CurrentOffset = (uint)this.ToFileOffset(imageDataDirectory.VirtualAddress);
				if ((ulong)dataReader.CurrentOffset + (ulong)imageDataDirectory.Size > (ulong)dataReader.Length)
				{
					return Array2.Empty<ImageDebugDirectory>();
				}
				ImageDebugDirectory[] array = new ImageDebugDirectory[num];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = new ImageDebugDirectory(ref dataReader, true);
				}
				return array;
			}
			catch (IOException)
			{
			}
			return Array2.Empty<ImageDebugDirectory>();
		}

		// Token: 0x040000F9 RID: 249
		private const bool USE_MEMORY_LAYOUT_WITH_MAPPED_FILES = false;

		// Token: 0x040000FA RID: 250
		private static readonly IPEType MemoryLayout = new PEImage.MemoryPEType();

		// Token: 0x040000FB RID: 251
		private static readonly IPEType FileLayout = new PEImage.FilePEType();

		// Token: 0x040000FC RID: 252
		private DataReaderFactory dataReaderFactory;

		// Token: 0x040000FD RID: 253
		private IPEType peType;

		// Token: 0x040000FE RID: 254
		private PEInfo peInfo;

		// Token: 0x040000FF RID: 255
		private UserValue<Win32Resources> win32Resources;

		// Token: 0x04000100 RID: 256
		private readonly Lock theLock = Lock.Create();

		// Token: 0x04000101 RID: 257
		private ImageDebugDirectory[] imageDebugDirectories;

		// Token: 0x020002CF RID: 719
		private sealed class FilePEType : IPEType
		{
			// Token: 0x06002141 RID: 8513 RVA: 0x0006850D File Offset: 0x0006670D
			public RVA ToRVA(PEInfo peInfo, FileOffset offset)
			{
				return peInfo.ToRVA(offset);
			}

			// Token: 0x06002142 RID: 8514 RVA: 0x00068516 File Offset: 0x00066716
			public FileOffset ToFileOffset(PEInfo peInfo, RVA rva)
			{
				return peInfo.ToFileOffset(rva);
			}
		}

		// Token: 0x020002D0 RID: 720
		private sealed class MemoryPEType : IPEType
		{
			// Token: 0x06002144 RID: 8516 RVA: 0x00068527 File Offset: 0x00066727
			public RVA ToRVA(PEInfo peInfo, FileOffset offset)
			{
				return (RVA)offset;
			}

			// Token: 0x06002145 RID: 8517 RVA: 0x0006852A File Offset: 0x0006672A
			public FileOffset ToFileOffset(PEInfo peInfo, RVA rva)
			{
				return (FileOffset)rva;
			}
		}
	}
}
