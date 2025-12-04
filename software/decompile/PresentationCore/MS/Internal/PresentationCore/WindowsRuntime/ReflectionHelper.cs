using System;
using System.Reflection;

namespace MS.Internal.PresentationCore.WindowsRuntime
{
	// Token: 0x02000394 RID: 916
	internal static class ReflectionHelper
	{
		// Token: 0x060025F8 RID: 9720 RVA: 0x001096E1 File Offset: 0x00107CE1
		public static TResult ReflectionStaticCall<TResult>(this Type type, string methodName)
		{
			MethodInfo method = type.GetMethod(methodName, Type.EmptyTypes);
			if (method == null)
			{
				throw new MissingMethodException(methodName);
			}
			return (TResult)((object)method.Invoke(null, null));
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x0010970C File Offset: 0x00107D0C
		public static TResult ReflectionStaticCall<TResult, TArg>(this Type type, string methodName, TArg arg)
		{
			MethodInfo method = type.GetMethod(methodName, new Type[]
			{
				typeof(TArg)
			});
			if (method == null)
			{
				throw new MissingMethodException(methodName);
			}
			return (TResult)((object)method.Invoke(null, new object[]
			{
				arg
			}));
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x0010975D File Offset: 0x00107D5D
		public static TResult ReflectionCall<TResult>(this object obj, string methodName)
		{
			return (TResult)((object)obj.ReflectionCall(methodName));
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x0010976B File Offset: 0x00107D6B
		public static object ReflectionCall(this object obj, string methodName)
		{
			MethodInfo method = obj.GetType().GetMethod(methodName, Type.EmptyTypes);
			if (method == null)
			{
				throw new MissingMethodException(methodName);
			}
			return method.Invoke(obj, null);
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x00109798 File Offset: 0x00107D98
		public static object ReflectionCall<TArg1>(this object obj, string methodName, TArg1 arg1)
		{
			MethodInfo method = obj.GetType().GetMethod(methodName, new Type[]
			{
				typeof(TArg1)
			});
			if (method == null)
			{
				throw new MissingMethodException(methodName);
			}
			return method.Invoke(obj, new object[]
			{
				arg1
			});
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x001097E9 File Offset: 0x00107DE9
		public static TResult ReflectionCall<TResult, TArg1>(this object obj, string methodName, TArg1 arg1)
		{
			return (TResult)((object)obj.ReflectionCall(methodName, arg1));
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x001097F8 File Offset: 0x00107DF8
		public static object ReflectionCall<TArg1, TArg2>(this object obj, string methodName, TArg1 arg1, TArg2 arg2)
		{
			MethodInfo method = obj.GetType().GetMethod(methodName, new Type[]
			{
				typeof(TArg1),
				typeof(TArg2)
			});
			if (method == null)
			{
				throw new MissingMethodException(methodName);
			}
			return method.Invoke(obj, new object[]
			{
				arg1,
				arg2
			});
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x0010985F File Offset: 0x00107E5F
		public static TResult ReflectionCall<TResult, TArg1, TArg2>(this object obj, string methodName, TArg1 arg1, TArg2 arg2)
		{
			return (TResult)((object)obj.ReflectionCall(methodName, arg1, arg2));
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x0010986F File Offset: 0x00107E6F
		public static TResult ReflectionGetField<TResult>(this object obj, string fieldName)
		{
			FieldInfo field = obj.GetType().GetField(fieldName);
			if (field == null)
			{
				throw new MissingFieldException(fieldName);
			}
			return (TResult)((object)field.GetValue(obj));
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x00109898 File Offset: 0x00107E98
		public static object ReflectionNew(this Type type)
		{
			ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
			if (constructor == null)
			{
				throw new MissingMethodException(type.FullName + "." + type.Name + "()");
			}
			return constructor.Invoke(null);
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x001098D8 File Offset: 0x00107ED8
		public static object ReflectionNew<TArg1>(this Type type, TArg1 arg1)
		{
			ConstructorInfo constructor = type.GetConstructor(new Type[]
			{
				typeof(TArg1)
			});
			if (constructor == null)
			{
				throw new MissingMethodException(string.Format("{0}.{1}({2})", type.FullName, type.Name, typeof(TArg1).Name));
			}
			return constructor.Invoke(new object[]
			{
				arg1
			});
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x00109948 File Offset: 0x00107F48
		public static object ReflectionNew<TArg1, TArg2>(this Type type, TArg1 arg1, TArg2 arg2)
		{
			ConstructorInfo constructor = type.GetConstructor(new Type[]
			{
				typeof(TArg1),
				typeof(TArg2)
			});
			if (constructor == null)
			{
				throw new MissingMethodException(string.Format("{0}.{1}({2},{3})", new object[]
				{
					type.FullName,
					type.Name,
					typeof(TArg1).Name,
					typeof(TArg2).Name
				}));
			}
			return constructor.Invoke(new object[]
			{
				arg1,
				arg2
			});
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x001099EF File Offset: 0x00107FEF
		public static TResult ReflectionGetProperty<TResult>(this object obj, string propertyName)
		{
			PropertyInfo property = obj.GetType().GetProperty(propertyName);
			if (property == null)
			{
				throw new MissingMemberException(propertyName);
			}
			return (TResult)((object)property.GetValue(obj));
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x00109A18 File Offset: 0x00108018
		public static object ReflectionGetProperty(this object obj, string propertyName)
		{
			return obj.ReflectionGetProperty(propertyName);
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x00109A21 File Offset: 0x00108021
		public static TResult ReflectionStaticGetProperty<TResult>(this Type type, string propertyName)
		{
			PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Static);
			if (property == null)
			{
				throw new MissingMemberException(propertyName);
			}
			return (TResult)((object)property.GetValue(null));
		}
	}
}
