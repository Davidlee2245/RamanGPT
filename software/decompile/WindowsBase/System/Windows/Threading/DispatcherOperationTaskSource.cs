using System;
using System.Threading.Tasks;

namespace System.Windows.Threading
{
	// Token: 0x0200018C RID: 396
	internal abstract class DispatcherOperationTaskSource
	{
		// Token: 0x06000F96 RID: 3990
		public abstract void Initialize(DispatcherOperation operation);

		// Token: 0x06000F97 RID: 3991
		public abstract Task GetTask();

		// Token: 0x06000F98 RID: 3992
		public abstract void SetCanceled();

		// Token: 0x06000F99 RID: 3993
		public abstract void SetResult(object result);

		// Token: 0x06000F9A RID: 3994
		public abstract void SetException(Exception exception);
	}
}
