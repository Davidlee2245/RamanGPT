using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001F5 RID: 501
	internal readonly struct PdbReaderContext
	{
		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06001987 RID: 6535 RVA: 0x0004E54F File Offset: 0x0004C74F
		public bool HasDebugInfo
		{
			get
			{
				return this.codeViewDebugDir != null;
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001988 RID: 6536 RVA: 0x0004E55D File Offset: 0x0004C75D
		public ImageDebugDirectory CodeViewDebugDirectory
		{
			get
			{
				return this.codeViewDebugDir;
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x0004E565 File Offset: 0x0004C765
		public PdbReaderOptions Options { get; }

		// Token: 0x0600198A RID: 6538 RVA: 0x0004E56D File Offset: 0x0004C76D
		public PdbReaderContext(IPEImage peImage, PdbReaderOptions options)
		{
			this.peImage = peImage;
			this.Options = options;
			this.codeViewDebugDir = PdbReaderContext.TryGetDebugDirectoryEntry(peImage, ImageDebugType.CodeView);
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x0004E58A File Offset: 0x0004C78A
		public ImageDebugDirectory TryGetDebugDirectoryEntry(ImageDebugType imageDebugType)
		{
			return PdbReaderContext.TryGetDebugDirectoryEntry(this.peImage, imageDebugType);
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x0004E598 File Offset: 0x0004C798
		private static ImageDebugDirectory TryGetDebugDirectoryEntry(IPEImage peImage, ImageDebugType imageDebugType)
		{
			IList<ImageDebugDirectory> imageDebugDirectories = peImage.ImageDebugDirectories;
			int count = imageDebugDirectories.Count;
			for (int i = 0; i < count; i++)
			{
				ImageDebugDirectory imageDebugDirectory = imageDebugDirectories[i];
				if (imageDebugDirectory.Type == imageDebugType)
				{
					return imageDebugDirectory;
				}
			}
			return null;
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x0004E5D4 File Offset: 0x0004C7D4
		public bool TryGetCodeViewData(out Guid guid, out uint age)
		{
			string text;
			return this.TryGetCodeViewData(out guid, out age, out text);
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x0004E5EC File Offset: 0x0004C7EC
		public bool TryGetCodeViewData(out Guid guid, out uint age, out string pdbFilename)
		{
			guid = Guid.Empty;
			age = 0U;
			pdbFilename = null;
			DataReader codeViewDataReader = this.GetCodeViewDataReader();
			if (codeViewDataReader.Length < 25U)
			{
				return false;
			}
			if (codeViewDataReader.ReadUInt32() != 1396986706U)
			{
				return false;
			}
			guid = codeViewDataReader.ReadGuid();
			age = codeViewDataReader.ReadUInt32();
			pdbFilename = codeViewDataReader.TryReadZeroTerminatedUtf8String();
			return pdbFilename != null;
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x0004E658 File Offset: 0x0004C858
		private DataReader GetCodeViewDataReader()
		{
			if (this.codeViewDebugDir == null)
			{
				return default(DataReader);
			}
			return this.CreateReader(this.codeViewDebugDir.AddressOfRawData, this.codeViewDebugDir.SizeOfData);
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x0004E694 File Offset: 0x0004C894
		public DataReader CreateReader(RVA rva, uint size)
		{
			if (rva == (RVA)0U || size == 0U)
			{
				return default(DataReader);
			}
			DataReader result = this.peImage.CreateReader(rva, size);
			if (result.Length != size)
			{
				return default(DataReader);
			}
			return result;
		}

		// Token: 0x0400092C RID: 2348
		private readonly IPEImage peImage;

		// Token: 0x0400092D RID: 2349
		private readonly ImageDebugDirectory codeViewDebugDir;
	}
}
