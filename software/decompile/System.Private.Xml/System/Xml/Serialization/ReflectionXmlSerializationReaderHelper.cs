using System;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x020005EA RID: 1514
	internal static class ReflectionXmlSerializationReaderHelper
	{
		// Token: 0x06003D60 RID: 15712 RVA: 0x0019CEAC File Offset: 0x0019BAAC
		public static ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate GetSetMemberValueDelegateWithType<TObj, TParam>(MemberInfo memberInfo)
		{
			PropertyInfo propInfo;
			if (!typeof(TObj).IsValueType)
			{
				Action<TObj, TParam> setTypedDelegate = null;
				PropertyInfo propInfo = memberInfo as PropertyInfo;
				if (propInfo != null)
				{
					MethodInfo setMethod = propInfo.GetSetMethod(true);
					if (setMethod == null)
					{
						return delegate(object o, object p)
						{
							propInfo.SetValue(o, p);
						};
					}
					setTypedDelegate = (Action<TObj, TParam>)setMethod.CreateDelegate(typeof(Action<TObj, TParam>));
				}
				else
				{
					FieldInfo fieldInfo2 = memberInfo as FieldInfo;
					if (fieldInfo2 != null)
					{
						ParameterExpression parameterExpression = Expression.Parameter(typeof(TObj));
						ParameterExpression parameterExpression2 = Expression.Parameter(typeof(TParam));
						MemberExpression left = Expression.Field(parameterExpression, fieldInfo2);
						BinaryExpression body = Expression.Assign(left, parameterExpression2);
						setTypedDelegate = Expression.Lambda<Action<TObj, TParam>>(body, new ParameterExpression[]
						{
							parameterExpression,
							parameterExpression2
						}).Compile();
					}
				}
				return delegate(object o, object p)
				{
					setTypedDelegate((TObj)((object)o), (TParam)((object)p));
				};
			}
			propInfo = (memberInfo as PropertyInfo);
			if (propInfo != null)
			{
				return delegate(object o, object p)
				{
					propInfo.SetValue(o, p);
				};
			}
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			if (fieldInfo != null)
			{
				return delegate(object o, object p)
				{
					fieldInfo.SetValue(o, p);
				};
			}
			throw new InvalidOperationException(SR.XmlInternalError);
		}

		// Token: 0x020005EB RID: 1515
		// (Invoke) Token: 0x06003D62 RID: 15714
		public delegate void SetMemberValueDelegate(object o, object val);
	}
}
