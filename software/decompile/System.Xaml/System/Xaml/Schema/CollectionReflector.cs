using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace System.Xaml.Schema
{
	// Token: 0x02000075 RID: 117
	internal static class CollectionReflector
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x0002E194 File Offset: 0x0002CF94
		internal static XamlCollectionKind LookupCollectionKind(Type type, out MethodInfo addMethod)
		{
			addMethod = null;
			if (type.IsArray)
			{
				return XamlCollectionKind.Array;
			}
			if (!typeof(IEnumerable).IsAssignableFrom(type) && CollectionReflector.LookupEnumeratorMethod(type) == null)
			{
				return XamlCollectionKind.None;
			}
			if (typeof(IDictionary).IsAssignableFrom(type))
			{
				return XamlCollectionKind.Dictionary;
			}
			if (CollectionReflector.TryGetIDictionaryAdder(type, out addMethod))
			{
				return XamlCollectionKind.Dictionary;
			}
			if (typeof(IList).IsAssignableFrom(type))
			{
				return XamlCollectionKind.Collection;
			}
			if (CollectionReflector.TryGetICollectionAdder(type, out addMethod))
			{
				return XamlCollectionKind.Collection;
			}
			if (CollectionReflector.TryGetDictionaryAdder(type, false, out addMethod))
			{
				return XamlCollectionKind.Dictionary;
			}
			if (CollectionReflector.TryGetCollectionAdder(type, false, out addMethod))
			{
				return XamlCollectionKind.Collection;
			}
			return XamlCollectionKind.None;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0002E228 File Offset: 0x0002D028
		internal static MethodInfo LookupAddMethod(Type type, XamlCollectionKind collectionKind)
		{
			MethodInfo methodInfo = null;
			if (collectionKind != XamlCollectionKind.Collection)
			{
				if (collectionKind == XamlCollectionKind.Dictionary)
				{
					if (CollectionReflector.TryGetDictionaryAdder(type, true, out methodInfo) && methodInfo == null)
					{
						throw new XamlSchemaException(SR.Get("AmbiguousDictionaryItemType", new object[]
						{
							type
						}));
					}
				}
			}
			else if (CollectionReflector.TryGetCollectionAdder(type, true, out methodInfo) && methodInfo == null)
			{
				throw new XamlSchemaException(SR.Get("AmbiguousCollectionItemType", new object[]
				{
					type
				}));
			}
			return methodInfo;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0002E2A0 File Offset: 0x0002D0A0
		private static bool TryGetICollectionAdder(Type type, out MethodInfo addMethod)
		{
			bool result = false;
			Type genericInterface = CollectionReflector.GetGenericInterface(type, typeof(ICollection<>), out result);
			if (genericInterface != null)
			{
				addMethod = genericInterface.GetMethod("Add");
				return true;
			}
			addMethod = null;
			return result;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0002E2E0 File Offset: 0x0002D0E0
		private static bool TryGetCollectionAdder(Type type, bool mayBeICollection, out MethodInfo addMethod)
		{
			bool flag = false;
			if (mayBeICollection && CollectionReflector.TryGetICollectionAdder(type, out addMethod))
			{
				if (addMethod != null)
				{
					return true;
				}
				flag = true;
			}
			bool flag2 = false;
			addMethod = CollectionReflector.GetAddMethod(type, 1, out flag2);
			if (addMethod == null && typeof(IList).IsAssignableFrom(type))
			{
				addMethod = CollectionReflector.IListAddMethod;
			}
			if (addMethod != null)
			{
				return true;
			}
			if (flag2 || flag)
			{
				addMethod = CollectionReflector.GetMethod(type, "Add", CollectionReflector.TypeOfObjectArray);
				return true;
			}
			return false;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0002E360 File Offset: 0x0002D160
		private static bool TryGetIDictionaryAdder(Type type, out MethodInfo addMethod)
		{
			bool result = false;
			Type genericInterface = CollectionReflector.GetGenericInterface(type, typeof(IDictionary<, >), out result);
			if (genericInterface != null)
			{
				addMethod = CollectionReflector.GetPublicMethod(genericInterface, "Add", 2);
				return true;
			}
			addMethod = null;
			return result;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0002E3A0 File Offset: 0x0002D1A0
		private static bool TryGetDictionaryAdder(Type type, bool mayBeIDictionary, out MethodInfo addMethod)
		{
			bool flag = false;
			if (mayBeIDictionary && CollectionReflector.TryGetIDictionaryAdder(type, out addMethod))
			{
				if (addMethod != null)
				{
					return true;
				}
				flag = true;
			}
			bool flag2 = false;
			addMethod = CollectionReflector.GetAddMethod(type, 2, out flag2);
			if (addMethod == null && typeof(IDictionary).IsAssignableFrom(type))
			{
				addMethod = CollectionReflector.IDictionaryAddMethod;
			}
			if (addMethod != null)
			{
				return true;
			}
			if (flag2 || flag)
			{
				addMethod = CollectionReflector.GetMethod(type, "Add", CollectionReflector.TypeOfTwoObjectArray);
				return true;
			}
			return false;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0002E41F File Offset: 0x0002D21F
		internal static MethodInfo GetAddMethod(Type type, Type contentType)
		{
			return CollectionReflector.GetMethod(type, "Add", new Type[]
			{
				contentType
			});
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0002E436 File Offset: 0x0002D236
		internal static MethodInfo GetEnumeratorMethod(Type type)
		{
			if (typeof(IEnumerable).IsAssignableFrom(type))
			{
				return CollectionReflector.IEnumerableGetEnumeratorMethod;
			}
			return CollectionReflector.LookupEnumeratorMethod(type);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0002E458 File Offset: 0x0002D258
		internal static MethodInfo GetIsReadOnlyMethod(Type collectionType, Type itemType)
		{
			Type type = typeof(ICollection<>).MakeGenericType(new Type[]
			{
				itemType
			});
			if (type.IsAssignableFrom(collectionType))
			{
				return type.GetProperty("IsReadOnly").GetGetMethod();
			}
			return null;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0002E49C File Offset: 0x0002D29C
		private static MethodInfo LookupEnumeratorMethod(Type type)
		{
			MethodInfo methodInfo = CollectionReflector.GetMethod(type, "GetEnumerator", Type.EmptyTypes);
			if (methodInfo != null && !typeof(IEnumerator).IsAssignableFrom(methodInfo.ReturnType))
			{
				methodInfo = null;
			}
			return methodInfo;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0002E4E0 File Offset: 0x0002D2E0
		private static Type GetGenericInterface(Type type, Type interfaceType, out bool hasMultiple)
		{
			Type type2 = null;
			hasMultiple = false;
			if (type.IsGenericType && type.GetGenericTypeDefinition() == interfaceType)
			{
				return type;
			}
			foreach (Type type3 in type.GetInterfaces())
			{
				if (type3.IsGenericType && type3.GetGenericTypeDefinition() == interfaceType)
				{
					if (type2 != null)
					{
						hasMultiple = true;
						return null;
					}
					type2 = type3;
				}
			}
			return type2;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0002E54C File Offset: 0x0002D34C
		private static MethodInfo GetAddMethod(Type type, int paramCount, out bool hasMoreThanOne)
		{
			MethodInfo methodInfo = null;
			MemberInfo[] member = type.GetMember("Add", MemberTypes.Method, CollectionReflector.GetBindingFlags(type));
			if (member != null)
			{
				foreach (MethodInfo methodInfo2 in member)
				{
					if (TypeReflector.IsPublicOrInternal(methodInfo2))
					{
						ParameterInfo[] parameters = methodInfo2.GetParameters();
						if (parameters != null && parameters.Length == paramCount)
						{
							if (methodInfo != null)
							{
								hasMoreThanOne = true;
								return null;
							}
							methodInfo = methodInfo2;
						}
					}
				}
			}
			hasMoreThanOne = false;
			return methodInfo;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0002E5C0 File Offset: 0x0002D3C0
		private static BindingFlags GetBindingFlags(Type type)
		{
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
			if (!type.IsVisible)
			{
				bindingFlags |= BindingFlags.NonPublic;
			}
			return bindingFlags;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0002E5E0 File Offset: 0x0002D3E0
		private static MethodInfo GetMethod(Type type, string name, Type[] argTypes)
		{
			MethodInfo methodInfo = type.GetMethod(name, CollectionReflector.GetBindingFlags(type), null, argTypes, null);
			if (methodInfo != null && !TypeReflector.IsPublicOrInternal(methodInfo))
			{
				methodInfo = null;
			}
			return methodInfo;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0002E614 File Offset: 0x0002D414
		private static MethodInfo GetPublicMethod(Type type, string name, int argCount)
		{
			foreach (MethodInfo methodInfo in type.GetMember(name, MemberTypes.Method, BindingFlags.Instance | BindingFlags.Public))
			{
				if (methodInfo.GetParameters().Length == argCount)
				{
					return methodInfo;
				}
			}
			return null;
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0002E651 File Offset: 0x0002D451
		private static Type[] TypeOfObjectArray
		{
			get
			{
				if (CollectionReflector.s_typeOfObjectArray == null)
				{
					CollectionReflector.s_typeOfObjectArray = new Type[]
					{
						typeof(object)
					};
				}
				return CollectionReflector.s_typeOfObjectArray;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0002E677 File Offset: 0x0002D477
		private static Type[] TypeOfTwoObjectArray
		{
			get
			{
				if (CollectionReflector.s_typeOfTwoObjectArray == null)
				{
					CollectionReflector.s_typeOfTwoObjectArray = new Type[]
					{
						typeof(object),
						typeof(object)
					};
				}
				return CollectionReflector.s_typeOfTwoObjectArray;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0002E6AA File Offset: 0x0002D4AA
		private static MethodInfo IEnumerableGetEnumeratorMethod
		{
			get
			{
				if (CollectionReflector.s_getEnumeratorMethod == null)
				{
					CollectionReflector.s_getEnumeratorMethod = typeof(IEnumerable).GetMethod("GetEnumerator");
				}
				return CollectionReflector.s_getEnumeratorMethod;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0002E6D7 File Offset: 0x0002D4D7
		private static MethodInfo IListAddMethod
		{
			get
			{
				if (CollectionReflector.s_listAddMethod == null)
				{
					CollectionReflector.s_listAddMethod = typeof(IList).GetMethod("Add");
				}
				return CollectionReflector.s_listAddMethod;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0002E704 File Offset: 0x0002D504
		private static MethodInfo IDictionaryAddMethod
		{
			get
			{
				if (CollectionReflector.s_dictionaryAddMethod == null)
				{
					CollectionReflector.s_dictionaryAddMethod = typeof(IDictionary).GetMethod("Add");
				}
				return CollectionReflector.s_dictionaryAddMethod;
			}
		}

		// Token: 0x04000331 RID: 817
		private static Type[] s_typeOfObjectArray;

		// Token: 0x04000332 RID: 818
		private static Type[] s_typeOfTwoObjectArray;

		// Token: 0x04000333 RID: 819
		private static MethodInfo s_getEnumeratorMethod;

		// Token: 0x04000334 RID: 820
		private static MethodInfo s_listAddMethod;

		// Token: 0x04000335 RID: 821
		private static MethodInfo s_dictionaryAddMethod;
	}
}
