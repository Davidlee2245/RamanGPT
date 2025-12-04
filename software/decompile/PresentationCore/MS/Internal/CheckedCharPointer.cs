using System;
using MS.Internal.FontCache;

namespace MS.Internal
{
	// Token: 0x020000C9 RID: 201
	internal struct CheckedCharPointer
	{
		// Token: 0x06000448 RID: 1096 RVA: 0x0008FE4F File Offset: 0x0008E44F
		internal unsafe CheckedCharPointer(char* pointer, int length)
		{
			this._checkedPointer = new CheckedPointer((void*)pointer, length * 2);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0008FE60 File Offset: 0x0008E460
		internal unsafe char* Probe(int offset, int length)
		{
			return (char*)this._checkedPointer.Probe(offset * 2, length * 2);
		}

		// Token: 0x040004C9 RID: 1225
		private CheckedPointer _checkedPointer;
	}
}
