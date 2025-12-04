using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Extensions;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x02000621 RID: 1569
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlReflectionImporter
	{
		// Token: 0x06003F8E RID: 16270 RVA: 0x001A74A3 File Offset: 0x001A60A3
		public XmlReflectionImporter() : this(null, null)
		{
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x001A74AD File Offset: 0x001A60AD
		[NullableContext(2)]
		public XmlReflectionImporter(string defaultNamespace) : this(null, defaultNamespace)
		{
		}

		// Token: 0x06003F90 RID: 16272 RVA: 0x001A74B7 File Offset: 0x001A60B7
		[NullableContext(2)]
		public XmlReflectionImporter(XmlAttributeOverrides attributeOverrides) : this(attributeOverrides, null)
		{
		}

		// Token: 0x06003F91 RID: 16273 RVA: 0x001A74C4 File Offset: 0x001A60C4
		[NullableContext(2)]
		public XmlReflectionImporter(XmlAttributeOverrides attributeOverrides, string defaultNamespace)
		{
			if (defaultNamespace == null)
			{
				defaultNamespace = string.Empty;
			}
			if (attributeOverrides == null)
			{
				attributeOverrides = new XmlAttributeOverrides();
			}
			this._attributeOverrides = attributeOverrides;
			this._defaultNs = defaultNamespace;
			this._typeScope = new TypeScope();
			this._modelScope = new ModelScope(this._typeScope);
		}

		// Token: 0x06003F92 RID: 16274 RVA: 0x001A7553 File Offset: 0x001A6153
		public void IncludeTypes(ICustomAttributeProvider provider)
		{
			this.IncludeTypes(provider, new RecursionLimiter());
		}

		// Token: 0x06003F93 RID: 16275 RVA: 0x001A7564 File Offset: 0x001A6164
		private void IncludeTypes(ICustomAttributeProvider provider, RecursionLimiter limiter)
		{
			object[] customAttributes = provider.GetCustomAttributes(typeof(XmlIncludeAttribute), false);
			for (int i = 0; i < customAttributes.Length; i++)
			{
				Type type = ((XmlIncludeAttribute)customAttributes[i]).Type;
				this.IncludeType(type, limiter);
			}
		}

		// Token: 0x06003F94 RID: 16276 RVA: 0x001A75A7 File Offset: 0x001A61A7
		public void IncludeType(Type type)
		{
			this.IncludeType(type, new RecursionLimiter());
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x001A75B8 File Offset: 0x001A61B8
		private void IncludeType(Type type, RecursionLimiter limiter)
		{
			int arrayNestingLevel = this._arrayNestingLevel;
			XmlArrayItemAttributes savedArrayItemAttributes = this._savedArrayItemAttributes;
			string savedArrayNamespace = this._savedArrayNamespace;
			this._arrayNestingLevel = 0;
			this._savedArrayItemAttributes = null;
			this._savedArrayNamespace = null;
			TypeMapping typeMapping = this.ImportTypeMapping(this._modelScope.GetTypeModel(type), this._defaultNs, XmlReflectionImporter.ImportContext.Element, string.Empty, null, limiter);
			if (typeMapping.IsAnonymousType && !typeMapping.TypeDesc.IsSpecial)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlAnonymousInclude, type.FullName));
			}
			this._arrayNestingLevel = arrayNestingLevel;
			this._savedArrayItemAttributes = savedArrayItemAttributes;
			this._savedArrayNamespace = savedArrayNamespace;
		}

		// Token: 0x06003F96 RID: 16278 RVA: 0x001A7650 File Offset: 0x001A6250
		public XmlTypeMapping ImportTypeMapping(Type type)
		{
			return this.ImportTypeMapping(type, null, null);
		}

		// Token: 0x06003F97 RID: 16279 RVA: 0x001A765B File Offset: 0x001A625B
		public XmlTypeMapping ImportTypeMapping(Type type, [Nullable(2)] string defaultNamespace)
		{
			return this.ImportTypeMapping(type, null, defaultNamespace);
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x001A7666 File Offset: 0x001A6266
		public XmlTypeMapping ImportTypeMapping(Type type, [Nullable(2)] XmlRootAttribute root)
		{
			return this.ImportTypeMapping(type, root, null);
		}

		// Token: 0x06003F99 RID: 16281 RVA: 0x001A7674 File Offset: 0x001A6274
		public XmlTypeMapping ImportTypeMapping(Type type, [Nullable(2)] XmlRootAttribute root, [Nullable(2)] string defaultNamespace)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			XmlTypeMapping xmlTypeMapping = new XmlTypeMapping(this._typeScope, this.ImportElement(this._modelScope.GetTypeModel(type), root, defaultNamespace, new RecursionLimiter()));
			xmlTypeMapping.SetKeyInternal(XmlMapping.GenerateKey(type, root, defaultNamespace));
			xmlTypeMapping.GenerateSerializer = true;
			return xmlTypeMapping;
		}

		// Token: 0x06003F9A RID: 16282 RVA: 0x001A76D0 File Offset: 0x001A62D0
		public XmlMembersMapping ImportMembersMapping([Nullable(2)] string elementName, [Nullable(2)] string ns, XmlReflectionMember[] members, bool hasWrapperElement)
		{
			return this.ImportMembersMapping(elementName, ns, members, hasWrapperElement, false);
		}

		// Token: 0x06003F9B RID: 16283 RVA: 0x001A76DE File Offset: 0x001A62DE
		public XmlMembersMapping ImportMembersMapping([Nullable(2)] string elementName, [Nullable(2)] string ns, XmlReflectionMember[] members, bool hasWrapperElement, bool rpc)
		{
			return this.ImportMembersMapping(elementName, ns, members, hasWrapperElement, rpc, false);
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x001A76EE File Offset: 0x001A62EE
		public XmlMembersMapping ImportMembersMapping([Nullable(2)] string elementName, [Nullable(2)] string ns, XmlReflectionMember[] members, bool hasWrapperElement, bool rpc, bool openModel)
		{
			return this.ImportMembersMapping(elementName, ns, members, hasWrapperElement, rpc, openModel, XmlMappingAccess.Read | XmlMappingAccess.Write);
		}

		// Token: 0x06003F9D RID: 16285 RVA: 0x001A7700 File Offset: 0x001A6300
		public XmlMembersMapping ImportMembersMapping([Nullable(2)] string elementName, [Nullable(2)] string ns, XmlReflectionMember[] members, bool hasWrapperElement, bool rpc, bool openModel, XmlMappingAccess access)
		{
			ElementAccessor elementAccessor = new ElementAccessor();
			elementAccessor.Name = ((elementName == null || elementName.Length == 0) ? elementName : XmlConvert.EncodeLocalName(elementName));
			elementAccessor.Namespace = ns;
			MembersMapping membersMapping = this.ImportMembersMapping(members, ns, hasWrapperElement, rpc, openModel, new RecursionLimiter());
			elementAccessor.Mapping = membersMapping;
			elementAccessor.Form = XmlSchemaForm.Qualified;
			if (!rpc)
			{
				if (hasWrapperElement)
				{
					elementAccessor = (ElementAccessor)this.ReconcileAccessor(elementAccessor, this._elements);
				}
				else
				{
					foreach (MemberMapping memberMapping in membersMapping.Members)
					{
						if (memberMapping.Elements != null && memberMapping.Elements.Length != 0)
						{
							memberMapping.Elements[0] = (ElementAccessor)this.ReconcileAccessor(memberMapping.Elements[0], this._elements);
						}
					}
				}
			}
			return new XmlMembersMapping(this._typeScope, elementAccessor, access)
			{
				GenerateSerializer = true
			};
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x001A77E0 File Offset: 0x001A63E0
		private XmlAttributes GetAttributes(Type type, bool canBeSimpleType)
		{
			XmlAttributes xmlAttributes = this._attributeOverrides[type];
			if (xmlAttributes != null)
			{
				return xmlAttributes;
			}
			if (canBeSimpleType && TypeScope.IsKnownType(type))
			{
				return this._defaultAttributes;
			}
			return new XmlAttributes(type);
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x001A7818 File Offset: 0x001A6418
		private XmlAttributes GetAttributes(MemberInfo memberInfo)
		{
			XmlAttributes xmlAttributes = this._attributeOverrides[memberInfo.DeclaringType, memberInfo.Name];
			if (xmlAttributes != null)
			{
				return xmlAttributes;
			}
			return new XmlAttributes(memberInfo);
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x001A7848 File Offset: 0x001A6448
		private ElementAccessor ImportElement(TypeModel model, XmlRootAttribute root, string defaultNamespace, RecursionLimiter limiter)
		{
			XmlAttributes attributes = this.GetAttributes(model.Type, true);
			if (root == null)
			{
				root = attributes.XmlRoot;
			}
			string text = (root == null) ? null : root.Namespace;
			if (text == null)
			{
				text = defaultNamespace;
			}
			if (text == null)
			{
				text = this._defaultNs;
			}
			this._arrayNestingLevel = -1;
			this._savedArrayItemAttributes = null;
			this._savedArrayNamespace = null;
			ElementAccessor elementAccessor = XmlReflectionImporter.CreateElementAccessor(this.ImportTypeMapping(model, text, XmlReflectionImporter.ImportContext.Element, string.Empty, attributes, limiter), text);
			if (root != null)
			{
				if (root.ElementName.Length > 0)
				{
					elementAccessor.Name = XmlConvert.EncodeLocalName(root.ElementName);
				}
				if (root.GetIsNullableSpecified() && !root.IsNullable && model.TypeDesc.IsOptionalValue)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlInvalidNotNullable, model.TypeDesc.BaseTypeDesc.FullName, "XmlRoot"));
				}
				elementAccessor.IsNullable = (root.GetIsNullableSpecified() ? root.IsNullable : (model.TypeDesc.IsNullable || model.TypeDesc.IsOptionalValue));
				XmlReflectionImporter.CheckNullable(elementAccessor.IsNullable, model.TypeDesc, elementAccessor.Mapping);
			}
			else
			{
				elementAccessor.IsNullable = (model.TypeDesc.IsNullable || model.TypeDesc.IsOptionalValue);
			}
			elementAccessor.Form = XmlSchemaForm.Qualified;
			return (ElementAccessor)this.ReconcileAccessor(elementAccessor, this._elements);
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x001A79A2 File Offset: 0x001A65A2
		private static string GetMappingName(Mapping mapping)
		{
			if (mapping is MembersMapping)
			{
				return "(method)";
			}
			if (mapping is TypeMapping)
			{
				return ((TypeMapping)mapping).TypeDesc.FullName;
			}
			throw new ArgumentException(SR.XmlInternalError, "mapping");
		}

		// Token: 0x06003FA2 RID: 16290 RVA: 0x001A79DA File Offset: 0x001A65DA
		private ElementAccessor ReconcileLocalAccessor(ElementAccessor accessor, string ns)
		{
			if (accessor.Namespace == ns)
			{
				return accessor;
			}
			return (ElementAccessor)this.ReconcileAccessor(accessor, this._elements);
		}

		// Token: 0x06003FA3 RID: 16291 RVA: 0x001A7A00 File Offset: 0x001A6600
		private Accessor ReconcileAccessor(Accessor accessor, NameTable accessors)
		{
			if (accessor.Any && accessor.Name.Length == 0)
			{
				return accessor;
			}
			Accessor accessor2 = (Accessor)accessors[accessor.Name, accessor.Namespace];
			if (accessor2 == null)
			{
				accessor.IsTopLevelInSchema = true;
				accessors.Add(accessor.Name, accessor.Namespace, accessor);
				return accessor;
			}
			if (accessor2.Mapping == accessor.Mapping)
			{
				return accessor2;
			}
			if (!(accessor.Mapping is MembersMapping) && !(accessor2.Mapping is MembersMapping) && (accessor.Mapping.TypeDesc == accessor2.Mapping.TypeDesc || (accessor2.Mapping is NullableMapping && accessor.Mapping.TypeDesc == ((NullableMapping)accessor2.Mapping).BaseMapping.TypeDesc) || (accessor.Mapping is NullableMapping && ((NullableMapping)accessor.Mapping).BaseMapping.TypeDesc == accessor2.Mapping.TypeDesc)))
			{
				string text = Convert.ToString(accessor.Default, CultureInfo.InvariantCulture);
				string text2 = Convert.ToString(accessor2.Default, CultureInfo.InvariantCulture);
				if (text == text2)
				{
					return accessor2;
				}
				throw new InvalidOperationException(SR.Format(SR.XmlCannotReconcileAccessorDefault, new object[]
				{
					accessor.Name,
					accessor.Namespace,
					text,
					text2
				}));
			}
			else
			{
				if (accessor.Mapping is MembersMapping || accessor2.Mapping is MembersMapping)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlMethodTypeNameConflict, accessor.Name, accessor.Namespace));
				}
				if (accessor.Mapping is ArrayMapping)
				{
					if (!(accessor2.Mapping is ArrayMapping))
					{
						throw new InvalidOperationException(SR.Format(SR.XmlCannotReconcileAccessor, new object[]
						{
							accessor.Name,
							accessor.Namespace,
							XmlReflectionImporter.GetMappingName(accessor2.Mapping),
							XmlReflectionImporter.GetMappingName(accessor.Mapping)
						}));
					}
					ArrayMapping arrayMapping = (ArrayMapping)accessor.Mapping;
					ArrayMapping arrayMapping2 = arrayMapping.IsAnonymousType ? null : ((ArrayMapping)this._types[accessor2.Mapping.TypeName, accessor2.Mapping.Namespace]);
					ArrayMapping next = arrayMapping2;
					while (arrayMapping2 != null)
					{
						if (arrayMapping2 == accessor.Mapping)
						{
							return accessor2;
						}
						arrayMapping2 = arrayMapping2.Next;
					}
					arrayMapping.Next = next;
					if (!arrayMapping.IsAnonymousType)
					{
						this._types[accessor2.Mapping.TypeName, accessor2.Mapping.Namespace] = arrayMapping;
					}
					return accessor2;
				}
				else
				{
					if (accessor is AttributeAccessor)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlCannotReconcileAttributeAccessor, new object[]
						{
							accessor.Name,
							accessor.Namespace,
							XmlReflectionImporter.GetMappingName(accessor2.Mapping),
							XmlReflectionImporter.GetMappingName(accessor.Mapping)
						}));
					}
					throw new InvalidOperationException(SR.Format(SR.XmlCannotReconcileAccessor, new object[]
					{
						accessor.Name,
						accessor.Namespace,
						XmlReflectionImporter.GetMappingName(accessor2.Mapping),
						XmlReflectionImporter.GetMappingName(accessor.Mapping)
					}));
				}
			}
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x001A1F4F File Offset: 0x001A0B4F
		private Exception CreateReflectionException(string context, Exception e)
		{
			return new InvalidOperationException(SR.Format(SR.XmlReflectionError, context), e);
		}

		// Token: 0x06003FA5 RID: 16293 RVA: 0x001A7D16 File Offset: 0x001A6916
		private Exception CreateTypeReflectionException(string context, Exception e)
		{
			return new InvalidOperationException(SR.Format(SR.XmlTypeReflectionError, context), e);
		}

		// Token: 0x06003FA6 RID: 16294 RVA: 0x001A7D29 File Offset: 0x001A6929
		private Exception CreateMemberReflectionException(FieldModel model, Exception e)
		{
			return new InvalidOperationException(SR.Format(model.IsProperty ? SR.XmlPropertyReflectionError : SR.XmlFieldReflectionError, model.Name), e);
		}

		// Token: 0x06003FA7 RID: 16295 RVA: 0x001A7D50 File Offset: 0x001A6950
		private TypeMapping ImportTypeMapping(TypeModel model, string ns, XmlReflectionImporter.ImportContext context, string dataType, XmlAttributes a, RecursionLimiter limiter)
		{
			return this.ImportTypeMapping(model, ns, context, dataType, a, false, false, limiter);
		}

		// Token: 0x06003FA8 RID: 16296 RVA: 0x001A7D70 File Offset: 0x001A6970
		private TypeMapping ImportTypeMapping(TypeModel model, string ns, XmlReflectionImporter.ImportContext context, string dataType, XmlAttributes a, bool repeats, bool openModel, RecursionLimiter limiter)
		{
			TypeMapping result;
			try
			{
				if (dataType.Length > 0)
				{
					TypeDesc typeDesc = TypeScope.IsOptionalValue(model.Type) ? model.TypeDesc.BaseTypeDesc : model.TypeDesc;
					if (!typeDesc.IsPrimitive)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidDataTypeUsage, dataType, "XmlElementAttribute.DataType"));
					}
					TypeDesc typeDesc2 = this._typeScope.GetTypeDesc(dataType, "http://www.w3.org/2001/XMLSchema");
					if (typeDesc2 == null)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidXsdDataType, dataType, "XmlElementAttribute.DataType", new XmlQualifiedName(dataType, "http://www.w3.org/2001/XMLSchema").ToString()));
					}
					if (typeDesc.FullName != typeDesc2.FullName)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlDataTypeMismatch, dataType, "XmlElementAttribute.DataType", typeDesc.FullName));
					}
				}
				if (a == null)
				{
					a = this.GetAttributes(model.Type, false);
				}
				if ((a.XmlFlags & (XmlAttributeFlags)(-193)) != (XmlAttributeFlags)0)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlInvalidTypeAttributes, model.Type.FullName));
				}
				switch (model.TypeDesc.Kind)
				{
				case TypeKind.Root:
				case TypeKind.Struct:
				case TypeKind.Class:
					if (context != XmlReflectionImporter.ImportContext.Element)
					{
						throw XmlReflectionImporter.UnsupportedException(model.TypeDesc, context);
					}
					if (model.TypeDesc.IsOptionalValue)
					{
						TypeDesc typeDesc3 = string.IsNullOrEmpty(dataType) ? model.TypeDesc.BaseTypeDesc : this._typeScope.GetTypeDesc(dataType, "http://www.w3.org/2001/XMLSchema");
						string typeName = (typeDesc3.DataType == null) ? typeDesc3.Name : typeDesc3.DataType.Name;
						TypeMapping typeMapping = this.GetTypeMapping(typeName, ns, typeDesc3, this._types, null);
						if (typeMapping == null)
						{
							typeMapping = this.ImportTypeMapping(this._modelScope.GetTypeModel(model.TypeDesc.BaseTypeDesc.Type), ns, context, dataType, null, repeats, openModel, limiter);
						}
						result = this.CreateNullableMapping(typeMapping, model.TypeDesc.Type);
					}
					else
					{
						result = this.ImportStructLikeMapping((StructModel)model, ns, openModel, a, limiter);
					}
					break;
				case TypeKind.Primitive:
					if (a.XmlFlags != (XmlAttributeFlags)0)
					{
						throw XmlReflectionImporter.InvalidAttributeUseException(model.Type);
					}
					result = this.ImportPrimitiveMapping((PrimitiveModel)model, context, dataType, repeats);
					break;
				case TypeKind.Enum:
					result = this.ImportEnumMapping((EnumModel)model, ns, repeats);
					break;
				case TypeKind.Array:
				case TypeKind.Collection:
				case TypeKind.Enumerable:
				{
					if (context != XmlReflectionImporter.ImportContext.Element)
					{
						throw XmlReflectionImporter.UnsupportedException(model.TypeDesc, context);
					}
					this._arrayNestingLevel++;
					ArrayMapping arrayMapping = this.ImportArrayLikeMapping((ArrayModel)model, ns, limiter);
					this._arrayNestingLevel--;
					result = arrayMapping;
					break;
				}
				default:
					if (model.TypeDesc.Kind == TypeKind.Serializable)
					{
						if ((a.XmlFlags & (XmlAttributeFlags)(-65)) != (XmlAttributeFlags)0)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlSerializableAttributes, model.TypeDesc.FullName, typeof(XmlSchemaProviderAttribute).Name));
						}
					}
					else if (a.XmlFlags != (XmlAttributeFlags)0)
					{
						throw XmlReflectionImporter.InvalidAttributeUseException(model.Type);
					}
					if (!model.TypeDesc.IsSpecial)
					{
						throw XmlReflectionImporter.UnsupportedException(model.TypeDesc, context);
					}
					result = this.ImportSpecialMapping(model.Type, model.TypeDesc, ns, context, limiter);
					break;
				}
			}
			catch (Exception ex)
			{
				if (ex is OutOfMemoryException)
				{
					throw;
				}
				throw this.CreateTypeReflectionException(model.TypeDesc.FullName, ex);
			}
			return result;
		}

		// Token: 0x06003FA9 RID: 16297 RVA: 0x001A80E8 File Offset: 0x001A6CE8
		internal static MethodInfo GetMethodFromSchemaProvider(XmlSchemaProviderAttribute provider, Type type)
		{
			if (provider.IsAny)
			{
				return null;
			}
			if (provider.MethodName == null)
			{
				throw new ArgumentNullException("MethodName");
			}
			if (!CSharpHelpers.IsValidLanguageIndependentIdentifier(provider.MethodName))
			{
				throw new ArgumentException(SR.Format(SR.XmlGetSchemaMethodName, provider.MethodName), "MethodName");
			}
			MethodInfo method = type.GetMethod(provider.MethodName, BindingFlags.Static | BindingFlags.Public, new Type[]
			{
				typeof(XmlSchemaSet)
			});
			if (method == null)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlGetSchemaMethodMissing, provider.MethodName, typeof(XmlSchemaSet).Name, type.FullName));
			}
			if (!typeof(XmlQualifiedName).IsAssignableFrom(method.ReturnType) && !typeof(XmlSchemaType).IsAssignableFrom(method.ReturnType))
			{
				throw new InvalidOperationException(SR.Format(SR.XmlGetSchemaMethodReturnType, new object[]
				{
					type.Name,
					provider.MethodName,
					typeof(XmlSchemaProviderAttribute).Name,
					typeof(XmlQualifiedName).FullName,
					typeof(XmlSchemaType).FullName
				}));
			}
			return method;
		}

		// Token: 0x06003FAA RID: 16298 RVA: 0x001A8220 File Offset: 0x001A6E20
		private SpecialMapping ImportSpecialMapping(Type type, TypeDesc typeDesc, string ns, XmlReflectionImporter.ImportContext context, RecursionLimiter limiter)
		{
			if (this._specials == null)
			{
				this._specials = new Hashtable();
			}
			SpecialMapping specialMapping = (SpecialMapping)this._specials[type];
			if (specialMapping != null)
			{
				this.CheckContext(specialMapping.TypeDesc, context);
				return specialMapping;
			}
			if (typeDesc.Kind == TypeKind.Serializable)
			{
				object[] customAttributes = type.GetCustomAttributes(typeof(XmlSchemaProviderAttribute), false);
				SerializableMapping serializableMapping;
				if (customAttributes.Length != 0)
				{
					XmlSchemaProviderAttribute xmlSchemaProviderAttribute = (XmlSchemaProviderAttribute)customAttributes[0];
					MethodInfo methodFromSchemaProvider = XmlReflectionImporter.GetMethodFromSchemaProvider(xmlSchemaProviderAttribute, type);
					serializableMapping = new SerializableMapping(methodFromSchemaProvider, xmlSchemaProviderAttribute.IsAny, ns);
					XmlQualifiedName xsiType = serializableMapping.XsiType;
					if (xsiType != null && !xsiType.IsEmpty)
					{
						if (this._serializables == null)
						{
							this._serializables = new NameTable();
						}
						SerializableMapping serializableMapping2 = (SerializableMapping)this._serializables[xsiType];
						if (serializableMapping2 != null)
						{
							if (serializableMapping2.Type == null)
							{
								serializableMapping = serializableMapping2;
							}
							else if (serializableMapping2.Type != type)
							{
								SerializableMapping next = serializableMapping2.Next;
								serializableMapping2.Next = serializableMapping;
								serializableMapping.Next = next;
							}
						}
						else
						{
							XmlSchemaType xsdType = serializableMapping.XsdType;
							if (xsdType != null)
							{
								this.SetBase(serializableMapping, xsdType.DerivedFrom);
							}
							this._serializables[xsiType] = serializableMapping;
						}
						serializableMapping.TypeName = xsiType.Name;
						serializableMapping.Namespace = xsiType.Namespace;
					}
					serializableMapping.TypeDesc = typeDesc;
					serializableMapping.Type = type;
					this.IncludeTypes(type);
				}
				else
				{
					serializableMapping = new SerializableMapping();
					serializableMapping.TypeDesc = typeDesc;
					serializableMapping.Type = type;
				}
				specialMapping = serializableMapping;
			}
			else
			{
				specialMapping = new SpecialMapping();
				specialMapping.TypeDesc = typeDesc;
			}
			this.CheckContext(typeDesc, context);
			this._specials.Add(type, specialMapping);
			this._typeScope.AddTypeMapping(specialMapping);
			return specialMapping;
		}

		// Token: 0x06003FAB RID: 16299 RVA: 0x001A83DC File Offset: 0x001A6FDC
		internal void SetBase(SerializableMapping mapping, XmlQualifiedName baseQname)
		{
			if (baseQname.IsEmpty)
			{
				return;
			}
			if (baseQname.Namespace == "http://www.w3.org/2001/XMLSchema")
			{
				return;
			}
			XmlSchemaSet schemas = mapping.Schemas;
			ArrayList arrayList = (ArrayList)schemas.Schemas(baseQname.Namespace);
			if (arrayList.Count == 0)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlMissingSchema, baseQname.Namespace));
			}
			if (arrayList.Count > 1)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlGetSchemaInclude, baseQname.Namespace, typeof(IXmlSerializable).Name, "GetSchema"));
			}
			XmlSchema xmlSchema = (XmlSchema)arrayList[0];
			XmlSchemaType xmlSchemaType = (XmlSchemaType)xmlSchema.SchemaTypes[baseQname];
			xmlSchemaType = ((xmlSchemaType.Redefined != null) ? xmlSchemaType.Redefined : xmlSchemaType);
			if (this._serializables[baseQname] == null)
			{
				SerializableMapping serializableMapping = new SerializableMapping(baseQname, schemas);
				this.SetBase(serializableMapping, xmlSchemaType.DerivedFrom);
				this._serializables.Add(baseQname, serializableMapping);
			}
			mapping.SetBaseMapping((SerializableMapping)this._serializables[baseQname]);
		}

		// Token: 0x06003FAC RID: 16300 RVA: 0x001A84EC File Offset: 0x001A70EC
		private static string GetContextName(XmlReflectionImporter.ImportContext context)
		{
			string result;
			switch (context)
			{
			case XmlReflectionImporter.ImportContext.Text:
				result = "text";
				break;
			case XmlReflectionImporter.ImportContext.Attribute:
				result = "attribute";
				break;
			case XmlReflectionImporter.ImportContext.Element:
				result = "element";
				break;
			default:
				throw new ArgumentException(SR.XmlInternalError, "context");
			}
			return result;
		}

		// Token: 0x06003FAD RID: 16301 RVA: 0x001A8536 File Offset: 0x001A7136
		private static Exception InvalidAttributeUseException(Type type)
		{
			return new InvalidOperationException(SR.Format(SR.XmlInvalidAttributeUse, type.FullName));
		}

		// Token: 0x06003FAE RID: 16302 RVA: 0x001A854D File Offset: 0x001A714D
		private static Exception UnsupportedException(TypeDesc typeDesc, XmlReflectionImporter.ImportContext context)
		{
			return new InvalidOperationException(SR.Format(SR.XmlIllegalTypeContext, typeDesc.FullName, XmlReflectionImporter.GetContextName(context)));
		}

		// Token: 0x06003FAF RID: 16303 RVA: 0x001A856C File Offset: 0x001A716C
		private StructMapping CreateRootMapping()
		{
			TypeDesc typeDesc = this._typeScope.GetTypeDesc(typeof(object));
			return new StructMapping
			{
				TypeDesc = typeDesc,
				TypeName = "anyType",
				Namespace = "http://www.w3.org/2001/XMLSchema",
				Members = Array.Empty<MemberMapping>(),
				IncludeInSchema = false
			};
		}

		// Token: 0x06003FB0 RID: 16304 RVA: 0x001A85C8 File Offset: 0x001A71C8
		private NullableMapping CreateNullableMapping(TypeMapping baseMapping, Type type)
		{
			TypeDesc nullableTypeDesc = baseMapping.TypeDesc.GetNullableTypeDesc(type);
			TypeMapping typeMapping;
			if (!baseMapping.IsAnonymousType)
			{
				typeMapping = (TypeMapping)this._nullables[baseMapping.TypeName, baseMapping.Namespace];
			}
			else
			{
				typeMapping = (TypeMapping)this._anonymous[type];
			}
			NullableMapping nullableMapping;
			if (typeMapping == null)
			{
				nullableMapping = new NullableMapping();
				nullableMapping.BaseMapping = baseMapping;
				nullableMapping.TypeDesc = nullableTypeDesc;
				nullableMapping.TypeName = baseMapping.TypeName;
				nullableMapping.Namespace = baseMapping.Namespace;
				nullableMapping.IncludeInSchema = baseMapping.IncludeInSchema;
				if (!baseMapping.IsAnonymousType)
				{
					this._nullables.Add(baseMapping.TypeName, baseMapping.Namespace, nullableMapping);
				}
				else
				{
					this._anonymous[type] = nullableMapping;
				}
				this._typeScope.AddTypeMapping(nullableMapping);
				return nullableMapping;
			}
			if (!(typeMapping is NullableMapping))
			{
				throw new InvalidOperationException(SR.Format(SR.XmlTypesDuplicate, new object[]
				{
					nullableTypeDesc.FullName,
					typeMapping.TypeDesc.FullName,
					nullableTypeDesc.Name,
					typeMapping.Namespace
				}));
			}
			nullableMapping = (NullableMapping)typeMapping;
			if (nullableMapping.BaseMapping is PrimitiveMapping && baseMapping is PrimitiveMapping)
			{
				return nullableMapping;
			}
			if (nullableMapping.BaseMapping == baseMapping)
			{
				return nullableMapping;
			}
			throw new InvalidOperationException(SR.Format(SR.XmlTypesDuplicate, new object[]
			{
				nullableTypeDesc.FullName,
				typeMapping.TypeDesc.FullName,
				nullableTypeDesc.Name,
				typeMapping.Namespace
			}));
		}

		// Token: 0x06003FB1 RID: 16305 RVA: 0x001A8744 File Offset: 0x001A7344
		private StructMapping GetRootMapping()
		{
			if (this._root == null)
			{
				this._root = this.CreateRootMapping();
				this._typeScope.AddTypeMapping(this._root);
			}
			return this._root;
		}

		// Token: 0x06003FB2 RID: 16306 RVA: 0x001A8774 File Offset: 0x001A7374
		private TypeMapping GetTypeMapping(string typeName, string ns, TypeDesc typeDesc, NameTable typeLib, Type type)
		{
			TypeMapping typeMapping;
			if (typeName == null || typeName.Length == 0)
			{
				typeMapping = ((type == null) ? null : ((TypeMapping)this._anonymous[type]));
			}
			else
			{
				typeMapping = (TypeMapping)typeLib[typeName, ns];
			}
			if (typeMapping == null)
			{
				return null;
			}
			if (!typeMapping.IsAnonymousType && typeMapping.TypeDesc != typeDesc)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlTypesDuplicate, new object[]
				{
					typeDesc.FullName,
					typeMapping.TypeDesc.FullName,
					typeName,
					ns
				}));
			}
			return typeMapping;
		}

		// Token: 0x06003FB3 RID: 16307 RVA: 0x001A880C File Offset: 0x001A740C
		private StructMapping ImportStructLikeMapping(StructModel model, string ns, bool openModel, XmlAttributes a, RecursionLimiter limiter)
		{
			if (model.TypeDesc.Kind == TypeKind.Root)
			{
				return this.GetRootMapping();
			}
			if (a == null)
			{
				a = this.GetAttributes(model.Type, false);
			}
			string text = ns;
			if (a.XmlType != null && a.XmlType.Namespace != null)
			{
				text = a.XmlType.Namespace;
			}
			else if (a.XmlRoot != null && a.XmlRoot.Namespace != null)
			{
				text = a.XmlRoot.Namespace;
			}
			string text2 = XmlReflectionImporter.IsAnonymousType(a, ns) ? null : this.XsdTypeName(model.Type, a, model.TypeDesc.Name);
			text2 = XmlConvert.EncodeLocalName(text2);
			StructMapping structMapping = (StructMapping)this.GetTypeMapping(text2, text, model.TypeDesc, this._types, model.Type);
			if (structMapping == null)
			{
				structMapping = new StructMapping();
				structMapping.TypeDesc = model.TypeDesc;
				structMapping.Namespace = text;
				structMapping.TypeName = text2;
				if (!structMapping.IsAnonymousType)
				{
					this._types.Add(text2, text, structMapping);
				}
				else
				{
					this._anonymous[model.Type] = structMapping;
				}
				if (a.XmlType != null)
				{
					structMapping.IncludeInSchema = a.XmlType.IncludeInSchema;
				}
				if (limiter.IsExceededLimit)
				{
					limiter.DeferredWorkItems.Add(new ImportStructWorkItem(model, structMapping));
					return structMapping;
				}
				int depth = limiter.Depth;
				limiter.Depth = depth + 1;
				this.InitializeStructMembers(structMapping, model, openModel, text2, limiter);
				while (limiter.DeferredWorkItems.Count > 0)
				{
					int index = limiter.DeferredWorkItems.Count - 1;
					ImportStructWorkItem importStructWorkItem = limiter.DeferredWorkItems[index];
					if (this.InitializeStructMembers(importStructWorkItem.Mapping, importStructWorkItem.Model, openModel, text2, limiter))
					{
						limiter.DeferredWorkItems.RemoveAt(index);
					}
				}
				depth = limiter.Depth;
				limiter.Depth = depth - 1;
			}
			return structMapping;
		}

		// Token: 0x06003FB4 RID: 16308 RVA: 0x001A89EC File Offset: 0x001A75EC
		private bool InitializeStructMembers(StructMapping mapping, StructModel model, bool openModel, string typeName, RecursionLimiter limiter)
		{
			if (mapping.IsFullyInitialized)
			{
				return true;
			}
			if (model.TypeDesc.BaseTypeDesc != null)
			{
				TypeModel typeModel = this._modelScope.GetTypeModel(model.Type.BaseType, false);
				if (!(typeModel is StructModel))
				{
					throw new NotSupportedException(SR.Format(SR.XmlUnsupportedInheritance, model.Type.BaseType.FullName));
				}
				StructMapping structMapping = this.ImportStructLikeMapping((StructModel)typeModel, mapping.Namespace, openModel, null, limiter);
				int num = limiter.DeferredWorkItems.IndexOf(structMapping);
				if (num < 0)
				{
					mapping.BaseMapping = structMapping;
					ICollection values = mapping.BaseMapping.LocalAttributes.Values;
					foreach (object obj in values)
					{
						AttributeAccessor accessor = (AttributeAccessor)obj;
						XmlReflectionImporter.AddUniqueAccessor(mapping.LocalAttributes, accessor);
					}
					if (mapping.BaseMapping.HasExplicitSequence())
					{
						goto IL_1CE;
					}
					values = mapping.BaseMapping.LocalElements.Values;
					using (IEnumerator enumerator2 = values.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							ElementAccessor accessor2 = (ElementAccessor)obj2;
							XmlReflectionImporter.AddUniqueAccessor(mapping.LocalElements, accessor2);
						}
						goto IL_1CE;
					}
				}
				if (!limiter.DeferredWorkItems.Contains(mapping))
				{
					limiter.DeferredWorkItems.Add(new ImportStructWorkItem(model, mapping));
				}
				int num2 = limiter.DeferredWorkItems.Count - 1;
				if (num < num2)
				{
					ImportStructWorkItem value = limiter.DeferredWorkItems[num];
					limiter.DeferredWorkItems[num] = limiter.DeferredWorkItems[num2];
					limiter.DeferredWorkItems[num2] = value;
				}
				return false;
			}
			IL_1CE:
			ArrayList arrayList = new ArrayList();
			TextAccessor textAccessor = null;
			bool hasElements = false;
			bool flag = false;
			foreach (MemberInfo memberInfo in model.GetMemberInfos())
			{
				if (memberInfo is FieldInfo || memberInfo is PropertyInfo)
				{
					XmlAttributes attributes = this.GetAttributes(memberInfo);
					if (!attributes.XmlIgnore)
					{
						FieldModel fieldModel = model.GetFieldModel(memberInfo);
						if (fieldModel != null)
						{
							try
							{
								MemberMapping memberMapping = this.ImportFieldMapping(model, fieldModel, attributes, mapping.Namespace, limiter);
								if (memberMapping != null)
								{
									if (mapping.BaseMapping == null || !mapping.BaseMapping.Declares(memberMapping, mapping.TypeName))
									{
										flag |= memberMapping.IsSequence;
										XmlReflectionImporter.AddUniqueAccessor(memberMapping, mapping.LocalElements, mapping.LocalAttributes, flag);
										if (memberMapping.Text != null)
										{
											if (!memberMapping.Text.Mapping.TypeDesc.CanBeTextValue && memberMapping.Text.Mapping.IsList)
											{
												throw new InvalidOperationException(SR.Format(SR.XmlIllegalTypedTextAttribute, typeName, memberMapping.Text.Name, memberMapping.Text.Mapping.TypeDesc.FullName));
											}
											if (textAccessor != null)
											{
												throw new InvalidOperationException(SR.Format(SR.XmlIllegalMultipleText, model.Type.FullName));
											}
											textAccessor = memberMapping.Text;
										}
										if (memberMapping.Xmlns != null)
										{
											if (mapping.XmlnsMember != null)
											{
												throw new InvalidOperationException(SR.Format(SR.XmlMultipleXmlns, model.Type.FullName));
											}
											mapping.XmlnsMember = memberMapping;
										}
										if (memberMapping.Elements != null && memberMapping.Elements.Length != 0)
										{
											hasElements = true;
										}
										arrayList.Add(memberMapping);
									}
								}
							}
							catch (Exception ex)
							{
								if (ex is OutOfMemoryException)
								{
									throw;
								}
								throw this.CreateMemberReflectionException(fieldModel, ex);
							}
						}
					}
				}
			}
			mapping.SetContentModel(textAccessor, hasElements);
			if (flag)
			{
				Hashtable hashtable = new Hashtable();
				for (int j = 0; j < arrayList.Count; j++)
				{
					MemberMapping memberMapping2 = (MemberMapping)arrayList[j];
					if (memberMapping2.IsParticle)
					{
						if (!memberMapping2.IsSequence)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlSequenceInconsistent, "Order", memberMapping2.Name));
						}
						if (hashtable[memberMapping2.SequenceId] != null)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlSequenceUnique, memberMapping2.SequenceId.ToString(CultureInfo.InvariantCulture), "Order", memberMapping2.Name));
						}
						hashtable[memberMapping2.SequenceId] = memberMapping2;
					}
				}
				arrayList.Sort(new MemberMappingComparer());
			}
			mapping.Members = (MemberMapping[])arrayList.ToArray(typeof(MemberMapping));
			if (mapping.BaseMapping == null)
			{
				mapping.BaseMapping = this.GetRootMapping();
			}
			if (mapping.XmlnsMember != null && mapping.BaseMapping.HasXmlnsMember)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlMultipleXmlns, model.Type.FullName));
			}
			this.IncludeTypes(model.Type, limiter);
			this._typeScope.AddTypeMapping(mapping);
			if (openModel)
			{
				mapping.IsOpenModel = true;
			}
			return true;
		}

		// Token: 0x06003FB5 RID: 16309 RVA: 0x001A8F3C File Offset: 0x001A7B3C
		private static bool IsAnonymousType(XmlAttributes a, string contextNs)
		{
			if (a.XmlType != null && a.XmlType.AnonymousType)
			{
				string @namespace = a.XmlType.Namespace;
				return string.IsNullOrEmpty(@namespace) || @namespace == contextNs;
			}
			return false;
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x001A8F80 File Offset: 0x001A7B80
		internal string XsdTypeName(Type type)
		{
			if (type == typeof(object))
			{
				return "anyType";
			}
			TypeDesc typeDesc = this._typeScope.GetTypeDesc(type);
			if (typeDesc.IsPrimitive && typeDesc.DataType != null && typeDesc.DataType.Name != null && typeDesc.DataType.Name.Length > 0)
			{
				return typeDesc.DataType.Name;
			}
			return this.XsdTypeName(type, this.GetAttributes(type, false), typeDesc.Name);
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x001A9004 File Offset: 0x001A7C04
		internal string XsdTypeName(Type type, XmlAttributes a, string name)
		{
			string text = name;
			if (a.XmlType != null && a.XmlType.TypeName.Length > 0)
			{
				text = a.XmlType.TypeName;
			}
			if (type.IsGenericType && text.Contains('{'))
			{
				Type genericTypeDefinition = type.GetGenericTypeDefinition();
				Type[] genericArguments = genericTypeDefinition.GetGenericArguments();
				Type[] genericArguments2 = type.GetGenericArguments();
				for (int i = 0; i < genericArguments.Length; i++)
				{
					string str = "{";
					Type type2 = genericArguments[i];
					string text2 = str + ((type2 != null) ? type2.ToString() : null) + "}";
					if (text.Contains(text2))
					{
						text = text.Replace(text2, this.XsdTypeName(genericArguments2[i]));
						if (!text.Contains('{'))
						{
							break;
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x001A90BC File Offset: 0x001A7CBC
		private static int CountAtLevel(XmlArrayItemAttributes attributes, int level)
		{
			int num = 0;
			for (int i = 0; i < attributes.Count; i++)
			{
				if (attributes[i].NestingLevel == level)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06003FB9 RID: 16313 RVA: 0x001A90F0 File Offset: 0x001A7CF0
		private void SetArrayMappingType(ArrayMapping mapping, string defaultNs, Type type)
		{
			XmlAttributes attributes = this.GetAttributes(type, false);
			bool flag = XmlReflectionImporter.IsAnonymousType(attributes, defaultNs);
			if (flag)
			{
				mapping.TypeName = null;
				mapping.Namespace = defaultNs;
				return;
			}
			ElementAccessor elementAccessor = null;
			TypeMapping typeMapping;
			if (mapping.Elements.Length == 1)
			{
				elementAccessor = mapping.Elements[0];
				typeMapping = elementAccessor.Mapping;
			}
			else
			{
				typeMapping = null;
			}
			bool flag2 = true;
			string text;
			string text2;
			if (attributes.XmlType != null)
			{
				text = attributes.XmlType.Namespace;
				text2 = this.XsdTypeName(type, attributes, attributes.XmlType.TypeName);
				text2 = XmlConvert.EncodeLocalName(text2);
				flag2 = (text2 == null);
			}
			else if (typeMapping is EnumMapping)
			{
				text = typeMapping.Namespace;
				text2 = typeMapping.DefaultElementName;
			}
			else if (typeMapping is PrimitiveMapping)
			{
				text = defaultNs;
				text2 = typeMapping.TypeDesc.DataType.Name;
			}
			else if (typeMapping is StructMapping && typeMapping.TypeDesc.IsRoot)
			{
				text = defaultNs;
				text2 = "anyType";
			}
			else if (typeMapping != null)
			{
				text = ((typeMapping.Namespace == "http://www.w3.org/2001/XMLSchema") ? defaultNs : typeMapping.Namespace);
				text2 = typeMapping.DefaultElementName;
			}
			else
			{
				text = defaultNs;
				string str = "Choice";
				int choiceNum = this._choiceNum;
				this._choiceNum = choiceNum + 1;
				text2 = str + choiceNum.ToString();
			}
			if (text2 == null)
			{
				text2 = "Any";
			}
			if (elementAccessor != null)
			{
				text = elementAccessor.Namespace;
			}
			if (text == null)
			{
				text = defaultNs;
			}
			string text3;
			text2 = (text3 = (flag2 ? ("ArrayOf" + CodeIdentifier.MakePascal(text2)) : text2));
			int num = 1;
			TypeMapping typeMapping2 = (TypeMapping)this._types[text3, text];
			while (typeMapping2 != null)
			{
				if (typeMapping2 is ArrayMapping)
				{
					ArrayMapping arrayMapping = (ArrayMapping)typeMapping2;
					if (AccessorMapping.ElementsMatch(arrayMapping.Elements, mapping.Elements))
					{
						break;
					}
				}
				text3 = text2 + num.ToString(CultureInfo.InvariantCulture);
				typeMapping2 = (TypeMapping)this._types[text3, text];
				num++;
			}
			mapping.TypeName = text3;
			mapping.Namespace = text;
		}

		// Token: 0x06003FBA RID: 16314 RVA: 0x001A92EC File Offset: 0x001A7EEC
		private ArrayMapping ImportArrayLikeMapping(ArrayModel model, string ns, RecursionLimiter limiter)
		{
			ArrayMapping arrayMapping = new ArrayMapping();
			arrayMapping.TypeDesc = model.TypeDesc;
			if (this._savedArrayItemAttributes == null)
			{
				this._savedArrayItemAttributes = new XmlArrayItemAttributes();
			}
			if (XmlReflectionImporter.CountAtLevel(this._savedArrayItemAttributes, this._arrayNestingLevel) == 0)
			{
				this._savedArrayItemAttributes.Add(XmlReflectionImporter.CreateArrayItemAttribute(this._typeScope.GetTypeDesc(model.Element.Type), this._arrayNestingLevel));
			}
			this.CreateArrayElementsFromAttributes(arrayMapping, this._savedArrayItemAttributes, model.Element.Type, (this._savedArrayNamespace == null) ? ns : this._savedArrayNamespace, limiter);
			this.SetArrayMappingType(arrayMapping, ns, model.Type);
			for (int i = 0; i < arrayMapping.Elements.Length; i++)
			{
				arrayMapping.Elements[i] = this.ReconcileLocalAccessor(arrayMapping.Elements[i], arrayMapping.Namespace);
			}
			this.IncludeTypes(model.Type);
			ArrayMapping arrayMapping2 = (ArrayMapping)this._types[arrayMapping.TypeName, arrayMapping.Namespace];
			if (arrayMapping2 != null)
			{
				ArrayMapping next = arrayMapping2;
				while (arrayMapping2 != null)
				{
					if (arrayMapping2.TypeDesc == model.TypeDesc)
					{
						return arrayMapping2;
					}
					arrayMapping2 = arrayMapping2.Next;
				}
				arrayMapping.Next = next;
				if (!arrayMapping.IsAnonymousType)
				{
					this._types[arrayMapping.TypeName, arrayMapping.Namespace] = arrayMapping;
				}
				else
				{
					this._anonymous[model.Type] = arrayMapping;
				}
				return arrayMapping;
			}
			this._typeScope.AddTypeMapping(arrayMapping);
			if (!arrayMapping.IsAnonymousType)
			{
				this._types.Add(arrayMapping.TypeName, arrayMapping.Namespace, arrayMapping);
			}
			else
			{
				this._anonymous[model.Type] = arrayMapping;
			}
			return arrayMapping;
		}

		// Token: 0x06003FBB RID: 16315 RVA: 0x001A9490 File Offset: 0x001A8090
		private void CheckContext(TypeDesc typeDesc, XmlReflectionImporter.ImportContext context)
		{
			switch (context)
			{
			case XmlReflectionImporter.ImportContext.Text:
				if (typeDesc.CanBeTextValue || typeDesc.IsEnum || typeDesc.IsPrimitive)
				{
					return;
				}
				break;
			case XmlReflectionImporter.ImportContext.Attribute:
				if (typeDesc.CanBeAttributeValue)
				{
					return;
				}
				break;
			case XmlReflectionImporter.ImportContext.Element:
				if (typeDesc.CanBeElementValue)
				{
					return;
				}
				break;
			default:
				throw new ArgumentException(SR.XmlInternalError, "context");
			}
			throw XmlReflectionImporter.UnsupportedException(typeDesc, context);
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x001A94F4 File Offset: 0x001A80F4
		private PrimitiveMapping ImportPrimitiveMapping(PrimitiveModel model, XmlReflectionImporter.ImportContext context, string dataType, bool repeats)
		{
			PrimitiveMapping primitiveMapping = new PrimitiveMapping();
			if (dataType.Length > 0)
			{
				primitiveMapping.TypeDesc = this._typeScope.GetTypeDesc(dataType, "http://www.w3.org/2001/XMLSchema");
				if (primitiveMapping.TypeDesc == null)
				{
					primitiveMapping.TypeDesc = this._typeScope.GetTypeDesc(dataType, "http://microsoft.com/wsdl/types/");
					if (primitiveMapping.TypeDesc == null)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlUdeclaredXsdType, dataType));
					}
				}
			}
			else
			{
				primitiveMapping.TypeDesc = model.TypeDesc;
			}
			primitiveMapping.TypeName = primitiveMapping.TypeDesc.DataType.Name;
			primitiveMapping.Namespace = (primitiveMapping.TypeDesc.IsXsdType ? "http://www.w3.org/2001/XMLSchema" : "http://microsoft.com/wsdl/types/");
			primitiveMapping.IsList = repeats;
			this.CheckContext(primitiveMapping.TypeDesc, context);
			return primitiveMapping;
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x001A95B8 File Offset: 0x001A81B8
		private EnumMapping ImportEnumMapping(EnumModel model, string ns, bool repeats)
		{
			XmlAttributes attributes = this.GetAttributes(model.Type, false);
			string text = ns;
			if (attributes.XmlType != null && attributes.XmlType.Namespace != null)
			{
				text = attributes.XmlType.Namespace;
			}
			string text2 = XmlReflectionImporter.IsAnonymousType(attributes, ns) ? null : this.XsdTypeName(model.Type, attributes, model.TypeDesc.Name);
			text2 = XmlConvert.EncodeLocalName(text2);
			EnumMapping enumMapping = (EnumMapping)this.GetTypeMapping(text2, text, model.TypeDesc, this._types, model.Type);
			if (enumMapping == null)
			{
				enumMapping = new EnumMapping();
				enumMapping.TypeDesc = model.TypeDesc;
				enumMapping.TypeName = text2;
				enumMapping.Namespace = text;
				enumMapping.IsFlags = model.Type.IsDefined(typeof(FlagsAttribute), false);
				if (enumMapping.IsFlags && repeats)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlIllegalAttributeFlagsArray, model.TypeDesc.FullName));
				}
				enumMapping.IsList = repeats;
				enumMapping.IncludeInSchema = (attributes.XmlType == null || attributes.XmlType.IncludeInSchema);
				if (!enumMapping.IsAnonymousType)
				{
					this._types.Add(text2, text, enumMapping);
				}
				else
				{
					this._anonymous[model.Type] = enumMapping;
				}
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < model.Constants.Length; i++)
				{
					ConstantMapping constantMapping = this.ImportConstantMapping(model.Constants[i]);
					if (constantMapping != null)
					{
						arrayList.Add(constantMapping);
					}
				}
				if (arrayList.Count == 0)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlNoSerializableMembers, model.TypeDesc.FullName));
				}
				enumMapping.Constants = (ConstantMapping[])arrayList.ToArray(typeof(ConstantMapping));
				this._typeScope.AddTypeMapping(enumMapping);
			}
			return enumMapping;
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x001A9780 File Offset: 0x001A8380
		private ConstantMapping ImportConstantMapping(ConstantModel model)
		{
			XmlAttributes attributes = this.GetAttributes(model.FieldInfo);
			if (attributes.XmlIgnore)
			{
				return null;
			}
			if ((attributes.XmlFlags & (XmlAttributeFlags)(-2)) != (XmlAttributeFlags)0)
			{
				throw new InvalidOperationException(SR.XmlInvalidConstantAttribute);
			}
			if (attributes.XmlEnum == null)
			{
				attributes.XmlEnum = new XmlEnumAttribute();
			}
			return new ConstantMapping
			{
				XmlName = ((attributes.XmlEnum.Name == null) ? model.Name : attributes.XmlEnum.Name),
				Name = model.Name,
				Value = model.Value
			};
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x001A9814 File Offset: 0x001A8414
		private MembersMapping ImportMembersMapping(XmlReflectionMember[] xmlReflectionMembers, string ns, bool hasWrapperElement, bool rpc, bool openModel, RecursionLimiter limiter)
		{
			MembersMapping membersMapping = new MembersMapping();
			membersMapping.TypeDesc = this._typeScope.GetTypeDesc(typeof(object[]));
			MemberMapping[] array = new MemberMapping[xmlReflectionMembers.Length];
			NameTable elements = new NameTable();
			NameTable attributes = new NameTable();
			TextAccessor textAccessor = null;
			bool flag = false;
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					MemberMapping memberMapping = this.ImportMemberMapping(xmlReflectionMembers[i], ns, xmlReflectionMembers, rpc, openModel, limiter);
					if (!hasWrapperElement && memberMapping.Attribute != null)
					{
						if (rpc)
						{
							throw new InvalidOperationException(SR.XmlRpcLitAttributeAttributes);
						}
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidAttributeType, "XmlAttribute"));
					}
					else
					{
						if (rpc && xmlReflectionMembers[i].IsReturnValue)
						{
							if (i > 0)
							{
								throw new InvalidOperationException(SR.XmlInvalidReturnPosition);
							}
							memberMapping.IsReturnValue = true;
						}
						array[i] = memberMapping;
						flag |= memberMapping.IsSequence;
						if (!xmlReflectionMembers[i].XmlAttributes.XmlIgnore)
						{
							XmlReflectionImporter.AddUniqueAccessor(memberMapping, elements, attributes, flag);
						}
						array[i] = memberMapping;
						if (memberMapping.Text != null)
						{
							if (textAccessor != null)
							{
								throw new InvalidOperationException(SR.XmlIllegalMultipleTextMembers);
							}
							textAccessor = memberMapping.Text;
						}
						if (memberMapping.Xmlns != null)
						{
							if (membersMapping.XmlnsMember != null)
							{
								throw new InvalidOperationException(SR.XmlMultipleXmlnsMembers);
							}
							membersMapping.XmlnsMember = memberMapping;
						}
					}
				}
				catch (Exception ex)
				{
					if (ex is OutOfMemoryException)
					{
						throw;
					}
					throw this.CreateReflectionException(xmlReflectionMembers[i].MemberName, ex);
				}
			}
			if (flag)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlSequenceMembers, "Order"));
			}
			membersMapping.Members = array;
			membersMapping.HasWrapperElement = hasWrapperElement;
			return membersMapping;
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x001A99B4 File Offset: 0x001A85B4
		private MemberMapping ImportMemberMapping(XmlReflectionMember xmlReflectionMember, string ns, XmlReflectionMember[] xmlReflectionMembers, bool rpc, bool openModel, RecursionLimiter limiter)
		{
			XmlSchemaForm form = rpc ? XmlSchemaForm.Unqualified : XmlSchemaForm.Qualified;
			XmlAttributes xmlAttributes = xmlReflectionMember.XmlAttributes;
			TypeDesc typeDesc = this._typeScope.GetTypeDesc(xmlReflectionMember.MemberType);
			if (xmlAttributes.XmlFlags == (XmlAttributeFlags)0)
			{
				if (typeDesc.IsArrayLike)
				{
					XmlArrayAttribute xmlArrayAttribute = XmlReflectionImporter.CreateArrayAttribute(typeDesc);
					xmlArrayAttribute.ElementName = xmlReflectionMember.MemberName;
					xmlArrayAttribute.Namespace = (rpc ? null : ns);
					xmlArrayAttribute.Form = form;
					xmlAttributes.XmlArray = xmlArrayAttribute;
				}
				else
				{
					XmlElementAttribute xmlElementAttribute = XmlReflectionImporter.CreateElementAttribute(typeDesc);
					if (typeDesc.IsStructLike)
					{
						XmlAttributes xmlAttributes2 = new XmlAttributes(xmlReflectionMember.MemberType);
						if (xmlAttributes2.XmlRoot != null)
						{
							if (xmlAttributes2.XmlRoot.ElementName.Length > 0)
							{
								xmlElementAttribute.ElementName = xmlAttributes2.XmlRoot.ElementName;
							}
							if (rpc)
							{
								xmlElementAttribute.Namespace = null;
								if (xmlAttributes2.XmlRoot.GetIsNullableSpecified())
								{
									xmlElementAttribute.IsNullable = xmlAttributes2.XmlRoot.IsNullable;
								}
							}
							else
							{
								xmlElementAttribute.Namespace = xmlAttributes2.XmlRoot.Namespace;
								xmlElementAttribute.IsNullable = xmlAttributes2.XmlRoot.IsNullable;
							}
						}
					}
					if (xmlElementAttribute.ElementName.Length == 0)
					{
						xmlElementAttribute.ElementName = xmlReflectionMember.MemberName;
					}
					if (xmlElementAttribute.Namespace == null && !rpc)
					{
						xmlElementAttribute.Namespace = ns;
					}
					xmlElementAttribute.Form = form;
					xmlAttributes.XmlElements.Add(xmlElementAttribute);
				}
			}
			else if (xmlAttributes.XmlRoot != null)
			{
				XmlReflectionImporter.CheckNullable(xmlAttributes.XmlRoot.IsNullable, typeDesc, null);
			}
			MemberMapping memberMapping = new MemberMapping();
			memberMapping.Name = xmlReflectionMember.MemberName;
			bool checkSpecified = XmlReflectionImporter.FindSpecifiedMember(xmlReflectionMember.MemberName, xmlReflectionMembers) != null;
			FieldModel fieldModel = new FieldModel(xmlReflectionMember.MemberName, xmlReflectionMember.MemberType, this._typeScope.GetTypeDesc(xmlReflectionMember.MemberType), checkSpecified, false);
			memberMapping.CheckShouldPersist = fieldModel.CheckShouldPersist;
			memberMapping.CheckSpecified = fieldModel.CheckSpecified;
			memberMapping.ReadOnly = fieldModel.ReadOnly;
			Type choiceIdentifierType = null;
			if (xmlAttributes.XmlChoiceIdentifier != null)
			{
				choiceIdentifierType = this.GetChoiceIdentifierType(xmlAttributes.XmlChoiceIdentifier, xmlReflectionMembers, typeDesc.IsArrayLike, fieldModel.Name);
			}
			this.ImportAccessorMapping(memberMapping, fieldModel, xmlAttributes, ns, choiceIdentifierType, rpc, openModel, limiter);
			if (xmlReflectionMember.OverrideIsNullable && memberMapping.Elements.Length != 0)
			{
				memberMapping.Elements[0].IsNullable = false;
			}
			return memberMapping;
		}

		// Token: 0x06003FC1 RID: 16321 RVA: 0x001A9C04 File Offset: 0x001A8804
		internal static XmlReflectionMember FindSpecifiedMember(string memberName, XmlReflectionMember[] reflectionMembers)
		{
			for (int i = 0; i < reflectionMembers.Length; i++)
			{
				if (string.Equals(reflectionMembers[i].MemberName, memberName + "Specified", StringComparison.Ordinal))
				{
					return reflectionMembers[i];
				}
			}
			return null;
		}

		// Token: 0x06003FC2 RID: 16322 RVA: 0x001A9C40 File Offset: 0x001A8840
		private MemberMapping ImportFieldMapping(StructModel parent, FieldModel model, XmlAttributes a, string ns, RecursionLimiter limiter)
		{
			MemberMapping memberMapping = new MemberMapping();
			memberMapping.Name = model.Name;
			memberMapping.CheckShouldPersist = model.CheckShouldPersist;
			memberMapping.CheckSpecified = model.CheckSpecified;
			memberMapping.MemberInfo = model.MemberInfo;
			memberMapping.CheckSpecifiedMemberInfo = model.CheckSpecifiedMemberInfo;
			memberMapping.CheckShouldPersistMethodInfo = model.CheckShouldPersistMethodInfo;
			memberMapping.ReadOnly = model.ReadOnly;
			Type choiceIdentifierType = null;
			if (a.XmlChoiceIdentifier != null)
			{
				choiceIdentifierType = this.GetChoiceIdentifierType(a.XmlChoiceIdentifier, parent, model.FieldTypeDesc.IsArrayLike, model.Name);
			}
			this.ImportAccessorMapping(memberMapping, model, a, ns, choiceIdentifierType, false, false, limiter);
			return memberMapping;
		}

		// Token: 0x06003FC3 RID: 16323 RVA: 0x001A9CE4 File Offset: 0x001A88E4
		private Type CheckChoiceIdentifierType(Type type, bool isArrayLike, string identifierName, string memberName)
		{
			if (type.IsArray)
			{
				if (!isArrayLike)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlChoiceIdentifierType, identifierName, memberName, type.GetElementType().FullName));
				}
				type = type.GetElementType();
			}
			else if (isArrayLike)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlChoiceIdentifierArrayType, identifierName, memberName, type.FullName));
			}
			if (!type.IsEnum)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlChoiceIdentifierTypeEnum, identifierName));
			}
			return type;
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x001A9D5C File Offset: 0x001A895C
		private Type GetChoiceIdentifierType(XmlChoiceIdentifierAttribute choice, XmlReflectionMember[] xmlReflectionMembers, bool isArrayLike, string accessorName)
		{
			for (int i = 0; i < xmlReflectionMembers.Length; i++)
			{
				if (choice.MemberName == xmlReflectionMembers[i].MemberName)
				{
					return this.CheckChoiceIdentifierType(xmlReflectionMembers[i].MemberType, isArrayLike, choice.MemberName, accessorName);
				}
			}
			throw new InvalidOperationException(SR.Format(SR.XmlChoiceIdentiferMemberMissing, choice.MemberName, accessorName));
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x001A9DBC File Offset: 0x001A89BC
		private Type GetChoiceIdentifierType(XmlChoiceIdentifierAttribute choice, StructModel structModel, bool isArrayLike, string accessorName)
		{
			MemberInfo[] array = structModel.Type.GetMember(choice.MemberName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
			if (array == null || array.Length == 0)
			{
				PropertyInfo property = structModel.Type.GetProperty(choice.MemberName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
				if (property == null)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlChoiceIdentiferMemberMissing, choice.MemberName, accessorName));
				}
				array = new MemberInfo[]
				{
					property
				};
			}
			else if (array.Length > 1)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlChoiceIdentiferAmbiguous, choice.MemberName));
			}
			FieldModel fieldModel = structModel.GetFieldModel(array[0]);
			if (fieldModel == null)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlChoiceIdentiferMemberMissing, choice.MemberName, accessorName));
			}
			choice.SetMemberInfo(fieldModel.MemberInfo);
			Type fieldType = fieldModel.FieldType;
			return this.CheckChoiceIdentifierType(fieldType, isArrayLike, choice.MemberName, accessorName);
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x001A9E8C File Offset: 0x001A8A8C
		private void CreateArrayElementsFromAttributes(ArrayMapping arrayMapping, XmlArrayItemAttributes attributes, Type arrayElementType, string arrayElementNs, RecursionLimiter limiter)
		{
			NameTable nameTable = new NameTable();
			int num = 0;
			while (attributes != null && num < attributes.Count)
			{
				XmlArrayItemAttribute xmlArrayItemAttribute = attributes[num];
				if (xmlArrayItemAttribute.NestingLevel == this._arrayNestingLevel)
				{
					Type type = (xmlArrayItemAttribute.Type != null) ? xmlArrayItemAttribute.Type : arrayElementType;
					TypeDesc typeDesc = this._typeScope.GetTypeDesc(type);
					ElementAccessor elementAccessor = new ElementAccessor();
					elementAccessor.Namespace = ((xmlArrayItemAttribute.Namespace == null) ? arrayElementNs : xmlArrayItemAttribute.Namespace);
					elementAccessor.Mapping = this.ImportTypeMapping(this._modelScope.GetTypeModel(type), elementAccessor.Namespace, XmlReflectionImporter.ImportContext.Element, xmlArrayItemAttribute.DataType, null, limiter);
					elementAccessor.Name = ((xmlArrayItemAttribute.ElementName.Length == 0) ? elementAccessor.Mapping.DefaultElementName : XmlConvert.EncodeLocalName(xmlArrayItemAttribute.ElementName));
					elementAccessor.IsNullable = (xmlArrayItemAttribute.GetIsNullableSpecified() ? xmlArrayItemAttribute.IsNullable : (typeDesc.IsNullable || typeDesc.IsOptionalValue));
					elementAccessor.Form = ((xmlArrayItemAttribute.Form == XmlSchemaForm.None) ? XmlSchemaForm.Qualified : xmlArrayItemAttribute.Form);
					XmlReflectionImporter.CheckForm(elementAccessor.Form, arrayElementNs != elementAccessor.Namespace);
					XmlReflectionImporter.CheckNullable(elementAccessor.IsNullable, typeDesc, elementAccessor.Mapping);
					XmlReflectionImporter.AddUniqueAccessor(nameTable, elementAccessor);
				}
				num++;
			}
			arrayMapping.Elements = (ElementAccessor[])nameTable.ToArray(typeof(ElementAccessor));
		}

		// Token: 0x06003FC7 RID: 16327 RVA: 0x001AA004 File Offset: 0x001A8C04
		private void ImportAccessorMapping(MemberMapping accessor, FieldModel model, XmlAttributes a, string ns, Type choiceIdentifierType, bool rpc, bool openModel, RecursionLimiter limiter)
		{
			XmlSchemaForm xmlSchemaForm = XmlSchemaForm.Qualified;
			int arrayNestingLevel = this._arrayNestingLevel;
			int num = -1;
			XmlArrayItemAttributes savedArrayItemAttributes = this._savedArrayItemAttributes;
			string savedArrayNamespace = this._savedArrayNamespace;
			this._arrayNestingLevel = 0;
			this._savedArrayItemAttributes = null;
			this._savedArrayNamespace = null;
			Type fieldType = model.FieldType;
			string name = model.Name;
			ArrayList arrayList = new ArrayList();
			NameTable nameTable = new NameTable();
			accessor.TypeDesc = this._typeScope.GetTypeDesc(fieldType);
			XmlAttributeFlags xmlFlags = a.XmlFlags;
			accessor.Ignore = a.XmlIgnore;
			if (rpc)
			{
				this.CheckTopLevelAttributes(a, name);
			}
			else
			{
				this.CheckAmbiguousChoice(a, fieldType, name);
			}
			XmlAttributeFlags xmlAttributeFlags = (XmlAttributeFlags)1300;
			XmlAttributeFlags xmlAttributeFlags2 = (XmlAttributeFlags)544;
			XmlAttributeFlags xmlAttributeFlags3 = (XmlAttributeFlags)10;
			if ((xmlFlags & xmlAttributeFlags3) != (XmlAttributeFlags)0 && fieldType == typeof(byte[]))
			{
				accessor.TypeDesc = this._typeScope.GetArrayTypeDesc(fieldType);
			}
			if (a.XmlChoiceIdentifier != null)
			{
				accessor.ChoiceIdentifier = new ChoiceIdentifierAccessor();
				accessor.ChoiceIdentifier.MemberName = a.XmlChoiceIdentifier.MemberName;
				accessor.ChoiceIdentifier.MemberInfo = a.XmlChoiceIdentifier.GetMemberInfo();
				accessor.ChoiceIdentifier.Mapping = this.ImportTypeMapping(this._modelScope.GetTypeModel(choiceIdentifierType), ns, XmlReflectionImporter.ImportContext.Element, string.Empty, null, limiter);
				this.CheckChoiceIdentifierMapping((EnumMapping)accessor.ChoiceIdentifier.Mapping);
			}
			if (accessor.TypeDesc.IsArrayLike)
			{
				Type arrayElementType = TypeScope.GetArrayElementType(fieldType, model.FieldTypeDesc.FullName + "." + model.Name);
				if ((xmlFlags & xmlAttributeFlags2) != (XmlAttributeFlags)0)
				{
					if ((xmlFlags & xmlAttributeFlags2) != xmlFlags)
					{
						throw new InvalidOperationException(SR.XmlIllegalAttributesArrayAttribute);
					}
					if (a.XmlAttribute != null && !accessor.TypeDesc.ArrayElementTypeDesc.IsPrimitive && !accessor.TypeDesc.ArrayElementTypeDesc.IsEnum)
					{
						if (accessor.TypeDesc.ArrayElementTypeDesc.Kind == TypeKind.Serializable)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlIllegalAttrOrTextInterface, name, accessor.TypeDesc.ArrayElementTypeDesc.FullName, typeof(IXmlSerializable).Name));
						}
						throw new InvalidOperationException(SR.Format(SR.XmlIllegalAttrOrText, name, accessor.TypeDesc.ArrayElementTypeDesc.FullName));
					}
					else
					{
						bool flag = a.XmlAttribute != null && (accessor.TypeDesc.ArrayElementTypeDesc.IsPrimitive || accessor.TypeDesc.ArrayElementTypeDesc.IsEnum);
						if (a.XmlAnyAttribute != null)
						{
							a.XmlAttribute = new XmlAttributeAttribute();
						}
						AttributeAccessor attributeAccessor = new AttributeAccessor();
						Type type = (a.XmlAttribute.Type == null) ? arrayElementType : a.XmlAttribute.Type;
						TypeDesc typeDesc = this._typeScope.GetTypeDesc(type);
						attributeAccessor.Name = Accessor.EscapeQName((a.XmlAttribute.AttributeName.Length == 0) ? name : a.XmlAttribute.AttributeName);
						attributeAccessor.Namespace = ((a.XmlAttribute.Namespace == null) ? ns : a.XmlAttribute.Namespace);
						attributeAccessor.Form = a.XmlAttribute.Form;
						if (attributeAccessor.Form == XmlSchemaForm.None && ns != attributeAccessor.Namespace)
						{
							attributeAccessor.Form = XmlSchemaForm.Qualified;
						}
						attributeAccessor.CheckSpecial();
						XmlReflectionImporter.CheckForm(attributeAccessor.Form, ns != attributeAccessor.Namespace);
						attributeAccessor.Mapping = this.ImportTypeMapping(this._modelScope.GetTypeModel(type), ns, XmlReflectionImporter.ImportContext.Attribute, a.XmlAttribute.DataType, null, flag, false, limiter);
						attributeAccessor.IsList = flag;
						attributeAccessor.Default = this.GetDefaultValue(model.FieldTypeDesc, model.FieldType, a);
						attributeAccessor.Any = (a.XmlAnyAttribute != null);
						if (attributeAccessor.Form == XmlSchemaForm.Qualified && attributeAccessor.Namespace != ns)
						{
							if (this._xsdAttributes == null)
							{
								this._xsdAttributes = new NameTable();
							}
							attributeAccessor = (AttributeAccessor)this.ReconcileAccessor(attributeAccessor, this._xsdAttributes);
						}
						accessor.Attribute = attributeAccessor;
					}
				}
				else if ((xmlFlags & xmlAttributeFlags) != (XmlAttributeFlags)0)
				{
					if ((xmlFlags & xmlAttributeFlags) != xmlFlags)
					{
						throw new InvalidOperationException(SR.XmlIllegalElementsArrayAttribute);
					}
					if (a.XmlText != null)
					{
						TextAccessor textAccessor = new TextAccessor();
						Type type2 = (a.XmlText.Type == null) ? arrayElementType : a.XmlText.Type;
						TypeDesc typeDesc2 = this._typeScope.GetTypeDesc(type2);
						textAccessor.Name = name;
						textAccessor.Mapping = this.ImportTypeMapping(this._modelScope.GetTypeModel(type2), ns, XmlReflectionImporter.ImportContext.Text, a.XmlText.DataType, null, true, false, limiter);
						if (!(textAccessor.Mapping is SpecialMapping) && typeDesc2 != this._typeScope.GetTypeDesc(typeof(string)))
						{
							throw new InvalidOperationException(SR.Format(SR.XmlIllegalArrayTextAttribute, name));
						}
						accessor.Text = textAccessor;
					}
					if (a.XmlText == null && a.XmlElements.Count == 0 && a.XmlAnyElements.Count == 0)
					{
						a.XmlElements.Add(XmlReflectionImporter.CreateElementAttribute(accessor.TypeDesc));
					}
					for (int i = 0; i < a.XmlElements.Count; i++)
					{
						XmlElementAttribute xmlElementAttribute = a.XmlElements[i];
						Type type3 = (xmlElementAttribute.Type == null) ? arrayElementType : xmlElementAttribute.Type;
						TypeDesc typeDesc3 = this._typeScope.GetTypeDesc(type3);
						TypeModel typeModel = this._modelScope.GetTypeModel(type3);
						ElementAccessor elementAccessor = new ElementAccessor();
						elementAccessor.Namespace = (rpc ? null : ((xmlElementAttribute.Namespace == null) ? ns : xmlElementAttribute.Namespace));
						elementAccessor.Mapping = this.ImportTypeMapping(typeModel, rpc ? ns : elementAccessor.Namespace, XmlReflectionImporter.ImportContext.Element, xmlElementAttribute.DataType, null, limiter);
						if (a.XmlElements.Count == 1)
						{
							elementAccessor.Name = XmlConvert.EncodeLocalName((xmlElementAttribute.ElementName.Length == 0) ? name : xmlElementAttribute.ElementName);
						}
						else
						{
							elementAccessor.Name = ((xmlElementAttribute.ElementName.Length == 0) ? elementAccessor.Mapping.DefaultElementName : XmlConvert.EncodeLocalName(xmlElementAttribute.ElementName));
						}
						elementAccessor.Default = this.GetDefaultValue(model.FieldTypeDesc, model.FieldType, a);
						if (xmlElementAttribute.GetIsNullableSpecified() && !xmlElementAttribute.IsNullable && typeModel.TypeDesc.IsOptionalValue)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlInvalidNotNullable, typeModel.TypeDesc.BaseTypeDesc.FullName, "XmlElement"));
						}
						elementAccessor.IsNullable = (xmlElementAttribute.GetIsNullableSpecified() ? xmlElementAttribute.IsNullable : typeModel.TypeDesc.IsOptionalValue);
						elementAccessor.Form = (rpc ? XmlSchemaForm.Unqualified : ((xmlElementAttribute.Form == XmlSchemaForm.None) ? xmlSchemaForm : xmlElementAttribute.Form));
						XmlReflectionImporter.CheckNullable(elementAccessor.IsNullable, typeDesc3, elementAccessor.Mapping);
						if (!rpc)
						{
							XmlReflectionImporter.CheckForm(elementAccessor.Form, ns != elementAccessor.Namespace);
							elementAccessor = this.ReconcileLocalAccessor(elementAccessor, ns);
						}
						if (xmlElementAttribute.Order != -1)
						{
							if (xmlElementAttribute.Order != num && num != -1)
							{
								throw new InvalidOperationException(SR.Format(SR.XmlSequenceMatch, "Order"));
							}
							num = xmlElementAttribute.Order;
						}
						XmlReflectionImporter.AddUniqueAccessor(nameTable, elementAccessor);
						arrayList.Add(elementAccessor);
					}
					NameTable nameTable2 = new NameTable();
					for (int j = 0; j < a.XmlAnyElements.Count; j++)
					{
						XmlAnyElementAttribute xmlAnyElementAttribute = a.XmlAnyElements[j];
						Type type4 = typeof(IXmlSerializable).IsAssignableFrom(arrayElementType) ? arrayElementType : (typeof(XmlNode).IsAssignableFrom(arrayElementType) ? arrayElementType : typeof(XmlElement));
						if (!arrayElementType.IsAssignableFrom(type4))
						{
							throw new InvalidOperationException(SR.Format(SR.XmlIllegalAnyElement, arrayElementType.FullName));
						}
						string name2 = (xmlAnyElementAttribute.Name.Length == 0) ? xmlAnyElementAttribute.Name : XmlConvert.EncodeLocalName(xmlAnyElementAttribute.Name);
						string text = xmlAnyElementAttribute.GetNamespaceSpecified() ? xmlAnyElementAttribute.Namespace : null;
						if (nameTable2[name2, text] == null)
						{
							nameTable2[name2, text] = xmlAnyElementAttribute;
							if (nameTable[name2, (text == null) ? ns : text] != null)
							{
								throw new InvalidOperationException(SR.Format(SR.XmlAnyElementDuplicate, name, xmlAnyElementAttribute.Name, (xmlAnyElementAttribute.Namespace == null) ? "null" : xmlAnyElementAttribute.Namespace));
							}
							ElementAccessor elementAccessor2 = new ElementAccessor();
							elementAccessor2.Name = name2;
							elementAccessor2.Namespace = ((text == null) ? ns : text);
							elementAccessor2.Any = true;
							elementAccessor2.AnyNamespaces = text;
							TypeDesc typeDesc4 = this._typeScope.GetTypeDesc(type4);
							TypeModel typeModel2 = this._modelScope.GetTypeModel(type4);
							if (elementAccessor2.Name.Length > 0)
							{
								typeModel2.TypeDesc.IsMixed = true;
							}
							elementAccessor2.Mapping = this.ImportTypeMapping(typeModel2, elementAccessor2.Namespace, XmlReflectionImporter.ImportContext.Element, string.Empty, null, limiter);
							elementAccessor2.Default = this.GetDefaultValue(model.FieldTypeDesc, model.FieldType, a);
							elementAccessor2.IsNullable = false;
							elementAccessor2.Form = xmlSchemaForm;
							XmlReflectionImporter.CheckNullable(elementAccessor2.IsNullable, typeDesc4, elementAccessor2.Mapping);
							if (!rpc)
							{
								XmlReflectionImporter.CheckForm(elementAccessor2.Form, ns != elementAccessor2.Namespace);
								elementAccessor2 = this.ReconcileLocalAccessor(elementAccessor2, ns);
							}
							nameTable.Add(elementAccessor2.Name, elementAccessor2.Namespace, elementAccessor2);
							arrayList.Add(elementAccessor2);
							if (xmlAnyElementAttribute.Order != -1)
							{
								if (xmlAnyElementAttribute.Order != num && num != -1)
								{
									throw new InvalidOperationException(SR.Format(SR.XmlSequenceMatch, "Order"));
								}
								num = xmlAnyElementAttribute.Order;
							}
						}
					}
				}
				else
				{
					if ((xmlFlags & xmlAttributeFlags3) != (XmlAttributeFlags)0 && (xmlFlags & xmlAttributeFlags3) != xmlFlags)
					{
						throw new InvalidOperationException(SR.XmlIllegalArrayArrayAttribute);
					}
					TypeDesc typeDesc5 = this._typeScope.GetTypeDesc(arrayElementType);
					if (a.XmlArray == null)
					{
						a.XmlArray = XmlReflectionImporter.CreateArrayAttribute(accessor.TypeDesc);
					}
					if (XmlReflectionImporter.CountAtLevel(a.XmlArrayItems, this._arrayNestingLevel) == 0)
					{
						a.XmlArrayItems.Add(XmlReflectionImporter.CreateArrayItemAttribute(typeDesc5, this._arrayNestingLevel));
					}
					ElementAccessor elementAccessor3 = new ElementAccessor();
					elementAccessor3.Name = XmlConvert.EncodeLocalName((a.XmlArray.ElementName.Length == 0) ? name : a.XmlArray.ElementName);
					elementAccessor3.Namespace = (rpc ? null : ((a.XmlArray.Namespace == null) ? ns : a.XmlArray.Namespace));
					this._savedArrayItemAttributes = a.XmlArrayItems;
					this._savedArrayNamespace = elementAccessor3.Namespace;
					ArrayMapping mapping = this.ImportArrayLikeMapping(this._modelScope.GetArrayModel(fieldType), ns, limiter);
					elementAccessor3.Mapping = mapping;
					elementAccessor3.IsNullable = a.XmlArray.IsNullable;
					elementAccessor3.Form = (rpc ? XmlSchemaForm.Unqualified : ((a.XmlArray.Form == XmlSchemaForm.None) ? xmlSchemaForm : a.XmlArray.Form));
					num = a.XmlArray.Order;
					XmlReflectionImporter.CheckNullable(elementAccessor3.IsNullable, accessor.TypeDesc, elementAccessor3.Mapping);
					if (!rpc)
					{
						XmlReflectionImporter.CheckForm(elementAccessor3.Form, ns != elementAccessor3.Namespace);
						elementAccessor3 = this.ReconcileLocalAccessor(elementAccessor3, ns);
					}
					this._savedArrayItemAttributes = null;
					this._savedArrayNamespace = null;
					XmlReflectionImporter.AddUniqueAccessor(nameTable, elementAccessor3);
					arrayList.Add(elementAccessor3);
				}
			}
			else if (!accessor.TypeDesc.IsVoid)
			{
				XmlAttributeFlags xmlAttributeFlags4 = (XmlAttributeFlags)3380;
				if ((xmlFlags & xmlAttributeFlags4) != xmlFlags)
				{
					throw new InvalidOperationException(SR.XmlIllegalAttribute);
				}
				if (accessor.TypeDesc.IsPrimitive || accessor.TypeDesc.IsEnum)
				{
					if (a.XmlAnyElements.Count > 0)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlIllegalAnyElement, accessor.TypeDesc.FullName));
					}
					if (a.XmlAttribute != null)
					{
						if (a.XmlElements.Count > 0)
						{
							throw new InvalidOperationException(SR.XmlIllegalAttribute);
						}
						if (a.XmlAttribute.Type != null)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlIllegalType, "XmlAttribute"));
						}
						AttributeAccessor attributeAccessor2 = new AttributeAccessor();
						attributeAccessor2.Name = Accessor.EscapeQName((a.XmlAttribute.AttributeName.Length == 0) ? name : a.XmlAttribute.AttributeName);
						attributeAccessor2.Namespace = ((a.XmlAttribute.Namespace == null) ? ns : a.XmlAttribute.Namespace);
						attributeAccessor2.Form = a.XmlAttribute.Form;
						if (attributeAccessor2.Form == XmlSchemaForm.None && ns != attributeAccessor2.Namespace)
						{
							attributeAccessor2.Form = XmlSchemaForm.Qualified;
						}
						attributeAccessor2.CheckSpecial();
						XmlReflectionImporter.CheckForm(attributeAccessor2.Form, ns != attributeAccessor2.Namespace);
						attributeAccessor2.Mapping = this.ImportTypeMapping(this._modelScope.GetTypeModel(fieldType), ns, XmlReflectionImporter.ImportContext.Attribute, a.XmlAttribute.DataType, null, limiter);
						attributeAccessor2.Default = this.GetDefaultValue(model.FieldTypeDesc, model.FieldType, a);
						attributeAccessor2.Any = (a.XmlAnyAttribute != null);
						if (attributeAccessor2.Form == XmlSchemaForm.Qualified && attributeAccessor2.Namespace != ns)
						{
							if (this._xsdAttributes == null)
							{
								this._xsdAttributes = new NameTable();
							}
							attributeAccessor2 = (AttributeAccessor)this.ReconcileAccessor(attributeAccessor2, this._xsdAttributes);
						}
						accessor.Attribute = attributeAccessor2;
					}
					else
					{
						if (a.XmlText != null)
						{
							if (a.XmlText.Type != null && a.XmlText.Type != fieldType)
							{
								throw new InvalidOperationException(SR.Format(SR.XmlIllegalType, "XmlText"));
							}
							accessor.Text = new TextAccessor
							{
								Name = name,
								Mapping = this.ImportTypeMapping(this._modelScope.GetTypeModel(fieldType), ns, XmlReflectionImporter.ImportContext.Text, a.XmlText.DataType, null, limiter)
							};
						}
						else if (a.XmlElements.Count == 0)
						{
							a.XmlElements.Add(XmlReflectionImporter.CreateElementAttribute(accessor.TypeDesc));
						}
						for (int k = 0; k < a.XmlElements.Count; k++)
						{
							XmlElementAttribute xmlElementAttribute2 = a.XmlElements[k];
							if (xmlElementAttribute2.Type != null && this._typeScope.GetTypeDesc(xmlElementAttribute2.Type) != accessor.TypeDesc)
							{
								throw new InvalidOperationException(SR.Format(SR.XmlIllegalType, "XmlElement"));
							}
							ElementAccessor elementAccessor4 = new ElementAccessor();
							elementAccessor4.Name = XmlConvert.EncodeLocalName((xmlElementAttribute2.ElementName.Length == 0) ? name : xmlElementAttribute2.ElementName);
							elementAccessor4.Namespace = (rpc ? null : ((xmlElementAttribute2.Namespace == null) ? ns : xmlElementAttribute2.Namespace));
							TypeModel typeModel3 = this._modelScope.GetTypeModel(fieldType);
							elementAccessor4.Mapping = this.ImportTypeMapping(typeModel3, rpc ? ns : elementAccessor4.Namespace, XmlReflectionImporter.ImportContext.Element, xmlElementAttribute2.DataType, null, limiter);
							if (elementAccessor4.Mapping.TypeDesc.Kind == TypeKind.Node)
							{
								elementAccessor4.Any = true;
							}
							elementAccessor4.Default = this.GetDefaultValue(model.FieldTypeDesc, model.FieldType, a);
							if (xmlElementAttribute2.GetIsNullableSpecified() && !xmlElementAttribute2.IsNullable && typeModel3.TypeDesc.IsOptionalValue)
							{
								throw new InvalidOperationException(SR.Format(SR.XmlInvalidNotNullable, typeModel3.TypeDesc.BaseTypeDesc.FullName, "XmlElement"));
							}
							elementAccessor4.IsNullable = (xmlElementAttribute2.GetIsNullableSpecified() ? xmlElementAttribute2.IsNullable : typeModel3.TypeDesc.IsOptionalValue);
							elementAccessor4.Form = (rpc ? XmlSchemaForm.Unqualified : ((xmlElementAttribute2.Form == XmlSchemaForm.None) ? xmlSchemaForm : xmlElementAttribute2.Form));
							XmlReflectionImporter.CheckNullable(elementAccessor4.IsNullable, accessor.TypeDesc, elementAccessor4.Mapping);
							if (!rpc)
							{
								XmlReflectionImporter.CheckForm(elementAccessor4.Form, ns != elementAccessor4.Namespace);
								elementAccessor4 = this.ReconcileLocalAccessor(elementAccessor4, ns);
							}
							if (xmlElementAttribute2.Order != -1)
							{
								if (xmlElementAttribute2.Order != num && num != -1)
								{
									throw new InvalidOperationException(SR.Format(SR.XmlSequenceMatch, "Order"));
								}
								num = xmlElementAttribute2.Order;
							}
							XmlReflectionImporter.AddUniqueAccessor(nameTable, elementAccessor4);
							arrayList.Add(elementAccessor4);
						}
					}
				}
				else if (a.Xmlns)
				{
					if (xmlFlags != XmlAttributeFlags.XmlnsDeclarations)
					{
						throw new InvalidOperationException(SR.XmlSoleXmlnsAttribute);
					}
					if (fieldType != typeof(XmlSerializerNamespaces))
					{
						throw new InvalidOperationException(SR.Format(SR.XmlXmlnsInvalidType, name, fieldType.FullName, typeof(XmlSerializerNamespaces).FullName));
					}
					accessor.Xmlns = new XmlnsAccessor();
					accessor.Ignore = true;
				}
				else if (a.XmlAttribute != null || a.XmlText != null)
				{
					if (accessor.TypeDesc.Kind == TypeKind.Serializable)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlIllegalAttrOrTextInterface, name, accessor.TypeDesc.FullName, typeof(IXmlSerializable).Name));
					}
					throw new InvalidOperationException(SR.Format(SR.XmlIllegalAttrOrText, name, accessor.TypeDesc));
				}
				else
				{
					if (a.XmlElements.Count == 0 && a.XmlAnyElements.Count == 0)
					{
						a.XmlElements.Add(XmlReflectionImporter.CreateElementAttribute(accessor.TypeDesc));
					}
					for (int l = 0; l < a.XmlElements.Count; l++)
					{
						XmlElementAttribute xmlElementAttribute3 = a.XmlElements[l];
						Type type5 = (xmlElementAttribute3.Type == null) ? fieldType : xmlElementAttribute3.Type;
						TypeDesc typeDesc6 = this._typeScope.GetTypeDesc(type5);
						ElementAccessor elementAccessor5 = new ElementAccessor();
						TypeModel typeModel4 = this._modelScope.GetTypeModel(type5);
						elementAccessor5.Namespace = (rpc ? null : ((xmlElementAttribute3.Namespace == null) ? ns : xmlElementAttribute3.Namespace));
						elementAccessor5.Mapping = this.ImportTypeMapping(typeModel4, rpc ? ns : elementAccessor5.Namespace, XmlReflectionImporter.ImportContext.Element, xmlElementAttribute3.DataType, null, false, openModel, limiter);
						if (a.XmlElements.Count == 1)
						{
							elementAccessor5.Name = XmlConvert.EncodeLocalName((xmlElementAttribute3.ElementName.Length == 0) ? name : xmlElementAttribute3.ElementName);
						}
						else
						{
							elementAccessor5.Name = ((xmlElementAttribute3.ElementName.Length == 0) ? elementAccessor5.Mapping.DefaultElementName : XmlConvert.EncodeLocalName(xmlElementAttribute3.ElementName));
						}
						elementAccessor5.Default = this.GetDefaultValue(model.FieldTypeDesc, model.FieldType, a);
						if (xmlElementAttribute3.GetIsNullableSpecified() && !xmlElementAttribute3.IsNullable && typeModel4.TypeDesc.IsOptionalValue)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlInvalidNotNullable, typeModel4.TypeDesc.BaseTypeDesc.FullName, "XmlElement"));
						}
						elementAccessor5.IsNullable = (xmlElementAttribute3.GetIsNullableSpecified() ? xmlElementAttribute3.IsNullable : typeModel4.TypeDesc.IsOptionalValue);
						elementAccessor5.Form = (rpc ? XmlSchemaForm.Unqualified : ((xmlElementAttribute3.Form == XmlSchemaForm.None) ? xmlSchemaForm : xmlElementAttribute3.Form));
						XmlReflectionImporter.CheckNullable(elementAccessor5.IsNullable, typeDesc6, elementAccessor5.Mapping);
						if (!rpc)
						{
							XmlReflectionImporter.CheckForm(elementAccessor5.Form, ns != elementAccessor5.Namespace);
							elementAccessor5 = this.ReconcileLocalAccessor(elementAccessor5, ns);
						}
						if (xmlElementAttribute3.Order != -1)
						{
							if (xmlElementAttribute3.Order != num && num != -1)
							{
								throw new InvalidOperationException(SR.Format(SR.XmlSequenceMatch, "Order"));
							}
							num = xmlElementAttribute3.Order;
						}
						XmlReflectionImporter.AddUniqueAccessor(nameTable, elementAccessor5);
						arrayList.Add(elementAccessor5);
					}
					NameTable nameTable3 = new NameTable();
					for (int m = 0; m < a.XmlAnyElements.Count; m++)
					{
						XmlAnyElementAttribute xmlAnyElementAttribute2 = a.XmlAnyElements[m];
						Type type6 = typeof(IXmlSerializable).IsAssignableFrom(fieldType) ? fieldType : (typeof(XmlNode).IsAssignableFrom(fieldType) ? fieldType : typeof(XmlElement));
						if (!fieldType.IsAssignableFrom(type6))
						{
							throw new InvalidOperationException(SR.Format(SR.XmlIllegalAnyElement, fieldType.FullName));
						}
						string name3 = (xmlAnyElementAttribute2.Name.Length == 0) ? xmlAnyElementAttribute2.Name : XmlConvert.EncodeLocalName(xmlAnyElementAttribute2.Name);
						string text2 = xmlAnyElementAttribute2.GetNamespaceSpecified() ? xmlAnyElementAttribute2.Namespace : null;
						if (nameTable3[name3, text2] == null)
						{
							nameTable3[name3, text2] = xmlAnyElementAttribute2;
							if (nameTable[name3, (text2 == null) ? ns : text2] != null)
							{
								throw new InvalidOperationException(SR.Format(SR.XmlAnyElementDuplicate, name, xmlAnyElementAttribute2.Name, (xmlAnyElementAttribute2.Namespace == null) ? "null" : xmlAnyElementAttribute2.Namespace));
							}
							ElementAccessor elementAccessor6 = new ElementAccessor();
							elementAccessor6.Name = name3;
							elementAccessor6.Namespace = ((text2 == null) ? ns : text2);
							elementAccessor6.Any = true;
							elementAccessor6.AnyNamespaces = text2;
							TypeDesc typeDesc7 = this._typeScope.GetTypeDesc(type6);
							TypeModel typeModel5 = this._modelScope.GetTypeModel(type6);
							if (elementAccessor6.Name.Length > 0)
							{
								typeModel5.TypeDesc.IsMixed = true;
							}
							elementAccessor6.Mapping = this.ImportTypeMapping(typeModel5, elementAccessor6.Namespace, XmlReflectionImporter.ImportContext.Element, string.Empty, null, false, openModel, limiter);
							elementAccessor6.Default = this.GetDefaultValue(model.FieldTypeDesc, model.FieldType, a);
							elementAccessor6.IsNullable = false;
							elementAccessor6.Form = xmlSchemaForm;
							XmlReflectionImporter.CheckNullable(elementAccessor6.IsNullable, typeDesc7, elementAccessor6.Mapping);
							if (!rpc)
							{
								XmlReflectionImporter.CheckForm(elementAccessor6.Form, ns != elementAccessor6.Namespace);
								elementAccessor6 = this.ReconcileLocalAccessor(elementAccessor6, ns);
							}
							if (xmlAnyElementAttribute2.Order != -1)
							{
								if (xmlAnyElementAttribute2.Order != num && num != -1)
								{
									throw new InvalidOperationException(SR.Format(SR.XmlSequenceMatch, "Order"));
								}
								num = xmlAnyElementAttribute2.Order;
							}
							nameTable.Add(elementAccessor6.Name, elementAccessor6.Namespace, elementAccessor6);
							arrayList.Add(elementAccessor6);
						}
					}
				}
			}
			accessor.Elements = (ElementAccessor[])arrayList.ToArray(typeof(ElementAccessor));
			accessor.SequenceId = num;
			if (rpc)
			{
				if (accessor.TypeDesc.IsArrayLike && accessor.Elements.Length != 0 && !(accessor.Elements[0].Mapping is ArrayMapping))
				{
					throw new InvalidOperationException(SR.Format(SR.XmlRpcLitArrayElement, accessor.Elements[0].Name));
				}
				if (accessor.Xmlns != null)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlRpcLitXmlns, accessor.Name));
				}
			}
			if (accessor.ChoiceIdentifier != null)
			{
				accessor.ChoiceIdentifier.MemberIds = new string[accessor.Elements.Length];
				int n = 0;
				while (n < accessor.Elements.Length)
				{
					bool flag2 = false;
					ElementAccessor elementAccessor7 = accessor.Elements[n];
					EnumMapping enumMapping = (EnumMapping)accessor.ChoiceIdentifier.Mapping;
					for (int num2 = 0; num2 < enumMapping.Constants.Length; num2++)
					{
						string xmlName = enumMapping.Constants[num2].XmlName;
						if (elementAccessor7.Any && elementAccessor7.Name.Length == 0)
						{
							string b = (elementAccessor7.AnyNamespaces == null) ? "##any" : elementAccessor7.AnyNamespaces;
							if (xmlName.Substring(0, xmlName.Length - 1) == b)
							{
								accessor.ChoiceIdentifier.MemberIds[n] = enumMapping.Constants[num2].Name;
								flag2 = true;
								break;
							}
						}
						else
						{
							int num3 = xmlName.LastIndexOf(':');
							string text3 = (num3 < 0) ? enumMapping.Namespace : xmlName.Substring(0, num3);
							string b2 = (num3 < 0) ? xmlName : xmlName.Substring(num3 + 1);
							if (elementAccessor7.Name == b2 && ((elementAccessor7.Form == XmlSchemaForm.Unqualified && string.IsNullOrEmpty(text3)) || elementAccessor7.Namespace == text3))
							{
								accessor.ChoiceIdentifier.MemberIds[n] = enumMapping.Constants[num2].Name;
								flag2 = true;
								break;
							}
						}
					}
					if (!flag2)
					{
						if (elementAccessor7.Any && elementAccessor7.Name.Length == 0)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlChoiceMissingAnyValue, accessor.ChoiceIdentifier.Mapping.TypeDesc.FullName));
						}
						string text4 = (elementAccessor7.Namespace != null && elementAccessor7.Namespace.Length > 0) ? (elementAccessor7.Namespace + ":" + elementAccessor7.Name) : elementAccessor7.Name;
						throw new InvalidOperationException(SR.Format(SR.XmlChoiceMissingValue, new object[]
						{
							accessor.ChoiceIdentifier.Mapping.TypeDesc.FullName,
							text4,
							elementAccessor7.Name,
							elementAccessor7.Namespace
						}));
					}
					else
					{
						n++;
					}
				}
			}
			this._arrayNestingLevel = arrayNestingLevel;
			this._savedArrayItemAttributes = savedArrayItemAttributes;
			this._savedArrayNamespace = savedArrayNamespace;
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x001AB974 File Offset: 0x001AA574
		private void CheckTopLevelAttributes(XmlAttributes a, string accessorName)
		{
			XmlAttributeFlags xmlFlags = a.XmlFlags;
			if ((xmlFlags & (XmlAttributeFlags)544) != (XmlAttributeFlags)0)
			{
				throw new InvalidOperationException(SR.XmlRpcLitAttributeAttributes);
			}
			if ((xmlFlags & (XmlAttributeFlags)1284) != (XmlAttributeFlags)0)
			{
				throw new InvalidOperationException(SR.XmlRpcLitAttributes);
			}
			if (a.XmlElements != null && a.XmlElements.Count > 0)
			{
				if (a.XmlElements.Count > 1)
				{
					throw new InvalidOperationException(SR.XmlRpcLitElements);
				}
				XmlElementAttribute xmlElementAttribute = a.XmlElements[0];
				if (xmlElementAttribute.Namespace != null)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlRpcLitElementNamespace, "Namespace", xmlElementAttribute.Namespace));
				}
				if (xmlElementAttribute.IsNullable)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlRpcLitElementNullable, "IsNullable", "true"));
				}
			}
			if (a.XmlArray != null && a.XmlArray.Namespace != null)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlRpcLitElementNamespace, "Namespace", a.XmlArray.Namespace));
			}
		}

		// Token: 0x06003FC9 RID: 16329 RVA: 0x001ABA68 File Offset: 0x001AA668
		private void CheckAmbiguousChoice(XmlAttributes a, Type accessorType, string accessorName)
		{
			Hashtable hashtable = new Hashtable();
			XmlElementAttributes xmlElements = a.XmlElements;
			if (xmlElements != null && xmlElements.Count >= 2 && a.XmlChoiceIdentifier == null)
			{
				for (int i = 0; i < xmlElements.Count; i++)
				{
					Type key = (xmlElements[i].Type == null) ? accessorType : xmlElements[i].Type;
					if (hashtable.Contains(key))
					{
						throw new InvalidOperationException(SR.Format(SR.XmlChoiceIdentiferMissing, typeof(XmlChoiceIdentifierAttribute).Name, accessorName));
					}
					hashtable.Add(key, false);
				}
			}
			if (hashtable.Contains(typeof(XmlElement)) && a.XmlAnyElements.Count > 0)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlChoiceIdentiferMissing, typeof(XmlChoiceIdentifierAttribute).Name, accessorName));
			}
			XmlArrayItemAttributes xmlArrayItems = a.XmlArrayItems;
			if (xmlArrayItems != null && xmlArrayItems.Count >= 2)
			{
				NameTable nameTable = new NameTable();
				for (int j = 0; j < xmlArrayItems.Count; j++)
				{
					Type type = (xmlArrayItems[j].Type == null) ? accessorType : xmlArrayItems[j].Type;
					string ns = xmlArrayItems[j].NestingLevel.ToString(CultureInfo.InvariantCulture);
					XmlArrayItemAttribute xmlArrayItemAttribute = (XmlArrayItemAttribute)nameTable[type.FullName, ns];
					if (xmlArrayItemAttribute != null)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlArrayItemAmbiguousTypes, new object[]
						{
							accessorName,
							xmlArrayItemAttribute.ElementName,
							xmlArrayItems[j].ElementName,
							typeof(XmlElementAttribute).Name,
							typeof(XmlChoiceIdentifierAttribute).Name,
							accessorName
						}));
					}
					nameTable[type.FullName, ns] = xmlArrayItems[j];
				}
			}
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x001ABC54 File Offset: 0x001AA854
		private void CheckChoiceIdentifierMapping(EnumMapping choiceMapping)
		{
			NameTable nameTable = new NameTable();
			for (int i = 0; i < choiceMapping.Constants.Length; i++)
			{
				string xmlName = choiceMapping.Constants[i].XmlName;
				int num = xmlName.LastIndexOf(':');
				string name = (num < 0) ? xmlName : xmlName.Substring(num + 1);
				string ns = (num < 0) ? "" : xmlName.Substring(0, num);
				if (nameTable[name, ns] != null)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlChoiceIdDuplicate, choiceMapping.TypeName, xmlName));
				}
				nameTable.Add(name, ns, choiceMapping.Constants[i]);
			}
		}

		// Token: 0x06003FCB RID: 16331 RVA: 0x001ABCF0 File Offset: 0x001AA8F0
		private object GetDefaultValue(TypeDesc fieldTypeDesc, Type t, XmlAttributes a)
		{
			if (a.XmlDefaultValue == null || a.XmlDefaultValue == DBNull.Value)
			{
				return null;
			}
			if (fieldTypeDesc.Kind != TypeKind.Primitive && fieldTypeDesc.Kind != TypeKind.Enum)
			{
				a.XmlDefaultValue = null;
				return a.XmlDefaultValue;
			}
			if (fieldTypeDesc.Kind != TypeKind.Enum)
			{
				return a.XmlDefaultValue;
			}
			string text = Enum.Format(t, a.XmlDefaultValue, "G").Replace(",", " ");
			string b = Enum.Format(t, a.XmlDefaultValue, "D");
			if (text == b)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlInvalidDefaultValue, text, a.XmlDefaultValue.GetType().FullName));
			}
			return text;
		}

		// Token: 0x06003FCC RID: 16332 RVA: 0x001ABDA4 File Offset: 0x001AA9A4
		private static XmlArrayItemAttribute CreateArrayItemAttribute(TypeDesc typeDesc, int nestingLevel)
		{
			return new XmlArrayItemAttribute
			{
				NestingLevel = nestingLevel
			};
		}

		// Token: 0x06003FCD RID: 16333 RVA: 0x001ABDC0 File Offset: 0x001AA9C0
		private static XmlArrayAttribute CreateArrayAttribute(TypeDesc typeDesc)
		{
			return new XmlArrayAttribute();
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x001ABDD4 File Offset: 0x001AA9D4
		private static XmlElementAttribute CreateElementAttribute(TypeDesc typeDesc)
		{
			return new XmlElementAttribute
			{
				IsNullable = typeDesc.IsOptionalValue
			};
		}

		// Token: 0x06003FCF RID: 16335 RVA: 0x001ABDF4 File Offset: 0x001AA9F4
		private static void AddUniqueAccessor(INameScope scope, Accessor accessor)
		{
			Accessor accessor2 = (Accessor)scope[accessor.Name, accessor.Namespace];
			if (accessor2 == null)
			{
				scope[accessor.Name, accessor.Namespace] = accessor;
				return;
			}
			if (accessor is ElementAccessor)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlDuplicateElementName, accessor2.Name, accessor2.Namespace));
			}
			throw new InvalidOperationException(SR.Format(SR.XmlDuplicateAttributeName, accessor2.Name, accessor2.Namespace));
		}

		// Token: 0x06003FD0 RID: 16336 RVA: 0x001ABE70 File Offset: 0x001AAA70
		private static void AddUniqueAccessor(MemberMapping member, INameScope elements, INameScope attributes, bool isSequence)
		{
			if (member.Attribute != null)
			{
				XmlReflectionImporter.AddUniqueAccessor(attributes, member.Attribute);
				return;
			}
			if (!isSequence && member.Elements != null && member.Elements.Length != 0)
			{
				for (int i = 0; i < member.Elements.Length; i++)
				{
					XmlReflectionImporter.AddUniqueAccessor(elements, member.Elements[i]);
				}
			}
		}

		// Token: 0x06003FD1 RID: 16337 RVA: 0x001ABEC7 File Offset: 0x001AAAC7
		private static void CheckForm(XmlSchemaForm form, bool isQualified)
		{
			if (isQualified && form == XmlSchemaForm.Unqualified)
			{
				throw new InvalidOperationException(SR.XmlInvalidFormUnqualified);
			}
		}

		// Token: 0x06003FD2 RID: 16338 RVA: 0x001ABEDB File Offset: 0x001AAADB
		private static void CheckNullable(bool isNullable, TypeDesc typeDesc, TypeMapping mapping)
		{
			if (mapping is NullableMapping)
			{
				return;
			}
			if (mapping is SerializableMapping)
			{
				return;
			}
			if (isNullable && !typeDesc.IsNullable)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlInvalidIsNullable, typeDesc.FullName));
			}
		}

		// Token: 0x06003FD3 RID: 16339 RVA: 0x001ABF10 File Offset: 0x001AAB10
		private static ElementAccessor CreateElementAccessor(TypeMapping mapping, string ns)
		{
			ElementAccessor elementAccessor = new ElementAccessor();
			bool flag = mapping.TypeDesc.Kind == TypeKind.Node;
			if (!flag && mapping is SerializableMapping)
			{
				flag = ((SerializableMapping)mapping).IsAny;
			}
			if (flag)
			{
				elementAccessor.Any = true;
			}
			else
			{
				elementAccessor.Name = mapping.DefaultElementName;
				elementAccessor.Namespace = ns;
			}
			elementAccessor.Mapping = mapping;
			return elementAccessor;
		}

		// Token: 0x06003FD4 RID: 16340 RVA: 0x001ABF74 File Offset: 0x001AAB74
		internal static XmlTypeMapping GetTopLevelMapping(Type type, string defaultNamespace)
		{
			defaultNamespace = (defaultNamespace ?? string.Empty);
			XmlAttributes xmlAttributes = new XmlAttributes(type);
			TypeDesc typeDesc = new TypeScope().GetTypeDesc(type);
			ElementAccessor elementAccessor = new ElementAccessor();
			if (typeDesc.Kind == TypeKind.Node)
			{
				elementAccessor.Any = true;
			}
			else
			{
				string @namespace = (xmlAttributes.XmlRoot == null) ? defaultNamespace : xmlAttributes.XmlRoot.Namespace;
				string text = string.Empty;
				if (xmlAttributes.XmlType != null)
				{
					text = xmlAttributes.XmlType.TypeName;
				}
				if (text.Length == 0)
				{
					text = type.Name;
				}
				elementAccessor.Name = XmlConvert.EncodeLocalName(text);
				elementAccessor.Namespace = @namespace;
			}
			XmlTypeMapping xmlTypeMapping = new XmlTypeMapping(null, elementAccessor);
			xmlTypeMapping.SetKeyInternal(XmlMapping.GenerateKey(type, xmlAttributes.XmlRoot, defaultNamespace));
			return xmlTypeMapping;
		}

		// Token: 0x04002288 RID: 8840
		private readonly TypeScope _typeScope;

		// Token: 0x04002289 RID: 8841
		private readonly XmlAttributeOverrides _attributeOverrides;

		// Token: 0x0400228A RID: 8842
		private readonly XmlAttributes _defaultAttributes = new XmlAttributes();

		// Token: 0x0400228B RID: 8843
		private readonly NameTable _types = new NameTable();

		// Token: 0x0400228C RID: 8844
		private readonly NameTable _nullables = new NameTable();

		// Token: 0x0400228D RID: 8845
		private readonly NameTable _elements = new NameTable();

		// Token: 0x0400228E RID: 8846
		private NameTable _xsdAttributes;

		// Token: 0x0400228F RID: 8847
		private Hashtable _specials;

		// Token: 0x04002290 RID: 8848
		private readonly Hashtable _anonymous = new Hashtable();

		// Token: 0x04002291 RID: 8849
		private NameTable _serializables;

		// Token: 0x04002292 RID: 8850
		private StructMapping _root;

		// Token: 0x04002293 RID: 8851
		private readonly string _defaultNs;

		// Token: 0x04002294 RID: 8852
		private readonly ModelScope _modelScope;

		// Token: 0x04002295 RID: 8853
		private int _arrayNestingLevel;

		// Token: 0x04002296 RID: 8854
		private XmlArrayItemAttributes _savedArrayItemAttributes;

		// Token: 0x04002297 RID: 8855
		private string _savedArrayNamespace;

		// Token: 0x04002298 RID: 8856
		private int _choiceNum = 1;

		// Token: 0x02000622 RID: 1570
		private enum ImportContext
		{
			// Token: 0x0400229A RID: 8858
			Text,
			// Token: 0x0400229B RID: 8859
			Attribute,
			// Token: 0x0400229C RID: 8860
			Element
		}
	}
}
