using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200030D RID: 781
	[Export(typeof(HexBufferLineFormatterFactoryService))]
	internal sealed class HexBufferLineFormatterFactoryServiceImpl : HexBufferLineFormatterFactoryService
	{
		// Token: 0x06001B43 RID: 6979 RVA: 0x0006B721 File Offset: 0x00069921
		public override HexBufferLineFormatter Create(HexBuffer buffer, HexBufferLineFormatterOptions options)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			return new HexBufferLineFormatterImpl(buffer, options);
		}
	}
}
