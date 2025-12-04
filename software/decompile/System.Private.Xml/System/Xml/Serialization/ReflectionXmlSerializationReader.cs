using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Xml.Extensions;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x020005CB RID: 1483
	internal class ReflectionXmlSerializationReader : XmlSerializationReader
	{
		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06003CDA RID: 15578 RVA: 0x001993E5 File Offset: 0x00197FE5
		private static TypeDesc StringTypeDesc { get; } = new TypeScope().GetTypeDesc(typeof(string));

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06003CDB RID: 15579 RVA: 0x001993EC File Offset: 0x00197FEC
		private static TypeDesc QnameTypeDesc { get; } = new TypeScope().GetTypeDesc(typeof(XmlQualifiedName));

		// Token: 0x06003CDC RID: 15580 RVA: 0x001993F3 File Offset: 0x00197FF3
		public ReflectionXmlSerializationReader(XmlMapping mapping, XmlReader xmlReader, XmlDeserializationEvents events, string encodingStyle)
		{
			base.Init(xmlReader, events, encodingStyle, null);
			this._mapping = mapping;
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x00199410 File Offset: 0x00198010
		protected override void InitCallbacks()
		{
			TypeScope scope = this._mapping.Scope;
			foreach (object obj in scope.TypeMappings)
			{
				TypeMapping typeMapping = (TypeMapping)obj;
				if (typeMapping.IsSoap && (typeMapping is StructMapping || typeMapping is EnumMapping || typeMapping is ArrayMapping || typeMapping is NullableMapping) && !typeMapping.TypeDesc.IsRoot)
				{
					base.AddReadCallback(typeMapping.TypeName, typeMapping.Namespace, typeMapping.TypeDesc.Type, this.CreateXmlSerializationReadCallback(typeMapping));
				}
			}
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x00070D8A File Offset: 0x0006F98A
		protected override void InitIDs()
		{
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x001994C8 File Offset: 0x001980C8
		public object ReadObject()
		{
			XmlMapping mapping = this._mapping;
			if (!mapping.IsReadable)
			{
				return null;
			}
			if (!mapping.GenerateSerializer)
			{
				throw new ArgumentException(SR.Format(SR.XmlInternalError, "xmlMapping"));
			}
			XmlTypeMapping xmlTypeMapping = mapping as XmlTypeMapping;
			if (xmlTypeMapping != null)
			{
				return this.GenerateTypeElement(xmlTypeMapping);
			}
			XmlMembersMapping xmlMembersMapping = mapping as XmlMembersMapping;
			if (xmlMembersMapping != null)
			{
				return this.GenerateMembersElement(xmlMembersMapping);
			}
			throw new ArgumentException(SR.Format(SR.XmlInternalError, "xmlMapping"));
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x0019953B File Offset: 0x0019813B
		private object GenerateMembersElement(XmlMembersMapping xmlMembersMapping)
		{
			if (xmlMembersMapping.Accessor.IsSoap)
			{
				return this.GenerateEncodedMembersElement(xmlMembersMapping);
			}
			return this.GenerateLiteralMembersElement(xmlMembersMapping);
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x0019955C File Offset: 0x0019815C
		private object GenerateLiteralMembersElement(XmlMembersMapping xmlMembersMapping)
		{
			ElementAccessor accessor = xmlMembersMapping.Accessor;
			MemberMapping[] members = ((MembersMapping)accessor.Mapping).Members;
			bool hasWrapperElement = ((MembersMapping)accessor.Mapping).HasWrapperElement;
			base.Reader.MoveToContent();
			object[] array = new object[members.Length];
			this.InitializeValueTypes(array, members);
			if (hasWrapperElement)
			{
				string name = accessor.Name;
				string text = (accessor.Form == XmlSchemaForm.Qualified) ? accessor.Namespace : string.Empty;
				base.Reader.MoveToContent();
				while (base.Reader.NodeType != XmlNodeType.EndElement)
				{
					if (base.Reader.NodeType == XmlNodeType.None)
					{
						break;
					}
					if (base.Reader.IsStartElement(accessor.Name, text))
					{
						if (!this.GenerateLiteralMembersElementInternal(members, hasWrapperElement, array))
						{
							continue;
						}
						base.ReadEndElement();
					}
					else
					{
						base.UnknownNode(null, text + ":" + name);
					}
					base.Reader.MoveToContent();
				}
			}
			else
			{
				this.GenerateLiteralMembersElementInternal(members, hasWrapperElement, array);
			}
			return array;
		}

		// Token: 0x06003CE2 RID: 15586 RVA: 0x00199658 File Offset: 0x00198258
		private bool GenerateLiteralMembersElementInternal(MemberMapping[] mappings, bool hasWrapperElement, object[] p)
		{
			ReflectionXmlSerializationReader.Member anyText = null;
			ReflectionXmlSerializationReader.Member anyElement = null;
			ReflectionXmlSerializationReader.Member member = null;
			List<ReflectionXmlSerializationReader.Member> list = new List<ReflectionXmlSerializationReader.Member>();
			List<ReflectionXmlSerializationReader.Member> list2 = new List<ReflectionXmlSerializationReader.Member>();
			List<ReflectionXmlSerializationReader.Member> list3 = new List<ReflectionXmlSerializationReader.Member>();
			for (int i = 0; i < mappings.Length; i++)
			{
				int index = i;
				MemberMapping memberMapping = mappings[index];
				Action<object> source = delegate(object o)
				{
					p[index] = o;
				};
				ReflectionXmlSerializationReader.Member member2 = new ReflectionXmlSerializationReader.Member(memberMapping);
				ReflectionXmlSerializationReader.Member anyMember = new ReflectionXmlSerializationReader.Member(memberMapping);
				if (memberMapping.Xmlns != null)
				{
					XmlSerializerNamespaces xmlns = new XmlSerializerNamespaces();
					p[index] = xmlns;
					member2.XmlnsSource = delegate(string ns, string name)
					{
						xmlns.Add(ns, name);
					};
				}
				member2.Source = source;
				anyMember.Source = source;
				if (memberMapping.CheckSpecified == SpecifiedAccessor.ReadWrite)
				{
					string b = memberMapping.Name + "Specified";
					for (int j = 0; j < mappings.Length; j++)
					{
						if (mappings[j].Name == b)
						{
							int indexJ = j;
							member2.CheckSpecifiedSource = delegate(object o)
							{
								p[indexJ] = o;
							};
						}
					}
				}
				bool flag = false;
				if (memberMapping.Text != null)
				{
					anyText = anyMember;
				}
				if (memberMapping.Attribute != null && memberMapping.Attribute.Any)
				{
					anyMember.Collection = new ReflectionXmlSerializationReader.CollectionMember();
					anyMember.ArraySource = anyMember.Source;
					anyMember.Source = delegate(object item)
					{
						anyMember.Collection.Add(item);
					};
					member = anyMember;
				}
				if (memberMapping.Attribute != null || memberMapping.Xmlns != null)
				{
					list3.Add(member2);
				}
				else if (memberMapping.Text != null)
				{
					list2.Add(member2);
				}
				if (!memberMapping.IsSequence)
				{
					Action<object> <>9__5;
					for (int k = 0; k < memberMapping.Elements.Length; k++)
					{
						if (memberMapping.Elements[k].Any && memberMapping.Elements[k].Name.Length == 0)
						{
							anyElement = anyMember;
							if (memberMapping.Attribute == null && memberMapping.Text == null)
							{
								anyMember.Collection = new ReflectionXmlSerializationReader.CollectionMember();
								ReflectionXmlSerializationReader.Member anyMember2 = anyMember;
								Action<object> arraySource;
								if ((arraySource = <>9__5) == null)
								{
									arraySource = (<>9__5 = delegate(object item)
									{
										anyMember.Collection.Add(item);
									});
								}
								anyMember2.ArraySource = arraySource;
								list2.Add(anyMember);
							}
							flag = true;
							break;
						}
					}
				}
				if (memberMapping.Attribute != null || memberMapping.Text != null || flag)
				{
					list.Add(anyMember);
				}
				else if (memberMapping.TypeDesc.IsArrayLike && (memberMapping.Elements.Length != 1 || !(memberMapping.Elements[0].Mapping is ArrayMapping)))
				{
					anyMember.Collection = new ReflectionXmlSerializationReader.CollectionMember();
					anyMember.ArraySource = delegate(object item)
					{
						anyMember.Collection.Add(item);
					};
					list.Add(anyMember);
					list2.Add(anyMember);
				}
				else
				{
					list.Add(member2);
				}
			}
			ReflectionXmlSerializationReader.Member[] array = list.ToArray();
			ReflectionXmlSerializationReader.Member[] array2 = list2.ToArray();
			if (array.Length != 0 && array[0].Mapping.IsReturnValue)
			{
				base.IsReturnValue = true;
			}
			if (list3.Count > 0)
			{
				ReflectionXmlSerializationReader.Member[] members = list3.ToArray();
				object obj = null;
				this.WriteAttributes(members, member, new UnknownNodeAction(base.UnknownNode), ref obj);
				base.Reader.MoveToElement();
			}
			if (hasWrapperElement)
			{
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					return false;
				}
				base.Reader.ReadStartElement();
			}
			base.Reader.MoveToContent();
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				this.WriteMemberElements(array, new UnknownNodeAction(base.UnknownNode), new UnknownNodeAction(base.UnknownNode), anyElement, anyText, null, null);
				base.Reader.MoveToContent();
			}
			foreach (ReflectionXmlSerializationReader.Member member3 in array2)
			{
				object obj2 = null;
				this.SetCollectionObjectWithCollectionMember(ref obj2, member3.Collection, member3.Mapping.TypeDesc.Type);
				member3.Source(obj2);
			}
			if (member != null)
			{
				object obj3 = null;
				this.SetCollectionObjectWithCollectionMember(ref obj3, member.Collection, member.Mapping.TypeDesc.Type);
				member.ArraySource(obj3);
			}
			return true;
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x00199B48 File Offset: 0x00198748
		private void InitializeValueTypes(object[] p, MemberMapping[] mappings)
		{
			for (int i = 0; i < mappings.Length; i++)
			{
				if (mappings[i].TypeDesc.IsValueType)
				{
					if (mappings[i].TypeDesc.IsOptionalValue && mappings[i].TypeDesc.BaseTypeDesc.UseReflection)
					{
						p[i] = null;
					}
					else
					{
						p[i] = this.ReflectionCreateObject(mappings[i].TypeDesc.Type);
					}
				}
			}
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x00199BB4 File Offset: 0x001987B4
		private object GenerateEncodedMembersElement(XmlMembersMapping xmlMembersMapping)
		{
			ElementAccessor accessor = xmlMembersMapping.Accessor;
			MembersMapping membersMapping = (MembersMapping)accessor.Mapping;
			MemberMapping[] members = membersMapping.Members;
			bool hasWrapperElement = membersMapping.HasWrapperElement;
			bool writeAccessors = membersMapping.WriteAccessors;
			base.Reader.MoveToContent();
			object[] p = new object[members.Length];
			this.InitializeValueTypes(p, members);
			bool flag = true;
			if (hasWrapperElement)
			{
				base.Reader.MoveToContent();
				while (base.Reader.NodeType == XmlNodeType.Element)
				{
					string attribute = base.Reader.GetAttribute("root", "http://schemas.xmlsoap.org/soap/encoding/");
					if (attribute == null || XmlConvert.ToBoolean(attribute))
					{
						break;
					}
					base.ReadReferencedElement();
					base.Reader.MoveToContent();
				}
				if (membersMapping.ValidateRpcWrapperElement)
				{
					string name = accessor.Name;
					string ns = (accessor.Form == XmlSchemaForm.Qualified) ? accessor.Namespace : string.Empty;
					if (!this.XmlNodeEqual(base.Reader, name, ns))
					{
						throw base.CreateUnknownNodeException();
					}
				}
				flag = base.Reader.IsEmptyElement;
				base.Reader.ReadStartElement();
			}
			ReflectionXmlSerializationReader.Member[] array = new ReflectionXmlSerializationReader.Member[members.Length];
			for (int i = 0; i < members.Length; i++)
			{
				int index = i;
				MemberMapping memberMapping = members[index];
				ReflectionXmlSerializationReader.Member member = new ReflectionXmlSerializationReader.Member(memberMapping);
				member.Source = delegate(object value)
				{
					p[index] = value;
				};
				array[index] = member;
				if (memberMapping.CheckSpecified == SpecifiedAccessor.ReadWrite)
				{
					string b = memberMapping.Name + "Specified";
					for (int j = 0; j < members.Length; j++)
					{
						if (members[j].Name == b)
						{
							int indexOfSpecifiedMember = j;
							member.CheckSpecifiedSource = delegate(object value)
							{
								p[indexOfSpecifiedMember] = value;
							};
							break;
						}
					}
				}
			}
			XmlSerializationReader.Fixup fixup = this.WriteMemberFixupBegin(array, p);
			if (array.Length != 0 && array[0].Mapping.IsReturnValue)
			{
				base.IsReturnValue = true;
			}
			List<ReflectionXmlSerializationReader.CheckTypeSource> list = null;
			if (!hasWrapperElement && !writeAccessors)
			{
				list = new List<ReflectionXmlSerializationReader.CheckTypeSource>();
			}
			base.Reader.MoveToContent();
			UnknownNodeAction <>9__2;
			UnknownNodeAction <>9__3;
			UnknownNodeAction <>9__4;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				UnknownNodeAction unknownNodeAction2;
				if (list == null)
				{
					UnknownNodeAction unknownNodeAction;
					if ((unknownNodeAction = <>9__2) == null)
					{
						unknownNodeAction = (<>9__2 = delegate(object _)
						{
							this.UnknownNode(p);
						});
					}
					unknownNodeAction2 = unknownNodeAction;
				}
				else
				{
					UnknownNodeAction unknownNodeAction3;
					if ((unknownNodeAction3 = <>9__3) == null)
					{
						unknownNodeAction3 = (<>9__3 = delegate(object _)
						{
							if (this.Reader.GetAttribute("id", null) != null)
							{
								this.ReadReferencedElement();
								return;
							}
							this.UnknownNode(p);
						});
					}
					unknownNodeAction2 = unknownNodeAction3;
				}
				ReflectionXmlSerializationReader.Member[] expectedMembers = array;
				UnknownNodeAction elementElseAction = unknownNodeAction2;
				UnknownNodeAction elseAction;
				if ((elseAction = <>9__4) == null)
				{
					elseAction = (<>9__4 = delegate(object _)
					{
						this.UnknownNode(p);
					});
				}
				this.WriteMemberElements(expectedMembers, elementElseAction, elseAction, null, null, fixup, list);
				base.Reader.MoveToContent();
			}
			if (!flag)
			{
				base.ReadEndElement();
			}
			if (list != null)
			{
				foreach (ReflectionXmlSerializationReader.CheckTypeSource checkTypeSource in list)
				{
					bool isReferenced = true;
					bool isObject = checkTypeSource.IsObject;
					object obj = isObject ? checkTypeSource.RefObject : base.GetTarget((string)checkTypeSource.RefObject);
					if (obj != null)
					{
						ReflectionXmlSerializationReader.CheckTypeSource checkTypeSource2 = new ReflectionXmlSerializationReader.CheckTypeSource
						{
							RefObject = obj,
							Type = obj.GetType(),
							Id = null
						};
						this.WriteMemberElementsIf(array, null, delegate(object _)
						{
							isReferenced = false;
						}, fixup, checkTypeSource2);
						if (isObject & isReferenced)
						{
							base.Referenced(obj);
						}
					}
				}
			}
			base.ReadReferencedElements();
			return p;
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x00199F98 File Offset: 0x00198B98
		private object GenerateTypeElement(XmlTypeMapping xmlTypeMapping)
		{
			ElementAccessor accessor = xmlTypeMapping.Accessor;
			TypeMapping mapping = accessor.Mapping;
			base.Reader.MoveToContent();
			MemberMapping memberMapping = new MemberMapping();
			memberMapping.TypeDesc = mapping.TypeDesc;
			memberMapping.Elements = new ElementAccessor[]
			{
				accessor
			};
			ReflectionXmlSerializationReader.ObjectHolder holder = new ReflectionXmlSerializationReader.ObjectHolder();
			ReflectionXmlSerializationReader.Member member = new ReflectionXmlSerializationReader.Member(memberMapping);
			member.Source = delegate(object value)
			{
				holder.Object = value;
			};
			member.GetSource = (() => holder.Object);
			UnknownNodeAction elementElseAction = new UnknownNodeAction(this.CreateUnknownNodeException);
			UnknownNodeAction elseAction = new UnknownNodeAction(base.UnknownNode);
			this.WriteMemberElements(new ReflectionXmlSerializationReader.Member[]
			{
				member
			}, elementElseAction, elseAction, accessor.Any ? member : null, null, null, null);
			object @object = holder.Object;
			if (accessor.IsSoap)
			{
				base.Referenced(@object);
				base.ReadReferencedElements();
			}
			return @object;
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x0019A08C File Offset: 0x00198C8C
		private void WriteMemberElements(ReflectionXmlSerializationReader.Member[] expectedMembers, UnknownNodeAction elementElseAction, UnknownNodeAction elseAction, ReflectionXmlSerializationReader.Member anyElement, ReflectionXmlSerializationReader.Member anyText, XmlSerializationReader.Fixup fixup = null, List<ReflectionXmlSerializationReader.CheckTypeSource> checkTypeHrefsSource = null)
		{
			bool flag = checkTypeHrefsSource != null;
			if (base.Reader.NodeType != XmlNodeType.Element)
			{
				if (anyText == null || anyText.Mapping == null || !this.WriteMemberText(anyText))
				{
					this.ProcessUnknownNode(elseAction);
				}
				return;
			}
			if (!flag)
			{
				this.WriteMemberElementsIf(expectedMembers, anyElement, elementElseAction, fixup, null);
				return;
			}
			if (base.Reader.GetAttribute("root", "http://schemas.xmlsoap.org/soap/encoding/") == "0")
			{
				elementElseAction(null);
				return;
			}
			this.WriteMemberElementsCheckType(checkTypeHrefsSource);
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x0019A110 File Offset: 0x00198D10
		private void WriteMemberElementsCheckType(List<ReflectionXmlSerializationReader.CheckTypeSource> checkTypeHrefsSource)
		{
			string text;
			object obj = base.ReadReferencingElement(null, null, true, out text);
			ReflectionXmlSerializationReader.CheckTypeSource checkTypeSource = new ReflectionXmlSerializationReader.CheckTypeSource();
			if (text != null)
			{
				checkTypeSource.RefObject = text;
				checkTypeSource.IsObject = false;
				checkTypeHrefsSource.Add(checkTypeSource);
				return;
			}
			if (obj != null)
			{
				checkTypeSource.RefObject = obj;
				checkTypeSource.IsObject = true;
				checkTypeHrefsSource.Add(checkTypeSource);
			}
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x0019A160 File Offset: 0x00198D60
		private void ProcessUnknownNode(UnknownNodeAction action)
		{
			if (action != null)
			{
				action(null);
			}
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x0019A16C File Offset: 0x00198D6C
		private void WriteMembers(ref object o, ReflectionXmlSerializationReader.Member[] members, UnknownNodeAction elementElseAction, UnknownNodeAction elseAction, ReflectionXmlSerializationReader.Member anyElement, ReflectionXmlSerializationReader.Member anyText)
		{
			base.Reader.MoveToContent();
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				this.WriteMemberElements(members, elementElseAction, elseAction, anyElement, anyText, null, null);
				base.Reader.MoveToContent();
			}
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x0019A1C0 File Offset: 0x00198DC0
		private void SetCollectionObjectWithCollectionMember([NotNull] ref object collection, ReflectionXmlSerializationReader.CollectionMember collectionMember, Type collectionType)
		{
			if (collectionType.IsArray)
			{
				Array array = collection as Array;
				Array array2;
				if (array != null && array.Length == collectionMember.Count)
				{
					array2 = array;
				}
				else
				{
					Type elementType = collectionType.GetElementType();
					array2 = Array.CreateInstance(elementType, collectionMember.Count);
				}
				for (int i = 0; i < collectionMember.Count; i++)
				{
					array2.SetValue(collectionMember[i], i);
				}
				collection = array2;
				return;
			}
			if (collection == null)
			{
				collection = this.ReflectionCreateObject(collectionType);
			}
			ReflectionXmlSerializationReader.AddObjectsIntoTargetCollection(collection, collectionMember, collectionType);
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x0019A240 File Offset: 0x00198E40
		private static void AddObjectsIntoTargetCollection(object targetCollection, List<object> sourceCollection, Type targetCollectionType)
		{
			IList list = targetCollection as IList;
			if (list != null)
			{
				using (List<object>.Enumerator enumerator = sourceCollection.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object value = enumerator.Current;
						list.Add(value);
					}
					return;
				}
			}
			MethodInfo method = targetCollectionType.GetMethod("Add");
			if (method == null)
			{
				throw new InvalidOperationException(SR.XmlInternalError);
			}
			object[] array = new object[1];
			foreach (object obj in sourceCollection)
			{
				array[0] = obj;
				method.Invoke(targetCollection, array);
			}
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x0019A30C File Offset: 0x00198F0C
		private static ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate GetSetMemberValueDelegate(object o, string memberName)
		{
			Tuple<Type, string> key = Tuple.Create<Type, string>(o.GetType(), memberName);
			ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate setMemberValueDelegate;
			if (!ReflectionXmlSerializationReader.s_setMemberValueDelegateCache.TryGetValue(key, out setMemberValueDelegate))
			{
				MemberInfo member = ReflectionXmlSerializationHelper.GetMember(o.GetType(), memberName);
				PropertyInfo propertyInfo = member as PropertyInfo;
				Type type;
				if (propertyInfo != null)
				{
					type = propertyInfo.PropertyType;
				}
				else
				{
					FieldInfo fieldInfo = member as FieldInfo;
					if (fieldInfo == null)
					{
						throw new InvalidOperationException(SR.XmlInternalError);
					}
					type = fieldInfo.FieldType;
				}
				MethodInfo method = typeof(ReflectionXmlSerializationReaderHelper).GetMethod("GetSetMemberValueDelegateWithType", BindingFlags.Static | BindingFlags.Public);
				MethodInfo methodInfo = method.MakeGenericMethod(new Type[]
				{
					o.GetType(),
					type
				});
				Func<MemberInfo, ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate> func = (Func<MemberInfo, ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate>)methodInfo.CreateDelegate(typeof(Func<MemberInfo, ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate>));
				setMemberValueDelegate = func(member);
				ReflectionXmlSerializationReader.s_setMemberValueDelegateCache.TryAdd(key, setMemberValueDelegate);
			}
			return setMemberValueDelegate;
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x0019A3E0 File Offset: 0x00198FE0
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

		// Token: 0x06003CEE RID: 15598 RVA: 0x0019A41C File Offset: 0x0019901C
		private bool WriteMemberText(ReflectionXmlSerializationReader.Member anyText)
		{
			MemberMapping mapping = anyText.Mapping;
			if (base.Reader.NodeType == XmlNodeType.Text || base.Reader.NodeType == XmlNodeType.CDATA || base.Reader.NodeType == XmlNodeType.Whitespace || base.Reader.NodeType == XmlNodeType.SignificantWhitespace)
			{
				TextAccessor text = mapping.Text;
				SpecialMapping specialMapping = text.Mapping as SpecialMapping;
				object obj;
				if (specialMapping != null)
				{
					if (specialMapping.TypeDesc.Kind != TypeKind.Node)
					{
						throw new InvalidOperationException(SR.XmlInternalError);
					}
					obj = base.Document.CreateTextNode(base.Reader.ReadString());
				}
				else if (mapping.TypeDesc.IsArrayLike)
				{
					if (text.Mapping.TypeDesc.CollapseWhitespace)
					{
						obj = base.CollapseWhitespace(base.Reader.ReadString());
					}
					else
					{
						obj = base.Reader.ReadString();
					}
				}
				else if (text.Mapping.TypeDesc == ReflectionXmlSerializationReader.StringTypeDesc || text.Mapping.TypeDesc.FormatterName == "String")
				{
					obj = base.ReadString(null, text.Mapping.TypeDesc.CollapseWhitespace);
				}
				else
				{
					obj = this.WritePrimitive(text.Mapping, (object state) => ((ReflectionXmlSerializationReader)state).Reader.ReadString(), this);
				}
				anyText.Source(obj);
				return true;
			}
			return false;
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x00070238 File Offset: 0x0006EE38
		private bool IsSequence(ReflectionXmlSerializationReader.Member[] members)
		{
			return false;
		}

		// Token: 0x06003CF0 RID: 15600 RVA: 0x0019A584 File Offset: 0x00199184
		private void WriteMemberElementsIf(ReflectionXmlSerializationReader.Member[] expectedMembers, ReflectionXmlSerializationReader.Member anyElementMember, UnknownNodeAction elementElseAction, XmlSerializationReader.Fixup fixup = null, ReflectionXmlSerializationReader.CheckTypeSource checkTypeSource = null)
		{
			bool flag = checkTypeSource != null;
			bool flag2 = this.IsSequence(expectedMembers);
			ElementAccessor elementAccessor = null;
			ReflectionXmlSerializationReader.Member member = null;
			bool flag3 = false;
			int elementIndex = -1;
			foreach (ReflectionXmlSerializationReader.Member member2 in expectedMembers)
			{
				if (member2.Mapping.Xmlns == null && !member2.Mapping.Ignore && (!flag2 || (!member2.Mapping.IsText && !member2.Mapping.IsAttribute)))
				{
					for (int j = 0; j < member2.Mapping.Elements.Length; j++)
					{
						ElementAccessor elementAccessor2 = member2.Mapping.Elements[j];
						string a = (elementAccessor2.Form == XmlSchemaForm.Qualified) ? elementAccessor2.Namespace : string.Empty;
						if (flag)
						{
							NullableMapping nullableMapping = elementAccessor2.Mapping as NullableMapping;
							Type type;
							if (nullableMapping != null)
							{
								TypeDesc typeDesc = nullableMapping.BaseMapping.TypeDesc;
								type = typeDesc.Type;
							}
							else
							{
								type = elementAccessor2.Mapping.TypeDesc.Type;
							}
							if (type.IsAssignableFrom(checkTypeSource.Type))
							{
								flag3 = true;
							}
						}
						else if (elementAccessor2.Name == base.Reader.LocalName && a == base.Reader.NamespaceURI)
						{
							flag3 = true;
						}
						if (flag3)
						{
							elementAccessor = elementAccessor2;
							member = member2;
							elementIndex = j;
							break;
						}
					}
					if (flag3)
					{
						break;
					}
				}
			}
			if (flag3)
			{
				if (!flag)
				{
					string defaultNamespace = (elementAccessor.Form == XmlSchemaForm.Qualified) ? elementAccessor.Namespace : string.Empty;
					bool flag4 = member.Mapping.TypeDesc.IsArrayLike && !member.Mapping.TypeDesc.IsArray;
					this.WriteElement(elementAccessor, member.Mapping.CheckSpecified == SpecifiedAccessor.ReadWrite, flag4 && member.Mapping.TypeDesc.IsNullable, member.Mapping.ReadOnly, defaultNamespace, member.FixupIndex, elementIndex, fixup, member);
					return;
				}
				member.Source(checkTypeSource.RefObject);
				if (member.FixupIndex >= 0)
				{
					fixup.Ids[member.FixupIndex] = checkTypeSource.Id;
					return;
				}
			}
			else
			{
				if (anyElementMember != null && anyElementMember.Mapping != null)
				{
					MemberMapping mapping = anyElementMember.Mapping;
					foreach (ElementAccessor elementAccessor3 in mapping.Elements)
					{
						if (elementAccessor3.Any && elementAccessor3.Name.Length == 0)
						{
							string defaultNamespace2 = (elementAccessor3.Form == XmlSchemaForm.Qualified) ? elementAccessor3.Namespace : string.Empty;
							this.WriteElement(elementAccessor3, mapping.CheckSpecified == SpecifiedAccessor.ReadWrite, false, false, defaultNamespace2, -1, -1, fixup, anyElementMember);
							return;
						}
					}
					return;
				}
				this.ProcessUnknownNode(elementElseAction);
			}
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x0019A858 File Offset: 0x00199458
		private object WriteElement(ElementAccessor element, bool checkSpecified, bool checkForNull, bool readOnly, string defaultNamespace, int fixupIndex = -1, int elementIndex = -1, XmlSerializationReader.Fixup fixup = null, ReflectionXmlSerializationReader.Member member = null)
		{
			object obj = null;
			ArrayMapping arrayMapping = element.Mapping as ArrayMapping;
			if (arrayMapping != null)
			{
				obj = this.WriteArray(arrayMapping, readOnly, element.IsNullable, defaultNamespace, fixupIndex, fixup, member);
			}
			else
			{
				NullableMapping nullableMapping = element.Mapping as NullableMapping;
				if (nullableMapping != null)
				{
					obj = this.WriteNullableMethod(nullableMapping, true, defaultNamespace);
				}
				else if (!element.Mapping.IsSoap && element.Mapping is PrimitiveMapping)
				{
					if (element.IsNullable && base.ReadNull())
					{
						if (element.Mapping.TypeDesc.IsValueType)
						{
							obj = this.ReflectionCreateObject(element.Mapping.TypeDesc.Type);
						}
						else
						{
							obj = null;
						}
					}
					else if (element.Default != null && element.Default != DBNull.Value && element.Mapping.TypeDesc.IsValueType && base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
					}
					else if (element.Mapping.TypeDesc.Type == typeof(TimeSpan) && base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						obj = default(TimeSpan);
					}
					else if (element.Mapping.TypeDesc == ReflectionXmlSerializationReader.QnameTypeDesc)
					{
						obj = base.ReadElementQualifiedName();
					}
					else if (element.Mapping.TypeDesc.FormatterName == "ByteArrayBase64")
					{
						obj = base.ToByteArrayBase64(false);
					}
					else if (element.Mapping.TypeDesc.FormatterName == "ByteArrayHex")
					{
						obj = base.ToByteArrayHex(false);
					}
					else
					{
						Func<object, string> readFunc = (object state) => ((XmlReader)state).ReadElementContentAsString();
						obj = this.WritePrimitive(element.Mapping, readFunc, base.Reader);
					}
				}
				else if (element.Mapping is StructMapping || (element.Mapping.IsSoap && element.Mapping is PrimitiveMapping))
				{
					TypeMapping mapping = element.Mapping;
					if (mapping.IsSoap)
					{
						object obj2 = (fixupIndex >= 0) ? base.ReadReferencingElement(mapping.TypeName, mapping.Namespace, out fixup.Ids[fixupIndex]) : base.ReadReferencedElement(mapping.TypeName, mapping.Namespace);
						if (!mapping.TypeDesc.IsValueType || obj2 != null)
						{
							obj = obj2;
							base.Referenced(obj);
						}
						if (fixupIndex >= 0)
						{
							if (member == null)
							{
								throw new InvalidOperationException(SR.XmlInternalError);
							}
							member.Source(obj);
							return obj;
						}
					}
					else if (checkForNull && member.Source == null && member.ArraySource == null)
					{
						base.Reader.Skip();
					}
					else
					{
						obj = this.WriteStructMethod((StructMapping)mapping, mapping.TypeDesc.IsNullable && element.IsNullable, true, defaultNamespace);
					}
				}
				else
				{
					SpecialMapping specialMapping = element.Mapping as SpecialMapping;
					if (specialMapping == null)
					{
						throw new InvalidOperationException(SR.XmlInternalError);
					}
					TypeKind kind = specialMapping.TypeDesc.Kind;
					if (kind != TypeKind.Node)
					{
						if (kind != TypeKind.Serializable)
						{
							throw new InvalidOperationException(SR.XmlInternalError);
						}
						SerializableMapping serializableMapping = (SerializableMapping)element.Mapping;
						bool flag = true;
						if (serializableMapping.DerivedMappings != null)
						{
							XmlQualifiedName xsiType = base.GetXsiType();
							if (!(xsiType == null) && !this.QNameEqual(xsiType, serializableMapping.XsiType.Name, serializableMapping.XsiType.Namespace, defaultNamespace))
							{
								flag = false;
							}
						}
						if (flag)
						{
							bool wrappedAny = !element.Any && ReflectionXmlSerializationReader.IsWildcard(serializableMapping);
							obj = base.ReadSerializable((IXmlSerializable)this.ReflectionCreateObject(serializableMapping.TypeDesc.Type), wrappedAny);
						}
						if (serializableMapping.DerivedMappings != null)
						{
							throw new NotImplementedException("sm.DerivedMappings != null");
						}
					}
					else
					{
						bool flag2 = specialMapping.TypeDesc.FullName == typeof(XmlDocument).FullName;
						if (flag2)
						{
							obj = base.ReadXmlDocument(!element.Any);
						}
						else
						{
							obj = base.ReadXmlNode(!element.Any);
						}
					}
				}
			}
			if (member != null)
			{
				Action<object> choiceSource = member.ChoiceSource;
				if (choiceSource != null)
				{
					choiceSource(element.Name);
				}
			}
			if (member != null && member.ArraySource != null)
			{
				if (member != null)
				{
					member.ArraySource(obj);
				}
			}
			else
			{
				if (member != null)
				{
					Action<object> source = member.Source;
					if (source != null)
					{
						source(obj);
					}
				}
				if (member != null)
				{
					Action<object> checkSpecifiedSource = member.CheckSpecifiedSource;
					if (checkSpecifiedSource != null)
					{
						checkSpecifiedSource(true);
					}
				}
			}
			return obj;
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x0019AD10 File Offset: 0x00199910
		private XmlSerializationReadCallback CreateXmlSerializationReadCallback(TypeMapping mapping)
		{
			ReflectionXmlSerializationReader.<>c__DisplayClass32_0 CS$<>8__locals1 = new ReflectionXmlSerializationReader.<>c__DisplayClass32_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.mapping = mapping;
			CS$<>8__locals1.structMapping = (CS$<>8__locals1.mapping as StructMapping);
			if (CS$<>8__locals1.structMapping != null)
			{
				return () => CS$<>8__locals1.<>4__this.WriteStructMethod(CS$<>8__locals1.structMapping, CS$<>8__locals1.mapping.TypeDesc.IsNullable, true, null);
			}
			ReflectionXmlSerializationReader.<>c__DisplayClass32_1 CS$<>8__locals2 = new ReflectionXmlSerializationReader.<>c__DisplayClass32_1();
			CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
			CS$<>8__locals2.enumMapping = (CS$<>8__locals2.CS$<>8__locals1.mapping as EnumMapping);
			if (CS$<>8__locals2.enumMapping != null)
			{
				return () => CS$<>8__locals2.CS$<>8__locals1.<>4__this.WriteEnumMethodSoap(CS$<>8__locals2.enumMapping);
			}
			NullableMapping nullableMapping = CS$<>8__locals2.CS$<>8__locals1.mapping as NullableMapping;
			if (nullableMapping != null)
			{
				return () => CS$<>8__locals2.CS$<>8__locals1.<>4__this.WriteNullableMethod(nullableMapping, false, null);
			}
			return new XmlSerializationReadCallback(this.DummyReadArrayMethod);
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x00070D8A File Offset: 0x0006F98A
		private static void NoopAction(object o)
		{
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x0019ADD8 File Offset: 0x001999D8
		private object DummyReadArrayMethod()
		{
			base.UnknownNode(null);
			return null;
		}

		// Token: 0x06003CF5 RID: 15605 RVA: 0x0019ADE4 File Offset: 0x001999E4
		private static Type GetMemberType(MemberInfo memberInfo)
		{
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			Type result;
			if (fieldInfo != null)
			{
				result = fieldInfo.FieldType;
			}
			else
			{
				PropertyInfo propertyInfo = memberInfo as PropertyInfo;
				if (propertyInfo == null)
				{
					throw new InvalidOperationException(SR.XmlInternalError);
				}
				result = propertyInfo.PropertyType;
			}
			return result;
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x0019AE24 File Offset: 0x00199A24
		private static bool IsWildcard(SpecialMapping mapping)
		{
			SerializableMapping serializableMapping = mapping as SerializableMapping;
			if (serializableMapping != null)
			{
				return serializableMapping.IsAny;
			}
			return mapping.TypeDesc.CanBeElementValue;
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x0019AE50 File Offset: 0x00199A50
		private object WriteArray(ArrayMapping arrayMapping, bool readOnly, bool isNullable, string defaultNamespace, int fixupIndex = -1, XmlSerializationReader.Fixup fixup = null, ReflectionXmlSerializationReader.Member member = null)
		{
			object obj = null;
			if (arrayMapping.IsSoap)
			{
				object obj2;
				if (fixupIndex >= 0)
				{
					obj2 = base.ReadReferencingElement(arrayMapping.TypeName, arrayMapping.Namespace, out fixup.Ids[fixupIndex]);
				}
				else
				{
					obj2 = base.ReadReferencedElement(arrayMapping.TypeName, arrayMapping.Namespace);
				}
				TypeDesc typeDesc = arrayMapping.TypeDesc;
				if (obj2 != null)
				{
					if (typeDesc.IsEnumerable || typeDesc.IsCollection)
					{
						this.WriteAddCollectionFixup(member.GetSource, member.Source, obj2, typeDesc, readOnly);
						member.Source = new Action<object>(ReflectionXmlSerializationReader.NoopAction);
					}
					else
					{
						if (member == null)
						{
							throw new InvalidOperationException(SR.XmlInternalError);
						}
						member.Source(obj2);
					}
				}
				obj = obj2;
			}
			else if (!base.ReadNull())
			{
				MemberMapping memberMapping = new MemberMapping
				{
					Elements = arrayMapping.Elements,
					TypeDesc = arrayMapping.TypeDesc,
					ReadOnly = readOnly
				};
				Type type = memberMapping.TypeDesc.Type;
				obj = this.ReflectionCreateObject(memberMapping.TypeDesc.Type);
				if (memberMapping.ChoiceIdentifier != null)
				{
					throw new NotImplementedException("memberMapping.ChoiceIdentifier != null");
				}
				ReflectionXmlSerializationReader.Member arrayMember = new ReflectionXmlSerializationReader.Member(memberMapping);
				arrayMember.Collection = new ReflectionXmlSerializationReader.CollectionMember();
				arrayMember.ArraySource = delegate(object item)
				{
					arrayMember.Collection.Add(item);
				};
				if ((readOnly && obj == null) || base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
				}
				else
				{
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						this.WriteMemberElements(new ReflectionXmlSerializationReader.Member[]
						{
							arrayMember
						}, new UnknownNodeAction(base.UnknownNode), new UnknownNodeAction(base.UnknownNode), null, null, null, null);
						base.Reader.MoveToContent();
					}
					base.ReadEndElement();
				}
				this.SetCollectionObjectWithCollectionMember(ref obj, arrayMember.Collection, type);
			}
			return obj;
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x0019B060 File Offset: 0x00199C60
		private object WritePrimitive(TypeMapping mapping, Func<object, string> readFunc, object funcState)
		{
			EnumMapping enumMapping = mapping as EnumMapping;
			if (enumMapping != null)
			{
				return this.WriteEnumMethod(enumMapping, readFunc, funcState);
			}
			if (mapping.TypeDesc == ReflectionXmlSerializationReader.StringTypeDesc)
			{
				return readFunc(funcState);
			}
			if (mapping.TypeDesc.FormatterName == "String")
			{
				if (mapping.TypeDesc.CollapseWhitespace)
				{
					return base.CollapseWhitespace(readFunc(funcState));
				}
				return readFunc(funcState);
			}
			else
			{
				if (!mapping.TypeDesc.HasCustomFormatter)
				{
					string s = readFunc(funcState);
					string formatterName = mapping.TypeDesc.FormatterName;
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
											return XmlConvert.ToInt64(s);
										}
									}
								}
								else if (formatterName == "Char")
								{
									return XmlConvert.ToChar(s);
								}
							}
							else if (formatterName == "SByte")
							{
								return XmlConvert.ToSByte(s);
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
										return XmlConvert.ToUInt16(s);
									}
								}
							}
							else if (formatterName == "Int16")
							{
								return XmlConvert.ToInt16(s);
							}
						}
						else if (num != 1324880019U)
						{
							if (num == 2386971688U)
							{
								if (formatterName == "Double")
								{
									return XmlConvert.ToDouble(s);
								}
							}
						}
						else if (formatterName == "UInt64")
						{
							return XmlConvert.ToUInt64(s);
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
										return XmlConvert.ToInt32(s);
									}
								}
							}
							else if (formatterName == "TimeSpan")
							{
								return XmlConvert.ToTimeSpan(s);
							}
						}
						else if (num != 2779444460U)
						{
							if (num == 2898774828U)
							{
								if (formatterName == "Guid")
								{
									return XmlConvert.ToGuid(s);
								}
							}
						}
						else if (formatterName == "Decimal")
						{
							return XmlConvert.ToDecimal(s);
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
									return XmlConvert.ToUInt32(s);
								}
							}
						}
						else if (formatterName == "Byte")
						{
							return XmlConvert.ToByte(s);
						}
					}
					else if (num != 3969205087U)
					{
						if (num == 4051133705U)
						{
							if (formatterName == "Single")
							{
								return XmlConvert.ToSingle(s);
							}
						}
					}
					else if (formatterName == "Boolean")
					{
						return XmlConvert.ToBoolean(s);
					}
					throw new InvalidOperationException(SR.Format(SR.XmlInternalErrorDetails, "unknown FormatterName: " + mapping.TypeDesc.FormatterName));
				}
				string methodName = "To" + mapping.TypeDesc.FormatterName;
				MethodInfo method = typeof(XmlSerializationReader).GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, new Type[]
				{
					typeof(string)
				});
				if (method == null)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlInternalErrorDetails, "unknown FormatterName: " + mapping.TypeDesc.FormatterName));
				}
				return method.Invoke(this, new object[]
				{
					readFunc(funcState)
				});
			}
		}

		// Token: 0x06003CF9 RID: 15609 RVA: 0x0019B4E5 File Offset: 0x0019A0E5
		private object WriteStructMethod(StructMapping mapping, bool isNullable, bool checkType, string defaultNamespace)
		{
			if (mapping.IsSoap)
			{
				return this.WriteEncodedStructMethod(mapping);
			}
			return this.WriteLiteralStructMethod(mapping, isNullable, checkType, defaultNamespace);
		}

		// Token: 0x06003CFA RID: 15610 RVA: 0x0019B504 File Offset: 0x0019A104
		private object WriteNullableMethod(NullableMapping nullableMapping, bool checkType, string defaultNamespace)
		{
			object result = Activator.CreateInstance(nullableMapping.TypeDesc.Type);
			if (!base.ReadNull())
			{
				result = this.WriteElement(new ElementAccessor
				{
					Mapping = nullableMapping.BaseMapping,
					Any = false,
					IsNullable = nullableMapping.BaseMapping.TypeDesc.IsNullable
				}, false, false, false, defaultNamespace, -1, -1, null, null);
			}
			return result;
		}

		// Token: 0x06003CFB RID: 15611 RVA: 0x0019B56C File Offset: 0x0019A16C
		private object WriteEnumMethod(EnumMapping mapping, Func<object, string> readFunc, object funcState)
		{
			string source = readFunc(funcState);
			return this.WriteEnumMethod(mapping, source);
		}

		// Token: 0x06003CFC RID: 15612 RVA: 0x0019B58C File Offset: 0x0019A18C
		private object WriteEnumMethodSoap(EnumMapping mapping)
		{
			string source = base.Reader.ReadElementString();
			return this.WriteEnumMethod(mapping, source);
		}

		// Token: 0x06003CFD RID: 15613 RVA: 0x0019B5B0 File Offset: 0x0019A1B0
		private object WriteEnumMethod(EnumMapping mapping, string source)
		{
			if (mapping.IsFlags)
			{
				Hashtable h = this.WriteHashtable(mapping, mapping.TypeDesc.Name);
				return Enum.ToObject(mapping.TypeDesc.Type, XmlSerializationReader.ToEnum(source, h, mapping.TypeDesc.Name));
			}
			foreach (ConstantMapping constantMapping in mapping.Constants)
			{
				if (string.Equals(constantMapping.XmlName, source))
				{
					return Enum.Parse(mapping.TypeDesc.Type, constantMapping.Name);
				}
			}
			throw base.CreateUnknownConstantException(source, mapping.TypeDesc.Type);
		}

		// Token: 0x06003CFE RID: 15614 RVA: 0x0019B64C File Offset: 0x0019A24C
		private Hashtable WriteHashtable(EnumMapping mapping, string name)
		{
			Hashtable hashtable = new Hashtable();
			ConstantMapping[] constants = mapping.Constants;
			for (int i = 0; i < constants.Length; i++)
			{
				hashtable.Add(constants[i].XmlName, constants[i].Value);
			}
			return hashtable;
		}

		// Token: 0x06003CFF RID: 15615 RVA: 0x0019B690 File Offset: 0x0019A290
		private object ReflectionCreateObject(Type type)
		{
			object result;
			if (type.IsArray)
			{
				result = Activator.CreateInstance(type, new object[]
				{
					32
				});
			}
			else
			{
				ConstructorInfo defaultConstructor = this.GetDefaultConstructor(type);
				if (defaultConstructor != null)
				{
					result = defaultConstructor.Invoke(Array.Empty<object>());
				}
				else
				{
					result = Activator.CreateInstance(type);
				}
			}
			return result;
		}

		// Token: 0x06003D00 RID: 15616 RVA: 0x0019B6E8 File Offset: 0x0019A2E8
		private ConstructorInfo GetDefaultConstructor(Type type)
		{
			if (type.IsValueType)
			{
				return null;
			}
			return ReflectionXmlSerializationReader.FindDefaultConstructor(type.GetTypeInfo());
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x0019B70C File Offset: 0x0019A30C
		private static ConstructorInfo FindDefaultConstructor(TypeInfo ti)
		{
			foreach (ConstructorInfo constructorInfo in ti.DeclaredConstructors)
			{
				if (!constructorInfo.IsStatic && constructorInfo.GetParameters().Length == 0)
				{
					return constructorInfo;
				}
			}
			return null;
		}

		// Token: 0x06003D02 RID: 15618 RVA: 0x0019B76C File Offset: 0x0019A36C
		private object WriteEncodedStructMethod(StructMapping structMapping)
		{
			if (structMapping.TypeDesc.IsRoot)
			{
				return null;
			}
			if (structMapping.TypeDesc.IsAbstract)
			{
				throw base.CreateAbstractTypeException(structMapping.TypeName, structMapping.Namespace);
			}
			object o = this.ReflectionCreateObject(structMapping.TypeDesc.Type);
			MemberMapping[] settableMembers = TypeScope.GetSettableMembers(structMapping);
			ReflectionXmlSerializationReader.Member[] array = new ReflectionXmlSerializationReader.Member[settableMembers.Length];
			for (int i = 0; i < settableMembers.Length; i++)
			{
				MemberMapping mapping = settableMembers[i];
				ReflectionXmlSerializationReader.Member member = new ReflectionXmlSerializationReader.Member(mapping);
				TypeDesc typeDesc = member.Mapping.TypeDesc;
				if (typeDesc.IsCollection || typeDesc.IsEnumerable)
				{
					member.Source = delegate(object value)
					{
						this.WriteAddCollectionFixup(o, member, value);
					};
				}
				else if (!member.Mapping.ReadOnly)
				{
					ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate setterDelegate = ReflectionXmlSerializationReader.GetSetMemberValueDelegate(o, member.Mapping.MemberInfo.Name);
					member.Source = delegate(object value)
					{
						setterDelegate(o, value);
					};
				}
				else
				{
					member.Source = new Action<object>(ReflectionXmlSerializationReader.NoopAction);
				}
				array[i] = member;
			}
			XmlSerializationReader.Fixup fixup = this.WriteMemberFixupBegin(array, o);
			UnknownNodeAction elseCall = delegate(object _)
			{
				this.UnknownNode(o);
			};
			this.WriteAttributes(array, null, elseCall, ref o);
			base.Reader.MoveToElement();
			if (base.Reader.IsEmptyElement)
			{
				base.Reader.Skip();
				return o;
			}
			base.Reader.ReadStartElement();
			base.Reader.MoveToContent();
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				this.WriteMemberElements(array, new UnknownNodeAction(base.UnknownNode), new UnknownNodeAction(base.UnknownNode), null, null, fixup, null);
				base.Reader.MoveToContent();
			}
			base.ReadEndElement();
			return o;
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x0019B9C4 File Offset: 0x0019A5C4
		private XmlSerializationReader.Fixup WriteMemberFixupBegin(ReflectionXmlSerializationReader.Member[] members, object o)
		{
			int num = 0;
			foreach (ReflectionXmlSerializationReader.Member member in members)
			{
				if (member.Mapping.Elements.Length != 0)
				{
					TypeMapping mapping = member.Mapping.Elements[0].Mapping;
					if (mapping is StructMapping || mapping is ArrayMapping || mapping is PrimitiveMapping || mapping is NullableMapping)
					{
						member.MultiRef = true;
						member.FixupIndex = num++;
					}
				}
			}
			XmlSerializationReader.Fixup fixup;
			if (num > 0)
			{
				fixup = new XmlSerializationReader.Fixup(o, this.CreateWriteFixupMethod(members), num);
				base.AddFixup(fixup);
			}
			else
			{
				fixup = null;
			}
			return fixup;
		}

		// Token: 0x06003D04 RID: 15620 RVA: 0x0019BA64 File Offset: 0x0019A664
		private XmlSerializationFixupCallback CreateWriteFixupMethod(ReflectionXmlSerializationReader.Member[] members)
		{
			return delegate(object fixupObject)
			{
				XmlSerializationReader.Fixup fixup = (XmlSerializationReader.Fixup)fixupObject;
				string[] ids = fixup.Ids;
				foreach (ReflectionXmlSerializationReader.Member member in members)
				{
					if (member.MultiRef)
					{
						int fixupIndex = member.FixupIndex;
						if (ids[fixupIndex] != null)
						{
							object target = this.GetTarget(ids[fixupIndex]);
							member.Source(target);
						}
					}
				}
			};
		}

		// Token: 0x06003D05 RID: 15621 RVA: 0x0019BA94 File Offset: 0x0019A694
		private void WriteAddCollectionFixup(object o, ReflectionXmlSerializationReader.Member member, object memberValue)
		{
			TypeDesc typeDesc = member.Mapping.TypeDesc;
			bool readOnly = member.Mapping.ReadOnly;
			Func<object> getSource = () => this.GetMemberValue(o, member.Mapping.MemberInfo);
			ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate setterDelegate = ReflectionXmlSerializationReader.GetSetMemberValueDelegate(o, member.Mapping.MemberInfo.Name);
			Action<object> setSource = delegate(object value)
			{
				setterDelegate(o, value);
			};
			this.WriteAddCollectionFixup(getSource, setSource, memberValue, typeDesc, readOnly);
		}

		// Token: 0x06003D06 RID: 15622 RVA: 0x0019BB2C File Offset: 0x0019A72C
		private object WriteAddCollectionFixup(Func<object> getSource, Action<object> setSource, object memberValue, TypeDesc typeDesc, bool readOnly)
		{
			object obj = getSource();
			if (obj == null)
			{
				if (readOnly)
				{
					throw base.CreateReadOnlyCollectionException(typeDesc.CSharpName);
				}
				obj = this.ReflectionCreateObject(typeDesc.Type);
				setSource(obj);
			}
			XmlSerializationReader.CollectionFixup fixup = new XmlSerializationReader.CollectionFixup(obj, new XmlSerializationCollectionFixupCallback(this.GetCreateCollectionOfObjectsCallback(typeDesc.Type).Invoke), memberValue);
			base.AddFixup(fixup);
			return obj;
		}

		// Token: 0x06003D07 RID: 15623 RVA: 0x0019BB94 File Offset: 0x0019A794
		private XmlSerializationCollectionFixupCallback GetCreateCollectionOfObjectsCallback(Type collectionType)
		{
			return delegate(object collection, object collectionItems)
			{
				if (collectionItems == null)
				{
					return;
				}
				if (collection == null)
				{
					return;
				}
				List<object> list = new List<object>();
				IEnumerable enumerable = collectionItems as IEnumerable;
				if (enumerable != null)
				{
					using (IEnumerator enumerator = enumerable.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object item = enumerator.Current;
							list.Add(item);
						}
						goto IL_58;
					}
					goto IL_4D;
					IL_58:
					ReflectionXmlSerializationReader.AddObjectsIntoTargetCollection(collection, list, collectionType);
					return;
				}
				IL_4D:
				throw new InvalidOperationException(SR.XmlInternalError);
			};
		}

		// Token: 0x06003D08 RID: 15624 RVA: 0x0019BBBC File Offset: 0x0019A7BC
		private object WriteLiteralStructMethod(StructMapping structMapping, bool isNullable, bool checkType, string defaultNamespace)
		{
			XmlQualifiedName xmlQualifiedName = checkType ? base.GetXsiType() : null;
			bool flag = false;
			if (isNullable)
			{
				flag = base.ReadNull();
			}
			if (checkType)
			{
				if (structMapping.TypeDesc.IsRoot && flag)
				{
					if (xmlQualifiedName != null)
					{
						return base.ReadTypedNull(xmlQualifiedName);
					}
					if (structMapping.TypeDesc.IsValueType)
					{
						return this.ReflectionCreateObject(structMapping.TypeDesc.Type);
					}
					return null;
				}
				else
				{
					object result = null;
					if (xmlQualifiedName == null || (!structMapping.TypeDesc.IsRoot && this.QNameEqual(xmlQualifiedName, structMapping.TypeName, structMapping.Namespace, defaultNamespace)))
					{
						if (structMapping.TypeDesc.IsRoot)
						{
							return base.ReadTypedPrimitive(new XmlQualifiedName("anyType", "http://www.w3.org/2001/XMLSchema"));
						}
					}
					else
					{
						if (this.WriteDerivedTypes(out result, structMapping, xmlQualifiedName, defaultNamespace, checkType, isNullable))
						{
							return result;
						}
						if (structMapping.TypeDesc.IsRoot && this.WriteEnumAndArrayTypes(out result, structMapping, xmlQualifiedName, defaultNamespace))
						{
							return result;
						}
						if (structMapping.TypeDesc.IsRoot)
						{
							return base.ReadTypedPrimitive(xmlQualifiedName);
						}
						throw base.CreateUnknownTypeException(xmlQualifiedName);
					}
				}
			}
			if (structMapping.TypeDesc.IsNullable && flag)
			{
				return null;
			}
			if (structMapping.TypeDesc.IsAbstract)
			{
				throw base.CreateAbstractTypeException(structMapping.TypeName, structMapping.Namespace);
			}
			if (structMapping.TypeDesc.Type != null && typeof(XmlSchemaObject).IsAssignableFrom(structMapping.TypeDesc.Type))
			{
				throw new NotImplementedException("XmlSchemaObject");
			}
			object o = this.ReflectionCreateObject(structMapping.TypeDesc.Type);
			MemberMapping[] settableMembers = TypeScope.GetSettableMembers(structMapping);
			MemberMapping memberMapping = null;
			MemberMapping memberMapping2 = null;
			ReflectionXmlSerializationReader.Member anyAttribute = null;
			ReflectionXmlSerializationReader.Member anyElement = null;
			ReflectionXmlSerializationReader.Member anyText = null;
			bool flag2 = structMapping.HasExplicitSequence();
			List<ReflectionXmlSerializationReader.Member> list = new List<ReflectionXmlSerializationReader.Member>(settableMembers.Length);
			List<MemberMapping> list2 = new List<MemberMapping>(settableMembers.Length);
			for (int i = 0; i < settableMembers.Length; i++)
			{
				MemberMapping memberMapping3 = settableMembers[i];
				ReflectionXmlSerializationReader.Member member = new ReflectionXmlSerializationReader.Member(memberMapping3);
				if (memberMapping3.Text != null)
				{
					memberMapping = memberMapping3;
				}
				if (memberMapping3.Attribute != null)
				{
					member.Source = delegate(object value)
					{
						this.SetOrAddValueToMember(o, value, member.Mapping.MemberInfo);
					};
					if (memberMapping3.Attribute.Any)
					{
						anyAttribute = member;
					}
				}
				if (!flag2)
				{
					for (int j = 0; j < memberMapping3.Elements.Length; j++)
					{
						if (memberMapping3.Elements[j].Any && (memberMapping3.Elements[j].Name == null || memberMapping3.Elements[j].Name.Length == 0))
						{
							memberMapping2 = memberMapping3;
							break;
						}
					}
				}
				else if (memberMapping3.IsParticle && !memberMapping3.IsSequence)
				{
					StructMapping structMapping2;
					structMapping.FindDeclaringMapping(memberMapping3, out structMapping2, structMapping.TypeName);
					throw new InvalidOperationException(SR.Format(SR.XmlSequenceHierarchy, new object[]
					{
						structMapping.TypeDesc.FullName,
						memberMapping3.Name,
						structMapping2.TypeDesc.FullName,
						"Order"
					}));
				}
				if (memberMapping3.TypeDesc.IsArrayLike)
				{
					if (member.Source == null && memberMapping3.TypeDesc.IsArrayLike && (memberMapping3.Elements.Length != 1 || !(memberMapping3.Elements[0].Mapping is ArrayMapping)))
					{
						member.Source = delegate(object item)
						{
							if (member.Collection == null)
							{
								member.Collection = new ReflectionXmlSerializationReader.CollectionMember();
							}
							member.Collection.Add(item);
						};
						member.ArraySource = member.Source;
					}
					else
					{
						bool isArray = memberMapping3.TypeDesc.IsArray;
					}
				}
				if (member.Source == null)
				{
					PropertyInfo pi = member.Mapping.MemberInfo as PropertyInfo;
					if (pi != null && typeof(IList).IsAssignableFrom(pi.PropertyType) && (pi.SetMethod == null || !pi.SetMethod.IsPublic))
					{
						member.Source = delegate(object value)
						{
							IList list3 = (IList)pi.GetValue(o);
							IList list4 = value as IList;
							if (list4 != null)
							{
								using (IEnumerator enumerator = list4.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										object value2 = enumerator.Current;
										list3.Add(value2);
									}
									return;
								}
							}
							list3.Add(value);
						};
					}
					else if (member.Mapping.Xmlns != null)
					{
						XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
						ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate setMemberValueDelegate = ReflectionXmlSerializationReader.GetSetMemberValueDelegate(o, member.Mapping.Name);
						setMemberValueDelegate(o, xmlSerializerNamespaces);
						member.XmlnsSource = delegate(string ns, string name)
						{
							xmlSerializerNamespaces.Add(ns, name);
						};
					}
					else
					{
						ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate setterDelegate = ReflectionXmlSerializationReader.GetSetMemberValueDelegate(o, member.Mapping.Name);
						member.Source = delegate(object value)
						{
							setterDelegate(o, value);
						};
					}
				}
				if (member.Mapping.CheckSpecified == SpecifiedAccessor.ReadWrite)
				{
					member.CheckSpecifiedSource = delegate(object _)
					{
						string str = member.Mapping.Name + "Specified";
						MethodInfo method = o.GetType().GetMethod("set_" + str);
						if (method != null)
						{
							method.Invoke(o, new object[]
							{
								true
							});
						}
					};
				}
				ChoiceIdentifierAccessor choice = memberMapping3.ChoiceIdentifier;
				if (choice != null && o != null)
				{
					member.ChoiceSource = delegate(object elementNameObject)
					{
						string b = elementNameObject as string;
						foreach (string text in choice.MemberIds)
						{
							if (text == b)
							{
								object value = Enum.Parse(choice.Mapping.TypeDesc.Type, text);
								this.SetOrAddValueToMember(o, value, choice.MemberInfo);
								return;
							}
						}
					};
				}
				list2.Add(memberMapping3);
				list.Add(member);
				if (memberMapping3 == memberMapping2)
				{
					anyElement = member;
				}
				else if (memberMapping3 == memberMapping)
				{
					anyText = member;
				}
			}
			ReflectionXmlSerializationReader.Member[] array = list.ToArray();
			MemberMapping[] array2 = list2.ToArray();
			UnknownNodeAction unknownNodeAction = delegate(object _)
			{
				this.UnknownNode(o);
			};
			this.WriteAttributes(array, anyAttribute, unknownNodeAction, ref o);
			base.Reader.MoveToElement();
			if (base.Reader.IsEmptyElement)
			{
				base.Reader.Skip();
				return o;
			}
			base.Reader.ReadStartElement();
			bool flag3 = this.IsSequence(array);
			this.WriteMembers(ref o, array, unknownNodeAction, unknownNodeAction, anyElement, anyText);
			foreach (ReflectionXmlSerializationReader.Member member3 in array)
			{
				if (member3.Collection != null)
				{
					MemberInfo[] member2 = o.GetType().GetMember(member3.Mapping.Name);
					MemberInfo memberInfo = member2[0];
					object val = null;
					this.SetCollectionObjectWithCollectionMember(ref val, member3.Collection, member3.Mapping.TypeDesc.Type);
					ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate setMemberValueDelegate2 = ReflectionXmlSerializationReader.GetSetMemberValueDelegate(o, memberInfo.Name);
					setMemberValueDelegate2(o, val);
				}
			}
			base.ReadEndElement();
			return o;
		}

		// Token: 0x06003D09 RID: 15625 RVA: 0x0019C2F4 File Offset: 0x0019AEF4
		private bool WriteEnumAndArrayTypes(out object o, StructMapping mapping, XmlQualifiedName xsiType, string defaultNamespace)
		{
			foreach (object obj in this._mapping.Scope.TypeMappings)
			{
				EnumMapping enumMapping = obj as EnumMapping;
				if (enumMapping != null)
				{
					if (this.QNameEqual(xsiType, enumMapping.TypeName, enumMapping.Namespace, defaultNamespace))
					{
						base.Reader.ReadStartElement();
						Func<object, string> readFunc = delegate(object state)
						{
							ReflectionXmlSerializationReader reflectionXmlSerializationReader = (ReflectionXmlSerializationReader)state;
							return reflectionXmlSerializationReader.CollapseWhitespace(reflectionXmlSerializationReader.Reader.ReadString());
						};
						o = this.WriteEnumMethod(enumMapping, readFunc, this);
						base.ReadEndElement();
						return true;
					}
				}
				else
				{
					ArrayMapping arrayMapping = obj as ArrayMapping;
					if (arrayMapping != null && this.QNameEqual(xsiType, arrayMapping.TypeName, arrayMapping.Namespace, defaultNamespace))
					{
						o = this.WriteArray(arrayMapping, false, false, defaultNamespace, -1, null, null);
						return true;
					}
				}
			}
			o = null;
			return false;
		}

		// Token: 0x06003D0A RID: 15626 RVA: 0x0019C3F8 File Offset: 0x0019AFF8
		private bool WriteDerivedTypes(out object o, StructMapping mapping, XmlQualifiedName xsiType, string defaultNamespace, bool checkType, bool isNullable)
		{
			for (StructMapping structMapping = mapping.DerivedMappings; structMapping != null; structMapping = structMapping.NextDerivedMapping)
			{
				if (this.QNameEqual(xsiType, structMapping.TypeName, structMapping.Namespace, defaultNamespace))
				{
					o = this.WriteStructMethod(structMapping, isNullable, checkType, defaultNamespace);
					return true;
				}
				if (this.WriteDerivedTypes(out o, structMapping, xsiType, defaultNamespace, checkType, isNullable))
				{
					return true;
				}
			}
			o = null;
			return false;
		}

		// Token: 0x06003D0B RID: 15627 RVA: 0x0019C458 File Offset: 0x0019B058
		private void WriteAttributes(ReflectionXmlSerializationReader.Member[] members, ReflectionXmlSerializationReader.Member anyAttribute, UnknownNodeAction elseCall, ref object o)
		{
			ReflectionXmlSerializationReader.Member member = null;
			List<AttributeAccessor> list = new List<AttributeAccessor>();
			foreach (ReflectionXmlSerializationReader.Member member2 in members)
			{
				if (member2.Mapping.Xmlns != null)
				{
					member = member2;
					IL_1BA:
					while (base.Reader.MoveToNextAttribute())
					{
						bool flag = false;
						foreach (ReflectionXmlSerializationReader.Member member3 in members)
						{
							if (member3.Mapping.Xmlns == null && !member3.Mapping.Ignore)
							{
								AttributeAccessor attribute = member3.Mapping.Attribute;
								if (attribute != null && !attribute.Any)
								{
									list.Add(attribute);
									if (attribute.IsSpecialXmlNamespace)
									{
										flag = this.XmlNodeEqual(base.Reader, attribute.Name, "http://www.w3.org/XML/1998/namespace");
									}
									else
									{
										flag = this.XmlNodeEqual(base.Reader, attribute.Name, (attribute.Form == XmlSchemaForm.Qualified) ? attribute.Namespace : string.Empty);
									}
									if (flag)
									{
										this.WriteAttribute(member3, null);
										flag = true;
										break;
									}
								}
							}
						}
						if (!flag)
						{
							bool flag2 = false;
							if (member != null)
							{
								if (base.IsXmlnsAttribute(base.Reader.Name))
								{
									member.XmlnsSource((base.Reader.Name.Length == 5) ? string.Empty : base.Reader.LocalName, base.Reader.Value);
								}
								else
								{
									flag2 = true;
								}
							}
							else if (!base.IsXmlnsAttribute(base.Reader.Name))
							{
								flag2 = true;
							}
							if (flag2)
							{
								if (anyAttribute != null)
								{
									XmlAttribute attr = base.Document.ReadNode(base.Reader) as XmlAttribute;
									base.ParseWsdlArrayType(attr);
									this.WriteAttribute(anyAttribute, attr);
								}
								else
								{
									elseCall(o);
								}
							}
						}
					}
					return;
				}
			}
			goto IL_1BA;
		}

		// Token: 0x06003D0C RID: 15628 RVA: 0x0019C630 File Offset: 0x0019B230
		private void WriteAttribute(ReflectionXmlSerializationReader.Member member, object attr = null)
		{
			AttributeAccessor attribute = member.Mapping.Attribute;
			SpecialMapping specialMapping = attribute.Mapping as SpecialMapping;
			object obj;
			if (specialMapping != null)
			{
				if (specialMapping.TypeDesc.Kind == TypeKind.Attribute)
				{
					obj = attr;
				}
				else
				{
					if (specialMapping.TypeDesc.CanBeAttributeValue)
					{
						throw new NotImplementedException("special.TypeDesc.CanBeAttributeValue");
					}
					throw new InvalidOperationException(SR.XmlInternalError);
				}
			}
			else if (attribute.IsList)
			{
				string value = base.Reader.Value;
				string[] array = value.Split(null);
				Array array2 = Array.CreateInstance(member.Mapping.TypeDesc.Type.GetElementType(), array.Length);
				int j;
				int i;
				for (i = 0; i < array.Length; i = j + 1)
				{
					array2.SetValue(this.WritePrimitive(attribute.Mapping, (object state) => ((string[])state)[i], array), i);
					j = i;
				}
				obj = array2;
			}
			else
			{
				obj = this.WritePrimitive(attribute.Mapping, (object state) => ((XmlReader)state).Value, base.Reader);
			}
			member.Source(obj);
			if (member.Mapping.CheckSpecified == SpecifiedAccessor.ReadWrite)
			{
				Action<object> checkSpecifiedSource = member.CheckSpecifiedSource;
				if (checkSpecifiedSource == null)
				{
					return;
				}
				checkSpecifiedSource(null);
			}
		}

		// Token: 0x06003D0D RID: 15629 RVA: 0x0019C790 File Offset: 0x0019B390
		private void SetOrAddValueToMember(object o, object value, MemberInfo memberInfo)
		{
			Type memberType = ReflectionXmlSerializationReader.GetMemberType(memberInfo);
			if (memberType == value.GetType())
			{
				ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate setMemberValueDelegate = ReflectionXmlSerializationReader.GetSetMemberValueDelegate(o, memberInfo.Name);
				setMemberValueDelegate(o, value);
				return;
			}
			if (memberType.IsArray)
			{
				this.AddItemInArrayMember(o, memberInfo, memberType, value);
				return;
			}
			ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate setMemberValueDelegate2 = ReflectionXmlSerializationReader.GetSetMemberValueDelegate(o, memberInfo.Name);
			setMemberValueDelegate2(o, value);
		}

		// Token: 0x06003D0E RID: 15630 RVA: 0x0019C7F0 File Offset: 0x0019B3F0
		private void AddItemInArrayMember(object o, MemberInfo memberInfo, Type memberType, object item)
		{
			Array array = (Array)this.GetMemberValue(o, memberInfo);
			int num;
			if (array == null)
			{
				num = 0;
			}
			else
			{
				num = array.Length;
			}
			Array array2 = Array.CreateInstance(memberType.GetElementType(), num + 1);
			if (array != null)
			{
				Array.Copy(array, array2, num);
			}
			array2.SetValue(item, num);
			ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate setMemberValueDelegate = ReflectionXmlSerializationReader.GetSetMemberValueDelegate(o, memberInfo.Name);
			setMemberValueDelegate(o, array2);
		}

		// Token: 0x06003D0F RID: 15631 RVA: 0x0019C851 File Offset: 0x0019B451
		private bool XmlNodeEqual(XmlReader source, string name, string ns)
		{
			return source.LocalName == name && string.Equals(source.NamespaceURI, ns);
		}

		// Token: 0x06003D10 RID: 15632 RVA: 0x0019C86F File Offset: 0x0019B46F
		private bool QNameEqual(XmlQualifiedName xsiType, string name, string ns, string defaultNamespace)
		{
			return xsiType.Name == name && string.Equals(xsiType.Namespace, defaultNamespace);
		}

		// Token: 0x06003D11 RID: 15633 RVA: 0x0019C88E File Offset: 0x0019B48E
		private void CreateUnknownNodeException(object o)
		{
			base.CreateUnknownNodeException();
		}

		// Token: 0x0400216D RID: 8557
		private readonly XmlMapping _mapping;

		// Token: 0x0400216E RID: 8558
		private static readonly ConcurrentDictionary<Tuple<Type, string>, ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate> s_setMemberValueDelegateCache = new ConcurrentDictionary<Tuple<Type, string>, ReflectionXmlSerializationReaderHelper.SetMemberValueDelegate>();

		// Token: 0x020005CC RID: 1484
		internal class CollectionMember : List<object>
		{
		}

		// Token: 0x020005CD RID: 1485
		internal class Member
		{
			// Token: 0x06003D14 RID: 15636 RVA: 0x0019C8DD File Offset: 0x0019B4DD
			public Member(MemberMapping mapping)
			{
				this.Mapping = mapping;
			}

			// Token: 0x0400216F RID: 8559
			public MemberMapping Mapping;

			// Token: 0x04002170 RID: 8560
			public ReflectionXmlSerializationReader.CollectionMember Collection;

			// Token: 0x04002171 RID: 8561
			public int FixupIndex = -1;

			// Token: 0x04002172 RID: 8562
			public bool MultiRef;

			// Token: 0x04002173 RID: 8563
			public Action<object> Source;

			// Token: 0x04002174 RID: 8564
			public Func<object> GetSource;

			// Token: 0x04002175 RID: 8565
			public Action<object> ArraySource;

			// Token: 0x04002176 RID: 8566
			public Action<object> CheckSpecifiedSource;

			// Token: 0x04002177 RID: 8567
			public Action<object> ChoiceSource;

			// Token: 0x04002178 RID: 8568
			public Action<string, string> XmlnsSource;
		}

		// Token: 0x020005CE RID: 1486
		internal class CheckTypeSource
		{
			// Token: 0x17000F3E RID: 3902
			// (get) Token: 0x06003D15 RID: 15637 RVA: 0x0019C8F3 File Offset: 0x0019B4F3
			// (set) Token: 0x06003D16 RID: 15638 RVA: 0x0019C8FB File Offset: 0x0019B4FB
			public string Id { get; set; }

			// Token: 0x17000F3F RID: 3903
			// (get) Token: 0x06003D17 RID: 15639 RVA: 0x0019C904 File Offset: 0x0019B504
			// (set) Token: 0x06003D18 RID: 15640 RVA: 0x0019C90C File Offset: 0x0019B50C
			public bool IsObject { get; set; }

			// Token: 0x17000F40 RID: 3904
			// (get) Token: 0x06003D19 RID: 15641 RVA: 0x0019C915 File Offset: 0x0019B515
			// (set) Token: 0x06003D1A RID: 15642 RVA: 0x0019C91D File Offset: 0x0019B51D
			public Type Type { get; set; }

			// Token: 0x17000F41 RID: 3905
			// (get) Token: 0x06003D1B RID: 15643 RVA: 0x0019C926 File Offset: 0x0019B526
			// (set) Token: 0x06003D1C RID: 15644 RVA: 0x0019C92E File Offset: 0x0019B52E
			public object RefObject { get; set; }
		}

		// Token: 0x020005CF RID: 1487
		internal class ObjectHolder
		{
			// Token: 0x0400217D RID: 8573
			public object Object;
		}
	}
}
