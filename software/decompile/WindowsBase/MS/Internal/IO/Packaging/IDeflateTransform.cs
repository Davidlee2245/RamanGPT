using System;
using System.IO;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000B6 RID: 182
	internal interface IDeflateTransform
	{
		// Token: 0x060005E3 RID: 1507
		void Decompress(Stream source, Stream sink);

		// Token: 0x060005E4 RID: 1508
		void Compress(Stream source, Stream sink);
	}
}
