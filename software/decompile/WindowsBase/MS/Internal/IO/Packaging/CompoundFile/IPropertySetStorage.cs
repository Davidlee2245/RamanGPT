using System;
using System.Runtime.InteropServices;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000E4 RID: 228
	internal interface IPropertySetStorage
	{
		// Token: 0x06000730 RID: 1840
		void Create(ref Guid rfmtid, ref Guid pclsid, uint grfFlags, uint grfMode, out IPropertyStorage ppprstg);

		// Token: 0x06000731 RID: 1841
		[PreserveSig]
		int Open(ref Guid rfmtid, uint grfMode, out IPropertyStorage ppprstg);

		// Token: 0x06000732 RID: 1842
		void Delete(ref Guid rfmtid);

		// Token: 0x06000733 RID: 1843
		void Enum(out IEnumSTATPROPSETSTG ppenum);
	}
}
