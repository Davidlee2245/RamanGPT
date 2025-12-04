using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Windows.Threading
{
	// Token: 0x02000188 RID: 392
	public class DispatcherOperation<TResult> : DispatcherOperation
	{
		// Token: 0x06000F8A RID: 3978 RVA: 0x00057B00 File Offset: 0x00056100
		internal DispatcherOperation(Dispatcher dispatcher, DispatcherPriority priority, Func<TResult> func) : base(dispatcher, func, priority, null, 0, new DispatcherOperationTaskSource<TResult>(), true)
		{
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x00057B13 File Offset: 0x00056113
		public new Task<TResult> Task
		{
			get
			{
				return (Task<TResult>)base.Task;
			}
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00057B20 File Offset: 0x00056120
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new TaskAwaiter<TResult> GetAwaiter()
		{
			return this.Task.GetAwaiter();
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x00057B2D File Offset: 0x0005612D
		public new TResult Result
		{
			get
			{
				return (TResult)((object)base.Result);
			}
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00057B3A File Offset: 0x0005613A
		protected override object InvokeDelegateCore()
		{
			return ((Func<TResult>)this._method)();
		}
	}
}
