using System;
using System.Threading.Tasks;

namespace System.Windows.Threading
{
	// Token: 0x0200018D RID: 397
	internal class DispatcherOperationTaskSource<TResult> : DispatcherOperationTaskSource
	{
		// Token: 0x06000F9C RID: 3996 RVA: 0x00057B71 File Offset: 0x00056171
		public override void Initialize(DispatcherOperation operation)
		{
			if (this._taskCompletionSource != null)
			{
				throw new InvalidOperationException();
			}
			this._taskCompletionSource = new TaskCompletionSource<TResult>(new DispatcherOperationTaskMapping(operation));
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x00057B92 File Offset: 0x00056192
		public override Task GetTask()
		{
			if (this._taskCompletionSource == null)
			{
				throw new InvalidOperationException();
			}
			return this._taskCompletionSource.Task;
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x00057BAD File Offset: 0x000561AD
		public override void SetCanceled()
		{
			if (this._taskCompletionSource == null)
			{
				throw new InvalidOperationException();
			}
			this._taskCompletionSource.SetCanceled();
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x00057BC8 File Offset: 0x000561C8
		public override void SetResult(object result)
		{
			if (this._taskCompletionSource == null)
			{
				throw new InvalidOperationException();
			}
			this._taskCompletionSource.SetResult((TResult)((object)result));
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x00057BE9 File Offset: 0x000561E9
		public override void SetException(Exception exception)
		{
			if (this._taskCompletionSource == null)
			{
				throw new InvalidOperationException();
			}
			this._taskCompletionSource.SetException(exception);
		}

		// Token: 0x040012A9 RID: 4777
		private TaskCompletionSource<TResult> _taskCompletionSource;
	}
}
