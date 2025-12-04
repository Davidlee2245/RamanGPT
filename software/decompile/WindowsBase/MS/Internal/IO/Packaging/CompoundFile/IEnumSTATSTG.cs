using System;
using System.Runtime.InteropServices.ComTypes;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000E8 RID: 232
	internal interface IEnumSTATSTG
	{
		// Token: 0x06000748 RID: 1864
		void Next(uint celt, out STATSTG rgelt, out uint pceltFetched);

		// Token: 0x06000749 RID: 1865
		void Skip(uint celt);

		// Token: 0x0600074A RID: 1866
		void Reset();

		// Token: 0x0600074B RID: 1867
		void Clone(out IEnumSTATSTG ppenum);
	}
}
