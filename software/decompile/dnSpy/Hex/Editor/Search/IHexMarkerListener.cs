using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x02000487 RID: 1159
	internal interface IHexMarkerListener
	{
		// Token: 0x060026C3 RID: 9923
		void RaiseTagsChanged(HexBufferSpan span);
	}
}
