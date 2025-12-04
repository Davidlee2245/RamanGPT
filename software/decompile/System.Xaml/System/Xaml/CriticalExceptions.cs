using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace System.Xaml
{
	// Token: 0x02000058 RID: 88
	internal static class CriticalExceptions
	{
		// Token: 0x0600042E RID: 1070 RVA: 0x00028FF2 File Offset: 0x00027DF2
		internal static bool IsCriticalException(Exception ex)
		{
			ex = CriticalExceptions.Unwrap(ex);
			return ex is NullReferenceException || ex is StackOverflowException || ex is OutOfMemoryException || ex is ThreadAbortException || ex is SEHException || ex is SecurityException;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0002902F File Offset: 0x00027E2F
		internal static Exception Unwrap(Exception ex)
		{
			while (ex.InnerException != null && ex is TargetInvocationException)
			{
				ex = ex.InnerException;
			}
			return ex;
		}
	}
}
