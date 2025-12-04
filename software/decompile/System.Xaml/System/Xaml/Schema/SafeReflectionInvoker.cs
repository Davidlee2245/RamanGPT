using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Xaml.Schema
{
	// Token: 0x0200007A RID: 122
	internal static class SafeReflectionInvoker
	{
		// Token: 0x060005E5 RID: 1509 RVA: 0x0002F680 File Offset: 0x0002E480
		public static bool IsInSystemXaml(Type type)
		{
			if (type.Assembly == SafeReflectionInvoker.SystemXaml)
			{
				return true;
			}
			if (type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				for (int i = 0; i < genericArguments.Length; i++)
				{
					if (SafeReflectionInvoker.IsInSystemXaml(genericArguments[i]))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0002F6CB File Offset: 0x0002E4CB
		internal static Delegate CreateDelegate(Type delegateType, Type targetType, string methodName)
		{
			return SafeReflectionInvoker.CreateDelegateCritical(delegateType, targetType, methodName);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0002F6D5 File Offset: 0x0002E4D5
		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		internal static Delegate CreateDelegateCritical(Type delegateType, Type targetType, string methodName)
		{
			return Delegate.CreateDelegate(delegateType, targetType, methodName);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0002F6DF File Offset: 0x0002E4DF
		internal static Delegate CreateDelegate(Type delegateType, object target, string methodName)
		{
			return SafeReflectionInvoker.CreateDelegateCritical(delegateType, target, methodName);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0002F6E9 File Offset: 0x0002E4E9
		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		internal static Delegate CreateDelegateCritical(Type delegateType, object target, string methodName)
		{
			return Delegate.CreateDelegate(delegateType, target, methodName);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0002F6F3 File Offset: 0x0002E4F3
		internal static object CreateInstance(Type type, object[] arguments)
		{
			return SafeReflectionInvoker.CreateInstanceCritical(type, arguments);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0002F6FC File Offset: 0x0002E4FC
		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		internal static object CreateInstanceCritical(Type type, object[] arguments)
		{
			return Activator.CreateInstance(type, arguments);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0002F705 File Offset: 0x0002E505
		internal static object InvokeMethod(MethodInfo method, object instance, object[] args)
		{
			return SafeReflectionInvoker.InvokeMethodCritical(method, instance, args);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0002F70F File Offset: 0x0002E50F
		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		internal static object InvokeMethodCritical(MethodInfo method, object instance, object[] args)
		{
			return method.Invoke(instance, args);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0002F71C File Offset: 0x0002E51C
		internal static bool IsSystemXamlNonPublic(MethodInfo method)
		{
			Type declaringType = method.DeclaringType;
			if (SafeReflectionInvoker.IsInSystemXaml(declaringType) && (!method.IsPublic || !declaringType.IsVisible))
			{
				return true;
			}
			if (method.IsGenericMethod)
			{
				foreach (Type type in method.GetGenericArguments())
				{
					if (SafeReflectionInvoker.IsInSystemXaml(type) && !type.IsVisible)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0400034B RID: 843
		private static readonly Assembly SystemXaml = typeof(SafeReflectionInvoker).Assembly;
	}
}
