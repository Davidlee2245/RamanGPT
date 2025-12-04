using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x02000628 RID: 1576
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaExporter
	{
		// Token: 0x06004000 RID: 16384 RVA: 0x001AC2E7 File Offset: 0x001AAEE7
		public XmlSchemaExporter(XmlSchemas schemas)
		{
			this._schemas = schemas;
		}

		// Token: 0x06004001 RID: 16385 RVA: 0x001AC322 File Offset: 0x001AAF22
		public void ExportTypeMapping(XmlTypeMapping xmlTypeMapping)
		{
			xmlTypeMapping.CheckShallow();
			this.CheckScope(xmlTypeMapping.Scope);
			this.ExportElement(xmlTypeMapping.Accessor);
			this.ExportRootIfNecessary(xmlTypeMapping.Scope);
		}

		// Token: 0x06004002 RID: 16386 RVA: 0x001AC350 File Offset: 0x001AAF50
		[return: Nullable(2)]
		public XmlQualifiedName ExportTypeMapping(XmlMembersMapping xmlMembersMapping)
		{
			xmlMembersMapping.CheckShallow();
			this.CheckScope(xmlMembersMapping.Scope);
			MembersMapping membersMapping = (MembersMapping)xmlMembersMapping.Accessor.Mapping;
			if (membersMapping.Members.Length == 1 && membersMapping.Members[0].Elements[0].Mapping is SpecialMapping)
			{
				SpecialMapping mapping = (SpecialMapping)membersMapping.Members[0].Elements[0].Mapping;
				XmlSchemaType xmlSchemaType = this.ExportSpecialMapping(mapping, xmlMembersMapping.Accessor.Namespace, false, null);
				if (xmlSchemaType != null && xmlSchemaType.Name != null && xmlSchemaType.Name.Length > 0)
				{
					xmlSchemaType.Name = xmlMembersMapping.Accessor.Name;
					this.AddSchemaItem(xmlSchemaType, xmlMembersMapping.Accessor.Namespace, null);
				}
				this.ExportRootIfNecessary(xmlMembersMapping.Scope);
				return new XmlQualifiedName(xmlMembersMapping.Accessor.Name, xmlMembersMapping.Accessor.Namespace);
			}
			return null;
		}

		// Token: 0x06004003 RID: 16387 RVA: 0x001AC441 File Offset: 0x001AB041
		public void ExportMembersMapping(XmlMembersMapping xmlMembersMapping)
		{
			this.ExportMembersMapping(xmlMembersMapping, true);
		}

		// Token: 0x06004004 RID: 16388 RVA: 0x001AC44C File Offset: 0x001AB04C
		public void ExportMembersMapping(XmlMembersMapping xmlMembersMapping, bool exportEnclosingType)
		{
			xmlMembersMapping.CheckShallow();
			MembersMapping membersMapping = (MembersMapping)xmlMembersMapping.Accessor.Mapping;
			this.CheckScope(xmlMembersMapping.Scope);
			if (membersMapping.HasWrapperElement && exportEnclosingType)
			{
				this.ExportElement(xmlMembersMapping.Accessor);
			}
			else
			{
				foreach (MemberMapping memberMapping in membersMapping.Members)
				{
					if (memberMapping.Attribute != null)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlBareAttributeMember, memberMapping.Attribute.Name));
					}
					if (memberMapping.Text != null)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlBareTextMember, memberMapping.Text.Name));
					}
					if (memberMapping.Elements != null && memberMapping.Elements.Length != 0)
					{
						if (memberMapping.TypeDesc.IsArrayLike && !(memberMapping.Elements[0].Mapping is ArrayMapping))
						{
							throw new InvalidOperationException(SR.Format(SR.XmlIllegalArrayElement, memberMapping.Elements[0].Name));
						}
						if (exportEnclosingType)
						{
							this.ExportElement(memberMapping.Elements[0]);
						}
						else
						{
							this.ExportMapping(memberMapping.Elements[0].Mapping, memberMapping.Elements[0].Namespace, memberMapping.Elements[0].Any);
						}
					}
				}
			}
			this.ExportRootIfNecessary(xmlMembersMapping.Scope);
		}

		// Token: 0x06004005 RID: 16389 RVA: 0x001AC59C File Offset: 0x001AB19C
		private static XmlSchemaType FindSchemaType(string name, XmlSchemaObjectCollection items)
		{
			foreach (object obj in items)
			{
				XmlSchemaType xmlSchemaType = obj as XmlSchemaType;
				if (xmlSchemaType != null && xmlSchemaType.Name == name)
				{
					return xmlSchemaType;
				}
			}
			return null;
		}

		// Token: 0x06004006 RID: 16390 RVA: 0x001AC608 File Offset: 0x001AB208
		private static bool IsAnyType(XmlSchemaType schemaType, bool mixed, bool unbounded)
		{
			XmlSchemaComplexType xmlSchemaComplexType = schemaType as XmlSchemaComplexType;
			if (xmlSchemaComplexType != null)
			{
				if (xmlSchemaComplexType.IsMixed != mixed)
				{
					return false;
				}
				if (xmlSchemaComplexType.Particle is XmlSchemaSequence)
				{
					XmlSchemaSequence xmlSchemaSequence = (XmlSchemaSequence)xmlSchemaComplexType.Particle;
					if (xmlSchemaSequence.Items.Count == 1 && xmlSchemaSequence.Items[0] is XmlSchemaAny)
					{
						XmlSchemaAny xmlSchemaAny = (XmlSchemaAny)xmlSchemaSequence.Items[0];
						return unbounded == xmlSchemaAny.IsMultipleOccurrence;
					}
				}
			}
			return false;
		}

		// Token: 0x06004007 RID: 16391 RVA: 0x001AC684 File Offset: 0x001AB284
		public string ExportAnyType([Nullable(2)] string ns)
		{
			string text = "any";
			int num = 0;
			XmlSchema xmlSchema = this._schemas[ns];
			if (xmlSchema != null)
			{
				for (;;)
				{
					XmlSchemaType xmlSchemaType = XmlSchemaExporter.FindSchemaType(text, xmlSchema.Items);
					if (xmlSchemaType == null)
					{
						goto IL_54;
					}
					if (XmlSchemaExporter.IsAnyType(xmlSchemaType, true, true))
					{
						break;
					}
					num++;
					text = "any" + num.ToString(CultureInfo.InvariantCulture);
				}
				return text;
			}
			IL_54:
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			xmlSchemaComplexType.Name = text;
			xmlSchemaComplexType.IsMixed = true;
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			this.AddSchemaItem(xmlSchemaComplexType, ns, null);
			return text;
		}

		// Token: 0x06004008 RID: 16392 RVA: 0x001AC748 File Offset: 0x001AB348
		[return: Nullable(2)]
		public string ExportAnyType(XmlMembersMapping members)
		{
			if (members.Count == 1 && members[0].Any && members[0].ElementName.Length == 0)
			{
				XmlMemberMapping xmlMemberMapping = members[0];
				string @namespace = xmlMemberMapping.Namespace;
				bool flag = xmlMemberMapping.Mapping.TypeDesc.IsArrayLike;
				bool flag2 = (flag && xmlMemberMapping.Mapping.TypeDesc.ArrayElementTypeDesc != null) ? xmlMemberMapping.Mapping.TypeDesc.ArrayElementTypeDesc.IsMixed : xmlMemberMapping.Mapping.TypeDesc.IsMixed;
				if (flag2 && xmlMemberMapping.Mapping.TypeDesc.IsMixed)
				{
					flag = true;
				}
				string text = flag2 ? "any" : (flag ? "anyElements" : "anyElement");
				string text2 = text;
				int num = 0;
				XmlSchema xmlSchema = this._schemas[@namespace];
				if (xmlSchema != null)
				{
					for (;;)
					{
						XmlSchemaType xmlSchemaType = XmlSchemaExporter.FindSchemaType(text2, xmlSchema.Items);
						if (xmlSchemaType == null)
						{
							goto IL_11A;
						}
						if (XmlSchemaExporter.IsAnyType(xmlSchemaType, flag2, flag))
						{
							break;
						}
						num++;
						text2 = text + num.ToString(CultureInfo.InvariantCulture);
					}
					return text2;
				}
				IL_11A:
				XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
				xmlSchemaComplexType.Name = text2;
				xmlSchemaComplexType.IsMixed = flag2;
				XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
				XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
				xmlSchemaAny.MinOccurs = 0m;
				if (flag)
				{
					xmlSchemaAny.MaxOccurs = decimal.MaxValue;
				}
				xmlSchemaSequence.Items.Add(xmlSchemaAny);
				xmlSchemaComplexType.Particle = xmlSchemaSequence;
				this.AddSchemaItem(xmlSchemaComplexType, @namespace, null);
				return text2;
			}
			return null;
		}

		// Token: 0x06004009 RID: 16393 RVA: 0x001AC8DB File Offset: 0x001AB4DB
		private void CheckScope(TypeScope scope)
		{
			if (this._scope == null)
			{
				this._scope = scope;
				return;
			}
			if (this._scope != scope)
			{
				throw new InvalidOperationException(SR.XmlMappingsScopeMismatch);
			}
		}

		// Token: 0x0600400A RID: 16394 RVA: 0x001AC904 File Offset: 0x001AB504
		private XmlSchemaElement ExportElement(ElementAccessor accessor)
		{
			if (!accessor.Mapping.IncludeInSchema && !accessor.Mapping.TypeDesc.IsRoot)
			{
				return null;
			}
			if (accessor.Any && accessor.Name.Length == 0)
			{
				throw new InvalidOperationException(SR.XmlIllegalWildcard);
			}
			XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)this._elements[accessor];
			if (xmlSchemaElement != null)
			{
				return xmlSchemaElement;
			}
			xmlSchemaElement = new XmlSchemaElement();
			xmlSchemaElement.Name = accessor.Name;
			xmlSchemaElement.IsNillable = accessor.IsNullable;
			this._elements.Add(accessor, xmlSchemaElement);
			xmlSchemaElement.Form = accessor.Form;
			this.AddSchemaItem(xmlSchemaElement, accessor.Namespace, null);
			this.ExportElementMapping(xmlSchemaElement, accessor.Mapping, accessor.Namespace, accessor.Any);
			return xmlSchemaElement;
		}

		// Token: 0x0600400B RID: 16395 RVA: 0x001AC9C8 File Offset: 0x001AB5C8
		private void CheckForDuplicateType(TypeMapping mapping, string newNamespace)
		{
			if (mapping.IsAnonymousType)
			{
				return;
			}
			string typeName = mapping.TypeName;
			XmlSchema xmlSchema = this._schemas[newNamespace];
			if (xmlSchema != null)
			{
				foreach (XmlSchemaObject xmlSchemaObject in xmlSchema.Items)
				{
					XmlSchemaType xmlSchemaType = xmlSchemaObject as XmlSchemaType;
					if (xmlSchemaType != null && xmlSchemaType.Name == typeName)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlDuplicateTypeName, typeName, newNamespace));
					}
				}
			}
		}

		// Token: 0x0600400C RID: 16396 RVA: 0x001ACA68 File Offset: 0x001AB668
		private XmlSchema AddSchema(string targetNamespace)
		{
			XmlSchema xmlSchema = new XmlSchema();
			xmlSchema.TargetNamespace = (string.IsNullOrEmpty(targetNamespace) ? null : targetNamespace);
			xmlSchema.ElementFormDefault = XmlSchemaForm.Qualified;
			xmlSchema.AttributeFormDefault = XmlSchemaForm.None;
			this._schemas.Add(xmlSchema);
			return xmlSchema;
		}

		// Token: 0x0600400D RID: 16397 RVA: 0x001ACAAC File Offset: 0x001AB6AC
		private void AddSchemaItem(XmlSchemaObject item, string ns, string referencingNs)
		{
			XmlSchema xmlSchema = this._schemas[ns];
			if (xmlSchema == null)
			{
				xmlSchema = this.AddSchema(ns);
			}
			if (item is XmlSchemaElement)
			{
				XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)item;
				if (xmlSchemaElement.Form == XmlSchemaForm.Unqualified)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlIllegalForm, xmlSchemaElement.Name));
				}
				xmlSchemaElement.Form = XmlSchemaForm.None;
			}
			else if (item is XmlSchemaAttribute)
			{
				XmlSchemaAttribute xmlSchemaAttribute = (XmlSchemaAttribute)item;
				if (xmlSchemaAttribute.Form == XmlSchemaForm.Unqualified)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlIllegalForm, xmlSchemaAttribute.Name));
				}
				xmlSchemaAttribute.Form = XmlSchemaForm.None;
			}
			xmlSchema.Items.Add(item);
			this.AddSchemaImport(ns, referencingNs);
		}

		// Token: 0x0600400E RID: 16398 RVA: 0x001ACB54 File Offset: 0x001AB754
		private void AddSchemaImport(string ns, string referencingNs)
		{
			if (referencingNs == null)
			{
				return;
			}
			if (XmlSchemaExporter.NamespacesEqual(ns, referencingNs))
			{
				return;
			}
			XmlSchema xmlSchema = this._schemas[referencingNs];
			if (xmlSchema == null)
			{
				xmlSchema = this.AddSchema(referencingNs);
			}
			if (this.FindImport(xmlSchema, ns) == null)
			{
				XmlSchemaImport xmlSchemaImport = new XmlSchemaImport();
				if (ns != null && ns.Length > 0)
				{
					xmlSchemaImport.Namespace = ns;
				}
				xmlSchema.Includes.Add(xmlSchemaImport);
			}
		}

		// Token: 0x0600400F RID: 16399 RVA: 0x001ACBB7 File Offset: 0x001AB7B7
		private static bool NamespacesEqual(string ns1, string ns2)
		{
			if (ns1 == null || ns1.Length == 0)
			{
				return ns2 == null || ns2.Length == 0;
			}
			return ns1 == ns2;
		}

		// Token: 0x06004010 RID: 16400 RVA: 0x001ACBDC File Offset: 0x001AB7DC
		private bool SchemaContainsItem(XmlSchemaObject item, string ns)
		{
			XmlSchema xmlSchema = this._schemas[ns];
			return xmlSchema != null && xmlSchema.Items.Contains(item);
		}

		// Token: 0x06004011 RID: 16401 RVA: 0x001ACC08 File Offset: 0x001AB808
		private XmlSchemaImport FindImport(XmlSchema schema, string ns)
		{
			foreach (object obj in schema.Includes)
			{
				if (obj is XmlSchemaImport)
				{
					XmlSchemaImport xmlSchemaImport = (XmlSchemaImport)obj;
					if (XmlSchemaExporter.NamespacesEqual(xmlSchemaImport.Namespace, ns))
					{
						return xmlSchemaImport;
					}
				}
			}
			return null;
		}

		// Token: 0x06004012 RID: 16402 RVA: 0x001ACC7C File Offset: 0x001AB87C
		private void ExportMapping(Mapping mapping, string ns, bool isAny)
		{
			if (mapping is ArrayMapping)
			{
				this.ExportArrayMapping((ArrayMapping)mapping, ns, null);
				return;
			}
			if (mapping is PrimitiveMapping)
			{
				this.ExportPrimitiveMapping((PrimitiveMapping)mapping, ns);
				return;
			}
			if (mapping is StructMapping)
			{
				this.ExportStructMapping((StructMapping)mapping, ns, null);
				return;
			}
			if (mapping is MembersMapping)
			{
				this.ExportMembersMapping((MembersMapping)mapping, ns);
				return;
			}
			if (mapping is SpecialMapping)
			{
				this.ExportSpecialMapping((SpecialMapping)mapping, ns, isAny, null);
				return;
			}
			if (mapping is NullableMapping)
			{
				this.ExportMapping(((NullableMapping)mapping).BaseMapping, ns, isAny);
				return;
			}
			throw new ArgumentException(SR.XmlInternalError, "mapping");
		}

		// Token: 0x06004013 RID: 16403 RVA: 0x001ACD2C File Offset: 0x001AB92C
		private void ExportElementMapping(XmlSchemaElement element, Mapping mapping, string ns, bool isAny)
		{
			if (mapping is ArrayMapping)
			{
				this.ExportArrayMapping((ArrayMapping)mapping, ns, element);
				return;
			}
			if (mapping is PrimitiveMapping)
			{
				PrimitiveMapping primitiveMapping = (PrimitiveMapping)mapping;
				if (primitiveMapping.IsAnonymousType)
				{
					element.SchemaType = this.ExportAnonymousPrimitiveMapping(primitiveMapping);
					return;
				}
				element.SchemaTypeName = this.ExportPrimitiveMapping(primitiveMapping, ns);
				return;
			}
			else
			{
				if (mapping is StructMapping)
				{
					this.ExportStructMapping((StructMapping)mapping, ns, element);
					return;
				}
				if (mapping is MembersMapping)
				{
					element.SchemaType = this.ExportMembersMapping((MembersMapping)mapping, ns);
					return;
				}
				if (mapping is SpecialMapping)
				{
					this.ExportSpecialMapping((SpecialMapping)mapping, ns, isAny, element);
					return;
				}
				if (mapping is NullableMapping)
				{
					this.ExportElementMapping(element, ((NullableMapping)mapping).BaseMapping, ns, isAny);
					return;
				}
				throw new ArgumentException(SR.XmlInternalError, "mapping");
			}
		}

		// Token: 0x06004014 RID: 16404 RVA: 0x001ACE00 File Offset: 0x001ABA00
		private XmlQualifiedName ExportNonXsdPrimitiveMapping(PrimitiveMapping mapping, string ns)
		{
			XmlSchemaSimpleType item = (XmlSchemaSimpleType)mapping.TypeDesc.DataType;
			if (!this.SchemaContainsItem(item, "http://microsoft.com/wsdl/types/"))
			{
				this.AddSchemaItem(item, "http://microsoft.com/wsdl/types/", ns);
			}
			else
			{
				this.AddSchemaImport(mapping.Namespace, ns);
			}
			return new XmlQualifiedName(mapping.TypeDesc.DataType.Name, "http://microsoft.com/wsdl/types/");
		}

		// Token: 0x06004015 RID: 16405 RVA: 0x001ACE64 File Offset: 0x001ABA64
		private XmlSchemaType ExportSpecialMapping(SpecialMapping mapping, string ns, bool isAny, XmlSchemaElement element)
		{
			TypeKind kind = mapping.TypeDesc.Kind;
			if (kind == TypeKind.Node)
			{
				XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
				xmlSchemaComplexType.IsMixed = mapping.TypeDesc.IsMixed;
				XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
				XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
				if (isAny)
				{
					xmlSchemaComplexType.AnyAttribute = new XmlSchemaAnyAttribute();
					xmlSchemaComplexType.IsMixed = true;
					xmlSchemaAny.MaxOccurs = decimal.MaxValue;
				}
				xmlSchemaSequence.Items.Add(xmlSchemaAny);
				xmlSchemaComplexType.Particle = xmlSchemaSequence;
				if (element != null)
				{
					element.SchemaType = xmlSchemaComplexType;
				}
				return xmlSchemaComplexType;
			}
			if (kind != TypeKind.Serializable)
			{
				throw new ArgumentException(SR.XmlInternalError, "mapping");
			}
			SerializableMapping serializableMapping = (SerializableMapping)mapping;
			if (serializableMapping.IsAny)
			{
				XmlSchemaComplexType xmlSchemaComplexType2 = new XmlSchemaComplexType();
				xmlSchemaComplexType2.IsMixed = mapping.TypeDesc.IsMixed;
				XmlSchemaSequence xmlSchemaSequence2 = new XmlSchemaSequence();
				XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
				if (isAny)
				{
					xmlSchemaComplexType2.AnyAttribute = new XmlSchemaAnyAttribute();
					xmlSchemaComplexType2.IsMixed = true;
					xmlSchemaAny2.MaxOccurs = decimal.MaxValue;
				}
				if (serializableMapping.NamespaceList.Length > 0)
				{
					xmlSchemaAny2.Namespace = serializableMapping.NamespaceList;
				}
				xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
				if (serializableMapping.Schemas != null)
				{
					foreach (object obj in serializableMapping.Schemas.Schemas())
					{
						XmlSchema xmlSchema = (XmlSchema)obj;
						if (xmlSchema.TargetNamespace != "http://www.w3.org/2001/XMLSchema")
						{
							this._schemas.Add(xmlSchema, true);
							this.AddSchemaImport(xmlSchema.TargetNamespace, ns);
						}
					}
				}
				xmlSchemaSequence2.Items.Add(xmlSchemaAny2);
				xmlSchemaComplexType2.Particle = xmlSchemaSequence2;
				if (element != null)
				{
					element.SchemaType = xmlSchemaComplexType2;
				}
				return xmlSchemaComplexType2;
			}
			if (serializableMapping.XsiType != null || serializableMapping.XsdType != null)
			{
				XmlSchemaType xmlSchemaType = serializableMapping.XsdType;
				foreach (object obj2 in serializableMapping.Schemas.Schemas())
				{
					XmlSchema xmlSchema2 = (XmlSchema)obj2;
					if (xmlSchema2.TargetNamespace != "http://www.w3.org/2001/XMLSchema")
					{
						this._schemas.Add(xmlSchema2, true);
						this.AddSchemaImport(xmlSchema2.TargetNamespace, ns);
						if (!serializableMapping.XsiType.IsEmpty && serializableMapping.XsiType.Namespace == xmlSchema2.TargetNamespace)
						{
							xmlSchemaType = (XmlSchemaType)xmlSchema2.SchemaTypes[serializableMapping.XsiType];
						}
					}
				}
				if (element != null)
				{
					element.SchemaTypeName = serializableMapping.XsiType;
					if (element.SchemaTypeName.IsEmpty)
					{
						element.SchemaType = xmlSchemaType;
					}
				}
				serializableMapping.CheckDuplicateElement(element, ns);
				return xmlSchemaType;
			}
			if (serializableMapping.Schema != null)
			{
				XmlSchemaComplexType xmlSchemaComplexType3 = new XmlSchemaComplexType();
				XmlSchemaAny xmlSchemaAny3 = new XmlSchemaAny();
				xmlSchemaComplexType3.Particle = new XmlSchemaSequence
				{
					Items = 
					{
						xmlSchemaAny3
					}
				};
				string targetNamespace = serializableMapping.Schema.TargetNamespace;
				xmlSchemaAny3.Namespace = ((targetNamespace == null) ? "" : targetNamespace);
				XmlSchema xmlSchema3 = this._schemas[targetNamespace];
				if (xmlSchema3 == null)
				{
					this._schemas.Add(serializableMapping.Schema);
				}
				else if (xmlSchema3 != serializableMapping.Schema)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlDuplicateNamespace, targetNamespace));
				}
				if (element != null)
				{
					element.SchemaType = xmlSchemaComplexType3;
				}
				serializableMapping.CheckDuplicateElement(element, ns);
				return xmlSchemaComplexType3;
			}
			XmlSchemaComplexType xmlSchemaComplexType4 = new XmlSchemaComplexType();
			XmlSchemaElement xmlSchemaElement = new XmlSchemaElement();
			xmlSchemaElement.RefName = new XmlQualifiedName("schema", "http://www.w3.org/2001/XMLSchema");
			xmlSchemaComplexType4.Particle = new XmlSchemaSequence
			{
				Items = 
				{
					xmlSchemaElement,
					new XmlSchemaAny()
				}
			};
			this.AddSchemaImport("http://www.w3.org/2001/XMLSchema", ns);
			if (element != null)
			{
				element.SchemaType = xmlSchemaComplexType4;
			}
			return xmlSchemaComplexType4;
		}

		// Token: 0x06004016 RID: 16406 RVA: 0x001AD290 File Offset: 0x001ABE90
		private XmlSchemaType ExportMembersMapping(MembersMapping mapping, string ns)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			this.ExportTypeMembers(xmlSchemaComplexType, mapping.Members, mapping.TypeName, ns, false, false);
			if (mapping.XmlnsMember != null)
			{
				this.AddXmlnsAnnotation(xmlSchemaComplexType, mapping.XmlnsMember.Name);
			}
			return xmlSchemaComplexType;
		}

		// Token: 0x06004017 RID: 16407 RVA: 0x001AD2D4 File Offset: 0x001ABED4
		private XmlSchemaType ExportAnonymousPrimitiveMapping(PrimitiveMapping mapping)
		{
			if (mapping is EnumMapping)
			{
				return this.ExportEnumMapping((EnumMapping)mapping, null);
			}
			throw new InvalidOperationException(SR.Format(SR.XmlInternalErrorDetails, "Unsupported anonymous mapping type: " + mapping.ToString()));
		}

		// Token: 0x06004018 RID: 16408 RVA: 0x001AD30C File Offset: 0x001ABF0C
		private XmlQualifiedName ExportPrimitiveMapping(PrimitiveMapping mapping, string ns)
		{
			XmlQualifiedName result;
			if (mapping is EnumMapping)
			{
				XmlSchemaType xmlSchemaType = this.ExportEnumMapping((EnumMapping)mapping, ns);
				result = new XmlQualifiedName(xmlSchemaType.Name, mapping.Namespace);
			}
			else if (mapping.TypeDesc.IsXsdType)
			{
				result = new XmlQualifiedName(mapping.TypeDesc.DataType.Name, "http://www.w3.org/2001/XMLSchema");
			}
			else
			{
				result = this.ExportNonXsdPrimitiveMapping(mapping, ns);
			}
			return result;
		}

		// Token: 0x06004019 RID: 16409 RVA: 0x001AD378 File Offset: 0x001ABF78
		private void ExportArrayMapping(ArrayMapping mapping, string ns, XmlSchemaElement element)
		{
			ArrayMapping arrayMapping = mapping;
			while (arrayMapping.Next != null)
			{
				arrayMapping = arrayMapping.Next;
			}
			XmlSchemaComplexType xmlSchemaComplexType = (XmlSchemaComplexType)this._types[arrayMapping];
			if (xmlSchemaComplexType == null)
			{
				this.CheckForDuplicateType(arrayMapping, arrayMapping.Namespace);
				xmlSchemaComplexType = new XmlSchemaComplexType();
				if (!mapping.IsAnonymousType)
				{
					xmlSchemaComplexType.Name = mapping.TypeName;
					this.AddSchemaItem(xmlSchemaComplexType, mapping.Namespace, ns);
				}
				if (!arrayMapping.IsAnonymousType)
				{
					this._types.Add(arrayMapping, xmlSchemaComplexType);
				}
				XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
				this.ExportElementAccessors(xmlSchemaSequence, mapping.Elements, true, false, mapping.Namespace);
				if (xmlSchemaSequence.Items.Count > 0)
				{
					if (xmlSchemaSequence.Items[0] is XmlSchemaChoice)
					{
						xmlSchemaComplexType.Particle = (XmlSchemaChoice)xmlSchemaSequence.Items[0];
					}
					else
					{
						xmlSchemaComplexType.Particle = xmlSchemaSequence;
					}
				}
			}
			else
			{
				this.AddSchemaImport(mapping.Namespace, ns);
			}
			if (element != null)
			{
				if (mapping.IsAnonymousType)
				{
					element.SchemaType = xmlSchemaComplexType;
					return;
				}
				element.SchemaTypeName = new XmlQualifiedName(xmlSchemaComplexType.Name, mapping.Namespace);
			}
		}

		// Token: 0x0600401A RID: 16410 RVA: 0x001AD490 File Offset: 0x001AC090
		private void ExportElementAccessors(XmlSchemaGroupBase group, ElementAccessor[] accessors, bool repeats, bool valueTypeOptional, string ns)
		{
			if (accessors.Length == 0)
			{
				return;
			}
			if (accessors.Length == 1)
			{
				this.ExportElementAccessor(group, accessors[0], repeats, valueTypeOptional, ns);
				return;
			}
			XmlSchemaChoice xmlSchemaChoice = new XmlSchemaChoice();
			xmlSchemaChoice.MaxOccurs = (repeats ? decimal.MaxValue : 1m);
			xmlSchemaChoice.MinOccurs = (repeats ? 0 : 1);
			for (int i = 0; i < accessors.Length; i++)
			{
				this.ExportElementAccessor(xmlSchemaChoice, accessors[i], false, valueTypeOptional, ns);
			}
			if (xmlSchemaChoice.Items.Count > 0)
			{
				group.Items.Add(xmlSchemaChoice);
			}
		}

		// Token: 0x0600401B RID: 16411 RVA: 0x001AD524 File Offset: 0x001AC124
		private void ExportAttributeAccessor(XmlSchemaComplexType type, AttributeAccessor accessor, bool valueTypeOptional, string ns)
		{
			if (accessor == null)
			{
				return;
			}
			XmlSchemaObjectCollection attributes;
			if (type.ContentModel != null)
			{
				if (type.ContentModel.Content is XmlSchemaComplexContentRestriction)
				{
					attributes = ((XmlSchemaComplexContentRestriction)type.ContentModel.Content).Attributes;
				}
				else if (type.ContentModel.Content is XmlSchemaComplexContentExtension)
				{
					attributes = ((XmlSchemaComplexContentExtension)type.ContentModel.Content).Attributes;
				}
				else
				{
					if (!(type.ContentModel.Content is XmlSchemaSimpleContentExtension))
					{
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidContent, type.ContentModel.Content.GetType().Name));
					}
					attributes = ((XmlSchemaSimpleContentExtension)type.ContentModel.Content).Attributes;
				}
			}
			else
			{
				attributes = type.Attributes;
			}
			if (accessor.IsSpecialXmlNamespace)
			{
				this.AddSchemaImport("http://www.w3.org/XML/1998/namespace", ns);
				attributes.Add(new XmlSchemaAttribute
				{
					Use = XmlSchemaUse.Optional,
					RefName = new XmlQualifiedName(accessor.Name, "http://www.w3.org/XML/1998/namespace")
				});
				return;
			}
			if (accessor.Any)
			{
				if (type.ContentModel == null)
				{
					type.AnyAttribute = new XmlSchemaAnyAttribute();
					return;
				}
				XmlSchemaContent content = type.ContentModel.Content;
				if (content is XmlSchemaComplexContentExtension)
				{
					XmlSchemaComplexContentExtension xmlSchemaComplexContentExtension = (XmlSchemaComplexContentExtension)content;
					xmlSchemaComplexContentExtension.AnyAttribute = new XmlSchemaAnyAttribute();
					return;
				}
				if (content is XmlSchemaComplexContentRestriction)
				{
					XmlSchemaComplexContentRestriction xmlSchemaComplexContentRestriction = (XmlSchemaComplexContentRestriction)content;
					xmlSchemaComplexContentRestriction.AnyAttribute = new XmlSchemaAnyAttribute();
					return;
				}
				if (type.ContentModel.Content is XmlSchemaSimpleContentExtension)
				{
					XmlSchemaSimpleContentExtension xmlSchemaSimpleContentExtension = (XmlSchemaSimpleContentExtension)content;
					xmlSchemaSimpleContentExtension.AnyAttribute = new XmlSchemaAnyAttribute();
					return;
				}
			}
			else
			{
				XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
				xmlSchemaAttribute.Use = XmlSchemaUse.None;
				if (!accessor.HasDefault && !valueTypeOptional && accessor.Mapping.TypeDesc.IsValueType)
				{
					xmlSchemaAttribute.Use = XmlSchemaUse.Required;
				}
				xmlSchemaAttribute.Name = accessor.Name;
				if (accessor.Namespace == null || accessor.Namespace == ns)
				{
					XmlSchema xmlSchema = this._schemas[ns];
					if (xmlSchema == null)
					{
						xmlSchemaAttribute.Form = ((accessor.Form == XmlSchemaForm.Unqualified) ? XmlSchemaForm.None : accessor.Form);
					}
					else
					{
						xmlSchemaAttribute.Form = ((accessor.Form == xmlSchema.AttributeFormDefault) ? XmlSchemaForm.None : accessor.Form);
					}
					attributes.Add(xmlSchemaAttribute);
				}
				else
				{
					if (this._attributes[accessor] == null)
					{
						xmlSchemaAttribute.Use = XmlSchemaUse.None;
						xmlSchemaAttribute.Form = accessor.Form;
						this.AddSchemaItem(xmlSchemaAttribute, accessor.Namespace, ns);
						this._attributes.Add(accessor, accessor);
					}
					attributes.Add(new XmlSchemaAttribute
					{
						Use = XmlSchemaUse.None,
						RefName = new XmlQualifiedName(accessor.Name, accessor.Namespace)
					});
					this.AddSchemaImport(accessor.Namespace, ns);
				}
				if (accessor.Mapping is PrimitiveMapping)
				{
					PrimitiveMapping primitiveMapping = (PrimitiveMapping)accessor.Mapping;
					if (primitiveMapping.IsList)
					{
						XmlSchemaSimpleType xmlSchemaSimpleType = new XmlSchemaSimpleType();
						XmlSchemaSimpleTypeList xmlSchemaSimpleTypeList = new XmlSchemaSimpleTypeList();
						if (primitiveMapping.IsAnonymousType)
						{
							xmlSchemaSimpleTypeList.ItemType = (XmlSchemaSimpleType)this.ExportAnonymousPrimitiveMapping(primitiveMapping);
						}
						else
						{
							xmlSchemaSimpleTypeList.ItemTypeName = this.ExportPrimitiveMapping(primitiveMapping, (accessor.Namespace == null) ? ns : accessor.Namespace);
						}
						xmlSchemaSimpleType.Content = xmlSchemaSimpleTypeList;
						xmlSchemaAttribute.SchemaType = xmlSchemaSimpleType;
					}
					else if (primitiveMapping.IsAnonymousType)
					{
						xmlSchemaAttribute.SchemaType = (XmlSchemaSimpleType)this.ExportAnonymousPrimitiveMapping(primitiveMapping);
					}
					else
					{
						xmlSchemaAttribute.SchemaTypeName = this.ExportPrimitiveMapping(primitiveMapping, (accessor.Namespace == null) ? ns : accessor.Namespace);
					}
				}
				else if (!(accessor.Mapping is SpecialMapping))
				{
					throw new InvalidOperationException(SR.XmlInternalError);
				}
				if (accessor.HasDefault)
				{
					xmlSchemaAttribute.DefaultValue = XmlSchemaExporter.ExportDefaultValue(accessor.Mapping, accessor.Default);
				}
			}
		}

		// Token: 0x0600401C RID: 16412 RVA: 0x001AD8EC File Offset: 0x001AC4EC
		private void ExportElementAccessor(XmlSchemaGroupBase group, ElementAccessor accessor, bool repeats, bool valueTypeOptional, string ns)
		{
			if (accessor.Any && accessor.Name.Length == 0)
			{
				XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
				xmlSchemaAny.MinOccurs = 0m;
				xmlSchemaAny.MaxOccurs = (repeats ? decimal.MaxValue : 1m);
				if (accessor.Namespace != null && accessor.Namespace.Length > 0 && accessor.Namespace != ns)
				{
					xmlSchemaAny.Namespace = accessor.Namespace;
				}
				group.Items.Add(xmlSchemaAny);
				return;
			}
			XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)this._elements[accessor];
			int value = (repeats || accessor.HasDefault || (!accessor.IsNullable && !accessor.Mapping.TypeDesc.IsValueType) || valueTypeOptional) ? 0 : 1;
			decimal maxOccurs = (repeats || accessor.IsUnbounded) ? decimal.MaxValue : 1m;
			if (xmlSchemaElement == null)
			{
				xmlSchemaElement = new XmlSchemaElement();
				xmlSchemaElement.IsNillable = accessor.IsNullable;
				xmlSchemaElement.Name = accessor.Name;
				if (accessor.HasDefault)
				{
					xmlSchemaElement.DefaultValue = XmlSchemaExporter.ExportDefaultValue(accessor.Mapping, accessor.Default);
				}
				if (accessor.IsTopLevelInSchema)
				{
					this._elements.Add(accessor, xmlSchemaElement);
					xmlSchemaElement.Form = accessor.Form;
					this.AddSchemaItem(xmlSchemaElement, accessor.Namespace, ns);
				}
				else
				{
					xmlSchemaElement.MinOccurs = value;
					xmlSchemaElement.MaxOccurs = maxOccurs;
					XmlSchema xmlSchema = this._schemas[ns];
					if (xmlSchema == null)
					{
						xmlSchemaElement.Form = ((accessor.Form == XmlSchemaForm.Qualified) ? XmlSchemaForm.None : accessor.Form);
					}
					else
					{
						xmlSchemaElement.Form = ((accessor.Form == xmlSchema.ElementFormDefault) ? XmlSchemaForm.None : accessor.Form);
					}
				}
				this.ExportElementMapping(xmlSchemaElement, accessor.Mapping, accessor.Namespace, accessor.Any);
			}
			if (accessor.IsTopLevelInSchema)
			{
				XmlSchemaElement xmlSchemaElement2 = new XmlSchemaElement();
				xmlSchemaElement2.RefName = new XmlQualifiedName(accessor.Name, accessor.Namespace);
				xmlSchemaElement2.MinOccurs = value;
				xmlSchemaElement2.MaxOccurs = maxOccurs;
				group.Items.Add(xmlSchemaElement2);
				this.AddSchemaImport(accessor.Namespace, ns);
				return;
			}
			group.Items.Add(xmlSchemaElement);
		}

		// Token: 0x0600401D RID: 16413 RVA: 0x001ADB30 File Offset: 0x001AC730
		internal static string ExportDefaultValue(TypeMapping mapping, object value)
		{
			if (!(mapping is PrimitiveMapping))
			{
				return null;
			}
			if (value == null || value == DBNull.Value)
			{
				return null;
			}
			if (mapping is EnumMapping)
			{
				EnumMapping enumMapping = (EnumMapping)mapping;
				ConstantMapping[] constants = enumMapping.Constants;
				if (!enumMapping.IsFlags)
				{
					for (int i = 0; i < constants.Length; i++)
					{
						if (constants[i].Name == (string)value)
						{
							return constants[i].XmlName;
						}
					}
					return null;
				}
				string[] array = new string[constants.Length];
				long[] array2 = new long[constants.Length];
				Hashtable hashtable = new Hashtable();
				for (int j = 0; j < constants.Length; j++)
				{
					array[j] = constants[j].XmlName;
					array2[j] = 1L << (j & 31);
					hashtable.Add(constants[j].Name, array2[j]);
				}
				long num = XmlCustomFormatter.ToEnum((string)value, hashtable, enumMapping.TypeName, false);
				if (num == 0L)
				{
					return null;
				}
				return XmlCustomFormatter.FromEnum(num, array, array2, mapping.TypeDesc.FullName);
			}
			else
			{
				PrimitiveMapping primitiveMapping = (PrimitiveMapping)mapping;
				if (!primitiveMapping.TypeDesc.HasCustomFormatter)
				{
					if (primitiveMapping.TypeDesc.FormatterName == "String")
					{
						return (string)value;
					}
					Type typeFromHandle = typeof(XmlConvert);
					MethodInfo method = typeFromHandle.GetMethod("ToString", new Type[]
					{
						primitiveMapping.TypeDesc.Type
					});
					if (method != null)
					{
						return (string)method.Invoke(typeFromHandle, new object[]
						{
							value
						});
					}
					throw new InvalidOperationException(SR.Format(SR.XmlInvalidDefaultValue, value, primitiveMapping.TypeDesc.Name));
				}
				else
				{
					string text = XmlCustomFormatter.FromDefaultValue(value, primitiveMapping.TypeDesc.FormatterName);
					if (text == null)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidDefaultValue, value, primitiveMapping.TypeDesc.Name));
					}
					return text;
				}
			}
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x001ADD14 File Offset: 0x001AC914
		private void ExportRootIfNecessary(TypeScope typeScope)
		{
			if (!this._needToExportRoot)
			{
				return;
			}
			foreach (object obj in typeScope.TypeMappings)
			{
				TypeMapping typeMapping = (TypeMapping)obj;
				if (typeMapping is StructMapping && typeMapping.TypeDesc.IsRoot)
				{
					this.ExportDerivedMappings((StructMapping)typeMapping);
				}
				else if (typeMapping is ArrayMapping)
				{
					this.ExportArrayMapping((ArrayMapping)typeMapping, typeMapping.Namespace, null);
				}
				else if (typeMapping is SerializableMapping)
				{
					this.ExportSpecialMapping((SerializableMapping)typeMapping, typeMapping.Namespace, false, null);
				}
			}
		}

		// Token: 0x0600401F RID: 16415 RVA: 0x001ADDCC File Offset: 0x001AC9CC
		private XmlQualifiedName ExportStructMapping(StructMapping mapping, string ns, XmlSchemaElement element)
		{
			if (mapping.TypeDesc.IsRoot)
			{
				this._needToExportRoot = true;
				return XmlQualifiedName.Empty;
			}
			if (mapping.IsAnonymousType)
			{
				if (this._references[mapping] != null)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlCircularReference2, mapping.TypeDesc.Name, "AnonymousType", "false"));
				}
				this._references[mapping] = mapping;
			}
			XmlSchemaComplexType xmlSchemaComplexType = (XmlSchemaComplexType)this._types[mapping];
			if (xmlSchemaComplexType == null)
			{
				if (!mapping.IncludeInSchema)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlCannotIncludeInSchema, mapping.TypeDesc.Name));
				}
				this.CheckForDuplicateType(mapping, mapping.Namespace);
				xmlSchemaComplexType = new XmlSchemaComplexType();
				if (!mapping.IsAnonymousType)
				{
					xmlSchemaComplexType.Name = mapping.TypeName;
					this.AddSchemaItem(xmlSchemaComplexType, mapping.Namespace, ns);
					this._types.Add(mapping, xmlSchemaComplexType);
				}
				xmlSchemaComplexType.IsAbstract = mapping.TypeDesc.IsAbstract;
				bool openModel = mapping.IsOpenModel;
				if (mapping.BaseMapping != null && mapping.BaseMapping.IncludeInSchema)
				{
					if (mapping.BaseMapping.IsAnonymousType)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlAnonymousBaseType, new object[]
						{
							mapping.TypeDesc.Name,
							mapping.BaseMapping.TypeDesc.Name,
							"AnonymousType",
							"false"
						}));
					}
					if (mapping.HasSimpleContent)
					{
						xmlSchemaComplexType.ContentModel = new XmlSchemaSimpleContent
						{
							Content = new XmlSchemaSimpleContentExtension
							{
								BaseTypeName = this.ExportStructMapping(mapping.BaseMapping, mapping.Namespace, null)
							}
						};
					}
					else
					{
						XmlSchemaComplexContentExtension xmlSchemaComplexContentExtension = new XmlSchemaComplexContentExtension();
						xmlSchemaComplexContentExtension.BaseTypeName = this.ExportStructMapping(mapping.BaseMapping, mapping.Namespace, null);
						xmlSchemaComplexType.ContentModel = new XmlSchemaComplexContent
						{
							Content = xmlSchemaComplexContentExtension,
							IsMixed = XmlSchemaImporter.IsMixed((XmlSchemaComplexType)this._types[mapping.BaseMapping])
						};
					}
					openModel = false;
				}
				this.ExportTypeMembers(xmlSchemaComplexType, mapping.Members, mapping.TypeName, mapping.Namespace, mapping.HasSimpleContent, openModel);
				this.ExportDerivedMappings(mapping);
				if (mapping.XmlnsMember != null)
				{
					this.AddXmlnsAnnotation(xmlSchemaComplexType, mapping.XmlnsMember.Name);
				}
			}
			else
			{
				this.AddSchemaImport(mapping.Namespace, ns);
			}
			if (mapping.IsAnonymousType)
			{
				this._references[mapping] = null;
				if (element != null)
				{
					element.SchemaType = xmlSchemaComplexType;
				}
				return XmlQualifiedName.Empty;
			}
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(xmlSchemaComplexType.Name, mapping.Namespace);
			if (element != null)
			{
				element.SchemaTypeName = xmlQualifiedName;
			}
			return xmlQualifiedName;
		}

		// Token: 0x06004020 RID: 16416 RVA: 0x001AE070 File Offset: 0x001ACC70
		private void ExportTypeMembers(XmlSchemaComplexType type, MemberMapping[] members, string name, string ns, bool hasSimpleContent, bool openModel)
		{
			XmlSchemaGroupBase xmlSchemaGroupBase = new XmlSchemaSequence();
			TypeMapping typeMapping = null;
			foreach (MemberMapping memberMapping in members)
			{
				if (!memberMapping.Ignore)
				{
					if (memberMapping.Text != null)
					{
						if (typeMapping != null)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlIllegalMultipleText, name));
						}
						typeMapping = memberMapping.Text.Mapping;
					}
					if (memberMapping.Elements.Length != 0)
					{
						bool repeats = memberMapping.TypeDesc.IsArrayLike && (memberMapping.Elements.Length != 1 || !(memberMapping.Elements[0].Mapping is ArrayMapping));
						bool valueTypeOptional = memberMapping.CheckSpecified != SpecifiedAccessor.None || memberMapping.CheckShouldPersist;
						this.ExportElementAccessors(xmlSchemaGroupBase, memberMapping.Elements, repeats, valueTypeOptional, ns);
					}
				}
			}
			if (xmlSchemaGroupBase.Items.Count > 0)
			{
				if (type.ContentModel != null)
				{
					if (type.ContentModel.Content is XmlSchemaComplexContentRestriction)
					{
						((XmlSchemaComplexContentRestriction)type.ContentModel.Content).Particle = xmlSchemaGroupBase;
					}
					else
					{
						if (!(type.ContentModel.Content is XmlSchemaComplexContentExtension))
						{
							throw new InvalidOperationException(SR.Format(SR.XmlInvalidContent, type.ContentModel.Content.GetType().Name));
						}
						((XmlSchemaComplexContentExtension)type.ContentModel.Content).Particle = xmlSchemaGroupBase;
					}
				}
				else
				{
					type.Particle = xmlSchemaGroupBase;
				}
			}
			if (typeMapping != null)
			{
				if (hasSimpleContent)
				{
					if (typeMapping is PrimitiveMapping && xmlSchemaGroupBase.Items.Count == 0)
					{
						PrimitiveMapping primitiveMapping = (PrimitiveMapping)typeMapping;
						if (primitiveMapping.IsList)
						{
							type.IsMixed = true;
						}
						else
						{
							if (primitiveMapping.IsAnonymousType)
							{
								throw new InvalidOperationException(SR.Format(SR.XmlAnonymousBaseType, new object[]
								{
									typeMapping.TypeDesc.Name,
									primitiveMapping.TypeDesc.Name,
									"AnonymousType",
									"false"
								}));
							}
							XmlSchemaSimpleContent xmlSchemaSimpleContent = new XmlSchemaSimpleContent();
							XmlSchemaSimpleContentExtension xmlSchemaSimpleContentExtension = new XmlSchemaSimpleContentExtension();
							xmlSchemaSimpleContent.Content = xmlSchemaSimpleContentExtension;
							type.ContentModel = xmlSchemaSimpleContent;
							xmlSchemaSimpleContentExtension.BaseTypeName = this.ExportPrimitiveMapping(primitiveMapping, ns);
						}
					}
				}
				else
				{
					type.IsMixed = true;
				}
			}
			bool flag = false;
			for (int j = 0; j < members.Length; j++)
			{
				AttributeAccessor attribute = members[j].Attribute;
				if (attribute != null)
				{
					this.ExportAttributeAccessor(type, members[j].Attribute, members[j].CheckSpecified != SpecifiedAccessor.None || members[j].CheckShouldPersist, ns);
					if (members[j].Attribute.Any)
					{
						flag = true;
					}
				}
			}
			if (openModel && !flag)
			{
				this.ExportAttributeAccessor(type, new AttributeAccessor
				{
					Any = true
				}, false, ns);
			}
		}

		// Token: 0x06004021 RID: 16417 RVA: 0x001AE328 File Offset: 0x001ACF28
		private void ExportDerivedMappings(StructMapping mapping)
		{
			if (mapping.IsAnonymousType)
			{
				return;
			}
			for (StructMapping structMapping = mapping.DerivedMappings; structMapping != null; structMapping = structMapping.NextDerivedMapping)
			{
				if (structMapping.IncludeInSchema)
				{
					this.ExportStructMapping(structMapping, structMapping.Namespace, null);
				}
			}
		}

		// Token: 0x06004022 RID: 16418 RVA: 0x001AE368 File Offset: 0x001ACF68
		private XmlSchemaType ExportEnumMapping(EnumMapping mapping, string ns)
		{
			if (!mapping.IncludeInSchema)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlCannotIncludeInSchema, mapping.TypeDesc.Name));
			}
			XmlSchemaSimpleType xmlSchemaSimpleType = (XmlSchemaSimpleType)this._types[mapping];
			if (xmlSchemaSimpleType == null)
			{
				this.CheckForDuplicateType(mapping, mapping.Namespace);
				xmlSchemaSimpleType = new XmlSchemaSimpleType();
				xmlSchemaSimpleType.Name = mapping.TypeName;
				if (!mapping.IsAnonymousType)
				{
					this._types.Add(mapping, xmlSchemaSimpleType);
					this.AddSchemaItem(xmlSchemaSimpleType, mapping.Namespace, ns);
				}
				XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction = new XmlSchemaSimpleTypeRestriction();
				xmlSchemaSimpleTypeRestriction.BaseTypeName = new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
				for (int i = 0; i < mapping.Constants.Length; i++)
				{
					ConstantMapping constantMapping = mapping.Constants[i];
					XmlSchemaEnumerationFacet xmlSchemaEnumerationFacet = new XmlSchemaEnumerationFacet();
					xmlSchemaEnumerationFacet.Value = constantMapping.XmlName;
					xmlSchemaSimpleTypeRestriction.Facets.Add(xmlSchemaEnumerationFacet);
				}
				if (!mapping.IsFlags)
				{
					xmlSchemaSimpleType.Content = xmlSchemaSimpleTypeRestriction;
				}
				else
				{
					xmlSchemaSimpleType.Content = new XmlSchemaSimpleTypeList
					{
						ItemType = new XmlSchemaSimpleType
						{
							Content = xmlSchemaSimpleTypeRestriction
						}
					};
				}
			}
			if (!mapping.IsAnonymousType)
			{
				this.AddSchemaImport(mapping.Namespace, ns);
			}
			return xmlSchemaSimpleType;
		}

		// Token: 0x06004023 RID: 16419 RVA: 0x001AE49C File Offset: 0x001AD09C
		private void AddXmlnsAnnotation(XmlSchemaComplexType type, string xmlnsMemberName)
		{
			XmlSchemaAnnotation xmlSchemaAnnotation = new XmlSchemaAnnotation();
			XmlSchemaAppInfo xmlSchemaAppInfo = new XmlSchemaAppInfo();
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("keepNamespaceDeclarations");
			if (xmlnsMemberName != null)
			{
				xmlElement.InsertBefore(xmlDocument.CreateTextNode(xmlnsMemberName), null);
			}
			xmlSchemaAppInfo.Markup = new XmlNode[]
			{
				xmlElement
			};
			xmlSchemaAnnotation.Items.Add(xmlSchemaAppInfo);
			type.Annotation = xmlSchemaAnnotation;
		}

		// Token: 0x040022AE RID: 8878
		private readonly XmlSchemas _schemas;

		// Token: 0x040022AF RID: 8879
		private readonly Hashtable _elements = new Hashtable();

		// Token: 0x040022B0 RID: 8880
		private readonly Hashtable _attributes = new Hashtable();

		// Token: 0x040022B1 RID: 8881
		private readonly Hashtable _types = new Hashtable();

		// Token: 0x040022B2 RID: 8882
		private readonly Hashtable _references = new Hashtable();

		// Token: 0x040022B3 RID: 8883
		private bool _needToExportRoot;

		// Token: 0x040022B4 RID: 8884
		private TypeScope _scope;
	}
}
