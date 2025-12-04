using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.W32Resources;

namespace dnlib.PE
{
	// Token: 0x0200002A RID: 42
	public interface IPEImage : IRvaFileOffsetConverter, IDisposable
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600011F RID: 287
		bool IsFileImageLayout { get; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000120 RID: 288
		bool MayHaveInvalidAddresses { get; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000121 RID: 289
		string Filename { get; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000122 RID: 290
		ImageDosHeader ImageDosHeader { get; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000123 RID: 291
		ImageNTHeaders ImageNTHeaders { get; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000124 RID: 292
		IList<ImageSectionHeader> ImageSectionHeaders { get; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000125 RID: 293
		IList<ImageDebugDirectory> ImageDebugDirectories { get; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000126 RID: 294
		// (set) Token: 0x06000127 RID: 295
		Win32Resources Win32Resources { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000128 RID: 296
		DataReaderFactory DataReaderFactory { get; }

		// Token: 0x06000129 RID: 297
		DataReader CreateReader(FileOffset offset);

		// Token: 0x0600012A RID: 298
		DataReader CreateReader(FileOffset offset, uint length);

		// Token: 0x0600012B RID: 299
		DataReader CreateReader(RVA rva);

		// Token: 0x0600012C RID: 300
		DataReader CreateReader(RVA rva, uint length);

		// Token: 0x0600012D RID: 301
		DataReader CreateReader();
	}
}
