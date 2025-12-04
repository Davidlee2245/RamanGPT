using System;
using MS.Internal.FontCache;

namespace MS.Internal
{
	// Token: 0x020000CC RID: 204
	internal struct CheckedUShortPointer
	{
		// Token: 0x0600045B RID: 1115 RVA: 0x000900B6 File Offset: 0x0008E6B6
		internal unsafe CheckedUShortPointer(ushort* pointer, int length)
		{
			this._checkedPointer = new CheckedPointer((void*)pointer, length * 2);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x000900C7 File Offset: 0x0008E6C7
		internal unsafe ushort* Probe(int offset, int length)
		{
			return (ushort*)this._checkedPointer.Probe(offset * 2, length * 2);
		}

		// Token: 0x040004CD RID: 1229
		private CheckedPointer _checkedPointer;
	}
}
