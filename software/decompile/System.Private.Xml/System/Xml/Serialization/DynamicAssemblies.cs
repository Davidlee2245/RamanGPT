using System;
using System.Collections;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x02000641 RID: 1601
	internal static class DynamicAssemblies
	{
		// Token: 0x06004291 RID: 17041 RVA: 0x001CA448 File Offset: 0x001C9048
		internal static bool IsTypeDynamic(Type type)
		{
			object obj = DynamicAssemblies.s_tableIsTypeDynamic[type];
			if (obj == null)
			{
				Assembly assembly = type.Assembly;
				bool flag = assembly.IsDynamic;
				if (!flag)
				{
					if (type.IsArray)
					{
						flag = DynamicAssemblies.IsTypeDynamic(type.GetElementType());
					}
					else if (type.IsGenericType)
					{
						Type[] genericArguments = type.GetGenericArguments();
						if (genericArguments != null)
						{
							foreach (Type type2 in genericArguments)
							{
								if (!(type2 == null) && !type2.IsGenericParameter)
								{
									flag = DynamicAssemblies.IsTypeDynamic(type2);
									if (flag)
									{
										break;
									}
								}
							}
						}
					}
				}
				obj = (DynamicAssemblies.s_tableIsTypeDynamic[type] = flag);
			}
			return (bool)obj;
		}

		// Token: 0x06004292 RID: 17042 RVA: 0x001CA4F0 File Offset: 0x001C90F0
		internal static bool IsTypeDynamic(Type[] arguments)
		{
			foreach (Type type in arguments)
			{
				if (DynamicAssemblies.IsTypeDynamic(type))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06004293 RID: 17043 RVA: 0x001CA51C File Offset: 0x001C911C
		internal static void Add(Assembly a)
		{
			Hashtable obj = DynamicAssemblies.s_nameToAssemblyMap;
			lock (obj)
			{
				if (DynamicAssemblies.s_assemblyToNameMap[a] == null)
				{
					Assembly left = DynamicAssemblies.s_nameToAssemblyMap[a.FullName] as Assembly;
					string text = null;
					if (left == null)
					{
						text = a.FullName;
					}
					else if (left != a)
					{
						text = a.FullName + ", " + DynamicAssemblies.s_nameToAssemblyMap.Count.ToString();
					}
					if (text != null)
					{
						DynamicAssemblies.s_nameToAssemblyMap.Add(text, a);
						DynamicAssemblies.s_assemblyToNameMap.Add(a, text);
					}
				}
			}
		}

		// Token: 0x06004294 RID: 17044 RVA: 0x001CA5D8 File Offset: 0x001C91D8
		internal static Assembly Get(string fullName)
		{
			if (DynamicAssemblies.s_nameToAssemblyMap == null)
			{
				return null;
			}
			return (Assembly)DynamicAssemblies.s_nameToAssemblyMap[fullName];
		}

		// Token: 0x06004295 RID: 17045 RVA: 0x001CA5F3 File Offset: 0x001C91F3
		internal static string GetName(Assembly a)
		{
			if (DynamicAssemblies.s_assemblyToNameMap == null)
			{
				return null;
			}
			return (string)DynamicAssemblies.s_assemblyToNameMap[a];
		}

		// Token: 0x0400237B RID: 9083
		private static readonly Hashtable s_nameToAssemblyMap = new Hashtable();

		// Token: 0x0400237C RID: 9084
		private static readonly Hashtable s_assemblyToNameMap = new Hashtable();

		// Token: 0x0400237D RID: 9085
		private static readonly Hashtable s_tableIsTypeDynamic = Hashtable.Synchronized(new Hashtable());
	}
}
