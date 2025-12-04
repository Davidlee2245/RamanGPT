using System;
using System.Threading;

namespace System.Windows.Threading
{
	// Token: 0x0200017A RID: 378
	internal class ExceptionWrapper
	{
		// Token: 0x06000EAD RID: 3757 RVA: 0x00022FCE File Offset: 0x000215CE
		internal ExceptionWrapper()
		{
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x0005490C File Offset: 0x00052F0C
		public object TryCatchWhen(object source, Delegate callback, object args, int numArgs, Delegate catchHandler)
		{
			object result = null;
			try
			{
				result = this.InternalRealCall(callback, args, numArgs);
			}
			catch (Exception e) when (this.FilterException(source, e))
			{
				if (!this.CatchException(source, e, catchHandler))
				{
					throw;
				}
			}
			return result;
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00054964 File Offset: 0x00052F64
		private object InternalRealCall(Delegate callback, object args, int numArgs)
		{
			object result = null;
			int num = numArgs;
			object obj = args;
			if (numArgs == -1)
			{
				object[] array = (object[])args;
				if (array == null || array.Length == 0)
				{
					num = 0;
				}
				else if (array.Length == 1)
				{
					num = 1;
					obj = array[0];
				}
			}
			if (num == 0)
			{
				Action action = callback as Action;
				if (action != null)
				{
					action();
				}
				else
				{
					Dispatcher.ShutdownCallback shutdownCallback = callback as Dispatcher.ShutdownCallback;
					if (shutdownCallback != null)
					{
						shutdownCallback();
					}
					else
					{
						result = callback.DynamicInvoke(Array.Empty<object>());
					}
				}
			}
			else if (num == 1)
			{
				DispatcherOperationCallback dispatcherOperationCallback = callback as DispatcherOperationCallback;
				if (dispatcherOperationCallback != null)
				{
					result = dispatcherOperationCallback(obj);
				}
				else
				{
					SendOrPostCallback sendOrPostCallback = callback as SendOrPostCallback;
					if (sendOrPostCallback != null)
					{
						sendOrPostCallback(obj);
					}
					else if (numArgs == -1)
					{
						result = callback.DynamicInvoke((object[])args);
					}
					else
					{
						result = callback.DynamicInvoke(new object[]
						{
							args
						});
					}
				}
			}
			else
			{
				result = callback.DynamicInvoke((object[])args);
			}
			return result;
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00054A3C File Offset: 0x0005303C
		private bool FilterException(object source, Exception e)
		{
			bool result = this.Catch != null;
			if (this.Filter != null)
			{
				result = this.Filter(source, e);
			}
			return result;
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00054A6A File Offset: 0x0005306A
		private bool CatchException(object source, Exception e, Delegate catchHandler)
		{
			if (catchHandler != null)
			{
				if (catchHandler is DispatcherOperationCallback)
				{
					((DispatcherOperationCallback)catchHandler)(null);
				}
				else
				{
					catchHandler.DynamicInvoke(null);
				}
			}
			return this.Catch != null && this.Catch(source, e);
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000EB2 RID: 3762 RVA: 0x00054AA8 File Offset: 0x000530A8
		// (remove) Token: 0x06000EB3 RID: 3763 RVA: 0x00054AE0 File Offset: 0x000530E0
		public event ExceptionWrapper.CatchHandler Catch;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000EB4 RID: 3764 RVA: 0x00054B18 File Offset: 0x00053118
		// (remove) Token: 0x06000EB5 RID: 3765 RVA: 0x00054B50 File Offset: 0x00053150
		public event ExceptionWrapper.FilterHandler Filter;

		// Token: 0x02000320 RID: 800
		// (Invoke) Token: 0x060016EC RID: 5868
		public delegate bool CatchHandler(object source, Exception e);

		// Token: 0x02000321 RID: 801
		// (Invoke) Token: 0x060016F0 RID: 5872
		public delegate bool FilterHandler(object source, Exception e);
	}
}
