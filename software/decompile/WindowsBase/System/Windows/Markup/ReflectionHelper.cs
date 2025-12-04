using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using MS.Internal;
using MS.Internal.WindowsBase;

namespace System.Windows.Markup
{
	// Token: 0x020001A8 RID: 424
	internal static class ReflectionHelper
	{
		// Token: 0x0600106A RID: 4202 RVA: 0x0005BA10 File Offset: 0x0005A010
		internal static Type GetQualifiedType(string typeName)
		{
			string[] array = typeName.Split(new char[]
			{
				','
			}, 2);
			Type result = null;
			if (array.Length == 1)
			{
				result = Type.GetType(array[0]);
			}
			else
			{
				if (array.Length != 2)
				{
					throw new InvalidOperationException(SR.Get("QualifiedNameHasWrongFormat", new object[]
					{
						typeName
					}));
				}
				Assembly assembly = null;
				try
				{
					assembly = ReflectionHelper.LoadAssembly(array[1].TrimStart(), null);
				}
				catch (Exception ex)
				{
					if (CriticalExceptions.IsCriticalException(ex))
					{
						throw;
					}
					assembly = null;
				}
				if (assembly != null)
				{
					try
					{
						result = assembly.GetType(array[0]);
					}
					catch (ArgumentException)
					{
						assembly = null;
					}
				}
			}
			return result;
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x0005BABC File Offset: 0x0005A0BC
		internal static bool IsNullableType(Type type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0005BAE0 File Offset: 0x0005A0E0
		internal static bool IsInternalType(Type type)
		{
			Type left = type;
			while (type.IsNestedAssembly || type.IsNestedFamORAssem || (left != type && type.IsNestedPublic))
			{
				type = type.DeclaringType;
			}
			return type.IsNotPublic || (left != type && type.IsPublic);
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x0005BB35 File Offset: 0x0005A135
		internal static bool IsPublicType(Type type)
		{
			while (type.IsNestedPublic)
			{
				type = type.DeclaringType;
			}
			return type.IsPublic;
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x0005BB4F File Offset: 0x0005A14F
		internal static Type GetFrameworkType(string assemblyName, Type type)
		{
			return type;
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x0005BB52 File Offset: 0x0005A152
		internal static Type GetMscorlibType(Type type)
		{
			return ReflectionHelper.GetFrameworkType("mscorlib", type);
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x0005BB5F File Offset: 0x0005A15F
		internal static Type GetSystemType(Type type)
		{
			return ReflectionHelper.GetFrameworkType("System", type);
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x0005BB6C File Offset: 0x0005A16C
		internal static Type GetReflectionType(object item)
		{
			if (item == null)
			{
				return null;
			}
			ICustomTypeProvider customTypeProvider = item as ICustomTypeProvider;
			if (customTypeProvider == null)
			{
				return item.GetType();
			}
			return customTypeProvider.GetCustomType();
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0005BB98 File Offset: 0x0005A198
		internal static string GetTypeConverterAttributeData(Type type, out Type converterType)
		{
			bool flag = false;
			return ReflectionHelper.GetCustomAttributeData(type, ReflectionHelper.GetSystemType(typeof(TypeConverterAttribute)), true, ref flag, out converterType);
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x0005BBC0 File Offset: 0x0005A1C0
		internal static string GetTypeConverterAttributeData(MemberInfo mi, out Type converterType)
		{
			return ReflectionHelper.GetCustomAttributeData(mi, ReflectionHelper.GetSystemType(typeof(TypeConverterAttribute)), out converterType);
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x0005BBD8 File Offset: 0x0005A1D8
		private static string GetCustomAttributeData(MemberInfo mi, Type attrType, out Type typeValue)
		{
			string customAttributeData = ReflectionHelper.GetCustomAttributeData(CustomAttributeData.GetCustomAttributes(mi), attrType, out typeValue, true, false);
			if (customAttributeData != null)
			{
				return customAttributeData;
			}
			return string.Empty;
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x0005BC00 File Offset: 0x0005A200
		private static string GetCustomAttributeData(IList<CustomAttributeData> list, Type attrType, out Type typeValue, bool allowTypeAlso, bool allowZeroArgs)
		{
			typeValue = null;
			string text = null;
			for (int i = 0; i < list.Count; i++)
			{
				text = ReflectionHelper.GetCustomAttributeData(list[i], attrType, out typeValue, allowTypeAlso, false, allowZeroArgs);
				if (text != null)
				{
					break;
				}
			}
			return text;
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x0005BC3C File Offset: 0x0005A23C
		internal static string GetCustomAttributeData(Type t, Type attrType, bool allowTypeAlso, ref bool attributeDataFound, out Type typeValue)
		{
			typeValue = null;
			attributeDataFound = false;
			Type type = t;
			string result = null;
			while (type != null && !attributeDataFound)
			{
				IList<CustomAttributeData> customAttributes = CustomAttributeData.GetCustomAttributes(type);
				int num = 0;
				while (num < customAttributes.Count && !attributeDataFound)
				{
					CustomAttributeData customAttributeData = customAttributes[num];
					if (customAttributeData.Constructor.ReflectedType == attrType)
					{
						attributeDataFound = true;
						result = ReflectionHelper.GetCustomAttributeData(customAttributeData, attrType, out typeValue, allowTypeAlso, false, false);
					}
					num++;
				}
				if (!attributeDataFound)
				{
					type = type.BaseType;
				}
			}
			return result;
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x0005BCBC File Offset: 0x0005A2BC
		private static string GetCustomAttributeData(CustomAttributeData cad, Type attrType, out Type typeValue, bool allowTypeAlso, bool noArgs, bool zeroArgsAllowed)
		{
			string text = null;
			typeValue = null;
			if (cad.Constructor.ReflectedType == attrType)
			{
				IList<CustomAttributeTypedArgument> constructorArguments = cad.ConstructorArguments;
				if (constructorArguments.Count == 1 && !noArgs)
				{
					CustomAttributeTypedArgument customAttributeTypedArgument = constructorArguments[0];
					text = (customAttributeTypedArgument.Value as string);
					if (text == null && allowTypeAlso && customAttributeTypedArgument.ArgumentType == typeof(Type))
					{
						typeValue = (customAttributeTypedArgument.Value as Type);
						text = typeValue.AssemblyQualifiedName;
					}
					if (text == null)
					{
						throw new ArgumentException(SR.Get("ParserAttributeArgsLow", new object[]
						{
							attrType.Name
						}));
					}
				}
				else
				{
					if (constructorArguments.Count != 0)
					{
						throw new ArgumentException(SR.Get("ParserAttributeArgsHigh", new object[]
						{
							attrType.Name
						}));
					}
					if (!noArgs && !zeroArgsAllowed)
					{
						throw new ArgumentException(SR.Get("ParserAttributeArgsLow", new object[]
						{
							attrType.Name
						}));
					}
					text = string.Empty;
				}
			}
			return text;
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x0005BDBC File Offset: 0x0005A3BC
		internal static void ResetCacheForAssembly(string assemblyName)
		{
			string key = assemblyName.ToUpper(CultureInfo.InvariantCulture);
			ReflectionHelper._loadedAssembliesHash[key] = null;
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x0005BDE1 File Offset: 0x0005A3E1
		internal static Assembly LoadAssembly(string assemblyName, string assemblyPath)
		{
			return ReflectionHelper.LoadAssemblyHelper(assemblyName, assemblyPath);
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x0005BDEA File Offset: 0x0005A3EA
		internal static Assembly GetAlreadyLoadedAssembly(string assemblyNameLookup)
		{
			return (Assembly)ReflectionHelper._loadedAssembliesHash[assemblyNameLookup];
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x0005BDFC File Offset: 0x0005A3FC
		private static Assembly LoadAssemblyHelper(string assemblyGivenName, string assemblyPath)
		{
			AssemblyName assemblyName = new AssemblyName(assemblyGivenName);
			string text = assemblyName.Name;
			text = text.ToUpper(CultureInfo.InvariantCulture);
			Assembly assembly = (Assembly)ReflectionHelper._loadedAssembliesHash[text];
			if (assembly != null)
			{
				if (assemblyName.Version != null)
				{
					AssemblyName assemblyName2 = new AssemblyName(assembly.FullName);
					if (!AssemblyName.ReferenceMatchesDefinition(assemblyName, assemblyName2))
					{
						string text2 = assemblyName.ToString();
						string text3 = assemblyName2.ToString();
						throw new InvalidOperationException(SR.Get("ParserAssemblyLoadVersionMismatch", new object[]
						{
							text2,
							text3
						}));
					}
				}
			}
			else
			{
				if (string.IsNullOrEmpty(assemblyPath))
				{
					assembly = SafeSecurityHelper.GetLoadedAssembly(assemblyName);
				}
				if (assembly == null)
				{
					if (!string.IsNullOrEmpty(assemblyPath))
					{
						assembly = Assembly.LoadFile(assemblyPath);
					}
					else
					{
						try
						{
							assembly = Assembly.Load(assemblyGivenName);
						}
						catch (FileNotFoundException)
						{
							assembly = null;
						}
					}
				}
				if (assembly != null)
				{
					ReflectionHelper._loadedAssembliesHash[text] = assembly;
				}
			}
			return assembly;
		}

		// Token: 0x040013AC RID: 5036
		private const string SystemReflectionAssemblyName = "System";

		// Token: 0x040013AD RID: 5037
		internal const string MscorlibReflectionAssemblyName = "mscorlib";

		// Token: 0x040013AE RID: 5038
		private static Hashtable _loadedAssembliesHash = new Hashtable(8);
	}
}
