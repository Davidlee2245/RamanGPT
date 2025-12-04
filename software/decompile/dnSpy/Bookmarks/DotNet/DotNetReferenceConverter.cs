using System;
using dnSpy.Contracts.Bookmarks.DotNet;
using dnSpy.Contracts.Documents;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x0200073C RID: 1852
	[ExportReferenceConverter]
	internal sealed class DotNetReferenceConverter : ReferenceConverter
	{
		// Token: 0x060037D1 RID: 14289 RVA: 0x000DA770 File Offset: 0x000D8970
		public override void Convert(ref object reference)
		{
			object obj = reference;
			DotNetMethodBodyBookmarkLocation bodyLoc = obj as DotNetMethodBodyBookmarkLocation;
			if (bodyLoc != null)
			{
				reference = new DotNetMethodBodyReference(bodyLoc.Module, bodyLoc.Token, bodyLoc.Offset);
				return;
			}
			DotNetTokenBookmarkLocation tokenLoc = obj as DotNetTokenBookmarkLocation;
			if (tokenLoc == null)
			{
				return;
			}
			reference = new DotNetTokenReference(tokenLoc.Module, tokenLoc.Token);
		}
	}
}
