using System;

namespace dnlib.Threading
{
	// Token: 0x0200001A RID: 26
	public interface ICancellationToken
	{
		// Token: 0x0600008B RID: 139
		void ThrowIfCancellationRequested();
	}
}
