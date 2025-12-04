using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x020005F3 RID: 1523
	internal class ReflectionXmlSerializationHelper
	{
		// Token: 0x06003D8E RID: 15758 RVA: 0x0019EFA8 File Offset: 0x0019DBA8
		public static MemberInfo GetMember(Type declaringType, string memberName)
		{
			MemberInfo[] member = declaringType.GetMember(memberName);
			if (member == null || member.Length == 0)
			{
				bool flag = false;
				Type baseType = declaringType.BaseType;
				while (baseType != null)
				{
					member = baseType.GetMember(memberName);
					if (member != null && member.Length != 0)
					{
						flag = true;
						break;
					}
					baseType = baseType.BaseType;
				}
				if (!flag)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlInternalErrorDetails, string.Format("Could not find member named {0} of type {1}", memberName, declaringType)));
				}
				declaringType = baseType;
			}
			MemberInfo result = member[0];
			if (member.Length != 1)
			{
				foreach (MemberInfo memberInfo in member)
				{
					if (declaringType == memberInfo.DeclaringType)
					{
						result = memberInfo;
						break;
					}
				}
			}
			return result;
		}
	}
}
