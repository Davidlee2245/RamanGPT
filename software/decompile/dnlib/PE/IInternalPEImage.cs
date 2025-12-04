using System;

namespace dnlib.PE
{
	// Token: 0x0200002B RID: 43
	public interface IInternalPEImage : IPEImage, IRvaFileOffsetConverter, IDisposable
	{
		// Token: 0x0600012E RID: 302
		void UnsafeDisableMemoryMappedIO();

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600012F RID: 303
		bool IsMemoryMappedIO { get; }
	}
}
