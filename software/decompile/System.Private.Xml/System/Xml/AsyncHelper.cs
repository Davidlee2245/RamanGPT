using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x0200007B RID: 123
	internal static class AsyncHelper
	{
		// Token: 0x06000873 RID: 2163 RVA: 0x000856D5 File Offset: 0x000842D5
		public static bool IsSuccess(this Task task)
		{
			return task.IsCompletedSuccessfully;
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x000856DD File Offset: 0x000842DD
		public static Task CallVoidFuncWhenFinishAsync<TArg>(this Task task, Action<TArg> func, TArg arg)
		{
			if (task.IsSuccess())
			{
				func(arg);
				return Task.CompletedTask;
			}
			return task.CallVoidFuncWhenFinishCoreAsync(func, arg);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x000856FC File Offset: 0x000842FC
		private static Task CallVoidFuncWhenFinishCoreAsync<TArg>(this Task task, Action<TArg> func, TArg arg)
		{
			AsyncHelper.<CallVoidFuncWhenFinishCoreAsync>d__5<TArg> <CallVoidFuncWhenFinishCoreAsync>d__;
			<CallVoidFuncWhenFinishCoreAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<CallVoidFuncWhenFinishCoreAsync>d__.task = task;
			<CallVoidFuncWhenFinishCoreAsync>d__.func = func;
			<CallVoidFuncWhenFinishCoreAsync>d__.arg = arg;
			<CallVoidFuncWhenFinishCoreAsync>d__.<>1__state = -1;
			<CallVoidFuncWhenFinishCoreAsync>d__.<>t__builder.Start<AsyncHelper.<CallVoidFuncWhenFinishCoreAsync>d__5<TArg>>(ref <CallVoidFuncWhenFinishCoreAsync>d__);
			return <CallVoidFuncWhenFinishCoreAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0008574F File Offset: 0x0008434F
		public static Task<bool> ReturnTrueTaskWhenFinishAsync(this Task task)
		{
			if (!task.IsSuccess())
			{
				return task.ReturnTrueTaskWhenFinishCoreAsync();
			}
			return AsyncHelper.DoneTaskTrue;
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00085768 File Offset: 0x00084368
		private static Task<bool> ReturnTrueTaskWhenFinishCoreAsync(this Task task)
		{
			AsyncHelper.<ReturnTrueTaskWhenFinishCoreAsync>d__7 <ReturnTrueTaskWhenFinishCoreAsync>d__;
			<ReturnTrueTaskWhenFinishCoreAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ReturnTrueTaskWhenFinishCoreAsync>d__.task = task;
			<ReturnTrueTaskWhenFinishCoreAsync>d__.<>1__state = -1;
			<ReturnTrueTaskWhenFinishCoreAsync>d__.<>t__builder.Start<AsyncHelper.<ReturnTrueTaskWhenFinishCoreAsync>d__7>(ref <ReturnTrueTaskWhenFinishCoreAsync>d__);
			return <ReturnTrueTaskWhenFinishCoreAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x000857AB File Offset: 0x000843AB
		public static Task CallTaskFuncWhenFinishAsync<TArg>(this Task task, Func<TArg, Task> func, TArg arg)
		{
			if (!task.IsSuccess())
			{
				return AsyncHelper.CallTaskFuncWhenFinishCoreAsync<TArg>(task, func, arg);
			}
			return func(arg);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x000857C8 File Offset: 0x000843C8
		private static Task CallTaskFuncWhenFinishCoreAsync<TArg>(Task task, Func<TArg, Task> func, TArg arg)
		{
			AsyncHelper.<CallTaskFuncWhenFinishCoreAsync>d__9<TArg> <CallTaskFuncWhenFinishCoreAsync>d__;
			<CallTaskFuncWhenFinishCoreAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<CallTaskFuncWhenFinishCoreAsync>d__.task = task;
			<CallTaskFuncWhenFinishCoreAsync>d__.func = func;
			<CallTaskFuncWhenFinishCoreAsync>d__.arg = arg;
			<CallTaskFuncWhenFinishCoreAsync>d__.<>1__state = -1;
			<CallTaskFuncWhenFinishCoreAsync>d__.<>t__builder.Start<AsyncHelper.<CallTaskFuncWhenFinishCoreAsync>d__9<TArg>>(ref <CallTaskFuncWhenFinishCoreAsync>d__);
			return <CallTaskFuncWhenFinishCoreAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0008581B File Offset: 0x0008441B
		public static Task<bool> CallBoolTaskFuncWhenFinishAsync<TArg>(this Task task, Func<TArg, Task<bool>> func, TArg arg)
		{
			if (!task.IsSuccess())
			{
				return task.CallBoolTaskFuncWhenFinishCoreAsync(func, arg);
			}
			return func(arg);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00085838 File Offset: 0x00084438
		private static Task<bool> CallBoolTaskFuncWhenFinishCoreAsync<TArg>(this Task task, Func<TArg, Task<bool>> func, TArg arg)
		{
			AsyncHelper.<CallBoolTaskFuncWhenFinishCoreAsync>d__11<TArg> <CallBoolTaskFuncWhenFinishCoreAsync>d__;
			<CallBoolTaskFuncWhenFinishCoreAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<CallBoolTaskFuncWhenFinishCoreAsync>d__.task = task;
			<CallBoolTaskFuncWhenFinishCoreAsync>d__.func = func;
			<CallBoolTaskFuncWhenFinishCoreAsync>d__.arg = arg;
			<CallBoolTaskFuncWhenFinishCoreAsync>d__.<>1__state = -1;
			<CallBoolTaskFuncWhenFinishCoreAsync>d__.<>t__builder.Start<AsyncHelper.<CallBoolTaskFuncWhenFinishCoreAsync>d__11<TArg>>(ref <CallBoolTaskFuncWhenFinishCoreAsync>d__);
			return <CallBoolTaskFuncWhenFinishCoreAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0008588B File Offset: 0x0008448B
		public static Task<bool> ContinueBoolTaskFuncWhenFalseAsync<TArg>(this Task<bool> task, Func<TArg, Task<bool>> func, TArg arg)
		{
			if (!task.IsSuccess())
			{
				return AsyncHelper.ContinueBoolTaskFuncWhenFalseCoreAsync<TArg>(task, func, arg);
			}
			if (!task.Result)
			{
				return func(arg);
			}
			return AsyncHelper.DoneTaskTrue;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x000858B4 File Offset: 0x000844B4
		private static Task<bool> ContinueBoolTaskFuncWhenFalseCoreAsync<TArg>(Task<bool> task, Func<TArg, Task<bool>> func, TArg arg)
		{
			AsyncHelper.<ContinueBoolTaskFuncWhenFalseCoreAsync>d__13<TArg> <ContinueBoolTaskFuncWhenFalseCoreAsync>d__;
			<ContinueBoolTaskFuncWhenFalseCoreAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ContinueBoolTaskFuncWhenFalseCoreAsync>d__.task = task;
			<ContinueBoolTaskFuncWhenFalseCoreAsync>d__.func = func;
			<ContinueBoolTaskFuncWhenFalseCoreAsync>d__.arg = arg;
			<ContinueBoolTaskFuncWhenFalseCoreAsync>d__.<>1__state = -1;
			<ContinueBoolTaskFuncWhenFalseCoreAsync>d__.<>t__builder.Start<AsyncHelper.<ContinueBoolTaskFuncWhenFalseCoreAsync>d__13<TArg>>(ref <ContinueBoolTaskFuncWhenFalseCoreAsync>d__);
			return <ContinueBoolTaskFuncWhenFalseCoreAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04000224 RID: 548
		public static readonly Task<bool> DoneTaskTrue = Task.FromResult<bool>(true);

		// Token: 0x04000225 RID: 549
		public static readonly Task<bool> DoneTaskFalse = Task.FromResult<bool>(false);

		// Token: 0x04000226 RID: 550
		public static readonly Task<int> DoneTaskZero = Task.FromResult<int>(0);
	}
}
