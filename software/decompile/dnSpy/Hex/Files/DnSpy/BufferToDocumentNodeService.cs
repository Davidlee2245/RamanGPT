using System;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x02000406 RID: 1030
	internal abstract class BufferToDocumentNodeService
	{
		// Token: 0x06002283 RID: 8835
		public abstract DsDocumentNode Find(HexBufferFile file);
	}
}
