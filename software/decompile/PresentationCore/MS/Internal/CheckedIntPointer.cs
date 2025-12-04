using System;
using MS.Internal.FontCache;

namespace MS.Internal
{
	// Token: 0x020000CB RID: 203
	internal struct CheckedIntPointer
	{
		// Token: 0x06000459 RID: 1113 RVA: 0x00090092 File Offset: 0x0008E692
		internal unsafe CheckedIntPointer(int* pointer, int length)
		{
			this._checkedPointer = new CheckedPointer((void*)pointer, length * 4);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x000900A3 File Offset: 0x0008E6A3
		internal unsafe int* Probe(int offset, int length)
		{
			return (int*)this._checkedPointer.Probe(offset * 4, length * 4);
		}

		// Token: 0x040004CC RID: 1228
		private CheckedPointer _checkedPointer;
	}
}
