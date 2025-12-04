using System;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000E5 RID: 229
	internal interface IEnumSTATPROPSETSTG
	{
		// Token: 0x06000734 RID: 1844
		int Next(uint celt, STATPROPSETSTG rgelt, out uint pceltFetched);

		// Token: 0x06000735 RID: 1845
		void Skip(uint celt);

		// Token: 0x06000736 RID: 1846
		void Reset();

		// Token: 0x06000737 RID: 1847
		void Clone(out IEnumSTATPROPSETSTG ppenum);
	}
}
