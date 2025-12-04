using System;
using System.Globalization;
using System.Reflection;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000A6 RID: 166
	internal class AttachedPropertyMethodSelector : Binder
	{
		// Token: 0x06000560 RID: 1376 RVA: 0x00036634 File Offset: 0x00034C34
		public override MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers)
		{
			if (types != null)
			{
				foreach (MethodBase methodBase in match)
				{
					if (AttachedPropertyMethodSelector.ParametersMatch(methodBase.GetParameters(), types))
					{
						return methodBase;
					}
				}
				return null;
			}
			if (match.Length > 1)
			{
				throw new AmbiguousMatchException();
			}
			return match[0];
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00036678 File Offset: 0x00034C78
		private static bool ParametersMatch(ParameterInfo[] parameters, Type[] types)
		{
			if (parameters.Length != types.Length)
			{
				return false;
			}
			bool flag = true;
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				Type right = types[i];
				if (parameterInfo.ParameterType != right)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
			flag = true;
			for (int j = 0; j < parameters.Length; j++)
			{
				ParameterInfo parameterInfo2 = parameters[j];
				if (!types[j].IsAssignableFrom(parameterInfo2.ParameterType))
				{
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000366E7 File Offset: 0x00034CE7
		public override MethodBase BindToMethod(BindingFlags bindingAttr, MethodBase[] match, ref object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] names, out object state)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x000366E7 File Offset: 0x00034CE7
		public override FieldInfo BindToField(BindingFlags bindingAttr, FieldInfo[] match, object value, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x000366E7 File Offset: 0x00034CE7
		public override object ChangeType(object value, Type type, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x000366E7 File Offset: 0x00034CE7
		public override void ReorderArgumentArray(ref object[] args, object state)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x000366E7 File Offset: 0x00034CE7
		public override PropertyInfo SelectProperty(BindingFlags bindingAttr, PropertyInfo[] match, Type returnType, Type[] indexes, ParameterModifier[] modifiers)
		{
			throw new NotImplementedException();
		}
	}
}
