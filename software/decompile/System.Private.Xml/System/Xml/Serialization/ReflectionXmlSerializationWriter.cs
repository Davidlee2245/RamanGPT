using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x020005EF RID: 1519
	internal class ReflectionXmlSerializationWriter : XmlSerializationWriter
	{
		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06003D6A RID: 15722 RVA: 0x0019D03C File Offset: 0x0019BC3C
		internal static TypeDesc StringTypeDesc { get; } = new TypeScope().GetTypeDesc(typeof(string));

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06003D6B RID: 15723 RVA: 0x0019D043 File Offset: 0x0019BC43
		internal static TypeDesc QnameTypeDesc { get; } = new TypeScope().GetTypeDesc(typeof(XmlQualifiedName));

		// Token: 0x06003D6C RID: 15724 RVA: 0x0019D04C File Offset: 0x0019BC4C
		public ReflectionXmlSerializationWriter(XmlMapping xmlMapping, XmlWriter xmlWriter, XmlSerializerNamespaces namespaces, string encodingStyle, string id)
		{
			base.Init(xmlWriter, namespaces, encodingStyle, id, null);
			if (!xmlMapping.IsWriteable || !xmlMapping.GenerateSerializer)
			{
				throw new ArgumentException(SR.Format(SR.XmlInternalError, "xmlMapping"));
			}
			if (xmlMapping is XmlTypeMapping || xmlMapping is XmlMembersMapping)
			{
				this._mapping = xmlMapping;
				return;
			}
			throw new ArgumentException(SR.Format(SR.XmlInternalError, "xmlMapping"));
		}

		// Token: 0x06003D6D RID: 15725 RVA: 0x0019D0C0 File Offset: 0x0019BCC0
		protected override void InitCallbacks()
		{
			TypeScope scope = this._mapping.Scope;
			foreach (object obj in scope.TypeMappings)
			{
				TypeMapping typeMapping = (TypeMapping)obj;
				if (typeMapping.IsSoap && (typeMapping is StructMapping || typeMapping is EnumMapping) && !typeMapping.TypeDesc.IsRoot)
				{
					base.AddWriteCallback(typeMapping.TypeDesc.Type, typeMapping.TypeName, typeMapping.Namespace, this.CreateXmlSerializationWriteCallback(typeMapping, typeMapping.TypeName, typeMapping.Namespace, typeMapping.TypeDesc.IsNullable));
				}
			}
		}

		// Token: 0x06003D6E RID: 15726 RVA: 0x0019D180 File Offset: 0x0019BD80
		public void WriteObject(object o)
		{
			XmlMapping mapping = this._mapping;
			XmlTypeMapping xmlTypeMapping = mapping as XmlTypeMapping;
			if (xmlTypeMapping != null)
			{
				this.WriteObjectOfTypeElement(o, xmlTypeMapping);
				return;
			}
			XmlMembersMapping xmlMembersMapping = mapping as XmlMembersMapping;
			if (xmlMembersMapping != null)
			{
				this.GenerateMembersElement(o, xmlMembersMapping);
			}
		}

		// Token: 0x06003D6F RID: 15727 RVA: 0x0019D1B9 File Offset: 0x0019BDB9
		private void WriteObjectOfTypeElement(object o, XmlTypeMapping mapping)
		{
			this.GenerateTypeElement(o, mapping);
		}

		// Token: 0x06003D70 RID: 15728 RVA: 0x0019D1C4 File Offset: 0x0019BDC4
		private void GenerateTypeElement(object o, XmlTypeMapping xmlMapping)
		{
			ElementAccessor accessor = xmlMapping.Accessor;
			TypeMapping mapping = accessor.Mapping;
			base.WriteStartDocument();
			if (o != null)
			{
				if (!mapping.TypeDesc.IsValueType && !mapping.TypeDesc.Type.IsPrimitive)
				{
					base.TopLevelElement();
				}
				this.WriteMember(o, null, new ElementAccessor[]
				{
					accessor
				}, null, null, mapping.TypeDesc, !accessor.IsSoap);
				if (mapping.IsSoap)
				{
					base.WriteReferencedElements();
				}
				return;
			}
			string ns = (accessor.Form == XmlSchemaForm.Qualified) ? accessor.Namespace : string.Empty;
			if (!accessor.IsNullable)
			{
				base.WriteEmptyTag(accessor.Name, ns);
				return;
			}
			if (mapping.IsSoap)
			{
				base.WriteNullTagEncoded(accessor.Name, ns);
				return;
			}
			base.WriteNullTagLiteral(accessor.Name, ns);
		}

		// Token: 0x06003D71 RID: 15729 RVA: 0x0019D290 File Offset: 0x0019BE90
		private void WriteMember(object o, object choiceSource, ElementAccessor[] elements, TextAccessor text, ChoiceIdentifierAccessor choice, TypeDesc memberTypeDesc, bool writeAccessors)
		{
			if (memberTypeDesc.IsArrayLike && (elements.Length != 1 || !(elements[0].Mapping is ArrayMapping)))
			{
				this.WriteArray(o, choiceSource, elements, text, choice, memberTypeDesc);
				return;
			}
			this.WriteElements(o, choiceSource, elements, text, choice, writeAccessors, memberTypeDesc.IsNullable);
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x0019D2E4 File Offset: 0x0019BEE4
		private void WriteArray(object o, object choiceSource, ElementAccessor[] elements, TextAccessor text, ChoiceIdentifierAccessor choice, TypeDesc arrayTypeDesc)
		{
			if (elements.Length == 0 && text == null)
			{
				return;
			}
			if (arrayTypeDesc.IsNullable && o == null)
			{
				return;
			}
			if (choice != null && (choiceSource == null || ((Array)choiceSource).Length < ((Array)o).Length))
			{
				throw base.CreateInvalidChoiceIdentifierValueException(choice.Mapping.TypeDesc.FullName, choice.MemberName);
			}
			this.WriteArrayItems(elements, text, choice, arrayTypeDesc, o);
		}

		// Token: 0x06003D73 RID: 15731 RVA: 0x0019D354 File Offset: 0x0019BF54
		private void WriteArrayItems(ElementAccessor[] elements, TextAccessor text, ChoiceIdentifierAccessor choice, TypeDesc arrayTypeDesc, object o)
		{
			IList list = o as IList;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					object o2 = list[i];
					this.WriteElements(o2, null, elements, text, choice, true, true);
				}
				return;
			}
			IEnumerable enumerable = o as IEnumerable;
			IEnumerator enumerator = enumerable.GetEnumerator();
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					object o3 = enumerator.Current;
					this.WriteElements(o3, null, elements, text, choice, true, true);
				}
			}
		}

		// Token: 0x06003D74 RID: 15732 RVA: 0x0019D3CC File Offset: 0x0019BFCC
		private void WriteElements(object o, object enumSource, ElementAccessor[] elements, TextAccessor text, ChoiceIdentifierAccessor choice, bool writeAccessors, bool isNullable)
		{
			if (elements.Length == 0 && text == null)
			{
				return;
			}
			if (elements.Length == 1 && text == null)
			{
				this.WriteElement(o, elements[0], writeAccessors);
				return;
			}
			if (isNullable && choice == null && o == null)
			{
				return;
			}
			int num = 0;
			List<ElementAccessor> list = new List<ElementAccessor>();
			ElementAccessor elementAccessor = null;
			string text2 = (choice != null) ? choice.Mapping.TypeDesc.FullName : null;
			foreach (ElementAccessor elementAccessor2 in elements)
			{
				if (elementAccessor2.Any)
				{
					num++;
					if (elementAccessor2.Name != null && elementAccessor2.Name.Length > 0)
					{
						list.Add(elementAccessor2);
					}
					else if (elementAccessor == null)
					{
						elementAccessor = elementAccessor2;
					}
				}
				else if (choice != null)
				{
					if (o != null && o.GetType() == elementAccessor2.Mapping.TypeDesc.Type)
					{
						this.WriteElement(o, elementAccessor2, writeAccessors);
						return;
					}
				}
				else
				{
					TypeDesc typeDesc = elementAccessor2.IsUnbounded ? elementAccessor2.Mapping.TypeDesc.CreateArrayTypeDesc() : elementAccessor2.Mapping.TypeDesc;
					if (o.GetType() == typeDesc.Type)
					{
						this.WriteElement(o, elementAccessor2, writeAccessors);
						return;
					}
				}
			}
			if (num > 0)
			{
				XmlElement xmlElement = o as XmlElement;
				if (xmlElement != null)
				{
					foreach (ElementAccessor elementAccessor3 in list)
					{
						if (elementAccessor3.Name == xmlElement.Name && elementAccessor3.Namespace == xmlElement.NamespaceURI)
						{
							this.WriteElement(xmlElement, elementAccessor3, writeAccessors);
							return;
						}
					}
					if (choice != null)
					{
						throw base.CreateChoiceIdentifierValueException(choice.Mapping.TypeDesc.FullName, choice.MemberName, xmlElement.Name, xmlElement.NamespaceURI);
					}
					if (elementAccessor != null)
					{
						this.WriteElement(xmlElement, elementAccessor, writeAccessors);
						return;
					}
					throw base.CreateUnknownAnyElementException(xmlElement.Name, xmlElement.NamespaceURI);
				}
			}
			if (text != null)
			{
				this.WriteText(o, text);
				return;
			}
			if (elements.Length != 0 && o != null)
			{
				throw base.CreateUnknownTypeException(o);
			}
		}

		// Token: 0x06003D75 RID: 15733 RVA: 0x0019D600 File Offset: 0x0019C200
		private void WriteText(object o, TextAccessor text)
		{
			PrimitiveMapping primitiveMapping = text.Mapping as PrimitiveMapping;
			if (primitiveMapping != null)
			{
				EnumMapping enumMapping = text.Mapping as EnumMapping;
				string value;
				if (enumMapping != null)
				{
					value = this.WriteEnumMethod(enumMapping, o);
				}
				else
				{
					this.WritePrimitiveValue(primitiveMapping.TypeDesc, o, false, out value);
				}
				byte[] array = o as byte[];
				if (array != null)
				{
					base.WriteValue(array);
					return;
				}
				base.WriteValue(value);
				return;
			}
			else
			{
				SpecialMapping specialMapping = text.Mapping as SpecialMapping;
				if (specialMapping == null)
				{
					return;
				}
				TypeKind kind = specialMapping.TypeDesc.Kind;
				if (kind == TypeKind.Node)
				{
					((XmlNode)o).WriteTo(base.Writer);
					return;
				}
				throw new InvalidOperationException(SR.XmlInternalError);
			}
		}

		// Token: 0x06003D76 RID: 15734 RVA: 0x0019D6A4 File Offset: 0x0019C2A4
		private void WriteElement(object o, ElementAccessor element, bool writeAccessor)
		{
			string text = writeAccessor ? element.Name : element.Mapping.TypeName;
			string ns = (element.Any && element.Name.Length == 0) ? null : ((element.Form == XmlSchemaForm.Qualified) ? (writeAccessor ? element.Namespace : element.Mapping.Namespace) : string.Empty);
			NullableMapping nullableMapping = element.Mapping as NullableMapping;
			if (nullableMapping != null)
			{
				if (o != null)
				{
					ElementAccessor elementAccessor = element.Clone();
					elementAccessor.Mapping = nullableMapping.BaseMapping;
					this.WriteElement(o, elementAccessor, writeAccessor);
					return;
				}
				if (element.IsNullable)
				{
					base.WriteNullTagLiteral(element.Name, ns);
					return;
				}
			}
			else if (element.Mapping is ArrayMapping)
			{
				ArrayMapping arrayMapping = element.Mapping as ArrayMapping;
				if (element.IsNullable && o == null)
				{
					base.WriteNullTagLiteral(element.Name, (element.Form == XmlSchemaForm.Qualified) ? element.Namespace : string.Empty);
					return;
				}
				if (arrayMapping.IsSoap)
				{
					if (arrayMapping.Elements == null || arrayMapping.Elements.Length != 1)
					{
						throw new InvalidOperationException(SR.XmlInternalError);
					}
					if (!writeAccessor)
					{
						base.WritePotentiallyReferencingElement(text, ns, o, arrayMapping.TypeDesc.Type, true, element.IsNullable);
						return;
					}
					base.WritePotentiallyReferencingElement(text, ns, o, null, false, element.IsNullable);
					return;
				}
				else
				{
					if (element.IsUnbounded)
					{
						TypeDesc typeDesc = arrayMapping.TypeDesc.CreateArrayTypeDesc();
						IEnumerable enumerable = (IEnumerable)o;
						using (IEnumerator enumerator = enumerable.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object o2 = enumerator.Current;
								element.IsUnbounded = false;
								this.WriteElement(o2, element, writeAccessor);
								element.IsUnbounded = true;
							}
							return;
						}
					}
					if (o != null)
					{
						base.WriteStartElement(text, ns, false);
						this.WriteArrayItems(arrayMapping.ElementsSortedByDerivation, null, null, arrayMapping.TypeDesc, o);
						base.WriteEndElement();
						return;
					}
				}
			}
			else if (element.Mapping is EnumMapping)
			{
				if (element.Mapping.IsSoap)
				{
					base.Writer.WriteStartElement(text, ns);
					this.WriteEnumMethod((EnumMapping)element.Mapping, o);
					base.WriteEndElement();
					return;
				}
				this.WritePrimitive(ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.WriteElementString, text, ns, element.Default, o, element.Mapping, false, true, element.IsNullable);
				return;
			}
			else if (element.Mapping is PrimitiveMapping)
			{
				PrimitiveMapping primitiveMapping = element.Mapping as PrimitiveMapping;
				if (primitiveMapping.TypeDesc == ReflectionXmlSerializationWriter.QnameTypeDesc)
				{
					this.WriteQualifiedNameElement(text, ns, element.Default, (XmlQualifiedName)o, element.IsNullable, primitiveMapping.IsSoap, primitiveMapping);
					return;
				}
				ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement writePrimitiveMethodRequirement = primitiveMapping.IsSoap ? ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.Encoded : ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.None;
				ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement writePrimitiveMethodRequirement2 = primitiveMapping.TypeDesc.XmlEncodingNotRequired ? ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.Raw : ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.None;
				this.WritePrimitive(element.IsNullable ? (ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.WriteNullableStringLiteral | writePrimitiveMethodRequirement | writePrimitiveMethodRequirement2) : (ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.WriteElementString | writePrimitiveMethodRequirement2), text, ns, element.Default, o, primitiveMapping, primitiveMapping.IsSoap, true, element.IsNullable);
				return;
			}
			else if (element.Mapping is StructMapping)
			{
				StructMapping structMapping = element.Mapping as StructMapping;
				if (structMapping.IsSoap)
				{
					base.WritePotentiallyReferencingElement(text, ns, o, (!writeAccessor) ? structMapping.TypeDesc.Type : null, !writeAccessor, element.IsNullable);
					return;
				}
				this.WriteStructMethod(structMapping, text, ns, o, element.IsNullable, false);
				return;
			}
			else
			{
				if (!(element.Mapping is SpecialMapping))
				{
					throw new InvalidOperationException(SR.XmlInternalError);
				}
				if (element.Mapping is SerializableMapping)
				{
					base.WriteSerializable((IXmlSerializable)o, text, ns, element.IsNullable, !element.Any);
					return;
				}
				XmlNode xmlNode = o as XmlNode;
				if (xmlNode != null)
				{
					base.WriteElementLiteral(xmlNode, text, ns, element.IsNullable, element.Any);
					return;
				}
				throw base.CreateInvalidAnyTypeException(o);
			}
		}

		// Token: 0x06003D77 RID: 15735 RVA: 0x0019DA74 File Offset: 0x0019C674
		private XmlSerializationWriteCallback CreateXmlSerializationWriteCallback(TypeMapping mapping, string name, string ns, bool isNullable)
		{
			ReflectionXmlSerializationWriter.<>c__DisplayClass20_0 CS$<>8__locals1 = new ReflectionXmlSerializationWriter.<>c__DisplayClass20_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.name = name;
			CS$<>8__locals1.ns = ns;
			CS$<>8__locals1.isNullable = isNullable;
			CS$<>8__locals1.structMapping = (mapping as StructMapping);
			if (CS$<>8__locals1.structMapping != null)
			{
				return delegate(object o)
				{
					CS$<>8__locals1.<>4__this.WriteStructMethod(CS$<>8__locals1.structMapping, CS$<>8__locals1.name, CS$<>8__locals1.ns, o, CS$<>8__locals1.isNullable, false);
				};
			}
			EnumMapping enumMapping = mapping as EnumMapping;
			if (enumMapping != null)
			{
				return delegate(object o)
				{
					CS$<>8__locals1.<>4__this.WriteEnumMethod(enumMapping, o);
				};
			}
			throw new InvalidOperationException(SR.XmlInternalError);
		}

		// Token: 0x06003D78 RID: 15736 RVA: 0x0019DB00 File Offset: 0x0019C700
		private void WriteQualifiedNameElement(string name, string ns, object defaultValue, XmlQualifiedName o, bool nullable, bool isSoap, PrimitiveMapping mapping)
		{
			bool flag = defaultValue != null && defaultValue != DBNull.Value && mapping.TypeDesc.HasDefaultSupport;
			if (flag && this.IsDefaultValue(mapping, o, defaultValue, nullable))
			{
				return;
			}
			if (isSoap)
			{
				if (nullable)
				{
					base.WriteNullableQualifiedNameEncoded(name, ns, o, new XmlQualifiedName(mapping.TypeName, mapping.Namespace));
					return;
				}
				base.WriteElementQualifiedName(name, ns, o, new XmlQualifiedName(mapping.TypeName, mapping.Namespace));
				return;
			}
			else
			{
				if (nullable)
				{
					base.WriteNullableQualifiedNameLiteral(name, ns, o);
					return;
				}
				base.WriteElementQualifiedName(name, ns, o);
				return;
			}
		}

		// Token: 0x06003D79 RID: 15737 RVA: 0x0019DB98 File Offset: 0x0019C798
		private void WriteStructMethod(StructMapping mapping, string n, string ns, object o, bool isNullable, bool needType)
		{
			if (mapping.IsSoap && mapping.TypeDesc.IsRoot)
			{
				return;
			}
			if (!mapping.IsSoap)
			{
				if (o == null)
				{
					if (isNullable)
					{
						base.WriteNullTagLiteral(n, ns);
					}
					return;
				}
				if (!needType && o.GetType() != mapping.TypeDesc.Type)
				{
					if (this.WriteDerivedTypes(mapping, n, ns, o, isNullable))
					{
						return;
					}
					if (!mapping.TypeDesc.IsRoot)
					{
						throw base.CreateUnknownTypeException(o);
					}
					if (this.WriteEnumAndArrayTypes(mapping, o, n, ns))
					{
						return;
					}
					base.WriteTypedPrimitive(n, ns, o, true);
					return;
				}
			}
			if (!mapping.TypeDesc.IsAbstract)
			{
				if (mapping.TypeDesc.Type != null && typeof(XmlSchemaObject).IsAssignableFrom(mapping.TypeDesc.Type))
				{
					base.EscapeName = false;
				}
				XmlSerializerNamespaces xmlSerializerNamespaces = null;
				MemberMapping[] allMembers = TypeScope.GetAllMembers(mapping);
				int num = this.FindXmlnsIndex(allMembers);
				if (num >= 0)
				{
					MemberMapping memberMapping = allMembers[num];
					xmlSerializerNamespaces = (XmlSerializerNamespaces)this.GetMemberValue(o, memberMapping.Name);
				}
				if (!mapping.IsSoap)
				{
					base.WriteStartElement(n, ns, o, false, xmlSerializerNamespaces);
					if (!mapping.TypeDesc.IsRoot && needType)
					{
						base.WriteXsiType(mapping.TypeName, mapping.Namespace);
					}
				}
				else if (xmlSerializerNamespaces != null)
				{
					base.WriteNamespaceDeclarations(xmlSerializerNamespaces);
				}
				foreach (MemberMapping memberMapping2 in allMembers)
				{
					bool flag = true;
					bool flag2 = true;
					if (memberMapping2.CheckSpecified != SpecifiedAccessor.None)
					{
						string memberName = memberMapping2.Name + "Specified";
						flag = (bool)this.GetMemberValue(o, memberName);
					}
					if (memberMapping2.CheckShouldPersist)
					{
						string name = "ShouldSerialize" + memberMapping2.Name;
						MethodInfo declaredMethod = o.GetType().GetTypeInfo().GetDeclaredMethod(name);
						flag2 = (bool)declaredMethod.Invoke(o, Array.Empty<object>());
					}
					if (memberMapping2.Attribute != null && (flag && flag2))
					{
						object memberValue = this.GetMemberValue(o, memberMapping2.Name);
						this.WriteMember(memberValue, memberMapping2.Attribute, memberMapping2.TypeDesc, o);
					}
				}
				foreach (MemberMapping memberMapping3 in allMembers)
				{
					if (memberMapping3.Xmlns == null)
					{
						bool flag3 = true;
						bool flag4 = true;
						if (memberMapping3.CheckSpecified != SpecifiedAccessor.None)
						{
							string memberName2 = memberMapping3.Name + "Specified";
							flag3 = (bool)this.GetMemberValue(o, memberName2);
						}
						if (memberMapping3.CheckShouldPersist)
						{
							string name2 = "ShouldSerialize" + memberMapping3.Name;
							MethodInfo declaredMethod2 = o.GetType().GetTypeInfo().GetDeclaredMethod(name2);
							flag4 = (bool)declaredMethod2.Invoke(o, Array.Empty<object>());
						}
						if (!memberMapping3.CheckShouldPersist || (memberMapping3.Elements.Length == 0 && memberMapping3.Text == null))
						{
							flag4 = true;
						}
						if (flag3 && flag4)
						{
							object choiceSource = null;
							if (memberMapping3.ChoiceIdentifier != null)
							{
								choiceSource = this.GetMemberValue(o, memberMapping3.ChoiceIdentifier.MemberName);
							}
							object memberValue2 = this.GetMemberValue(o, memberMapping3.Name);
							this.WriteMember(memberValue2, choiceSource, memberMapping3.ElementsSortedByDerivation, memberMapping3.Text, memberMapping3.ChoiceIdentifier, memberMapping3.TypeDesc, true);
						}
					}
				}
				if (!mapping.IsSoap)
				{
					base.WriteEndElement(o);
				}
			}
		}

		// Token: 0x06003D7A RID: 15738 RVA: 0x0019DEF8 File Offset: 0x0019CAF8
		private object GetMemberValue(object o, string memberName)
		{
			MemberInfo member = ReflectionXmlSerializationHelper.GetMember(o.GetType(), memberName);
			return this.GetMemberValue(o, member);
		}

		// Token: 0x06003D7B RID: 15739 RVA: 0x0019DF1C File Offset: 0x0019CB1C
		private bool WriteEnumAndArrayTypes(StructMapping structMapping, object o, string n, string ns)
		{
			if (o is Enum)
			{
				base.Writer.WriteStartElement(n, ns);
				EnumMapping enumMapping = null;
				Type type = o.GetType();
				foreach (object obj in this._mapping.Scope.TypeMappings)
				{
					EnumMapping enumMapping2 = obj as EnumMapping;
					if (enumMapping2 != null && enumMapping2.TypeDesc.Type == type)
					{
						enumMapping = enumMapping2;
						break;
					}
				}
				if (enumMapping == null)
				{
					throw new InvalidOperationException(SR.XmlInternalError);
				}
				base.WriteXsiType(enumMapping.TypeName, ns);
				base.Writer.WriteString(this.WriteEnumMethod(enumMapping, o));
				base.Writer.WriteEndElement();
				return true;
			}
			else
			{
				if (!(o is Array))
				{
					return false;
				}
				base.Writer.WriteStartElement(n, ns);
				ArrayMapping arrayMapping = null;
				Type type2 = o.GetType();
				foreach (object obj2 in this._mapping.Scope.TypeMappings)
				{
					ArrayMapping arrayMapping2 = obj2 as ArrayMapping;
					if (arrayMapping2 != null && arrayMapping2.TypeDesc.Type == type2)
					{
						arrayMapping = arrayMapping2;
						break;
					}
				}
				if (arrayMapping == null)
				{
					throw new InvalidOperationException(SR.XmlInternalError);
				}
				base.WriteXsiType(arrayMapping.TypeName, ns);
				this.WriteMember(o, null, arrayMapping.ElementsSortedByDerivation, null, null, arrayMapping.TypeDesc, true);
				base.Writer.WriteEndElement();
				return true;
			}
		}

		// Token: 0x06003D7C RID: 15740 RVA: 0x0019E0D8 File Offset: 0x0019CCD8
		private string WriteEnumMethod(EnumMapping mapping, object v)
		{
			string text = null;
			if (mapping != null)
			{
				ConstantMapping[] constants = mapping.Constants;
				if (constants.Length != 0)
				{
					bool flag = false;
					long num = Convert.ToInt64(v);
					foreach (ConstantMapping constantMapping in constants)
					{
						if (num == constantMapping.Value)
						{
							text = constantMapping.XmlName;
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						if (!mapping.IsFlags)
						{
							throw base.CreateInvalidEnumValueException(v, mapping.TypeDesc.FullName);
						}
						string[] array = new string[constants.Length];
						long[] array2 = new long[constants.Length];
						for (int j = 0; j < constants.Length; j++)
						{
							array[j] = constants[j].XmlName;
							array2[j] = constants[j].Value;
						}
						text = XmlSerializationWriter.FromEnum(num, array, array2);
					}
				}
			}
			else
			{
				text = v.ToString();
			}
			if (mapping.IsSoap)
			{
				base.WriteXsiType(mapping.TypeName, mapping.Namespace);
				base.Writer.WriteString(text);
				return null;
			}
			return text;
		}

		// Token: 0x06003D7D RID: 15741 RVA: 0x0019A3E0 File Offset: 0x00198FE0
		private object GetMemberValue(object o, MemberInfo memberInfo)
		{
			PropertyInfo propertyInfo = memberInfo as PropertyInfo;
			if (propertyInfo != null)
			{
				return propertyInfo.GetValue(o);
			}
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			if (fieldInfo != null)
			{
				return fieldInfo.GetValue(o);
			}
			throw new InvalidOperationException(SR.XmlInternalError);
		}

		// Token: 0x06003D7E RID: 15742 RVA: 0x0019E1D0 File Offset: 0x0019CDD0
		private void WriteMember(object memberValue, AttributeAccessor attribute, TypeDesc memberTypeDesc, object container)
		{
			if (memberTypeDesc.IsAbstract)
			{
				return;
			}
			if (memberTypeDesc.IsArrayLike)
			{
				StringBuilder stringBuilder = new StringBuilder();
				TypeDesc arrayElementTypeDesc = memberTypeDesc.ArrayElementTypeDesc;
				bool flag = this.CanOptimizeWriteListSequence(arrayElementTypeDesc);
				if (attribute.IsList && flag)
				{
					base.Writer.WriteStartAttribute(null, attribute.Name, (attribute.Form == XmlSchemaForm.Qualified) ? attribute.Namespace : string.Empty);
				}
				if (memberValue != null)
				{
					IEnumerable enumerable = (IEnumerable)memberValue;
					IEnumerator enumerator = enumerable.GetEnumerator();
					bool flag2 = false;
					if (enumerator != null)
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							if (attribute.IsList)
							{
								EnumMapping enumMapping = attribute.Mapping as EnumMapping;
								string value;
								if (enumMapping != null)
								{
									value = this.WriteEnumMethod(enumMapping, obj);
								}
								else
								{
									this.WritePrimitiveValue(arrayElementTypeDesc, obj, true, out value);
								}
								if (flag)
								{
									if (flag2)
									{
										base.Writer.WriteString(" ");
									}
									if (obj is byte[])
									{
										base.WriteValue((byte[])obj);
									}
									else
									{
										base.WriteValue(value);
									}
								}
								else
								{
									if (flag2)
									{
										stringBuilder.Append(' ');
									}
									stringBuilder.Append(value);
								}
							}
							else
							{
								this.WriteAttribute(obj, attribute, container);
							}
							flag2 = true;
						}
						if (attribute.IsList)
						{
							if (flag)
							{
								base.Writer.WriteEndAttribute();
								return;
							}
							if (stringBuilder.Length != 0)
							{
								string ns = (attribute.Form == XmlSchemaForm.Qualified) ? attribute.Namespace : string.Empty;
								base.WriteAttribute(attribute.Name, ns, stringBuilder.ToString());
								return;
							}
						}
					}
				}
			}
			else
			{
				this.WriteAttribute(memberValue, attribute, container);
			}
		}

		// Token: 0x06003D7F RID: 15743 RVA: 0x0019E35B File Offset: 0x0019CF5B
		private bool CanOptimizeWriteListSequence(TypeDesc listElementTypeDesc)
		{
			return listElementTypeDesc != null && listElementTypeDesc != ReflectionXmlSerializationWriter.QnameTypeDesc;
		}

		// Token: 0x06003D80 RID: 15744 RVA: 0x0019E370 File Offset: 0x0019CF70
		private void WriteAttribute(object memberValue, AttributeAccessor attribute, object container)
		{
			SpecialMapping specialMapping = attribute.Mapping as SpecialMapping;
			if (specialMapping == null)
			{
				string ns = (attribute.Form == XmlSchemaForm.Qualified) ? attribute.Namespace : string.Empty;
				this.WritePrimitive(ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.WriteAttribute, attribute.Name, ns, attribute.Default, memberValue, attribute.Mapping, false, false, false);
				return;
			}
			if (specialMapping.TypeDesc.Kind == TypeKind.Attribute || specialMapping.TypeDesc.CanBeAttributeValue)
			{
				base.WriteXmlAttribute((XmlNode)memberValue, container);
				return;
			}
			throw new InvalidOperationException(SR.XmlInternalError);
		}

		// Token: 0x06003D81 RID: 15745 RVA: 0x0019E3F8 File Offset: 0x0019CFF8
		private int FindXmlnsIndex(MemberMapping[] members)
		{
			for (int i = 0; i < members.Length; i++)
			{
				if (members[i].Xmlns != null)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003D82 RID: 15746 RVA: 0x0019E420 File Offset: 0x0019D020
		private bool WriteDerivedTypes(StructMapping mapping, string n, string ns, object o, bool isNullable)
		{
			Type type = o.GetType();
			for (StructMapping structMapping = mapping.DerivedMappings; structMapping != null; structMapping = structMapping.NextDerivedMapping)
			{
				if (type == structMapping.TypeDesc.Type)
				{
					this.WriteStructMethod(structMapping, n, ns, o, isNullable, true);
					return true;
				}
				if (this.WriteDerivedTypes(structMapping, n, ns, o, isNullable))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003D83 RID: 15747 RVA: 0x0019E480 File Offset: 0x0019D080
		private void WritePrimitive(ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement method, string name, string ns, object defaultValue, object o, TypeMapping mapping, bool writeXsiType, bool isElement, bool isNullable)
		{
			TypeDesc typeDesc = mapping.TypeDesc;
			bool flag = defaultValue != null && defaultValue != DBNull.Value && mapping.TypeDesc.HasDefaultSupport;
			if (flag)
			{
				if (mapping is EnumMapping)
				{
					if (((EnumMapping)mapping).IsFlags)
					{
						IEnumerable<string> values = defaultValue.ToString().Split(null, StringSplitOptions.RemoveEmptyEntries);
						string b = string.Join(", ", values);
						if (o.ToString() == b)
						{
							return;
						}
					}
					else if (o.ToString() == defaultValue.ToString())
					{
						return;
					}
				}
				else if (this.IsDefaultValue(mapping, o, defaultValue, isNullable))
				{
					return;
				}
			}
			XmlQualifiedName xsiType = null;
			if (writeXsiType)
			{
				xsiType = new XmlQualifiedName(mapping.TypeName, mapping.Namespace);
			}
			string value = null;
			EnumMapping enumMapping = mapping as EnumMapping;
			bool flag2;
			if (enumMapping != null)
			{
				value = this.WriteEnumMethod(enumMapping, o);
				flag2 = true;
			}
			else
			{
				flag2 = this.WritePrimitiveValue(typeDesc, o, isElement, out value);
			}
			if (flag2)
			{
				if (this.hasRequirement(method, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.WriteElementString))
				{
					if (this.hasRequirement(method, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.Raw))
					{
						base.WriteElementStringRaw(name, ns, value, xsiType);
						return;
					}
					base.WriteElementString(name, ns, value, xsiType);
					return;
				}
				else if (this.hasRequirement(method, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.WriteNullableStringLiteral))
				{
					if (this.hasRequirement(method, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.Encoded))
					{
						if (this.hasRequirement(method, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.Raw))
						{
							base.WriteNullableStringEncodedRaw(name, ns, value, xsiType);
							return;
						}
						base.WriteNullableStringEncoded(name, ns, value, xsiType);
						return;
					}
					else
					{
						if (this.hasRequirement(method, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.Raw))
						{
							base.WriteNullableStringLiteralRaw(name, ns, value);
							return;
						}
						base.WriteNullableStringLiteral(name, ns, value);
						return;
					}
				}
				else if (this.hasRequirement(method, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.WriteAttribute))
				{
					base.WriteAttribute(name, ns, value);
					return;
				}
			}
			else
			{
				byte[] array = o as byte[];
				if (array != null)
				{
					if (this.hasRequirement(method, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.Raw | ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.WriteElementString))
					{
						base.WriteElementStringRaw(name, ns, XmlSerializationWriter.FromByteArrayBase64(array));
						return;
					}
					if (this.hasRequirement(method, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.Raw | ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.WriteNullableStringLiteral))
					{
						base.WriteNullableStringLiteralRaw(name, ns, XmlSerializationWriter.FromByteArrayBase64(array));
						return;
					}
					if (this.hasRequirement(method, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement.WriteAttribute))
					{
						base.WriteAttribute(name, ns, array);
					}
				}
			}
		}

		// Token: 0x06003D84 RID: 15748 RVA: 0x0019E65B File Offset: 0x0019D25B
		private bool hasRequirement(ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement value, ReflectionXmlSerializationWriter.WritePrimitiveMethodRequirement requirement)
		{
			return (value & requirement) == requirement;
		}

		// Token: 0x06003D85 RID: 15749 RVA: 0x0019E664 File Offset: 0x0019D264
		private bool IsDefaultValue(TypeMapping mapping, object o, object value, bool isNullable)
		{
			if (value is string && ((string)value).Length == 0)
			{
				string text = (string)o;
				return text == null || text.Length == 0;
			}
			return value.Equals(o);
		}

		// Token: 0x06003D86 RID: 15750 RVA: 0x0019E6A4 File Offset: 0x0019D2A4
		private bool WritePrimitiveValue(TypeDesc typeDesc, object o, bool isElement, out string stringValue)
		{
			if (typeDesc == ReflectionXmlSerializationWriter.StringTypeDesc || typeDesc.FormatterName == "String")
			{
				stringValue = (string)o;
				return true;
			}
			if (!typeDesc.HasCustomFormatter)
			{
				stringValue = this.ConvertPrimitiveToString(o, typeDesc);
				return true;
			}
			if (o is byte[] && typeDesc.FormatterName == "ByteArrayHex")
			{
				stringValue = XmlSerializationWriter.FromByteArrayHex((byte[])o);
				return true;
			}
			if (o is DateTime)
			{
				if (typeDesc.FormatterName == "DateTime")
				{
					stringValue = XmlSerializationWriter.FromDateTime((DateTime)o);
					return true;
				}
				if (typeDesc.FormatterName == "Date")
				{
					stringValue = XmlSerializationWriter.FromDate((DateTime)o);
					return true;
				}
				if (typeDesc.FormatterName == "Time")
				{
					stringValue = XmlSerializationWriter.FromTime((DateTime)o);
					return true;
				}
				throw new InvalidOperationException(SR.Format(SR.XmlInternalErrorDetails, "Invalid DateTime"));
			}
			else
			{
				if (typeDesc == ReflectionXmlSerializationWriter.QnameTypeDesc)
				{
					stringValue = base.FromXmlQualifiedName((XmlQualifiedName)o);
					return true;
				}
				if (o is string)
				{
					string formatterName = typeDesc.FormatterName;
					if (!(formatterName == "XmlName"))
					{
						if (!(formatterName == "XmlNCName"))
						{
							if (!(formatterName == "XmlNmToken"))
							{
								if (!(formatterName == "XmlNmTokens"))
								{
									stringValue = null;
									return false;
								}
								stringValue = XmlSerializationWriter.FromXmlNmTokens((string)o);
							}
							else
							{
								stringValue = XmlSerializationWriter.FromXmlNmToken((string)o);
							}
						}
						else
						{
							stringValue = XmlSerializationWriter.FromXmlNCName((string)o);
						}
					}
					else
					{
						stringValue = XmlSerializationWriter.FromXmlName((string)o);
					}
					return true;
				}
				if (o is char && typeDesc.FormatterName == "Char")
				{
					stringValue = XmlSerializationWriter.FromChar((char)o);
					return true;
				}
				if (!(o is byte[]))
				{
					throw new InvalidOperationException(SR.XmlInternalError);
				}
				stringValue = null;
				return false;
			}
		}

		// Token: 0x06003D87 RID: 15751 RVA: 0x0019E884 File Offset: 0x0019D484
		private string ConvertPrimitiveToString(object o, TypeDesc typeDesc)
		{
			string formatterName = typeDesc.FormatterName;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(formatterName);
			if (num <= 2386971688U)
			{
				if (num <= 697196164U)
				{
					if (num != 423635464U)
					{
						if (num != 679076413U)
						{
							if (num == 697196164U)
							{
								if (formatterName == "Int64")
								{
									return XmlConvert.ToString((long)o);
								}
							}
						}
						else if (formatterName == "Char")
						{
							return XmlConvert.ToString((char)o);
						}
					}
					else if (formatterName == "SByte")
					{
						return XmlConvert.ToString((sbyte)o);
					}
				}
				else if (num <= 1323747186U)
				{
					if (num != 765439473U)
					{
						if (num == 1323747186U)
						{
							if (formatterName == "UInt16")
							{
								return XmlConvert.ToString((ushort)o);
							}
						}
					}
					else if (formatterName == "Int16")
					{
						return XmlConvert.ToString((short)o);
					}
				}
				else if (num != 1324880019U)
				{
					if (num == 2386971688U)
					{
						if (formatterName == "Double")
						{
							return XmlConvert.ToString((double)o);
						}
					}
				}
				else if (formatterName == "UInt64")
				{
					return XmlConvert.ToString((ulong)o);
				}
			}
			else if (num <= 2898774828U)
			{
				if (num <= 2711245919U)
				{
					if (num != 2417551388U)
					{
						if (num == 2711245919U)
						{
							if (formatterName == "Int32")
							{
								return XmlConvert.ToString((int)o);
							}
						}
					}
					else if (formatterName == "TimeSpan")
					{
						return XmlConvert.ToString((TimeSpan)o);
					}
				}
				else if (num != 2779444460U)
				{
					if (num == 2898774828U)
					{
						if (formatterName == "Guid")
						{
							return XmlConvert.ToString((Guid)o);
						}
					}
				}
				else if (formatterName == "Decimal")
				{
					return XmlConvert.ToString((decimal)o);
				}
			}
			else if (num <= 3538687084U)
			{
				if (num != 3409549631U)
				{
					if (num == 3538687084U)
					{
						if (formatterName == "UInt32")
						{
							return XmlConvert.ToString((uint)o);
						}
					}
				}
				else if (formatterName == "Byte")
				{
					return XmlConvert.ToString((byte)o);
				}
			}
			else if (num != 3969205087U)
			{
				if (num == 4051133705U)
				{
					if (formatterName == "Single")
					{
						return XmlConvert.ToString((float)o);
					}
				}
			}
			else if (formatterName == "Boolean")
			{
				return XmlConvert.ToString((bool)o);
			}
			return o.ToString();
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x0019EBB8 File Offset: 0x0019D7B8
		private void GenerateMembersElement(object o, XmlMembersMapping xmlMembersMapping)
		{
			ElementAccessor accessor = xmlMembersMapping.Accessor;
			MembersMapping membersMapping = (MembersMapping)accessor.Mapping;
			bool hasWrapperElement = membersMapping.HasWrapperElement;
			bool writeAccessors = membersMapping.WriteAccessors;
			bool flag = xmlMembersMapping.IsSoap && writeAccessors;
			base.WriteStartDocument();
			if (!membersMapping.IsSoap)
			{
				base.TopLevelElement();
			}
			object[] array = (object[])o;
			int num = array.Length;
			if (hasWrapperElement)
			{
				base.WriteStartElement(accessor.Name, (accessor.Form == XmlSchemaForm.Qualified) ? accessor.Namespace : string.Empty, membersMapping.IsSoap);
				int num2 = this.FindXmlnsIndex(membersMapping.Members);
				if (num2 >= 0)
				{
					MemberMapping memberMapping = membersMapping.Members[num2];
					XmlSerializerNamespaces xmlns = (XmlSerializerNamespaces)array[num2];
					if (num > num2)
					{
						base.WriteNamespaceDeclarations(xmlns);
					}
				}
				for (int i = 0; i < membersMapping.Members.Length; i++)
				{
					MemberMapping memberMapping2 = membersMapping.Members[i];
					if (memberMapping2.Attribute != null && !memberMapping2.Ignore)
					{
						object memberValue = array[i];
						bool? flag2 = null;
						if (memberMapping2.CheckSpecified != SpecifiedAccessor.None)
						{
							string b = memberMapping2.Name + "Specified";
							for (int j = 0; j < Math.Min(num, membersMapping.Members.Length); j++)
							{
								if (membersMapping.Members[j].Name == b)
								{
									flag2 = new bool?((bool)array[j]);
									break;
								}
							}
						}
						if (num > i && (flag2 == null || flag2.Value))
						{
							this.WriteMember(memberValue, memberMapping2.Attribute, memberMapping2.TypeDesc, null);
						}
					}
				}
			}
			for (int k = 0; k < membersMapping.Members.Length; k++)
			{
				MemberMapping memberMapping3 = membersMapping.Members[k];
				if (memberMapping3.Xmlns == null && !memberMapping3.Ignore)
				{
					bool? flag3 = null;
					if (memberMapping3.CheckSpecified != SpecifiedAccessor.None)
					{
						string b2 = memberMapping3.Name + "Specified";
						for (int l = 0; l < Math.Min(num, membersMapping.Members.Length); l++)
						{
							if (membersMapping.Members[l].Name == b2)
							{
								flag3 = new bool?((bool)array[l]);
								break;
							}
						}
					}
					if (num > k && (flag3 == null || flag3.Value))
					{
						object o2 = array[k];
						object choiceSource = null;
						if (memberMapping3.ChoiceIdentifier != null)
						{
							for (int m = 0; m < membersMapping.Members.Length; m++)
							{
								if (membersMapping.Members[m].Name == memberMapping3.ChoiceIdentifier.MemberName)
								{
									choiceSource = array[m];
									break;
								}
							}
						}
						if (flag && memberMapping3.IsReturnValue && memberMapping3.Elements.Length != 0)
						{
							base.WriteRpcResult(memberMapping3.Elements[0].Name, string.Empty);
						}
						this.WriteMember(o2, choiceSource, memberMapping3.ElementsSortedByDerivation, memberMapping3.Text, memberMapping3.ChoiceIdentifier, memberMapping3.TypeDesc, writeAccessors || hasWrapperElement);
					}
				}
			}
			if (hasWrapperElement)
			{
				base.WriteEndElement();
			}
			if (accessor.IsSoap)
			{
				if (!hasWrapperElement && !writeAccessors && num > membersMapping.Members.Length)
				{
					for (int n = membersMapping.Members.Length; n < num; n++)
					{
						if (array[n] != null)
						{
							base.WritePotentiallyReferencingElement(null, null, array[n], array[n].GetType(), true, false);
						}
					}
				}
				base.WriteReferencedElements();
			}
		}

		// Token: 0x040021BA RID: 8634
		private readonly XmlMapping _mapping;

		// Token: 0x020005F0 RID: 1520
		[Flags]
		private enum WritePrimitiveMethodRequirement
		{
			// Token: 0x040021BE RID: 8638
			None = 0,
			// Token: 0x040021BF RID: 8639
			Raw = 1,
			// Token: 0x040021C0 RID: 8640
			WriteAttribute = 2,
			// Token: 0x040021C1 RID: 8641
			WriteElementString = 4,
			// Token: 0x040021C2 RID: 8642
			WriteNullableStringLiteral = 8,
			// Token: 0x040021C3 RID: 8643
			Encoded = 16
		}
	}
}
