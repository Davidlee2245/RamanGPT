using System;
using System.Reflection;

namespace dnlib.DotNet
{
	// Token: 0x0200010C RID: 268
	internal static class ReflectionExtensions
	{
		// Token: 0x06000E1F RID: 3615 RVA: 0x000234E8 File Offset: 0x000216E8
		public static void GetTypeNamespaceAndName_TypeDefOrRef(this Type type, out string @namespace, out string name)
		{
			name = (type.Name ?? string.Empty);
			if (!type.IsNested)
			{
				@namespace = (type.Namespace ?? string.Empty);
				return;
			}
			string fullName = type.DeclaringType.FullName;
			string fullName2 = type.FullName;
			if (fullName.Length + 1 + name.Length == fullName2.Length)
			{
				@namespace = string.Empty;
				return;
			}
			@namespace = fullName2.Substring(fullName.Length + 1, fullName2.Length - fullName.Length - 1 - name.Length - 1);
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0002357C File Offset: 0x0002177C
		public static bool IsSZArray(this Type self)
		{
			if (self == null || !self.IsArray)
			{
				return false;
			}
			PropertyInfo property = self.GetType().GetProperty("IsSzArray", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null)
			{
				return (bool)property.GetValue(self, Array2.Empty<object>());
			}
			return (self.Name ?? string.Empty).EndsWith("[]");
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x000235D8 File Offset: 0x000217D8
		public static ElementType GetElementType2(this Type a)
		{
			if (a == null)
			{
				return ElementType.End;
			}
			if (a.IsArray)
			{
				if (!a.IsSZArray())
				{
					return ElementType.Array;
				}
				return ElementType.SZArray;
			}
			else
			{
				if (a.IsByRef)
				{
					return ElementType.ByRef;
				}
				if (a.IsPointer)
				{
					return ElementType.Ptr;
				}
				if (a.IsGenericParameter)
				{
					if (a.DeclaringMethod != null)
					{
						return ElementType.MVar;
					}
					return ElementType.Var;
				}
				else
				{
					if (a.IsGenericType && !a.IsGenericTypeDefinition)
					{
						return ElementType.GenericInst;
					}
					if (a == typeof(void))
					{
						return ElementType.Void;
					}
					if (a == typeof(bool))
					{
						return ElementType.Boolean;
					}
					if (a == typeof(char))
					{
						return ElementType.Char;
					}
					if (a == typeof(sbyte))
					{
						return ElementType.I1;
					}
					if (a == typeof(byte))
					{
						return ElementType.U1;
					}
					if (a == typeof(short))
					{
						return ElementType.I2;
					}
					if (a == typeof(ushort))
					{
						return ElementType.U2;
					}
					if (a == typeof(int))
					{
						return ElementType.I4;
					}
					if (a == typeof(uint))
					{
						return ElementType.U4;
					}
					if (a == typeof(long))
					{
						return ElementType.I8;
					}
					if (a == typeof(ulong))
					{
						return ElementType.U8;
					}
					if (a == typeof(float))
					{
						return ElementType.R4;
					}
					if (a == typeof(double))
					{
						return ElementType.R8;
					}
					if (a == typeof(string))
					{
						return ElementType.String;
					}
					if (a == typeof(TypedReference))
					{
						return ElementType.TypedByRef;
					}
					if (a == typeof(IntPtr))
					{
						return ElementType.I;
					}
					if (a == typeof(UIntPtr))
					{
						return ElementType.U;
					}
					if (a == typeof(object))
					{
						return ElementType.Object;
					}
					if (!a.IsValueType)
					{
						return ElementType.Class;
					}
					return ElementType.ValueType;
				}
			}
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x000237BE File Offset: 0x000219BE
		public static bool IsGenericButNotGenericMethodDefinition(this MethodBase mb)
		{
			return mb != null && !mb.IsGenericMethodDefinition && mb.IsGenericMethod;
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x000237D3 File Offset: 0x000219D3
		internal static bool MustTreatTypeAsGenericInstType(this Type declaringType, Type t)
		{
			return declaringType != null && declaringType.IsGenericTypeDefinition && t == declaringType;
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x000237E9 File Offset: 0x000219E9
		public static bool IsTypeDef(this Type type)
		{
			return type != null && !type.HasElementType && (!type.IsGenericType || type.IsGenericTypeDefinition);
		}
	}
}
