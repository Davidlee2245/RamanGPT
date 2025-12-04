using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml.Extensions;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x0200060A RID: 1546
	internal class TypeScope
	{
		// Token: 0x06003E8B RID: 16011 RVA: 0x001A40E4 File Offset: 0x001A2CE4
		static TypeScope()
		{
			TypeScope.AddPrimitive(typeof(string), "string", "String", (TypeFlags)2106);
			TypeScope.AddPrimitive(typeof(int), "int", "Int32", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(bool), "boolean", "Boolean", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(short), "short", "Int16", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(long), "long", "Int64", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(float), "float", "Single", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(double), "double", "Double", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(decimal), "decimal", "Decimal", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(DateTime), "dateTime", "DateTime", (TypeFlags)4200);
			TypeScope.AddPrimitive(typeof(XmlQualifiedName), "QName", "XmlQualifiedName", (TypeFlags)5226);
			TypeScope.AddPrimitive(typeof(byte), "unsignedByte", "Byte", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(sbyte), "byte", "SByte", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(ushort), "unsignedShort", "UInt16", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(uint), "unsignedInt", "UInt32", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(ulong), "unsignedLong", "UInt64", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(DateTime), "date", "Date", (TypeFlags)4328);
			TypeScope.AddPrimitive(typeof(DateTime), "time", "Time", (TypeFlags)4328);
			TypeScope.AddPrimitive(typeof(string), "Name", "XmlName", (TypeFlags)234);
			TypeScope.AddPrimitive(typeof(string), "NCName", "XmlNCName", (TypeFlags)234);
			TypeScope.AddPrimitive(typeof(string), "NMTOKEN", "XmlNmToken", (TypeFlags)234);
			TypeScope.AddPrimitive(typeof(string), "NMTOKENS", "XmlNmTokens", (TypeFlags)234);
			TypeScope.AddPrimitive(typeof(byte[]), "base64Binary", "ByteArrayBase64", (TypeFlags)6890);
			TypeScope.AddPrimitive(typeof(byte[]), "hexBinary", "ByteArrayHex", (TypeFlags)6890);
			XmlSchemaPatternFacet xmlSchemaPatternFacet = new XmlSchemaPatternFacet();
			xmlSchemaPatternFacet.Value = "[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}";
			TypeScope.AddNonXsdPrimitive(typeof(Guid), "guid", "http://microsoft.com/wsdl/types/", "Guid", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), new XmlSchemaFacet[]
			{
				xmlSchemaPatternFacet
			}, (TypeFlags)4648);
			TypeScope.AddNonXsdPrimitive(typeof(char), "char", "http://microsoft.com/wsdl/types/", "Char", new XmlQualifiedName("unsignedShort", "http://www.w3.org/2001/XMLSchema"), Array.Empty<XmlSchemaFacet>(), (TypeFlags)616);
			TypeScope.AddNonXsdPrimitive(typeof(TimeSpan), "TimeSpan", "http://microsoft.com/wsdl/types/", "TimeSpan", new XmlQualifiedName("duration", "http://www.w3.org/2001/XMLSchema"), Array.Empty<XmlSchemaFacet>(), (TypeFlags)4136);
			TypeScope.AddSoapEncodedTypes("http://schemas.xmlsoap.org/soap/encoding/");
			TypeScope.AddPrimitive(typeof(string), "normalizedString", "String", (TypeFlags)2234);
			for (int i = 0; i < TypeScope.s_unsupportedTypes.Length; i++)
			{
				TypeScope.AddPrimitive(typeof(string), TypeScope.s_unsupportedTypes[i], "String", (TypeFlags)32954);
			}
		}

		// Token: 0x06003E8C RID: 16012 RVA: 0x001A4590 File Offset: 0x001A3190
		internal static bool IsKnownType(Type type)
		{
			if (type == typeof(object))
			{
				return true;
			}
			if (type.IsEnum)
			{
				return false;
			}
			switch (type.GetTypeCode())
			{
			case TypeCode.Boolean:
				return true;
			case TypeCode.Char:
				return true;
			case TypeCode.SByte:
				return true;
			case TypeCode.Byte:
				return true;
			case TypeCode.Int16:
				return true;
			case TypeCode.UInt16:
				return true;
			case TypeCode.Int32:
				return true;
			case TypeCode.UInt32:
				return true;
			case TypeCode.Int64:
				return true;
			case TypeCode.UInt64:
				return true;
			case TypeCode.Single:
				return true;
			case TypeCode.Double:
				return true;
			case TypeCode.Decimal:
				return true;
			case TypeCode.DateTime:
				return true;
			case TypeCode.String:
				return true;
			}
			return type == typeof(XmlQualifiedName) || type == typeof(byte[]) || type == typeof(Guid) || type == typeof(TimeSpan) || type == typeof(XmlNode[]);
		}

		// Token: 0x06003E8D RID: 16013 RVA: 0x001A4690 File Offset: 0x001A3290
		private static void AddSoapEncodedTypes(string ns)
		{
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "normalizedString", ns, "String", new XmlQualifiedName("normalizedString", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)2218);
			for (int i = 0; i < TypeScope.s_unsupportedTypes.Length; i++)
			{
				TypeScope.AddSoapEncodedPrimitive(typeof(string), TypeScope.s_unsupportedTypes[i], ns, "String", new XmlQualifiedName(TypeScope.s_unsupportedTypes[i], "http://www.w3.org/2001/XMLSchema"), (TypeFlags)32938);
			}
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "string", ns, "String", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)58);
			TypeScope.AddSoapEncodedPrimitive(typeof(int), "int", ns, "Int32", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(bool), "boolean", ns, "Boolean", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(short), "short", ns, "Int16", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(long), "long", ns, "Int64", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(float), "float", ns, "Single", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(double), "double", ns, "Double", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(decimal), "decimal", ns, "Decimal", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(DateTime), "dateTime", ns, "DateTime", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4200);
			TypeScope.AddSoapEncodedPrimitive(typeof(XmlQualifiedName), "QName", ns, "XmlQualifiedName", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)5226);
			TypeScope.AddSoapEncodedPrimitive(typeof(byte), "unsignedByte", ns, "Byte", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(sbyte), "byte", ns, "SByte", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(ushort), "unsignedShort", ns, "UInt16", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(uint), "unsignedInt", ns, "UInt32", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(ulong), "unsignedLong", ns, "UInt64", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(DateTime), "date", ns, "Date", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4328);
			TypeScope.AddSoapEncodedPrimitive(typeof(DateTime), "time", ns, "Time", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4328);
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "Name", ns, "XmlName", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)234);
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "NCName", ns, "XmlNCName", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)234);
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "NMTOKEN", ns, "XmlNmToken", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)234);
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "NMTOKENS", ns, "XmlNmTokens", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)234);
			TypeScope.AddSoapEncodedPrimitive(typeof(byte[]), "base64Binary", ns, "ByteArrayBase64", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4842);
			TypeScope.AddSoapEncodedPrimitive(typeof(byte[]), "hexBinary", ns, "ByteArrayHex", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4842);
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "arrayCoordinate", ns, "String", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)40);
			TypeScope.AddSoapEncodedPrimitive(typeof(byte[]), "base64", ns, "ByteArrayBase64", new XmlQualifiedName("base64Binary", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)554);
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x001A4B88 File Offset: 0x001A3788
		private static void AddPrimitive(Type type, string dataTypeName, string formatterName, TypeFlags flags)
		{
			XmlSchemaSimpleType xmlSchemaSimpleType = new XmlSchemaSimpleType();
			xmlSchemaSimpleType.Name = dataTypeName;
			TypeDesc value = new TypeDesc(type, true, xmlSchemaSimpleType, formatterName, flags);
			if (TypeScope.s_primitiveTypes[type] == null)
			{
				TypeScope.s_primitiveTypes.Add(type, value);
			}
			TypeScope.s_primitiveDataTypes.Add(xmlSchemaSimpleType, value);
			TypeScope.s_primitiveNames.Add(dataTypeName, "http://www.w3.org/2001/XMLSchema", value);
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x001A4BE4 File Offset: 0x001A37E4
		private static void AddNonXsdPrimitive(Type type, string dataTypeName, string ns, string formatterName, XmlQualifiedName baseTypeName, XmlSchemaFacet[] facets, TypeFlags flags)
		{
			XmlSchemaSimpleType xmlSchemaSimpleType = new XmlSchemaSimpleType();
			xmlSchemaSimpleType.Name = dataTypeName;
			XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction = new XmlSchemaSimpleTypeRestriction();
			xmlSchemaSimpleTypeRestriction.BaseTypeName = baseTypeName;
			foreach (XmlSchemaFacet item in facets)
			{
				xmlSchemaSimpleTypeRestriction.Facets.Add(item);
			}
			xmlSchemaSimpleType.Content = xmlSchemaSimpleTypeRestriction;
			TypeDesc value = new TypeDesc(type, false, xmlSchemaSimpleType, formatterName, flags);
			if (TypeScope.s_primitiveTypes[type] == null)
			{
				TypeScope.s_primitiveTypes.Add(type, value);
			}
			TypeScope.s_primitiveDataTypes.Add(xmlSchemaSimpleType, value);
			TypeScope.s_primitiveNames.Add(dataTypeName, ns, value);
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x001A4C7A File Offset: 0x001A387A
		private static void AddSoapEncodedPrimitive(Type type, string dataTypeName, string ns, string formatterName, XmlQualifiedName baseTypeName, TypeFlags flags)
		{
			TypeScope.AddNonXsdPrimitive(type, dataTypeName, ns, formatterName, baseTypeName, Array.Empty<XmlSchemaFacet>(), flags);
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x001A4C8E File Offset: 0x001A388E
		internal TypeDesc GetTypeDesc(string name, string ns)
		{
			return this.GetTypeDesc(name, ns, (TypeFlags)56);
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x001A4C9C File Offset: 0x001A389C
		internal TypeDesc GetTypeDesc(string name, string ns, TypeFlags flags)
		{
			TypeDesc typeDesc = (TypeDesc)TypeScope.s_primitiveNames[name, ns];
			if (typeDesc != null && (typeDesc.Flags & flags) != TypeFlags.None)
			{
				return typeDesc;
			}
			return null;
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x001A4CCB File Offset: 0x001A38CB
		internal TypeDesc GetTypeDesc(XmlSchemaSimpleType dataType)
		{
			return (TypeDesc)TypeScope.s_primitiveDataTypes[dataType];
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x001A4CDD File Offset: 0x001A38DD
		internal TypeDesc GetTypeDesc(Type type)
		{
			return this.GetTypeDesc(type, null, true, true);
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x001A4CE9 File Offset: 0x001A38E9
		internal TypeDesc GetTypeDesc(Type type, MemberInfo source, bool directReference)
		{
			return this.GetTypeDesc(type, source, directReference, true);
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x001A4CF8 File Offset: 0x001A38F8
		internal TypeDesc GetTypeDesc(Type type, MemberInfo source, bool directReference, bool throwOnError)
		{
			if (type.ContainsGenericParameters)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlUnsupportedOpenGenericType, type));
			}
			TypeDesc typeDesc = (TypeDesc)TypeScope.s_primitiveTypes[type];
			if (typeDesc == null)
			{
				typeDesc = (TypeDesc)this._typeDescs[type];
				if (typeDesc == null)
				{
					typeDesc = this.ImportTypeDesc(type, source, directReference);
				}
			}
			if (throwOnError)
			{
				typeDesc.CheckSupported();
			}
			return typeDesc;
		}

		// Token: 0x06003E97 RID: 16023 RVA: 0x001A4D5C File Offset: 0x001A395C
		internal TypeDesc GetArrayTypeDesc(Type type)
		{
			TypeDesc typeDesc = (TypeDesc)this._arrayTypeDescs[type];
			if (typeDesc == null)
			{
				typeDesc = this.GetTypeDesc(type);
				if (!typeDesc.IsArrayLike)
				{
					typeDesc = this.ImportTypeDesc(type, null, false);
				}
				typeDesc.CheckSupported();
				this._arrayTypeDescs.Add(type, typeDesc);
			}
			return typeDesc;
		}

		// Token: 0x06003E98 RID: 16024 RVA: 0x001A4DAC File Offset: 0x001A39AC
		internal TypeMapping GetTypeMappingFromTypeDesc(TypeDesc typeDesc)
		{
			foreach (object obj in this.TypeMappings)
			{
				TypeMapping typeMapping = (TypeMapping)obj;
				if (typeMapping.TypeDesc == typeDesc)
				{
					return typeMapping;
				}
			}
			return null;
		}

		// Token: 0x06003E99 RID: 16025 RVA: 0x001A4E10 File Offset: 0x001A3A10
		internal Type GetTypeFromTypeDesc(TypeDesc typeDesc)
		{
			if (typeDesc.Type != null)
			{
				return typeDesc.Type;
			}
			foreach (object obj in this._typeDescs)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (dictionaryEntry.Value == typeDesc)
				{
					return dictionaryEntry.Key as Type;
				}
			}
			return null;
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x001A4E94 File Offset: 0x001A3A94
		private TypeDesc ImportTypeDesc(Type type, MemberInfo memberInfo, bool directReference)
		{
			Type type2 = null;
			Type type3 = null;
			TypeFlags typeFlags = TypeFlags.None;
			Exception ex = null;
			if (!type.IsVisible)
			{
				typeFlags |= TypeFlags.Unsupported;
				ex = new InvalidOperationException(SR.Format(SR.XmlTypeInaccessible, type.FullName));
			}
			else if (directReference && type.IsAbstract && type.IsSealed)
			{
				typeFlags |= TypeFlags.Unsupported;
				ex = new InvalidOperationException(SR.Format(SR.XmlTypeStatic, type.FullName));
			}
			if (DynamicAssemblies.IsTypeDynamic(type))
			{
				typeFlags |= TypeFlags.UseReflection;
			}
			if (!type.IsValueType)
			{
				typeFlags |= TypeFlags.Reference;
			}
			TypeKind typeKind;
			if (type == typeof(object))
			{
				typeKind = TypeKind.Root;
				typeFlags |= TypeFlags.HasDefaultConstructor;
			}
			else if (type == typeof(ValueType))
			{
				typeKind = TypeKind.Enum;
				typeFlags |= TypeFlags.Unsupported;
				if (ex == null)
				{
					ex = new NotSupportedException(SR.Format(SR.XmlSerializerUnsupportedType, type.FullName));
				}
			}
			else if (type == typeof(void))
			{
				typeKind = TypeKind.Void;
			}
			else if (typeof(IXmlSerializable).IsAssignableFrom(type))
			{
				typeKind = TypeKind.Serializable;
				typeFlags |= (TypeFlags)36;
				typeFlags |= TypeScope.GetConstructorFlags(type, ref ex);
			}
			else if (type.IsArray)
			{
				typeKind = TypeKind.Array;
				if (type.GetArrayRank() > 1)
				{
					typeFlags |= TypeFlags.Unsupported;
					if (ex == null)
					{
						ex = new NotSupportedException(SR.Format(SR.XmlUnsupportedRank, type.FullName));
					}
				}
				type2 = type.GetElementType();
				typeFlags |= TypeFlags.HasDefaultConstructor;
			}
			else if (typeof(ICollection).IsAssignableFrom(type) && !TypeScope.IsArraySegment(type))
			{
				typeKind = TypeKind.Collection;
				type2 = TypeScope.GetCollectionElementType(type, (memberInfo == null) ? null : (memberInfo.DeclaringType.FullName + "." + memberInfo.Name));
				typeFlags |= TypeScope.GetConstructorFlags(type, ref ex);
			}
			else if (type == typeof(XmlQualifiedName))
			{
				typeKind = TypeKind.Primitive;
			}
			else if (type.IsPrimitive)
			{
				typeKind = TypeKind.Primitive;
				typeFlags |= TypeFlags.Unsupported;
				if (ex == null)
				{
					ex = new NotSupportedException(SR.Format(SR.XmlSerializerUnsupportedType, type.FullName));
				}
			}
			else if (type.IsEnum)
			{
				typeKind = TypeKind.Enum;
			}
			else if (type.IsValueType)
			{
				typeKind = TypeKind.Struct;
				if (TypeScope.IsOptionalValue(type))
				{
					type3 = type.GetGenericArguments()[0];
					typeFlags |= TypeFlags.OptionalValue;
				}
				else
				{
					type3 = type.BaseType;
				}
				if (type.IsAbstract)
				{
					typeFlags |= TypeFlags.Abstract;
				}
			}
			else if (type.IsClass)
			{
				if (type == typeof(XmlAttribute))
				{
					typeKind = TypeKind.Attribute;
					typeFlags |= (TypeFlags)12;
				}
				else if (typeof(XmlNode).IsAssignableFrom(type))
				{
					typeKind = TypeKind.Node;
					type3 = type.BaseType;
					typeFlags |= (TypeFlags)52;
					if (typeof(XmlText).IsAssignableFrom(type))
					{
						typeFlags &= (TypeFlags)(-33);
					}
					else if (typeof(XmlElement).IsAssignableFrom(type))
					{
						typeFlags &= (TypeFlags)(-17);
					}
					else if (type.IsAssignableFrom(typeof(XmlAttribute)))
					{
						typeFlags |= TypeFlags.CanBeAttributeValue;
					}
				}
				else
				{
					typeKind = TypeKind.Class;
					type3 = type.BaseType;
					if (type.IsAbstract)
					{
						typeFlags |= TypeFlags.Abstract;
					}
				}
			}
			else if (type.IsInterface)
			{
				typeKind = TypeKind.Void;
				typeFlags |= TypeFlags.Unsupported;
				if (ex == null)
				{
					if (memberInfo == null)
					{
						ex = new NotSupportedException(SR.Format(SR.XmlUnsupportedInterface, type.FullName));
					}
					else
					{
						ex = new NotSupportedException(SR.Format(SR.XmlUnsupportedInterfaceDetails, memberInfo.DeclaringType.FullName + "." + memberInfo.Name, type.FullName));
					}
				}
			}
			else
			{
				typeKind = TypeKind.Void;
				typeFlags |= TypeFlags.Unsupported;
				if (ex == null)
				{
					ex = new NotSupportedException(SR.Format(SR.XmlSerializerUnsupportedType, type.FullName));
				}
			}
			if (typeKind == TypeKind.Class && !type.IsAbstract)
			{
				typeFlags |= TypeScope.GetConstructorFlags(type, ref ex);
			}
			if ((typeKind == TypeKind.Struct || typeKind == TypeKind.Class) && typeof(IEnumerable).IsAssignableFrom(type) && !TypeScope.IsArraySegment(type))
			{
				type2 = TypeScope.GetEnumeratorElementType(type, ref typeFlags);
				typeKind = TypeKind.Enumerable;
				typeFlags |= TypeScope.GetConstructorFlags(type, ref ex);
			}
			TypeDesc typeDesc = new TypeDesc(type, CodeIdentifier.MakeValid(TypeScope.TypeName(type)), type.ToString(), typeKind, null, typeFlags, null);
			typeDesc.Exception = ex;
			if (directReference && (typeDesc.IsClass || typeKind == TypeKind.Serializable))
			{
				typeDesc.CheckNeedConstructor();
			}
			if (typeDesc.IsUnsupported)
			{
				return typeDesc;
			}
			this._typeDescs.Add(type, typeDesc);
			if (type2 != null)
			{
				TypeDesc typeDesc2 = this.GetTypeDesc(type2, memberInfo, true, false);
				if (directReference && (typeDesc2.IsCollection || typeDesc2.IsEnumerable) && !typeDesc2.IsPrimitive)
				{
					typeDesc2.CheckNeedConstructor();
				}
				typeDesc.ArrayElementTypeDesc = typeDesc2;
			}
			if (type3 != null && type3 != typeof(object) && type3 != typeof(ValueType))
			{
				typeDesc.BaseTypeDesc = this.GetTypeDesc(type3, memberInfo, false, false);
			}
			if (type.IsNestedPublic)
			{
				Type declaringType = type.DeclaringType;
				while (declaringType != null && !declaringType.ContainsGenericParameters && (!declaringType.IsAbstract || !declaringType.IsSealed))
				{
					this.GetTypeDesc(declaringType, null, false);
					declaringType = declaringType.DeclaringType;
				}
			}
			return typeDesc;
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x001A53F3 File Offset: 0x001A3FF3
		private static bool IsArraySegment(Type t)
		{
			return t.IsGenericType && t.GetGenericTypeDefinition() == typeof(ArraySegment<>);
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x001A5414 File Offset: 0x001A4014
		internal static bool IsOptionalValue(Type type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>).GetGenericTypeDefinition();
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x001A5440 File Offset: 0x001A4040
		internal static string TypeName(Type t)
		{
			if (t.IsArray)
			{
				return "ArrayOf" + TypeScope.TypeName(t.GetElementType());
			}
			if (t.IsGenericType)
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				string text = t.Name;
				int num = text.IndexOf('`');
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				stringBuilder.Append(text);
				stringBuilder.Append("Of");
				Type[] genericArguments = t.GetGenericArguments();
				for (int i = 0; i < genericArguments.Length; i++)
				{
					stringBuilder.Append(TypeScope.TypeName(genericArguments[i]));
					stringBuilder2.Append(genericArguments[i].Namespace);
				}
				return stringBuilder.ToString();
			}
			return t.Name;
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x001A5500 File Offset: 0x001A4100
		internal static Type GetArrayElementType(Type type, string memberInfo)
		{
			if (type.IsArray)
			{
				return type.GetElementType();
			}
			if (TypeScope.IsArraySegment(type))
			{
				return null;
			}
			if (typeof(ICollection).IsAssignableFrom(type))
			{
				return TypeScope.GetCollectionElementType(type, memberInfo);
			}
			if (typeof(IEnumerable).IsAssignableFrom(type))
			{
				TypeFlags typeFlags = TypeFlags.None;
				return TypeScope.GetEnumeratorElementType(type, ref typeFlags);
			}
			return null;
		}

		// Token: 0x06003E9F RID: 16031 RVA: 0x001A5560 File Offset: 0x001A4160
		internal static MemberMapping[] GetAllMembers(StructMapping mapping)
		{
			if (mapping.BaseMapping == null)
			{
				return mapping.Members;
			}
			ArrayList arrayList = new ArrayList();
			TypeScope.GetAllMembers(mapping, arrayList);
			return (MemberMapping[])arrayList.ToArray(typeof(MemberMapping));
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x001A55A0 File Offset: 0x001A41A0
		internal static void GetAllMembers(StructMapping mapping, ArrayList list)
		{
			if (mapping.BaseMapping != null)
			{
				TypeScope.GetAllMembers(mapping.BaseMapping, list);
			}
			for (int i = 0; i < mapping.Members.Length; i++)
			{
				list.Add(mapping.Members[i]);
			}
		}

		// Token: 0x06003EA1 RID: 16033 RVA: 0x001A55E4 File Offset: 0x001A41E4
		internal static MemberMapping[] GetAllMembers(StructMapping mapping, Dictionary<string, MemberInfo> memberInfos)
		{
			MemberMapping[] allMembers = TypeScope.GetAllMembers(mapping);
			TypeScope.PopulateMemberInfos(mapping, allMembers, memberInfos);
			return allMembers;
		}

		// Token: 0x06003EA2 RID: 16034 RVA: 0x001A5604 File Offset: 0x001A4204
		internal static MemberMapping[] GetSettableMembers(StructMapping structMapping)
		{
			ArrayList arrayList = new ArrayList();
			TypeScope.GetSettableMembers(structMapping, arrayList);
			return (MemberMapping[])arrayList.ToArray(typeof(MemberMapping));
		}

		// Token: 0x06003EA3 RID: 16035 RVA: 0x001A5634 File Offset: 0x001A4234
		private static void GetSettableMembers(StructMapping mapping, ArrayList list)
		{
			if (mapping.BaseMapping != null)
			{
				TypeScope.GetSettableMembers(mapping.BaseMapping, list);
			}
			if (mapping.Members != null)
			{
				foreach (MemberMapping memberMapping in mapping.Members)
				{
					MemberInfo memberInfo = memberMapping.MemberInfo;
					PropertyInfo propertyInfo = memberInfo as PropertyInfo;
					if (propertyInfo != null && !TypeScope.CanWriteProperty(propertyInfo, memberMapping.TypeDesc))
					{
						throw new InvalidOperationException(SR.Format(SR.XmlReadOnlyPropertyError, propertyInfo.DeclaringType, propertyInfo.Name));
					}
					list.Add(memberMapping);
				}
			}
		}

		// Token: 0x06003EA4 RID: 16036 RVA: 0x001A56C4 File Offset: 0x001A42C4
		private static bool CanWriteProperty(PropertyInfo propertyInfo, TypeDesc typeDesc)
		{
			return typeDesc.Kind == TypeKind.Collection || typeDesc.Kind == TypeKind.Enumerable || (propertyInfo.SetMethod != null && propertyInfo.SetMethod.IsPublic);
		}

		// Token: 0x06003EA5 RID: 16037 RVA: 0x001A56F8 File Offset: 0x001A42F8
		internal static MemberMapping[] GetSettableMembers(StructMapping mapping, Dictionary<string, MemberInfo> memberInfos)
		{
			MemberMapping[] settableMembers = TypeScope.GetSettableMembers(mapping);
			TypeScope.PopulateMemberInfos(mapping, settableMembers, memberInfos);
			return settableMembers;
		}

		// Token: 0x06003EA6 RID: 16038 RVA: 0x001A5718 File Offset: 0x001A4318
		private static void PopulateMemberInfos(StructMapping structMapping, MemberMapping[] mappings, Dictionary<string, MemberInfo> memberInfos)
		{
			memberInfos.Clear();
			for (int i = 0; i < mappings.Length; i++)
			{
				memberInfos[mappings[i].Name] = mappings[i].MemberInfo;
				if (mappings[i].ChoiceIdentifier != null)
				{
					memberInfos[mappings[i].ChoiceIdentifier.MemberName] = mappings[i].ChoiceIdentifier.MemberInfo;
				}
				if (mappings[i].CheckSpecifiedMemberInfo != null)
				{
					memberInfos[mappings[i].Name + "Specified"] = mappings[i].CheckSpecifiedMemberInfo;
				}
			}
			Dictionary<string, MemberInfo> dictionary = null;
			MemberInfo value = null;
			foreach (KeyValuePair<string, MemberInfo> keyValuePair in memberInfos)
			{
				if (TypeScope.ShouldBeReplaced(keyValuePair.Value, structMapping.TypeDesc.Type, out value))
				{
					if (dictionary == null)
					{
						dictionary = new Dictionary<string, MemberInfo>();
					}
					dictionary.Add(keyValuePair.Key, value);
				}
			}
			if (dictionary != null)
			{
				foreach (KeyValuePair<string, MemberInfo> keyValuePair2 in dictionary)
				{
					memberInfos[keyValuePair2.Key] = keyValuePair2.Value;
				}
				for (int j = 0; j < mappings.Length; j++)
				{
					MemberInfo memberInfo;
					if (dictionary.TryGetValue(mappings[j].Name, out memberInfo))
					{
						MemberMapping memberMapping = mappings[j].Clone();
						memberMapping.MemberInfo = memberInfo;
						mappings[j] = memberMapping;
					}
				}
			}
		}

		// Token: 0x06003EA7 RID: 16039 RVA: 0x001A58A8 File Offset: 0x001A44A8
		private static bool ShouldBeReplaced(MemberInfo memberInfoToBeReplaced, Type derivedType, out MemberInfo replacedInfo)
		{
			replacedInfo = memberInfoToBeReplaced;
			Type type = derivedType;
			Type declaringType = memberInfoToBeReplaced.DeclaringType;
			if (declaringType.IsAssignableFrom(type))
			{
				while (type != declaringType)
				{
					TypeInfo typeInfo = type.GetTypeInfo();
					foreach (PropertyInfo propertyInfo in typeInfo.DeclaredProperties)
					{
						if (propertyInfo.Name == memberInfoToBeReplaced.Name)
						{
							replacedInfo = propertyInfo;
							if (replacedInfo != memberInfoToBeReplaced)
							{
								if (!propertyInfo.GetMethod.IsPublic && memberInfoToBeReplaced is PropertyInfo && ((PropertyInfo)memberInfoToBeReplaced).GetMethod.IsPublic)
								{
									break;
								}
								return true;
							}
						}
					}
					foreach (FieldInfo fieldInfo in typeInfo.DeclaredFields)
					{
						if (fieldInfo.Name == memberInfoToBeReplaced.Name)
						{
							replacedInfo = fieldInfo;
							if (replacedInfo != memberInfoToBeReplaced)
							{
								return true;
							}
						}
					}
					type = type.BaseType;
				}
			}
			return false;
		}

		// Token: 0x06003EA8 RID: 16040 RVA: 0x001A59E0 File Offset: 0x001A45E0
		private static TypeFlags GetConstructorFlags(Type type, ref Exception exception)
		{
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, Array.Empty<Type>());
			if (constructor != null)
			{
				TypeFlags typeFlags = TypeFlags.HasDefaultConstructor;
				if (!constructor.IsPublic)
				{
					typeFlags |= TypeFlags.CtorInaccessible;
				}
				else
				{
					object[] customAttributes = constructor.GetCustomAttributes(typeof(ObsoleteAttribute), false);
					if (customAttributes != null && customAttributes.Length != 0)
					{
						ObsoleteAttribute obsoleteAttribute = (ObsoleteAttribute)customAttributes[0];
						if (obsoleteAttribute.IsError)
						{
							typeFlags |= TypeFlags.CtorInaccessible;
						}
					}
				}
				return typeFlags;
			}
			return TypeFlags.None;
		}

		// Token: 0x06003EA9 RID: 16041 RVA: 0x001A5A54 File Offset: 0x001A4654
		private static Type GetEnumeratorElementType(Type type, ref TypeFlags flags)
		{
			if (!typeof(IEnumerable).IsAssignableFrom(type))
			{
				return null;
			}
			MethodInfo methodInfo = type.GetMethod("GetEnumerator", Array.Empty<Type>());
			if (methodInfo == null || !typeof(IEnumerator).IsAssignableFrom(methodInfo.ReturnType))
			{
				methodInfo = null;
				foreach (MemberInfo memberInfo in type.GetMember("System.Collections.Generic.IEnumerable<*", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
				{
					methodInfo = (memberInfo as MethodInfo);
					if (methodInfo != null && typeof(IEnumerator).IsAssignableFrom(methodInfo.ReturnType))
					{
						flags |= TypeFlags.GenericInterface;
						break;
					}
					methodInfo = null;
				}
				if (methodInfo == null)
				{
					flags |= TypeFlags.UsePrivateImplementation;
					methodInfo = type.GetMethod("System.Collections.IEnumerable.GetEnumerator", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, Array.Empty<Type>());
				}
			}
			if (methodInfo == null || !typeof(IEnumerator).IsAssignableFrom(methodInfo.ReturnType))
			{
				return null;
			}
			XmlAttributes xmlAttributes = new XmlAttributes(methodInfo);
			if (xmlAttributes.XmlIgnore)
			{
				return null;
			}
			PropertyInfo property = methodInfo.ReturnType.GetProperty("Current");
			Type type2 = (property == null) ? typeof(object) : property.PropertyType;
			MethodInfo method = type.GetMethod("Add", new Type[]
			{
				type2
			});
			if (method == null && type2 != typeof(object))
			{
				type2 = typeof(object);
				method = type.GetMethod("Add", new Type[]
				{
					type2
				});
			}
			if (method == null)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlNoAddMethod, type.FullName, type2, "IEnumerable"));
			}
			return type2;
		}

		// Token: 0x06003EAA RID: 16042 RVA: 0x001A5C10 File Offset: 0x001A4810
		internal static PropertyInfo GetDefaultIndexer(Type type, string memberInfo)
		{
			if (typeof(IDictionary).IsAssignableFrom(type))
			{
				if (memberInfo == null)
				{
					throw new NotSupportedException(SR.Format(SR.XmlUnsupportedIDictionary, type.FullName));
				}
				throw new NotSupportedException(SR.Format(SR.XmlUnsupportedIDictionaryDetails, memberInfo, type.FullName));
			}
			else
			{
				MemberInfo[] defaultMembers = type.GetDefaultMembers();
				PropertyInfo propertyInfo = null;
				if (defaultMembers != null && defaultMembers.Length != 0)
				{
					Type type2 = type;
					while (type2 != null)
					{
						for (int i = 0; i < defaultMembers.Length; i++)
						{
							if (defaultMembers[i] is PropertyInfo)
							{
								PropertyInfo propertyInfo2 = (PropertyInfo)defaultMembers[i];
								if (!(propertyInfo2.DeclaringType != type2) && propertyInfo2.CanRead)
								{
									MethodInfo getMethod = propertyInfo2.GetMethod;
									ParameterInfo[] parameters = getMethod.GetParameters();
									if (parameters.Length == 1 && parameters[0].ParameterType == typeof(int))
									{
										propertyInfo = propertyInfo2;
										break;
									}
								}
							}
						}
						if (propertyInfo != null)
						{
							break;
						}
						type2 = type2.BaseType;
					}
				}
				if (propertyInfo == null)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlNoDefaultAccessors, type.FullName));
				}
				MethodInfo method = type.GetMethod("Add", new Type[]
				{
					propertyInfo.PropertyType
				});
				if (method == null)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlNoAddMethod, type.FullName, propertyInfo.PropertyType, "ICollection"));
				}
				return propertyInfo;
			}
		}

		// Token: 0x06003EAB RID: 16043 RVA: 0x001A5D75 File Offset: 0x001A4975
		private static Type GetCollectionElementType(Type type, string memberInfo)
		{
			return TypeScope.GetDefaultIndexer(type, memberInfo).PropertyType;
		}

		// Token: 0x06003EAC RID: 16044 RVA: 0x001A5D84 File Offset: 0x001A4984
		internal static XmlQualifiedName ParseWsdlArrayType(string type, out string dims, XmlSchemaObject parent)
		{
			int num = type.LastIndexOf(':');
			string text;
			if (num <= 0)
			{
				text = "";
			}
			else
			{
				text = type.Substring(0, num);
			}
			int num2 = type.IndexOf('[', num + 1);
			if (num2 <= num)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlInvalidArrayTypeSyntax, type));
			}
			string name = type.Substring(num + 1, num2 - num - 1);
			dims = type.Substring(num2);
			while (parent != null)
			{
				string text2;
				if (parent.Namespaces != null && parent.Namespaces.Namespaces.TryGetValue(text, out text2) && text2 != null)
				{
					text = text2;
					break;
				}
				parent = parent.Parent;
			}
			return new XmlQualifiedName(name, text);
		}

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06003EAD RID: 16045 RVA: 0x001A5E22 File Offset: 0x001A4A22
		internal ICollection Types
		{
			get
			{
				return this._typeDescs.Keys;
			}
		}

		// Token: 0x06003EAE RID: 16046 RVA: 0x001A5E2F File Offset: 0x001A4A2F
		internal void AddTypeMapping(TypeMapping typeMapping)
		{
			this._typeMappings.Add(typeMapping);
		}

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06003EAF RID: 16047 RVA: 0x001A5E3E File Offset: 0x001A4A3E
		internal ICollection TypeMappings
		{
			get
			{
				return this._typeMappings;
			}
		}

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06003EB0 RID: 16048 RVA: 0x001A5E46 File Offset: 0x001A4A46
		internal static Hashtable PrimtiveTypes
		{
			get
			{
				return TypeScope.s_primitiveTypes;
			}
		}

		// Token: 0x04002231 RID: 8753
		private readonly Hashtable _typeDescs = new Hashtable();

		// Token: 0x04002232 RID: 8754
		private readonly Hashtable _arrayTypeDescs = new Hashtable();

		// Token: 0x04002233 RID: 8755
		private readonly ArrayList _typeMappings = new ArrayList();

		// Token: 0x04002234 RID: 8756
		private static readonly Hashtable s_primitiveTypes = new Hashtable();

		// Token: 0x04002235 RID: 8757
		private static readonly Hashtable s_primitiveDataTypes = new Hashtable();

		// Token: 0x04002236 RID: 8758
		private static readonly NameTable s_primitiveNames = new NameTable();

		// Token: 0x04002237 RID: 8759
		private static readonly string[] s_unsupportedTypes = new string[]
		{
			"anyURI",
			"duration",
			"ENTITY",
			"ENTITIES",
			"gDay",
			"gMonth",
			"gMonthDay",
			"gYear",
			"gYearMonth",
			"ID",
			"IDREF",
			"IDREFS",
			"integer",
			"language",
			"negativeInteger",
			"nonNegativeInteger",
			"nonPositiveInteger",
			"NOTATION",
			"positiveInteger",
			"token"
		};
	}
}
