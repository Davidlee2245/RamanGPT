using System;
using System.Reflection;
using System.Windows.Markup;

namespace System.Xaml
{
	// Token: 0x02000034 RID: 52
	internal static class LooseTypeExtensions
	{
		// Token: 0x060001CA RID: 458 RVA: 0x00020140 File Offset: 0x0001EF40
		internal static bool AssemblyQualifiedNameEquals(Type t1, Type t2)
		{
			if (t1 == null)
			{
				return t2 == null;
			}
			if (t2 == null)
			{
				return false;
			}
			if (t1.FullName != t2.FullName)
			{
				return false;
			}
			if (t1.Assembly.FullName == t2.Assembly.FullName)
			{
				return true;
			}
			AssemblyName assemblyName = new AssemblyName(t1.Assembly.FullName);
			AssemblyName assemblyName2 = new AssemblyName(t2.Assembly.FullName);
			if (assemblyName.Name == assemblyName2.Name)
			{
				return assemblyName.CultureInfo.Equals(assemblyName2.CultureInfo) && SafeSecurityHelper.IsSameKeyToken(assemblyName.GetPublicKeyToken(), assemblyName2.GetPublicKeyToken());
			}
			return LooseTypeExtensions.IsWindowsBaseToSystemXamlComparison(t1.Assembly, t2.Assembly, assemblyName, assemblyName2);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00020200 File Offset: 0x0001F000
		private static bool IsWindowsBaseToSystemXamlComparison(Assembly a1, Assembly a2, AssemblyName name1, AssemblyName name2)
		{
			AssemblyName assemblyName = null;
			if (name1.Name == "WindowsBase" && a2 == typeof(MarkupExtension).Assembly)
			{
				assemblyName = name1;
			}
			else if (name2.Name == "WindowsBase" && a1 == typeof(MarkupExtension).Assembly)
			{
				assemblyName = name2;
			}
			return assemblyName != null && SafeSecurityHelper.IsSameKeyToken(assemblyName.GetPublicKeyToken(), LooseTypeExtensions.WindowsBaseToken);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0002027C File Offset: 0x0001F07C
		internal static bool IsAssemblyQualifiedNameAssignableFrom(Type t1, Type t2)
		{
			if (t1 == null || t2 == null)
			{
				return false;
			}
			if (LooseTypeExtensions.AssemblyQualifiedNameEquals(t1, t2))
			{
				return true;
			}
			if (LooseTypeExtensions.IsLooseSubClassOf(t2, t1))
			{
				return true;
			}
			if (t1.IsInterface)
			{
				return LooseTypeExtensions.LooselyImplementInterface(t2, t1);
			}
			if (!t1.IsGenericParameter)
			{
				return false;
			}
			Type[] genericParameterConstraints = t1.GetGenericParameterConstraints();
			for (int i = 0; i < genericParameterConstraints.Length; i++)
			{
				if (!LooseTypeExtensions.IsAssemblyQualifiedNameAssignableFrom(genericParameterConstraints[i], t2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x000202F0 File Offset: 0x0001F0F0
		private static bool LooselyImplementInterface(Type t, Type interfaceType)
		{
			Type type = t;
			while (type != null)
			{
				Type[] interfaces = type.GetInterfaces();
				for (int i = 0; i < interfaces.Length; i++)
				{
					if (LooseTypeExtensions.AssemblyQualifiedNameEquals(interfaces[i], interfaceType) || LooseTypeExtensions.LooselyImplementInterface(interfaces[i], interfaceType))
					{
						return true;
					}
				}
				type = type.BaseType;
			}
			return false;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00020340 File Offset: 0x0001F140
		private static bool IsLooseSubClassOf(Type t1, Type t2)
		{
			if (t1 == null || t2 == null)
			{
				return false;
			}
			if (LooseTypeExtensions.AssemblyQualifiedNameEquals(t1, t2))
			{
				return false;
			}
			Type baseType = t1.BaseType;
			while (baseType != null)
			{
				if (LooseTypeExtensions.AssemblyQualifiedNameEquals(baseType, t2))
				{
					return true;
				}
				baseType = baseType.BaseType;
			}
			return false;
		}

		// Token: 0x040001DD RID: 477
		private const string WindowsBase = "WindowsBase";

		// Token: 0x040001DE RID: 478
		private static readonly byte[] WindowsBaseToken = new byte[]
		{
			49,
			191,
			56,
			86,
			173,
			54,
			78,
			53
		};
	}
}
