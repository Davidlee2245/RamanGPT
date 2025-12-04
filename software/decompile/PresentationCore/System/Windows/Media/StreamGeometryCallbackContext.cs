using System;

namespace System.Windows.Media
{
	// Token: 0x020006DB RID: 1755
	internal class StreamGeometryCallbackContext : ByteStreamGeometryContext
	{
		// Token: 0x06004438 RID: 17464 RVA: 0x0016CCB7 File Offset: 0x0016B2B7
		internal StreamGeometryCallbackContext(StreamGeometry owner)
		{
			this._owner = owner;
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x0016CCC6 File Offset: 0x0016B2C6
		protected override void CloseCore(byte[] data)
		{
			this._owner.Close(data);
		}

		// Token: 0x04002B50 RID: 11088
		private StreamGeometry _owner;
	}
}
