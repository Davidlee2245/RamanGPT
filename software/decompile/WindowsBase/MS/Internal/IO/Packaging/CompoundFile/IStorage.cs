using System;
using System.Runtime.InteropServices.ComTypes;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000E2 RID: 226
	internal interface IStorage
	{
		// Token: 0x06000716 RID: 1814
		int CreateStream(string pwcsName, int grfMode, int reserved1, int reserved2, out IStream ppstm);

		// Token: 0x06000717 RID: 1815
		int OpenStream(string pwcsName, int reserved1, int grfMode, int reserved2, out IStream ppstm);

		// Token: 0x06000718 RID: 1816
		int CreateStorage(string pwcsName, int grfMode, int reserved1, int reserved2, out IStorage ppstg);

		// Token: 0x06000719 RID: 1817
		int OpenStorage(string pwcsName, IStorage pstgPriority, int grfMode, IntPtr snbExclude, int reserved, out IStorage ppstg);

		// Token: 0x0600071A RID: 1818
		void CopyTo(int ciidExclude, Guid[] rgiidExclude, IntPtr snbExclude, IStorage ppstg);

		// Token: 0x0600071B RID: 1819
		void MoveElementTo(string pwcsName, IStorage pstgDest, string pwcsNewName, int grfFlags);

		// Token: 0x0600071C RID: 1820
		void Commit(int grfCommitFlags);

		// Token: 0x0600071D RID: 1821
		void Revert();

		// Token: 0x0600071E RID: 1822
		void EnumElements(int reserved1, IntPtr reserved2, int reserved3, out IEnumSTATSTG ppEnum);

		// Token: 0x0600071F RID: 1823
		void DestroyElement(string pwcsName);

		// Token: 0x06000720 RID: 1824
		void RenameElement(string pwcsOldName, string pwcsNewName);

		// Token: 0x06000721 RID: 1825
		void SetElementTimes(string pwcsName, FILETIME pctime, FILETIME patime, FILETIME pmtime);

		// Token: 0x06000722 RID: 1826
		void SetClass(ref Guid clsid);

		// Token: 0x06000723 RID: 1827
		void SetStateBits(int grfStateBits, int grfMask);

		// Token: 0x06000724 RID: 1828
		void Stat(out STATSTG pstatstg, int grfStatFlag);
	}
}
