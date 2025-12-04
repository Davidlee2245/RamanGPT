using System;
using System.Reflection;

namespace System.Xml.Extensions
{
	// Token: 0x020002AC RID: 684
	internal static class ExtensionMethods
	{
		// Token: 0x06001CE4 RID: 7396 RVA: 0x0010187A File Offset: 0x0010047A
		internal static ConstructorInfo GetConstructor(this Type type, BindingFlags bindingFlags, Type[] parameterTypes)
		{
			return type.GetConstructor(bindingFlags, null, parameterTypes, null);
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x00101886 File Offset: 0x00100486
		internal static MethodInfo GetMethod(this Type type, string methodName, BindingFlags bindingFlags, Type[] parameterTypes)
		{
			return type.GetMethod(methodName, bindingFlags, null, parameterTypes, null);
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x00101894 File Offset: 0x00100494
		internal static Uri ToUri(string s)
		{
			if (s != null && s.Length > 0)
			{
				s = s.Trim(new char[]
				{
					' ',
					'\t',
					'\n',
					'\r'
				});
				if (s.Length == 0 || s.IndexOf("##", StringComparison.Ordinal) != -1)
				{
					throw new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Uri"));
				}
			}
			Uri result;
			if (!Uri.TryCreate(s, UriKind.RelativeOrAbsolute, out result))
			{
				throw new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Uri"));
			}
			return result;
		}
	}
}
