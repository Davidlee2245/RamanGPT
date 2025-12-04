using System;

namespace System.Windows
{
	// Token: 0x0200041C RID: 1052
	public class AutoResizedEventArgs : EventArgs
	{
		// Token: 0x06002CCE RID: 11470 RVA: 0x0012183E File Offset: 0x0011FE3E
		public AutoResizedEventArgs(Size size)
		{
			this._size = size;
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06002CCF RID: 11471 RVA: 0x0012184D File Offset: 0x0011FE4D
		public Size Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x04001E2F RID: 7727
		private Size _size;
	}
}
