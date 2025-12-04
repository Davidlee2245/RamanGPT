using System;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000E7 RID: 231
	internal interface IEnumSTATPROPSTG
	{
		// Token: 0x06000744 RID: 1860
		int Next(uint celt, STATPROPSTG rgelt, out uint pceltFetched);

		// Token: 0x06000745 RID: 1861
		void Skip(uint celt);

		// Token: 0x06000746 RID: 1862
		void Reset();

		// Token: 0x06000747 RID: 1863
		void Clone(out IEnumSTATPROPSTG ppenum);
	}
}
