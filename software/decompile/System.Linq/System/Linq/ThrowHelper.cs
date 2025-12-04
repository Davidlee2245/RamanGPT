using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Linq
{
	// Token: 0x02000064 RID: 100
	internal static class ThrowHelper
	{
		// Token: 0x060003CB RID: 971 RVA: 0x00017206 File Offset: 0x00016206
		[DoesNotReturn]
		internal static void ThrowArgumentNullException(ExceptionArgument argument)
		{
			throw new ArgumentNullException(ThrowHelper.GetArgumentString(argument));
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00017213 File Offset: 0x00016213
		[DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument)
		{
			throw new ArgumentOutOfRangeException(ThrowHelper.GetArgumentString(argument));
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00017220 File Offset: 0x00016220
		[DoesNotReturn]
		internal static void ThrowMoreThanOneElementException()
		{
			throw new InvalidOperationException(SR.MoreThanOneElement);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0001722C File Offset: 0x0001622C
		[DoesNotReturn]
		internal static void ThrowMoreThanOneMatchException()
		{
			throw new InvalidOperationException(SR.MoreThanOneMatch);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00017238 File Offset: 0x00016238
		[DoesNotReturn]
		internal static void ThrowNoElementsException()
		{
			throw new InvalidOperationException(SR.NoElements);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00017244 File Offset: 0x00016244
		[DoesNotReturn]
		internal static void ThrowNoMatchException()
		{
			throw new InvalidOperationException(SR.NoMatch);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00012E3D File Offset: 0x00011E3D
		[DoesNotReturn]
		internal static void ThrowNotSupportedException()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00017250 File Offset: 0x00016250
		private static string GetArgumentString(ExceptionArgument argument)
		{
			switch (argument)
			{
			case ExceptionArgument.collectionSelector:
				return "collectionSelector";
			case ExceptionArgument.count:
				return "count";
			case ExceptionArgument.elementSelector:
				return "elementSelector";
			case ExceptionArgument.enumerable:
				return "enumerable";
			case ExceptionArgument.first:
				return "first";
			case ExceptionArgument.func:
				return "func";
			case ExceptionArgument.index:
				return "index";
			case ExceptionArgument.inner:
				return "inner";
			case ExceptionArgument.innerKeySelector:
				return "innerKeySelector";
			case ExceptionArgument.keySelector:
				return "keySelector";
			case ExceptionArgument.outer:
				return "outer";
			case ExceptionArgument.outerKeySelector:
				return "outerKeySelector";
			case ExceptionArgument.predicate:
				return "predicate";
			case ExceptionArgument.resultSelector:
				return "resultSelector";
			case ExceptionArgument.second:
				return "second";
			case ExceptionArgument.selector:
				return "selector";
			case ExceptionArgument.source:
				return "source";
			default:
				return string.Empty;
			}
		}
	}
}
