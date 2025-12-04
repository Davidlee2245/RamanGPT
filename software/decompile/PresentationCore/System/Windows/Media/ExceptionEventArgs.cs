using System;

namespace System.Windows.Media
{
	// Token: 0x0200067B RID: 1659
	public sealed class ExceptionEventArgs : EventArgs
	{
		// Token: 0x0600423C RID: 16956 RVA: 0x00167FAC File Offset: 0x001665AC
		internal ExceptionEventArgs(Exception errorException)
		{
			if (errorException == null)
			{
				throw new ArgumentNullException("errorException");
			}
			this._errorException = errorException;
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x0600423D RID: 16957 RVA: 0x00167FC9 File Offset: 0x001665C9
		public Exception ErrorException
		{
			get
			{
				return this._errorException;
			}
		}

		// Token: 0x040029D1 RID: 10705
		private Exception _errorException;
	}
}
