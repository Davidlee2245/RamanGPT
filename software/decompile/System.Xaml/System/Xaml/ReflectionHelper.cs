using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace System.Xaml
{
	// Token: 0x02000054 RID: 84
	internal static class ReflectionHelper
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00028790 File Offset: 0x00027590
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

		// Token: 0x06000410 RID: 1040 RVA: 0x0002883C File Offset: 0x0002763C
		internal static bool IsNullableType(Type type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00028860 File Offset: 0x00027660
		internal static bool IsInternalType(Type type)
		{
			Type left = type;
			while (type.IsNestedAssembly || type.IsNestedFamORAssem || (left != type && type.IsNestedPublic))
			{
				type = type.DeclaringType;
			}
			return type.IsNotPublic || (left != type && type.IsPublic);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000288B5 File Offset: 0x000276B5
		internal static bool IsPublicType(Type type)
		{
			while (type.IsNestedPublic)
			{
				type = type.DeclaringType;
			}
			return type.IsPublic;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x000288CF File Offset: 0x000276CF
		internal static Type GetFrameworkType(string assemblyName, Type type)
		{
			return type;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x000288D2 File Offset: 0x000276D2
		internal static Type GetMscorlibType(Type type)
		{
			return ReflectionHelper.GetFrameworkType("mscorlib", type);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x000288DF File Offset: 0x000276DF
		internal static Type GetSystemType(Type type)
		{
			return ReflectionHelper.GetFrameworkType("System", type);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000288EC File Offset: 0x000276EC
		internal static string GetTypeConverterAttributeData(Type type, out Type converterType)
		{
			bool flag = false;
			return ReflectionHelper.GetCustomAttributeData(type, ReflectionHelper.GetSystemType(typeof(TypeConverterAttribute)), true, ref flag, out converterType);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00028914 File Offset: 0x00027714
		internal static string GetTypeConverterAttributeData(MemberInfo mi, out Type converterType)
		{
			return ReflectionHelper.GetCustomAttributeData(mi, ReflectionHelper.GetSystemType(typeof(TypeConverterAttribute)), out converterType);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0002892C File Offset: 0x0002772C
		private static string GetCustomAttributeData(MemberInfo mi, Type attrType, out Type typeValue)
		{
			string customAttributeData = ReflectionHelper.GetCustomAttributeData(CustomAttributeData.GetCustomAttributes(mi), attrType, out typeValue, true, false);
			if (customAttributeData != null)
			{
				return customAttributeData;
			}
			return string.Empty;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00028954 File Offset: 0x00027754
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

		// Token: 0x0600041A RID: 1050 RVA: 0x00028990 File Offset: 0x00027790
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

		// Token: 0x0600041B RID: 1051 RVA: 0x00028A10 File Offset: 0x00027810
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

		// Token: 0x0600041C RID: 1052 RVA: 0x00028B10 File Offset: 0x00027910
		internal static void ResetCacheForAssembly(string assemblyName)
		{
			string key = assemblyName.ToUpper(CultureInfo.InvariantCulture);
			ReflectionHelper._loadedAssembliesHash[key] = null;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00028B35 File Offset: 0x00027935
		internal static Assembly LoadAssembly(string assemblyName, string assemblyPath)
		{
			return ReflectionHelper.LoadAssemblyHelper(assemblyName, assemblyPath);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00028B3E File Offset: 0x0002793E
		internal static Assembly GetAlreadyLoadedAssembly(string assemblyNameLookup)
		{
			return (Assembly)ReflectionHelper._loadedAssembliesHash[assemblyNameLookup];
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00028B50 File Offset: 0x00027950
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

		// Token: 0x040002A0 RID: 672
		private const string SystemReflectionAssemblyName = "System";

		// Token: 0x040002A1 RID: 673
		internal const string MscorlibReflectionAssemblyName = "mscorlib";

		// Token: 0x040002A2 RID: 674
		private static Hashtable _loadedAssembliesHash = new Hashtable(8);
	}
}
