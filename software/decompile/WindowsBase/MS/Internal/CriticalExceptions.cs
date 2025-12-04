using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000044 RID: 68
	[FriendAccessAllowed]
	internal static class CriticalExceptions
	{
		// Token: 0x06000385 RID: 901 RVA: 0x00030A09 File Offset: 0x0002F009
		[FriendAccessAllowed]
		internal static bool IsCriticalException(Exception ex)
		{
			ex = CriticalExceptions.Unwrap(ex);
			return ex is NullReferenceException || ex is StackOverflowException || ex is OutOfMemoryException || ex is ThreadAbortException || ex is SEHException || ex is SecurityException;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00030A46 File Offset: 0x0002F046
		[FriendAccessAllowed]
		internal static bool IsCriticalApplicationException(Exception ex)
		{
			ex = CriticalExceptions.Unwrap(ex);
			return ex is StackOverflowException || ex is OutOfMemoryException || ex is ThreadAbortException || ex is SecurityException;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00030A73 File Offset: 0x0002F073
		[FriendAccessAllowed]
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
