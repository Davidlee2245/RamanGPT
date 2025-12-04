using System;
using System.Runtime.InteropServices.ComTypes;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000E6 RID: 230
	internal interface IPropertyStorage
	{
		// Token: 0x06000738 RID: 1848
		int ReadMultiple(uint cpspec, PROPSPEC[] rgpspec, PROPVARIANT[] rgpropvar);

		// Token: 0x06000739 RID: 1849
		void WriteMultiple(uint cpspec, PROPSPEC[] rgpspec, PROPVARIANT[] rgpropvar, uint propidNameFirst);

		// Token: 0x0600073A RID: 1850
		void DeleteMultiple(uint cpspec, PROPSPEC[] rgpspec);

		// Token: 0x0600073B RID: 1851
		void ReadPropertyNames(uint cpropid, uint[] rgpropid, string[] rglpwstrName);

		// Token: 0x0600073C RID: 1852
		void WritePropertyNames(uint cpropid, uint[] rgpropid, string[] rglpwstrName);

		// Token: 0x0600073D RID: 1853
		void DeletePropertyNames(uint cpropid, uint[] rgpropid);

		// Token: 0x0600073E RID: 1854
		void Commit(uint grfCommitFlags);

		// Token: 0x0600073F RID: 1855
		void Revert();

		// Token: 0x06000740 RID: 1856
		void Enum(out IEnumSTATPROPSTG ppenum);

		// Token: 0x06000741 RID: 1857
		void SetTimes(ref FILETIME pctime, ref FILETIME patime, ref FILETIME pmtime);

		// Token: 0x06000742 RID: 1858
		void SetClass(ref Guid clsid);

		// Token: 0x06000743 RID: 1859
		void Stat(out STATPROPSETSTG pstatpsstg);
	}
}
