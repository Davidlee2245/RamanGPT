using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Reflection;
using System.Text;
using System.Windows.Markup;
using System.Xaml.Schema;
using System.Xml;
using System.Xml.Serialization;
using MS.Internal.Xaml.Runtime;

namespace System.Xaml
{
	// Token: 0x02000047 RID: 71
	public class XamlObjectReader : XamlReader
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x0002322F File Offset: 0x0002202F
		public XamlObjectReader(object instance) : this(instance, null)
		{
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00023239 File Offset: 0x00022039
		public XamlObjectReader(object instance, XamlObjectReaderSettings settings) : this(instance, new XamlSchemaContext(), settings)
		{
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00023248 File Offset: 0x00022048
		public XamlObjectReader(object instance, XamlSchemaContext schemaContext) : this(instance, schemaContext, null)
		{
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00023254 File Offset: 0x00022054
		public XamlObjectReader(object instance, XamlSchemaContext schemaContext, XamlObjectReaderSettings settings)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.schemaContext = schemaContext;
			this.settings = (settings ?? new XamlObjectReaderSettings());
			this.nodes = new Stack<XamlObjectReader.MarkupInfo>();
			this.currentXamlNode = new XamlNode(XamlNode.InternalNodeType.StartOfStream);
			XamlObjectReader.SerializerContext serializerContext = new XamlObjectReader.SerializerContext(schemaContext, this.settings)
			{
				RootType = ((instance != null) ? instance.GetType() : null)
			};
			XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = XamlObjectReader.ObjectMarkupInfo.ForObject(instance, serializerContext, null, true);
			while (serializerContext.PendingNameScopes.Count > 0)
			{
				serializerContext.PendingNameScopes.Dequeue().Resume(serializerContext);
			}
			Stack<XamlObjectReader.HashSet<string>> stack = new Stack<XamlObjectReader.HashSet<string>>();
			stack.Push(new XamlObjectReader.HashSet<string>());
			objectMarkupInfo.EnsureNoDuplicateNames(stack);
			objectMarkupInfo.FindNamespace(serializerContext);
			this.nodes.Push(objectMarkupInfo);
			foreach (XamlNode xamlNode in serializerContext.GetSortedNamespaceNodes())
			{
				this.nodes.Push(new XamlObjectReader.NamespaceMarkupInfo
				{
					XamlNode = xamlNode
				});
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00023374 File Offset: 0x00022174
		public override bool Read()
		{
			if (this.nodes.Count == 0)
			{
				if (this.currentXamlNode.NodeType != XamlNodeType.None)
				{
					this.currentXamlNode = new XamlNode(XamlNode.InternalNodeType.EndOfStream);
				}
				return false;
			}
			XamlObjectReader.MarkupInfo markupInfo = this.nodes.Pop();
			this.currentXamlNode = markupInfo.XamlNode;
			XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = markupInfo as XamlObjectReader.ObjectMarkupInfo;
			this.currentInstance = ((objectMarkupInfo != null) ? objectMarkupInfo.Object : null);
			List<XamlObjectReader.MarkupInfo> list = markupInfo.Decompose();
			if (list != null)
			{
				list.Reverse();
				foreach (XamlObjectReader.MarkupInfo item in list)
				{
					this.nodes.Push(item);
				}
			}
			return true;
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002DC RID: 732 RVA: 0x00023434 File Offset: 0x00022234
		public override XamlNodeType NodeType
		{
			get
			{
				return this.currentXamlNode.NodeType;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002DD RID: 733 RVA: 0x00023441 File Offset: 0x00022241
		public override NamespaceDeclaration Namespace
		{
			get
			{
				return this.currentXamlNode.NamespaceDeclaration;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0002344E File Offset: 0x0002224E
		public override XamlType Type
		{
			get
			{
				return this.currentXamlNode.XamlType;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0002345B File Offset: 0x0002225B
		public override XamlMember Member
		{
			get
			{
				return this.currentXamlNode.Member;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00023468 File Offset: 0x00022268
		public override object Value
		{
			get
			{
				return this.currentXamlNode.Value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00023475 File Offset: 0x00022275
		public override XamlSchemaContext SchemaContext
		{
			get
			{
				return this.schemaContext;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0002347D File Offset: 0x0002227D
		public override bool IsEof
		{
			get
			{
				return this.currentXamlNode.IsEof;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0002348A File Offset: 0x0002228A
		public virtual object Instance
		{
			get
			{
				if (this.currentXamlNode.NodeType != XamlNodeType.StartObject)
				{
					return null;
				}
				return this.currentInstance;
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000234A2 File Offset: 0x000222A2
		internal static DesignerSerializationVisibility GetSerializationVisibility(XamlMember member)
		{
			return XamlObjectReader.XamlMemberExtensions.GetNearestMember(member, XamlObjectReader.XamlMemberExtensions.GetNearestBaseMemberCriterion.HasSerializationVisibility).SerializationVisibility;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000234B0 File Offset: 0x000222B0
		internal static string GetConstructorArgument(XamlMember member)
		{
			return XamlObjectReader.XamlMemberExtensions.GetNearestMember(member, XamlObjectReader.XamlMemberExtensions.GetNearestBaseMemberCriterion.HasConstructorArgument).ConstructorArgument;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x000234C0 File Offset: 0x000222C0
		internal static bool GetDefaultValue(XamlMember member, out object value)
		{
			XamlMember nearestMember = XamlObjectReader.XamlMemberExtensions.GetNearestMember(member, XamlObjectReader.XamlMemberExtensions.GetNearestBaseMemberCriterion.HasDefaultValue);
			if (nearestMember.HasDefaultValue)
			{
				value = nearestMember.DefaultValue;
				return true;
			}
			value = null;
			return false;
		}

		// Token: 0x0400026A RID: 618
		private XamlObjectReaderSettings settings;

		// Token: 0x0400026B RID: 619
		private XamlSchemaContext schemaContext;

		// Token: 0x0400026C RID: 620
		private XamlNode currentXamlNode;

		// Token: 0x0400026D RID: 621
		private object currentInstance;

		// Token: 0x0400026E RID: 622
		private Stack<XamlObjectReader.MarkupInfo> nodes;

		// Token: 0x020000FC RID: 252
		private class NameScopeMarkupInfo : XamlObjectReader.ObjectMarkupInfo
		{
			// Token: 0x1700034C RID: 844
			// (get) Token: 0x06000B84 RID: 2948 RVA: 0x0003E240 File Offset: 0x0003D040
			// (set) Token: 0x06000B85 RID: 2949 RVA: 0x0003E248 File Offset: 0x0003D048
			public XamlObjectReader.ReferenceTable ParentTable { get; set; }

			// Token: 0x1700034D RID: 845
			// (get) Token: 0x06000B86 RID: 2950 RVA: 0x0003E251 File Offset: 0x0003D051
			// (set) Token: 0x06000B87 RID: 2951 RVA: 0x0003E259 File Offset: 0x0003D059
			public object SourceObject { get; set; }

			// Token: 0x06000B88 RID: 2952 RVA: 0x0003E262 File Offset: 0x0003D062
			public void Resume(XamlObjectReader.SerializerContext context)
			{
				context.ReferenceTable = new XamlObjectReader.ReferenceTable(this.ParentTable);
				base.AddRecordMembers(this.SourceObject, context);
			}

			// Token: 0x06000B89 RID: 2953 RVA: 0x0003E282 File Offset: 0x0003D082
			public override void EnsureNoDuplicateNames(Stack<XamlObjectReader.HashSet<string>> namesInCurrentScope)
			{
				namesInCurrentScope.Push(new XamlObjectReader.HashSet<string>());
				base.EnsureNoDuplicateNames(namesInCurrentScope);
				namesInCurrentScope.Pop();
			}
		}

		// Token: 0x020000FD RID: 253
		private class ObjectReferenceEqualityComparer : IEqualityComparer<object>
		{
			// Token: 0x06000B8B RID: 2955 RVA: 0x0003E2A5 File Offset: 0x0003D0A5
			public bool Equals(object x, object y)
			{
				return x == y;
			}

			// Token: 0x06000B8C RID: 2956 RVA: 0x0003E2AB File Offset: 0x0003D0AB
			public int GetHashCode(object obj)
			{
				if (obj == null)
				{
					return 0;
				}
				return obj.GetHashCode();
			}
		}

		// Token: 0x020000FE RID: 254
		private class ValueMarkupInfo : XamlObjectReader.ObjectOrValueMarkupInfo
		{
		}

		// Token: 0x020000FF RID: 255
		private class MemberMarkupInfo : XamlObjectReader.MarkupInfo
		{
			// Token: 0x1700034E RID: 846
			// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0003E2C0 File Offset: 0x0003D0C0
			// (set) Token: 0x06000B90 RID: 2960 RVA: 0x0003E2C8 File Offset: 0x0003D0C8
			public bool IsContent { get; set; }

			// Token: 0x1700034F RID: 847
			// (get) Token: 0x06000B91 RID: 2961 RVA: 0x0003E2D1 File Offset: 0x0003D0D1
			// (set) Token: 0x06000B92 RID: 2962 RVA: 0x0003E2D9 File Offset: 0x0003D0D9
			public bool IsFactoryMethod { get; set; }

			// Token: 0x17000350 RID: 848
			// (get) Token: 0x06000B93 RID: 2963 RVA: 0x0003E2E2 File Offset: 0x0003D0E2
			public List<XamlObjectReader.MarkupInfo> Children
			{
				get
				{
					return this.children;
				}
			}

			// Token: 0x06000B94 RID: 2964 RVA: 0x0003E2EA File Offset: 0x0003D0EA
			public override List<XamlObjectReader.MarkupInfo> Decompose()
			{
				this.children.Add(XamlObjectReader.EndMemberMarkupInfo.Instance);
				return this.children;
			}

			// Token: 0x17000351 RID: 849
			// (get) Token: 0x06000B95 RID: 2965 RVA: 0x0003E302 File Offset: 0x0003D102
			public bool IsAtomic
			{
				get
				{
					return this.children.Count == 1 && this.children[0] is XamlObjectReader.ValueMarkupInfo;
				}
			}

			// Token: 0x17000352 RID: 850
			// (get) Token: 0x06000B96 RID: 2966 RVA: 0x0003E328 File Offset: 0x0003D128
			public bool IsAttributableMarkupExtension
			{
				get
				{
					if (this.children.Count != 1)
					{
						return false;
					}
					XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = this.children[0] as XamlObjectReader.ObjectMarkupInfo;
					return objectMarkupInfo != null && objectMarkupInfo.IsAttributableMarkupExtension;
				}
			}

			// Token: 0x17000353 RID: 851
			// (get) Token: 0x06000B97 RID: 2967 RVA: 0x0003E364 File Offset: 0x0003D164
			public bool IsAttributable
			{
				get
				{
					if (base.XamlNode.Member == XamlLanguage.PositionalParameters)
					{
						foreach (XamlObjectReader.MarkupInfo markupInfo in this.children)
						{
							XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = markupInfo as XamlObjectReader.ObjectMarkupInfo;
							if (objectMarkupInfo != null && !objectMarkupInfo.IsAttributableMarkupExtension)
							{
								return false;
							}
						}
						return true;
					}
					if (this.Children.Count > 1)
					{
						return false;
					}
					if (this.Children.Count == 0 || this.Children[0] is XamlObjectReader.ValueMarkupInfo)
					{
						return true;
					}
					XamlObjectReader.ObjectMarkupInfo objectMarkupInfo2 = this.Children[0] as XamlObjectReader.ObjectMarkupInfo;
					if (objectMarkupInfo2 == null)
					{
						throw new InvalidOperationException(SR.Get("ExpectedObjectMarkupInfo"));
					}
					return objectMarkupInfo2.IsAttributableMarkupExtension;
				}
			}

			// Token: 0x06000B98 RID: 2968 RVA: 0x0003E440 File Offset: 0x0003D240
			public override void FindNamespace(XamlObjectReader.SerializerContext context)
			{
				XamlMember member = base.XamlNode.Member;
				if (this.MemberRequiresNamespaceHoisting(member))
				{
					context.FindPrefix(member.PreferredXamlNamespace);
				}
				foreach (XamlObjectReader.MarkupInfo markupInfo in this.Children)
				{
					markupInfo.FindNamespace(context);
				}
			}

			// Token: 0x06000B99 RID: 2969 RVA: 0x0003E4B8 File Offset: 0x0003D2B8
			private bool MemberRequiresNamespaceHoisting(XamlMember member)
			{
				return (member.IsAttachable || (member.IsDirective && !XamlXmlWriter.IsImplicit(member))) && member.PreferredXamlNamespace != "http://www.w3.org/XML/1998/namespace";
			}

			// Token: 0x06000B9A RID: 2970 RVA: 0x0003E4E4 File Offset: 0x0003D2E4
			public static XamlObjectReader.XamlTemplateMarkupInfo ConvertToXamlReader(object propertyValue, XamlValueConverter<XamlDeferringLoader> deferringLoader, XamlObjectReader.SerializerContext context)
			{
				if (deferringLoader.ConverterInstance == null)
				{
					throw new XamlObjectReaderException(SR.Get("DeferringLoaderInstanceNull", new object[]
					{
						deferringLoader
					}));
				}
				context.Instance = propertyValue;
				XamlReader xamlReader = context.Runtime.DeferredSave(context.TypeDescriptorContext, deferringLoader, propertyValue);
				context.Instance = null;
				XamlObjectReader.XamlTemplateMarkupInfo result;
				using (xamlReader)
				{
					result = new XamlObjectReader.XamlTemplateMarkupInfo(xamlReader, context);
				}
				return result;
			}

			// Token: 0x06000B9B RID: 2971 RVA: 0x0003E55C File Offset: 0x0003D35C
			public static XamlObjectReader.MemberMarkupInfo ForAttachedProperty(object source, XamlMember attachedProperty, object value, XamlObjectReader.SerializerContext context)
			{
				if (XamlObjectReader.GetSerializationVisibility(attachedProperty) == DesignerSerializationVisibility.Hidden)
				{
					return null;
				}
				if (XamlObjectReader.MemberMarkupInfo.ShouldWriteProperty(source, attachedProperty, context))
				{
					if (context.IsPropertyWriteVisible(attachedProperty))
					{
						return new XamlObjectReader.MemberMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.StartMember, attachedProperty),
							Children = 
							{
								XamlObjectReader.MemberMarkupInfo.GetPropertyValueInfo(value, attachedProperty, context)
							}
						};
					}
					if (attachedProperty.Type.IsDictionary)
					{
						return XamlObjectReader.MemberMarkupInfo.ForDictionary(value, attachedProperty, context, true);
					}
					if (attachedProperty.Type.IsCollection)
					{
						return XamlObjectReader.MemberMarkupInfo.ForSequence(value, attachedProperty, context, true);
					}
				}
				return null;
			}

			// Token: 0x06000B9C RID: 2972 RVA: 0x0003E5DC File Offset: 0x0003D3DC
			public static XamlObjectReader.MemberMarkupInfo ForDictionaryItems(object sourceOrValue, XamlMember property, XamlType propertyType, XamlObjectReader.SerializerContext context)
			{
				object obj;
				if (property != null)
				{
					obj = context.Runtime.GetValue(sourceOrValue, property);
					if (obj == null)
					{
						return null;
					}
				}
				else
				{
					obj = sourceOrValue;
				}
				XamlType keyType = propertyType.KeyType;
				XamlObjectReader.MemberMarkupInfo memberMarkupInfo = new XamlObjectReader.MemberMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Items)
				};
				foreach (DictionaryEntry entry in context.Runtime.GetDictionaryItems(obj, propertyType))
				{
					XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = XamlObjectReader.ObjectMarkupInfo.ForObject(entry.Value, context, null, false);
					XamlType xamlType = null;
					if (entry.Key != null)
					{
						xamlType = context.GetXamlType(entry.Key.GetType());
					}
					XamlObjectReader.ObjectOrValueMarkupInfo item;
					if (entry.Key != null && xamlType != keyType)
					{
						TypeConverter converterInstance = XamlObjectReader.TypeConverterExtensions.GetConverterInstance<TypeConverter>(xamlType.TypeConverter);
						item = XamlObjectReader.ObjectMarkupInfo.ForObject(entry.Key, context, converterInstance, false);
					}
					else
					{
						ValueSerializer converterInstance2 = XamlObjectReader.TypeConverterExtensions.GetConverterInstance<ValueSerializer>(keyType.ValueSerializer);
						TypeConverter converterInstance3 = XamlObjectReader.TypeConverterExtensions.GetConverterInstance<TypeConverter>(keyType.TypeConverter);
						item = XamlObjectReader.MemberMarkupInfo.GetPropertyValueInfoInternal(entry.Key, converterInstance2, converterInstance3, false, null, context);
					}
					if (!XamlObjectReader.MemberMarkupInfo.ShouldOmitKey(entry, context))
					{
						objectMarkupInfo.Properties.Insert(0, new XamlObjectReader.MemberMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Key),
							Children = 
							{
								item
							}
						});
					}
					memberMarkupInfo.Children.Add(objectMarkupInfo);
				}
				return memberMarkupInfo;
			}

			// Token: 0x06000B9D RID: 2973 RVA: 0x0003E74C File Offset: 0x0003D54C
			public static bool ShouldOmitKey(DictionaryEntry entry, XamlObjectReader.SerializerContext context)
			{
				if (entry.Value != null)
				{
					XamlMember aliasedProperty = context.GetXamlType(entry.Value.GetType()).GetAliasedProperty(XamlLanguage.Key);
					if (aliasedProperty != null && XamlObjectReader.ObjectMarkupInfo.CanPropertyXamlRoundtrip(aliasedProperty, context))
					{
						object value = context.Runtime.GetValue(entry.Value, aliasedProperty);
						if (value == null)
						{
							return entry.Key == null;
						}
						if (value.Equals(entry.Key))
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06000B9E RID: 2974 RVA: 0x0003E7C8 File Offset: 0x0003D5C8
			public static XamlObjectReader.MemberMarkupInfo ForProperty(object source, XamlMember property, XamlObjectReader.SerializerContext context)
			{
				if (XamlObjectReader.MemberMarkupInfo.ShouldWriteProperty(source, property, context))
				{
					if (context.IsPropertyWriteVisible(property))
					{
						return XamlObjectReader.MemberMarkupInfo.ForReadWriteProperty(source, property, context);
					}
					if (property.Type.IsXData)
					{
						return XamlObjectReader.MemberMarkupInfo.ForXmlSerializable(source, property, context);
					}
					if (property.Type.IsDictionary)
					{
						return XamlObjectReader.MemberMarkupInfo.ForDictionary(source, property, context, false);
					}
					if (property.Type.IsCollection)
					{
						return XamlObjectReader.MemberMarkupInfo.ForSequence(source, property, context, false);
					}
				}
				return null;
			}

			// Token: 0x06000B9F RID: 2975 RVA: 0x0003E838 File Offset: 0x0003D638
			private static XamlObjectReader.MemberMarkupInfo ForSequence(object source, XamlMember property, XamlObjectReader.SerializerContext context, bool isAttachable)
			{
				XamlObjectReader.MemberMarkupInfo memberMarkupInfo = XamlObjectReader.MemberMarkupInfo.ForSequenceItems(source, isAttachable ? null : property, property.Type, context, false);
				if (memberMarkupInfo != null && memberMarkupInfo.Children.Count != 0)
				{
					return new XamlObjectReader.MemberMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartMember, property),
						Children = 
						{
							new XamlObjectReader.ObjectMarkupInfo
							{
								XamlNode = new XamlNode(XamlNodeType.GetObject),
								Properties = 
								{
									memberMarkupInfo
								}
							}
						}
					};
				}
				return null;
			}

			// Token: 0x06000BA0 RID: 2976 RVA: 0x0003E8A8 File Offset: 0x0003D6A8
			private static XamlObjectReader.MemberMarkupInfo ForDictionary(object source, XamlMember property, XamlObjectReader.SerializerContext context, bool isAttachable)
			{
				XamlObjectReader.MemberMarkupInfo memberMarkupInfo = XamlObjectReader.MemberMarkupInfo.ForDictionaryItems(source, isAttachable ? null : property, property.Type, context);
				if (memberMarkupInfo != null && memberMarkupInfo.Children.Count != 0)
				{
					return new XamlObjectReader.MemberMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartMember, property),
						Children = 
						{
							new XamlObjectReader.ObjectMarkupInfo
							{
								XamlNode = new XamlNode(XamlNodeType.GetObject),
								Properties = 
								{
									memberMarkupInfo
								}
							}
						}
					};
				}
				return null;
			}

			// Token: 0x06000BA1 RID: 2977 RVA: 0x0003E918 File Offset: 0x0003D718
			private static XamlObjectReader.MemberMarkupInfo ForXmlSerializable(object source, XamlMember property, XamlObjectReader.SerializerContext context)
			{
				IXmlSerializable xmlSerializable = (IXmlSerializable)context.Runtime.GetValue(source, property);
				if (xmlSerializable == null)
				{
					return null;
				}
				StringBuilder stringBuilder = new StringBuilder();
				XmlWriterSettings settings = new XmlWriterSettings
				{
					ConformanceLevel = ConformanceLevel.Auto,
					Indent = true,
					OmitXmlDeclaration = true
				};
				using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, settings))
				{
					xmlSerializable.WriteXml(xmlWriter);
				}
				if (stringBuilder.Length > 0)
				{
					return new XamlObjectReader.MemberMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartMember, property),
						Children = 
						{
							new XamlObjectReader.ObjectMarkupInfo
							{
								XamlNode = new XamlNode(XamlNodeType.StartObject, XamlLanguage.XData),
								Properties = 
								{
									new XamlObjectReader.MemberMarkupInfo
									{
										XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.XData.GetMember("Text")),
										Children = 
										{
											new XamlObjectReader.ValueMarkupInfo
											{
												XamlNode = new XamlNode(XamlNodeType.Value, stringBuilder.ToString())
											}
										}
									}
								}
							}
						}
					};
				}
				return null;
			}

			// Token: 0x06000BA2 RID: 2978 RVA: 0x0003EA18 File Offset: 0x0003D818
			private static XamlObjectReader.MemberMarkupInfo ForReadWriteProperty(object source, XamlMember xamlProperty, XamlObjectReader.SerializerContext context)
			{
				object value = context.Runtime.GetValue(source, xamlProperty);
				XamlType declaringType = xamlProperty.DeclaringType;
				XamlObjectReader.MemberMarkupInfo memberMarkupInfo;
				if (xamlProperty == declaringType.GetAliasedProperty(XamlLanguage.Lang) && value is string)
				{
					memberMarkupInfo = new XamlObjectReader.MemberMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Lang),
						Children = 
						{
							XamlObjectReader.MemberMarkupInfo.GetPropertyValueInfo(value, xamlProperty, context)
						}
					};
				}
				else
				{
					memberMarkupInfo = new XamlObjectReader.MemberMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartMember, xamlProperty),
						Children = 
						{
							XamlObjectReader.MemberMarkupInfo.GetPropertyValueInfo(value, xamlProperty, context)
						}
					};
				}
				XamlObjectReader.MemberMarkupInfo.RemoveObjectNodesForCollectionOrDictionary(memberMarkupInfo);
				return memberMarkupInfo;
			}

			// Token: 0x06000BA3 RID: 2979 RVA: 0x0003EAB0 File Offset: 0x0003D8B0
			private static void RemoveObjectNodesForCollectionOrDictionary(XamlObjectReader.MemberMarkupInfo memberInfo)
			{
				XamlType type = memberInfo.XamlNode.Member.Type;
				if ((type.IsCollection || type.IsDictionary) && memberInfo.Children.Count == 1)
				{
					XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = memberInfo.Children[0] as XamlObjectReader.ObjectMarkupInfo;
					if (objectMarkupInfo != null && objectMarkupInfo.Properties.Count == 1 && type == objectMarkupInfo.XamlNode.XamlType && objectMarkupInfo.Properties[0].XamlNode.Member == XamlLanguage.Items)
					{
						XamlObjectReader.MemberMarkupInfo memberMarkupInfo = objectMarkupInfo.Properties[0] as XamlObjectReader.MemberMarkupInfo;
						if (memberMarkupInfo != null && memberMarkupInfo.Children.Count > 0)
						{
							XamlObjectReader.ObjectMarkupInfo objectMarkupInfo2 = memberMarkupInfo.Children[0] as XamlObjectReader.ObjectMarkupInfo;
							if (objectMarkupInfo2 == null || objectMarkupInfo2.XamlNode.XamlType == null || !objectMarkupInfo2.XamlNode.XamlType.IsMarkupExtension)
							{
								objectMarkupInfo.XamlNode = new XamlNode(XamlNodeType.GetObject);
							}
						}
					}
				}
			}

			// Token: 0x06000BA4 RID: 2980 RVA: 0x0003EBD0 File Offset: 0x0003D9D0
			public static XamlObjectReader.MemberMarkupInfo ForSequenceItems(object sourceOrValue, XamlMember property, XamlType xamlType, XamlObjectReader.SerializerContext context, bool allowReadOnly)
			{
				object obj;
				if (property != null)
				{
					obj = context.Runtime.GetValue(sourceOrValue, property);
					if (obj == null)
					{
						return null;
					}
				}
				else
				{
					obj = sourceOrValue;
				}
				if (!allowReadOnly && xamlType.IsReadOnlyMethod != null && (bool)xamlType.IsReadOnlyMethod.Invoke(obj, null))
				{
					return null;
				}
				XamlObjectReader.MemberMarkupInfo memberMarkupInfo = new XamlObjectReader.MemberMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Items)
				};
				bool flag = false;
				IList<object> collectionItems = context.Runtime.GetCollectionItems(obj, xamlType);
				for (int i = 0; i < collectionItems.Count; i++)
				{
					XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = XamlObjectReader.ObjectMarkupInfo.ForObject(collectionItems[i], context, null, false);
					XamlObjectReader.ObjectOrValueMarkupInfo objectOrValueMarkupInfo = null;
					if (xamlType.ContentWrappers != null && objectMarkupInfo.Properties != null && objectMarkupInfo.Properties.Count == 1)
					{
						XamlObjectReader.MemberMarkupInfo memberMarkupInfo2 = (XamlObjectReader.MemberMarkupInfo)objectMarkupInfo.Properties[0];
						if (memberMarkupInfo2.XamlNode.Member == objectMarkupInfo.XamlNode.XamlType.ContentProperty)
						{
							using (IEnumerator<XamlType> enumerator = xamlType.ContentWrappers.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									if (enumerator.Current == objectMarkupInfo.XamlNode.XamlType && memberMarkupInfo2.Children.Count == 1)
									{
										XamlObjectReader.ObjectOrValueMarkupInfo objectOrValueMarkupInfo2 = (XamlObjectReader.ObjectOrValueMarkupInfo)memberMarkupInfo2.Children[0];
										if (!(objectOrValueMarkupInfo2 is XamlObjectReader.ValueMarkupInfo))
										{
											objectOrValueMarkupInfo = objectOrValueMarkupInfo2;
											break;
										}
										bool isFirstElementOfCollection = i == 0;
										bool isLastElementOfCollection = i == collectionItems.Count - 1;
										if (!flag && !XamlObjectReader.MemberMarkupInfo.ShouldUnwrapDueToWhitespace((string)objectOrValueMarkupInfo2.XamlNode.Value, xamlType, isFirstElementOfCollection, isLastElementOfCollection))
										{
											objectOrValueMarkupInfo = objectOrValueMarkupInfo2;
											flag = true;
											break;
										}
									}
								}
							}
						}
					}
					if (!(objectOrValueMarkupInfo is XamlObjectReader.ValueMarkupInfo))
					{
						flag = false;
					}
					memberMarkupInfo.Children.Add(objectOrValueMarkupInfo ?? objectMarkupInfo);
				}
				return memberMarkupInfo;
			}

			// Token: 0x06000BA5 RID: 2981 RVA: 0x0003EDD4 File Offset: 0x0003DBD4
			private static bool ShouldUnwrapDueToWhitespace(string value, XamlType xamlType, bool isFirstElementOfCollection, bool isLastElementOfCollection)
			{
				return XamlXmlWriter.HasSignificantWhitespace(value) && (!xamlType.IsWhitespaceSignificantCollection || (XamlXmlWriter.ContainsConsecutiveInnerSpaces(value) || XamlXmlWriter.ContainsWhitespaceThatIsNotSpace(value)) || (XamlXmlWriter.ContainsTrailingSpace(value) && isLastElementOfCollection) || (XamlXmlWriter.ContainsLeadingSpace(value) && isFirstElementOfCollection));
			}

			// Token: 0x06000BA6 RID: 2982 RVA: 0x0003EE20 File Offset: 0x0003DC20
			private static XamlObjectReader.ObjectOrValueMarkupInfo GetPropertyValueInfo(object propertyValue, XamlMember xamlProperty, XamlObjectReader.SerializerContext context)
			{
				return XamlObjectReader.MemberMarkupInfo.GetPropertyValueInfoInternal(propertyValue, XamlObjectReader.TypeConverterExtensions.GetConverterInstance<ValueSerializer>(xamlProperty.ValueSerializer), XamlObjectReader.TypeConverterExtensions.GetConverterInstance<TypeConverter>(xamlProperty.TypeConverter), xamlProperty != null && xamlProperty.DeferringLoader != null, xamlProperty, context);
			}

			// Token: 0x06000BA7 RID: 2983 RVA: 0x0003EE58 File Offset: 0x0003DC58
			private static XamlObjectReader.ObjectOrValueMarkupInfo GetPropertyValueInfoInternal(object propertyValue, ValueSerializer propertyValueSerializer, TypeConverter propertyConverter, bool isXamlTemplate, XamlMember xamlProperty, XamlObjectReader.SerializerContext context)
			{
				context.Instance = propertyValue;
				XamlObjectReader.ObjectOrValueMarkupInfo result;
				if (isXamlTemplate && propertyValue != null)
				{
					result = XamlObjectReader.MemberMarkupInfo.ConvertToXamlReader(propertyValue, xamlProperty.DeferringLoader, context);
				}
				else if (context.TryValueSerializeToString(propertyValueSerializer, propertyConverter, context, ref propertyValue))
				{
					XamlObjectReader.MemberMarkupInfo.ThrowIfPropertiesAreAttached(context.Instance, xamlProperty, context);
					context.Instance = null;
					result = new XamlObjectReader.ValueMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.Value, propertyValue)
					};
				}
				else if (propertyConverter != null && context.TryConvertToMarkupExtension(propertyConverter, ref propertyValue))
				{
					context.Instance = null;
					result = XamlObjectReader.ObjectMarkupInfo.ForObject(propertyValue, context, null, false);
				}
				else if (propertyConverter != null && context.TryTypeConvertToString(propertyConverter, ref propertyValue))
				{
					XamlObjectReader.MemberMarkupInfo.ThrowIfPropertiesAreAttached(context.Instance, xamlProperty, context);
					context.Instance = null;
					result = new XamlObjectReader.ValueMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.Value, propertyValue ?? string.Empty)
					};
				}
				else if (propertyValue is string)
				{
					XamlObjectReader.MemberMarkupInfo.ThrowIfPropertiesAreAttached(propertyValue, xamlProperty, context);
					context.Instance = null;
					result = new XamlObjectReader.ValueMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.Value, propertyValue)
					};
				}
				else
				{
					context.Instance = null;
					result = XamlObjectReader.ObjectMarkupInfo.ForObject(propertyValue, context, propertyConverter, false);
				}
				return result;
			}

			// Token: 0x06000BA8 RID: 2984 RVA: 0x0003EF78 File Offset: 0x0003DD78
			private static void ThrowIfPropertiesAreAttached(object value, XamlMember property, XamlObjectReader.SerializerContext context)
			{
				KeyValuePair<AttachableMemberIdentifier, object>[] attachedProperties = context.Runtime.GetAttachedProperties(value);
				if (attachedProperties == null)
				{
					return;
				}
				if (property != null)
				{
					throw new InvalidOperationException(SR.Get("AttachedPropertyOnTypeConvertedOrStringProperty", new object[]
					{
						property.Name,
						value.ToString(),
						attachedProperties[0].Key.ToString()
					}));
				}
				throw new InvalidOperationException(SR.Get("AttachedPropertyOnDictionaryKey", new object[]
				{
					value.ToString(),
					attachedProperties[0].Key.ToString()
				}));
			}

			// Token: 0x06000BA9 RID: 2985 RVA: 0x0003F010 File Offset: 0x0003DE10
			private static bool ShouldWriteProperty(object source, XamlMember property, XamlObjectReader.SerializerContext context)
			{
				bool flag = !context.IsPropertyWriteVisible(property);
				object objA;
				if (!flag && XamlObjectReader.GetDefaultValue(property, out objA))
				{
					object value = context.Runtime.GetValue(source, property);
					return !object.Equals(objA, value);
				}
				ShouldSerializeResult shouldSerializeResult = context.Runtime.ShouldSerialize(property, source);
				if (shouldSerializeResult != ShouldSerializeResult.Default)
				{
					return shouldSerializeResult == ShouldSerializeResult.True;
				}
				return !flag || !context.Settings.RequireExplicitContentVisibility || XamlObjectReader.GetSerializationVisibility(property) == DesignerSerializationVisibility.Content;
			}

			// Token: 0x04000520 RID: 1312
			private List<XamlObjectReader.MarkupInfo> children = new List<XamlObjectReader.MarkupInfo>();
		}

		// Token: 0x02000100 RID: 256
		private abstract class MarkupInfo
		{
			// Token: 0x17000354 RID: 852
			// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0003F097 File Offset: 0x0003DE97
			// (set) Token: 0x06000BAC RID: 2988 RVA: 0x0003F09F File Offset: 0x0003DE9F
			public XamlNode XamlNode { get; set; }

			// Token: 0x06000BAD RID: 2989 RVA: 0x0002A836 File Offset: 0x00029636
			public virtual void FindNamespace(XamlObjectReader.SerializerContext context)
			{
			}

			// Token: 0x06000BAE RID: 2990 RVA: 0x00020633 File Offset: 0x0001F433
			public virtual List<XamlObjectReader.MarkupInfo> Decompose()
			{
				return null;
			}
		}

		// Token: 0x02000101 RID: 257
		private class EndObjectMarkupInfo : XamlObjectReader.MarkupInfo
		{
			// Token: 0x06000BB0 RID: 2992 RVA: 0x0003F0A8 File Offset: 0x0003DEA8
			private EndObjectMarkupInfo()
			{
				base.XamlNode = new XamlNode(XamlNodeType.EndObject);
			}

			// Token: 0x17000355 RID: 853
			// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x0003F0BC File Offset: 0x0003DEBC
			public static XamlObjectReader.EndObjectMarkupInfo Instance
			{
				get
				{
					return XamlObjectReader.EndObjectMarkupInfo.instance;
				}
			}

			// Token: 0x04000524 RID: 1316
			private static XamlObjectReader.EndObjectMarkupInfo instance = new XamlObjectReader.EndObjectMarkupInfo();
		}

		// Token: 0x02000102 RID: 258
		private class EndMemberMarkupInfo : XamlObjectReader.MarkupInfo
		{
			// Token: 0x06000BB3 RID: 2995 RVA: 0x0003F0CF File Offset: 0x0003DECF
			private EndMemberMarkupInfo()
			{
				base.XamlNode = new XamlNode(XamlNodeType.EndMember);
			}

			// Token: 0x17000356 RID: 854
			// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x0003F0E3 File Offset: 0x0003DEE3
			public static XamlObjectReader.EndMemberMarkupInfo Instance
			{
				get
				{
					return XamlObjectReader.EndMemberMarkupInfo.instance;
				}
			}

			// Token: 0x04000525 RID: 1317
			private static XamlObjectReader.EndMemberMarkupInfo instance = new XamlObjectReader.EndMemberMarkupInfo();
		}

		// Token: 0x02000103 RID: 259
		private class NamespaceMarkupInfo : XamlObjectReader.MarkupInfo
		{
		}

		// Token: 0x02000104 RID: 260
		private abstract class ObjectOrValueMarkupInfo : XamlObjectReader.MarkupInfo
		{
			// Token: 0x06000BB7 RID: 2999 RVA: 0x0002A836 File Offset: 0x00029636
			public virtual void EnsureNoDuplicateNames(Stack<XamlObjectReader.HashSet<string>> namesInCurrentScope)
			{
			}
		}

		// Token: 0x02000105 RID: 261
		private class ObjectMarkupInfo : XamlObjectReader.ObjectOrValueMarkupInfo
		{
			// Token: 0x17000357 RID: 855
			// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0003F0FE File Offset: 0x0003DEFE
			public List<XamlObjectReader.MarkupInfo> Properties
			{
				get
				{
					return this.properties;
				}
			}

			// Token: 0x17000358 RID: 856
			// (get) Token: 0x06000BBA RID: 3002 RVA: 0x0003F106 File Offset: 0x0003DF06
			// (set) Token: 0x06000BBB RID: 3003 RVA: 0x0003F10E File Offset: 0x0003DF0E
			public string Name { get; set; }

			// Token: 0x17000359 RID: 857
			// (get) Token: 0x06000BBC RID: 3004 RVA: 0x0003F117 File Offset: 0x0003DF17
			// (set) Token: 0x06000BBD RID: 3005 RVA: 0x0003F11F File Offset: 0x0003DF1F
			public object Object { get; set; }

			// Token: 0x06000BBE RID: 3006 RVA: 0x0003F128 File Offset: 0x0003DF28
			public override List<XamlObjectReader.MarkupInfo> Decompose()
			{
				this.SortProperties();
				this.Properties.Add(XamlObjectReader.EndObjectMarkupInfo.Instance);
				return this.properties;
			}

			// Token: 0x06000BBF RID: 3007 RVA: 0x0003F146 File Offset: 0x0003DF46
			private void SortProperties()
			{
				if (this.IsAttributableMarkupExtension)
				{
					this.Properties.Sort(XamlObjectReader.ObjectMarkupInfo.PropertySorterForCurlySyntax.Instance);
				}
				else
				{
					this.Properties.Sort(XamlObjectReader.ObjectMarkupInfo.PropertySorterForXmlSyntax.Instance);
				}
				this.ReorderPropertiesWithDO();
			}

			// Token: 0x06000BC0 RID: 3008 RVA: 0x0003F178 File Offset: 0x0003DF78
			private void ReorderPropertiesWithDO()
			{
				List<XamlObjectReader.MarkupInfo> list;
				this.SelectAndRemovePropertiesWithDO(out list);
				if (list != null)
				{
					this.InsertPropertiesWithDO(list);
				}
			}

			// Token: 0x06000BC1 RID: 3009 RVA: 0x0003F198 File Offset: 0x0003DF98
			private void InsertPropertiesWithDO(List<XamlObjectReader.MarkupInfo> propertiesWithDO)
			{
				int num;
				XamlObjectReader.HashSet<string> hashSet = this.FindAllAttributableProperties(out num);
				foreach (XamlObjectReader.MarkupInfo markupInfo in propertiesWithDO)
				{
					XamlObjectReader.MemberMarkupInfo memberMarkupInfo = (XamlObjectReader.MemberMarkupInfo)markupInfo;
					if (this.IsMemberOnlyDependentOnAttributableMembers(memberMarkupInfo.XamlNode.Member, hashSet) && (memberMarkupInfo.IsAtomic || memberMarkupInfo.IsAttributableMarkupExtension))
					{
						this.properties.Insert(num, markupInfo);
						hashSet.Add(memberMarkupInfo.XamlNode.Member.Name);
						num++;
					}
					else
					{
						this.Properties.Add(markupInfo);
					}
				}
			}

			// Token: 0x06000BC2 RID: 3010 RVA: 0x0003F258 File Offset: 0x0003E058
			private bool IsMemberOnlyDependentOnAttributableMembers(XamlMember member, XamlObjectReader.HashSet<string> namesOfAttributableProperties)
			{
				foreach (XamlMember xamlMember in member.DependsOn)
				{
					if (!namesOfAttributableProperties.Contains(xamlMember.Name))
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06000BC3 RID: 3011 RVA: 0x0003F2B4 File Offset: 0x0003E0B4
			private XamlObjectReader.HashSet<string> FindAllAttributableProperties(out int posOfFirstNonAttributableProperty)
			{
				XamlObjectReader.HashSet<string> hashSet = new XamlObjectReader.HashSet<string>();
				int i;
				for (i = 0; i < this.Properties.Count; i++)
				{
					XamlObjectReader.MemberMarkupInfo memberMarkupInfo = (XamlObjectReader.MemberMarkupInfo)this.Properties[i];
					if (!memberMarkupInfo.IsAtomic && !memberMarkupInfo.IsAttributableMarkupExtension)
					{
						break;
					}
					hashSet.Add(memberMarkupInfo.XamlNode.Member.Name);
				}
				posOfFirstNonAttributableProperty = i;
				return hashSet;
			}

			// Token: 0x06000BC4 RID: 3012 RVA: 0x0003F320 File Offset: 0x0003E120
			private void SelectAndRemovePropertiesWithDO(out List<XamlObjectReader.MarkupInfo> removedProperties)
			{
				removedProperties = null;
				XamlObjectReader.PartiallyOrderedList<string, XamlObjectReader.MarkupInfo> partiallyOrderedList = null;
				int i = 0;
				while (i < this.properties.Count)
				{
					XamlObjectReader.MarkupInfo markupInfo = this.properties[i];
					if (markupInfo.XamlNode.Member.DependsOn.Count > 0)
					{
						if (partiallyOrderedList == null)
						{
							partiallyOrderedList = new XamlObjectReader.PartiallyOrderedList<string, XamlObjectReader.MarkupInfo>();
						}
						string name = markupInfo.XamlNode.Member.Name;
						partiallyOrderedList.Add(name, markupInfo);
						foreach (XamlMember xamlMember in markupInfo.XamlNode.Member.DependsOn)
						{
							partiallyOrderedList.SetOrder(xamlMember.Name, name);
						}
						this.properties.RemoveAt(i);
					}
					else
					{
						i++;
					}
				}
				if (partiallyOrderedList == null)
				{
					return;
				}
				removedProperties = new List<XamlObjectReader.MarkupInfo>(partiallyOrderedList);
			}

			// Token: 0x1700035A RID: 858
			// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x0003F418 File Offset: 0x0003E218
			public virtual bool IsAttributableMarkupExtension
			{
				get
				{
					if (this.isAttributableMarkupExtension != null)
					{
						return this.isAttributableMarkupExtension.Value;
					}
					if ((base.XamlNode.NodeType == XamlNodeType.StartObject && !base.XamlNode.XamlType.IsMarkupExtension) || base.XamlNode.NodeType == XamlNodeType.GetObject)
					{
						this.isAttributableMarkupExtension = new bool?(false);
						return false;
					}
					using (List<XamlObjectReader.MarkupInfo>.Enumerator enumerator = this.Properties.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (!((XamlObjectReader.MemberMarkupInfo)enumerator.Current).IsAttributable)
							{
								this.isAttributableMarkupExtension = new bool?(false);
								return false;
							}
						}
					}
					this.isAttributableMarkupExtension = new bool?(true);
					return true;
				}
			}

			// Token: 0x06000BC6 RID: 3014 RVA: 0x0003F4EC File Offset: 0x0003E2EC
			public override void FindNamespace(XamlObjectReader.SerializerContext context)
			{
				if (base.XamlNode.NodeType == XamlNodeType.StartObject)
				{
					context.FindPrefix(base.XamlNode.XamlType.PreferredXamlNamespace);
					XamlType xamlType = base.XamlNode.XamlType;
					if (xamlType.IsGeneric)
					{
						context.FindPrefix(XamlLanguage.TypeArguments.PreferredXamlNamespace);
						this.FindNamespaceForTypeArguments(xamlType.TypeArguments, context);
					}
				}
				foreach (XamlObjectReader.MarkupInfo markupInfo in this.Properties)
				{
					markupInfo.FindNamespace(context);
				}
			}

			// Token: 0x06000BC7 RID: 3015 RVA: 0x0003F5A0 File Offset: 0x0003E3A0
			private void FindNamespaceForTypeArguments(IList<XamlType> types, XamlObjectReader.SerializerContext context)
			{
				if (types == null || types.Count == 0)
				{
					return;
				}
				foreach (XamlType xamlType in types)
				{
					context.FindPrefix(xamlType.PreferredXamlNamespace);
					this.FindNamespaceForTypeArguments(xamlType.TypeArguments, context);
				}
			}

			// Token: 0x06000BC8 RID: 3016 RVA: 0x0003F608 File Offset: 0x0003E408
			private void AddItemsProperty(object value, XamlObjectReader.SerializerContext context, XamlType xamlType)
			{
				XamlObjectReader.MemberMarkupInfo memberMarkupInfo = null;
				if (xamlType.IsDictionary)
				{
					memberMarkupInfo = XamlObjectReader.MemberMarkupInfo.ForDictionaryItems(value, null, xamlType, context);
				}
				else if (xamlType.IsCollection)
				{
					memberMarkupInfo = XamlObjectReader.MemberMarkupInfo.ForSequenceItems(value, null, xamlType, context, true);
				}
				if (memberMarkupInfo != null && memberMarkupInfo.Children.Count != 0)
				{
					this.properties.Add(memberMarkupInfo);
				}
			}

			// Token: 0x06000BC9 RID: 3017 RVA: 0x0003F65C File Offset: 0x0003E45C
			private ParameterInfo[] GetMethodParams(MemberInfo memberInfo)
			{
				ParameterInfo[] result = null;
				MethodBase methodBase = memberInfo as MethodBase;
				if (methodBase != null)
				{
					result = methodBase.GetParameters();
				}
				return result;
			}

			// Token: 0x06000BCA RID: 3018 RVA: 0x0003F684 File Offset: 0x0003E484
			private void AddFactoryMethodAndValidateArguments(Type valueType, MemberInfo memberInfo, ICollection arguments, XamlObjectReader.SerializerContext context, out ParameterInfo[] methodParams)
			{
				methodParams = null;
				if (memberInfo == null)
				{
					methodParams = Array.Empty<ParameterInfo>();
				}
				else if (memberInfo is ConstructorInfo)
				{
					ConstructorInfo constructorInfo = (ConstructorInfo)memberInfo;
					methodParams = constructorInfo.GetParameters();
				}
				else if (memberInfo is MethodInfo)
				{
					MethodInfo methodInfo = (MethodInfo)memberInfo;
					methodParams = methodInfo.GetParameters();
					string text = memberInfo.Name;
					Type declaringType = memberInfo.DeclaringType;
					if (declaringType != valueType)
					{
						text = XamlObjectReader.ObjectMarkupInfo.ConvertTypeAndMethodToString(declaringType, text, context);
					}
					this.Properties.Add(new XamlObjectReader.MemberMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.FactoryMethod),
						IsFactoryMethod = true,
						Children = 
						{
							new XamlObjectReader.ValueMarkupInfo
							{
								XamlNode = new XamlNode(XamlNodeType.Value, text)
							}
						}
					});
				}
				else
				{
					if (!valueType.IsValueType)
					{
						throw new XamlObjectReaderException(SR.Get("ObjectReaderInstanceDescriptorInvalidMethod"));
					}
					if (arguments != null && arguments.Count > 0)
					{
						throw new XamlObjectReaderException(SR.Get("ObjectReaderInstanceDescriptorIncompatibleArguments"));
					}
					return;
				}
				if (arguments != null)
				{
					if (arguments.Count != methodParams.Length)
					{
						throw new XamlObjectReaderException(SR.Get("ObjectReaderInstanceDescriptorIncompatibleArguments"));
					}
					int num = 0;
					foreach (object obj in arguments)
					{
						ParameterInfo parameterInfo = methodParams[num++];
						if (obj == null)
						{
							if (parameterInfo.ParameterType.IsValueType && (!parameterInfo.ParameterType.IsGenericType || !(parameterInfo.ParameterType.GetGenericTypeDefinition() == typeof(Nullable<>))))
							{
								throw new XamlObjectReaderException(SR.Get("ObjectReaderInstanceDescriptorIncompatibleArgumentTypes", new object[]
								{
									"null",
									parameterInfo.ParameterType
								}));
							}
						}
						else if (!parameterInfo.ParameterType.IsAssignableFrom(obj.GetType()))
						{
							throw new XamlObjectReaderException(SR.Get("ObjectReaderInstanceDescriptorIncompatibleArgumentTypes", new object[]
							{
								obj.GetType(),
								parameterInfo.ParameterType
							}));
						}
					}
				}
			}

			// Token: 0x06000BCB RID: 3019 RVA: 0x0003F8A0 File Offset: 0x0003E6A0
			private void AddArgumentsMembers(ICollection arguments, XamlObjectReader.SerializerContext context)
			{
				if (arguments != null && arguments.Count > 0)
				{
					new XamlObjectReader.MemberMarkupInfo().XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Items);
					XamlObjectReader.MemberMarkupInfo memberMarkupInfo = new XamlObjectReader.MemberMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Arguments)
					};
					foreach (object value in arguments)
					{
						memberMarkupInfo.Children.Add(XamlObjectReader.ObjectMarkupInfo.ForObject(value, context, null, false));
					}
					this.Properties.Add(memberMarkupInfo);
				}
			}

			// Token: 0x06000BCC RID: 3020 RVA: 0x0003F948 File Offset: 0x0003E748
			private bool TryAddPositionalParameters(XamlType xamlType, MemberInfo member, ICollection arguments, XamlObjectReader.SerializerContext context)
			{
				if (arguments != null && arguments.Count > 0)
				{
					ParameterInfo[] methodParams = this.GetMethodParams(member);
					XamlObjectReader.MemberMarkupInfo memberMarkupInfo = new XamlObjectReader.MemberMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.PositionalParameters)
					};
					int num = 0;
					foreach (object obj in arguments)
					{
						XamlType xamlType2 = context.GetXamlType(methodParams[num++].ParameterType);
						ValueSerializer converterInstance = XamlObjectReader.TypeConverterExtensions.GetConverterInstance<ValueSerializer>(xamlType2.ValueSerializer);
						TypeConverter converterInstance2 = XamlObjectReader.TypeConverterExtensions.GetConverterInstance<TypeConverter>(xamlType2.TypeConverter);
						object obj2 = obj;
						context.Instance = obj;
						if (converterInstance2 != null && converterInstance != null && context.CanRoundtripUsingValueSerializer(converterInstance, converterInstance2, obj))
						{
							string data = context.ConvertToString(converterInstance, obj);
							context.Instance = null;
							memberMarkupInfo.Children.Add(new XamlObjectReader.ValueMarkupInfo
							{
								XamlNode = new XamlNode(XamlNodeType.Value, data)
							});
						}
						else if ((converterInstance2 != null && context.TryConvertToMarkupExtension(converterInstance2, ref obj2)) || obj2 is MarkupExtension)
						{
							context.Instance = null;
							XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = XamlObjectReader.ObjectMarkupInfo.ForObject(obj2, context, null, false);
							if (!objectMarkupInfo.IsAttributableMarkupExtension)
							{
								return false;
							}
							memberMarkupInfo.Children.Add(objectMarkupInfo);
						}
						else if (converterInstance2 != null && context.CanRoundTripString(converterInstance2))
						{
							string data2 = context.ConvertTo<string>(converterInstance2, obj);
							context.Instance = null;
							memberMarkupInfo.Children.Add(new XamlObjectReader.ValueMarkupInfo
							{
								XamlNode = new XamlNode(XamlNodeType.Value, data2)
							});
						}
						else
						{
							if (!(obj is string))
							{
								context.Instance = null;
								return false;
							}
							context.Instance = null;
							memberMarkupInfo.Children.Add(new XamlObjectReader.ValueMarkupInfo
							{
								XamlNode = new XamlNode(XamlNodeType.Value, obj)
							});
						}
					}
					this.Properties.Add(memberMarkupInfo);
					return true;
				}
				return false;
			}

			// Token: 0x06000BCD RID: 3021 RVA: 0x0003FB4C File Offset: 0x0003E94C
			protected void AddRecordMembers(object value, XamlObjectReader.SerializerContext context)
			{
				this.AddRecordMembers(value, context, null);
			}

			// Token: 0x06000BCE RID: 3022 RVA: 0x0003FB58 File Offset: 0x0003E958
			private bool TryGetInstanceDescriptorInfo(object value, XamlObjectReader.SerializerContext context, TypeConverter converter, out MemberInfo member, out ICollection arguments, out bool isComplete)
			{
				bool result = false;
				member = null;
				arguments = null;
				isComplete = false;
				context.Instance = value;
				if (converter != null && context.CanConvertTo(converter, typeof(InstanceDescriptor)))
				{
					this.ConvertToInstanceDescriptor(context, value, converter, out member, out arguments, out isComplete);
					result = true;
				}
				return result;
			}

			// Token: 0x06000BCF RID: 3023 RVA: 0x0003FBA4 File Offset: 0x0003E9A4
			private void ConvertToInstanceDescriptor(XamlObjectReader.SerializerContext context, object instance, TypeConverter converter, out MemberInfo member, out ICollection arguments, out bool isComplete)
			{
				InstanceDescriptor instanceDescriptor = context.ConvertTo<InstanceDescriptor>(converter, instance);
				context.Instance = null;
				member = instanceDescriptor.MemberInfo;
				arguments = instanceDescriptor.Arguments;
				isComplete = instanceDescriptor.IsComplete;
			}

			// Token: 0x06000BD0 RID: 3024 RVA: 0x0003FBDC File Offset: 0x0003E9DC
			private bool TryGetDefaultConstructorInfo(XamlType type, out MemberInfo member, out ICollection arguments, out bool isComplete)
			{
				arguments = null;
				isComplete = false;
				member = null;
				return type.IsConstructible && !type.ConstructionRequiresArguments;
			}

			// Token: 0x06000BD1 RID: 3025 RVA: 0x0003FBFC File Offset: 0x0003E9FC
			protected void AddRecordMembers(object value, XamlObjectReader.SerializerContext context, TypeConverter converter)
			{
				Type type = value.GetType();
				XamlType xamlType = context.GetXamlType(type);
				context.Instance = value;
				if (converter == null || !context.CanConvertTo(converter, typeof(InstanceDescriptor)))
				{
					context.Instance = null;
					converter = XamlObjectReader.TypeConverterExtensions.GetConverterInstance<TypeConverter>(xamlType.TypeConverter);
				}
				bool flag;
				ParameterInfo[] methodParameters;
				this.AddRecordConstructionMembers(value, xamlType, context, converter, out flag, out methodParameters);
				if (!flag || xamlType.GetAliasedProperty(XamlLanguage.Name) != null || context.Runtime.AttachedPropertyCount(value) > 0)
				{
					this.AddRecordMembers(value, context, methodParameters, xamlType);
				}
			}

			// Token: 0x06000BD2 RID: 3026 RVA: 0x0003FC88 File Offset: 0x0003EA88
			private void AddRecordMembers(object value, XamlObjectReader.SerializerContext context, ParameterInfo[] methodParameters, XamlType xamlType)
			{
				foreach (XamlMember xamlMember in XamlObjectReader.ObjectMarkupInfo.GetXamlSerializableProperties(xamlType, context))
				{
					if (XamlObjectReader.GetSerializationVisibility(xamlMember) != DesignerSerializationVisibility.Hidden && !XamlObjectReader.ObjectMarkupInfo.PropertyUsedInMethodSignature(xamlMember, methodParameters))
					{
						XamlObjectReader.MemberMarkupInfo memberMarkupInfo = XamlObjectReader.MemberMarkupInfo.ForProperty(value, xamlMember, context);
						if (memberMarkupInfo != null)
						{
							if (xamlMember == xamlType.GetAliasedProperty(XamlLanguage.Name))
							{
								if (XamlObjectReader.ObjectMarkupInfo.IsNull(memberMarkupInfo) || XamlObjectReader.ObjectMarkupInfo.IsEmptyString(memberMarkupInfo))
								{
									continue;
								}
								this.Name = XamlObjectReader.ObjectMarkupInfo.ValidateNamePropertyAndFindName(memberMarkupInfo);
							}
							memberMarkupInfo.IsContent = this.IsPropertyContent(memberMarkupInfo, xamlType);
							this.Properties.Add(memberMarkupInfo);
						}
					}
				}
				this.AddItemsProperty(value, context, xamlType);
				XamlObjectReader.ObjectMarkupInfo.AddAttachedProperties(value, this, context);
			}

			// Token: 0x06000BD3 RID: 3027 RVA: 0x0003FD50 File Offset: 0x0003EB50
			private void AddRecordConstructionMembers(object value, XamlType valueXamlType, XamlObjectReader.SerializerContext context, TypeConverter converter, out bool isComplete, out ParameterInfo[] methodParams)
			{
				MemberInfo memberInfo = null;
				ICollection collection = null;
				isComplete = false;
				if (valueXamlType.IsMarkupExtension)
				{
					if (!this.TryGetInstanceDescriptorInfo(value, context, converter, out memberInfo, out collection, out isComplete))
					{
						if (!this.TryGetDefaultConstructorInfo(valueXamlType, out memberInfo, out collection, out isComplete))
						{
							this.GetConstructorInfo(value, valueXamlType, context, out memberInfo, out collection, out isComplete);
							if (!this.TryAddPositionalParameters(valueXamlType, memberInfo, collection, context))
							{
								this.AddArgumentsMembers(collection, context);
							}
						}
					}
					else if (!this.TryAddPositionalParameters(valueXamlType, memberInfo, collection, context))
					{
						MemberInfo memberInfo2 = memberInfo;
						ICollection collection2 = collection;
						bool flag = isComplete;
						if (!this.TryGetDefaultConstructorInfo(valueXamlType, out memberInfo, out collection, out isComplete))
						{
							memberInfo = memberInfo2;
							collection = collection2;
							isComplete = flag;
							this.AddArgumentsMembers(collection, context);
						}
					}
				}
				else if (!this.TryGetDefaultConstructorInfo(valueXamlType, out memberInfo, out collection, out isComplete))
				{
					if (!this.TryGetInstanceDescriptorInfo(value, context, converter, out memberInfo, out collection, out isComplete))
					{
						this.GetConstructorInfo(value, valueXamlType, context, out memberInfo, out collection, out isComplete);
					}
					this.AddArgumentsMembers(collection, context);
				}
				this.AddFactoryMethodAndValidateArguments(value.GetType(), memberInfo, collection, context, out methodParams);
			}

			// Token: 0x06000BD4 RID: 3028 RVA: 0x0003FE3C File Offset: 0x0003EC3C
			private bool IsPropertyContent(XamlObjectReader.MemberMarkupInfo propertyInfo, XamlType containingType)
			{
				XamlMember member = propertyInfo.XamlNode.Member;
				return !(member != containingType.ContentProperty) && (!propertyInfo.IsAtomic || XamlLanguage.String.CanAssignTo(member.Type));
			}

			// Token: 0x06000BD5 RID: 3029 RVA: 0x0003FE84 File Offset: 0x0003EC84
			private void GetConstructorInfo(object value, XamlType valueXamlType, XamlObjectReader.SerializerContext context, out MemberInfo member, out ICollection arguments, out bool isComplete)
			{
				member = null;
				arguments = null;
				isComplete = false;
				ICollection<XamlMember> allMembers = valueXamlType.GetAllMembers();
				ICollection<XamlMember> allExcludedReadOnlyMembers = valueXamlType.GetAllExcludedReadOnlyMembers();
				List<XamlMember> list = new List<XamlMember>();
				foreach (XamlMember xamlMember in allMembers)
				{
					if (context.IsPropertyReadVisible(xamlMember) && !string.IsNullOrEmpty(XamlObjectReader.GetConstructorArgument(xamlMember)))
					{
						list.Add(xamlMember);
					}
				}
				foreach (XamlMember xamlMember2 in allExcludedReadOnlyMembers)
				{
					if (context.IsPropertyReadVisible(xamlMember2) && !string.IsNullOrEmpty(XamlObjectReader.GetConstructorArgument(xamlMember2)))
					{
						list.Add(xamlMember2);
					}
				}
				foreach (ConstructorInfo constructorInfo in valueXamlType.GetConstructors())
				{
					ParameterInfo[] parameters = constructorInfo.GetParameters();
					if (parameters.Length == list.Count)
					{
						IList list2 = new List<object>(parameters.Length);
						foreach (ParameterInfo parameterInfo in parameters)
						{
							XamlMember xamlMember3 = null;
							foreach (XamlMember xamlMember4 in list)
							{
								if (xamlMember4.Type.UnderlyingType == parameterInfo.ParameterType && XamlObjectReader.GetConstructorArgument(xamlMember4) == parameterInfo.Name)
								{
									xamlMember3 = xamlMember4;
									break;
								}
							}
							if (xamlMember3 == null)
							{
								break;
							}
							list2.Add(context.Runtime.GetValue(value, xamlMember3));
						}
						if (list2.Count == list.Count)
						{
							member = constructorInfo;
							arguments = list2;
							if (list2.Count == allMembers.Count && !valueXamlType.IsCollection && !valueXamlType.IsDictionary)
							{
								isComplete = true;
								break;
							}
							break;
						}
					}
				}
				if (!(member == null) || valueXamlType.UnderlyingType.IsValueType)
				{
					return;
				}
				if (list.Count == 0)
				{
					throw new XamlObjectReaderException(SR.Get("ObjectReaderNoDefaultConstructor", new object[]
					{
						value.GetType()
					}));
				}
				throw new XamlObjectReaderException(SR.Get("ObjectReaderNoMatchingConstructor", new object[]
				{
					value.GetType()
				}));
			}

			// Token: 0x06000BD6 RID: 3030 RVA: 0x00040138 File Offset: 0x0003EF38
			private static void CheckTypeCanRoundtrip(XamlObjectReader.ObjectMarkupInfo objInfo)
			{
				XamlType xamlType = objInfo.XamlNode.XamlType;
				if (!xamlType.IsConstructible)
				{
					using (List<XamlObjectReader.MarkupInfo>.Enumerator enumerator = objInfo.Properties.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (((XamlObjectReader.MemberMarkupInfo)enumerator.Current).IsFactoryMethod && !xamlType.UnderlyingType.IsNested)
							{
								return;
							}
						}
					}
					if (xamlType.UnderlyingType.IsNested)
					{
						throw new XamlObjectReaderException(SR.Get("ObjectReaderTypeIsNested", new object[]
						{
							xamlType.Name
						}));
					}
					throw new XamlObjectReaderException(SR.Get("ObjectReaderTypeCannotRoundtrip", new object[]
					{
						xamlType.Name
					}));
				}
			}

			// Token: 0x06000BD7 RID: 3031 RVA: 0x00040204 File Offset: 0x0003F004
			public void AssignName(XamlObjectReader.SerializerContext context)
			{
				if (this.Name == null)
				{
					this.Name = context.AllocateIdentifier();
					this.AddNameProperty(context);
				}
			}

			// Token: 0x06000BD8 RID: 3032 RVA: 0x00040221 File Offset: 0x0003F021
			public void AssignName(string name, XamlObjectReader.SerializerContext context)
			{
				if (this.Name == null)
				{
					this.Name = name;
					if (name.StartsWith("__ReferenceID", StringComparison.Ordinal))
					{
						this.AddNameProperty(context);
					}
				}
			}

			// Token: 0x06000BD9 RID: 3033 RVA: 0x00040248 File Offset: 0x0003F048
			public void AddNameProperty(XamlObjectReader.SerializerContext context)
			{
				this.Properties.Add(new XamlObjectReader.MemberMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Name),
					Children = 
					{
						new XamlObjectReader.ValueMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.Value, this.Name)
						}
					}
				});
				if (base.XamlNode.NodeType == XamlNodeType.GetObject)
				{
					XamlType data = context.LocalAssemblyAwareGetXamlType(this.Object.GetType());
					base.XamlNode = new XamlNode(XamlNodeType.StartObject, data);
				}
			}

			// Token: 0x06000BDA RID: 3034 RVA: 0x000402C8 File Offset: 0x0003F0C8
			public override void EnsureNoDuplicateNames(Stack<XamlObjectReader.HashSet<string>> namesInCurrentScope)
			{
				if (!string.IsNullOrEmpty(this.Name) && !namesInCurrentScope.Peek().Add(this.Name))
				{
					throw new XamlObjectReaderException(SR.Get("ObjectReaderXamlNamedElementAlreadyRegistered", new object[]
					{
						this.Name
					}));
				}
				foreach (XamlObjectReader.MarkupInfo markupInfo in this.Properties)
				{
					foreach (XamlObjectReader.MarkupInfo markupInfo2 in ((XamlObjectReader.MemberMarkupInfo)markupInfo).Children)
					{
						((XamlObjectReader.ObjectOrValueMarkupInfo)markupInfo2).EnsureNoDuplicateNames(namesInCurrentScope);
					}
				}
			}

			// Token: 0x06000BDB RID: 3035 RVA: 0x0004039C File Offset: 0x0003F19C
			private static string ConvertTypeAndMethodToString(Type type, string methodName, XamlObjectReader.SerializerContext context)
			{
				return context.ConvertXamlTypeToString(context.LocalAssemblyAwareGetXamlType(type)) + "." + methodName;
			}

			// Token: 0x06000BDC RID: 3036 RVA: 0x000403B8 File Offset: 0x0003F1B8
			private static XamlObjectReader.ObjectMarkupInfo ForArray(Array value, XamlObjectReader.SerializerContext context)
			{
				if (value.Rank > 1)
				{
					throw new XamlObjectReaderException(SR.Get("ObjectReaderMultidimensionalArrayNotSupported"));
				}
				XamlType itemType = context.LocalAssemblyAwareGetXamlType(value.GetType()).ItemType;
				XamlObjectReader.MemberMarkupInfo memberMarkupInfo = new XamlObjectReader.MemberMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Items)
				};
				foreach (object value2 in value)
				{
					memberMarkupInfo.Children.Add(XamlObjectReader.ObjectMarkupInfo.ForObject(value2, context, null, false));
				}
				XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = new XamlObjectReader.ObjectMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.StartObject, XamlLanguage.Array),
					Object = value,
					Properties = 
					{
						new XamlObjectReader.MemberMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Array.GetMember("Type")),
							Children = 
							{
								new XamlObjectReader.ValueMarkupInfo
								{
									XamlNode = new XamlNode(XamlNodeType.Value, context.ConvertXamlTypeToString(itemType))
								}
							}
						}
					}
				};
				if (memberMarkupInfo.Children.Count != 0)
				{
					XamlObjectReader.ObjectMarkupInfo item = new XamlObjectReader.ObjectMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.GetObject),
						Properties = 
						{
							memberMarkupInfo
						}
					};
					XamlObjectReader.MemberMarkupInfo item2 = new XamlObjectReader.MemberMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Array.ContentProperty),
						Children = 
						{
							item
						}
					};
					objectMarkupInfo.Properties.Add(item2);
				}
				XamlObjectReader.ObjectMarkupInfo.AddAttachedProperties(value, objectMarkupInfo, context);
				return objectMarkupInfo;
			}

			// Token: 0x06000BDD RID: 3037 RVA: 0x00040534 File Offset: 0x0003F334
			private static void AddAttachedProperties(object value, XamlObjectReader.ObjectMarkupInfo objectInfo, XamlObjectReader.SerializerContext context)
			{
				KeyValuePair<AttachableMemberIdentifier, object>[] attachedProperties = context.Runtime.GetAttachedProperties(value);
				if (attachedProperties != null)
				{
					foreach (KeyValuePair<AttachableMemberIdentifier, object> keyValuePair in attachedProperties)
					{
						XamlType xamlType = context.GetXamlType(keyValuePair.Key.DeclaringType);
						if (xamlType.IsVisibleTo(context.LocalAssembly))
						{
							XamlMember attachableMember = xamlType.GetAttachableMember(keyValuePair.Key.MemberName);
							if (attachableMember == null)
							{
								throw new XamlObjectReaderException(SR.Get("ObjectReaderAttachedPropertyNotFound", new object[]
								{
									xamlType,
									keyValuePair.Key.MemberName
								}));
							}
							if (XamlObjectReader.ObjectMarkupInfo.CanPropertyXamlRoundtrip(attachableMember, context))
							{
								XamlObjectReader.MemberMarkupInfo memberMarkupInfo = XamlObjectReader.MemberMarkupInfo.ForAttachedProperty(value, attachableMember, keyValuePair.Value, context);
								if (memberMarkupInfo != null)
								{
									objectInfo.Properties.Add(memberMarkupInfo);
								}
							}
						}
					}
				}
			}

			// Token: 0x06000BDE RID: 3038 RVA: 0x0004060B File Offset: 0x0003F40B
			private static XamlObjectReader.ObjectMarkupInfo ForNull()
			{
				return new XamlObjectReader.ObjectMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.StartObject, XamlLanguage.Null)
				};
			}

			// Token: 0x06000BDF RID: 3039 RVA: 0x00040624 File Offset: 0x0003F424
			public static XamlObjectReader.ObjectMarkupInfo ForObject(object value, XamlObjectReader.SerializerContext context, TypeConverter instanceConverter = null, bool isRoot = false)
			{
				if (value == null)
				{
					return XamlObjectReader.ObjectMarkupInfo.ForNull();
				}
				XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = context.ReferenceTable.Find(value);
				if (objectMarkupInfo != null)
				{
					objectMarkupInfo.AssignName(context);
					return new XamlObjectReader.ReferenceMarkupInfo(objectMarkupInfo);
				}
				context.IsRoot = isRoot;
				Array array = value as Array;
				if (array != null)
				{
					return XamlObjectReader.ObjectMarkupInfo.ForArray(array, context);
				}
				XamlType xamlType = context.GetXamlType(value.GetType());
				ValueSerializer valueSerializer = null;
				TypeConverter typeConverter = null;
				if (xamlType.ContentProperty == null || (xamlType.ContentProperty.TypeConverter != BuiltInValueConverter.String && xamlType.ContentProperty.TypeConverter != BuiltInValueConverter.Object))
				{
					valueSerializer = XamlObjectReader.TypeConverterExtensions.GetConverterInstance<ValueSerializer>(xamlType.ValueSerializer);
					typeConverter = XamlObjectReader.TypeConverterExtensions.GetConverterInstance<TypeConverter>(xamlType.TypeConverter);
				}
				context.Instance = value;
				XamlObjectReader.ObjectMarkupInfo objectMarkupInfo2;
				if (xamlType.DeferringLoader != null)
				{
					objectMarkupInfo2 = XamlObjectReader.MemberMarkupInfo.ConvertToXamlReader(value, xamlType.DeferringLoader, context);
				}
				else if (typeConverter != null && valueSerializer != null && context.CanRoundtripUsingValueSerializer(valueSerializer, typeConverter, value))
				{
					if (isRoot)
					{
						context.ReserveDefaultPrefixForRootObject(value);
					}
					string value2 = context.ConvertToString(valueSerializer, value);
					context.Instance = null;
					objectMarkupInfo2 = XamlObjectReader.ObjectMarkupInfo.ForTypeConverted(value2, value, context);
				}
				else if (typeConverter != null && context.TryConvertToMarkupExtension(typeConverter, ref value))
				{
					context.Instance = null;
					if (isRoot)
					{
						context.ReserveDefaultPrefixForRootObject(value);
					}
					objectMarkupInfo2 = XamlObjectReader.ObjectMarkupInfo.ForObject(value, context, null, false);
				}
				else
				{
					Type type = value as Type;
					if (type != null)
					{
						context.Instance = null;
						objectMarkupInfo2 = XamlObjectReader.ObjectMarkupInfo.ForObject(new TypeExtension(type), context, null, false);
					}
					else if (typeConverter != null && context.CanRoundTripString(typeConverter))
					{
						if (isRoot)
						{
							context.ReserveDefaultPrefixForRootObject(value);
						}
						string value3 = context.ConvertTo<string>(typeConverter, value);
						context.Instance = null;
						objectMarkupInfo2 = XamlObjectReader.ObjectMarkupInfo.ForTypeConverted(value3, value, context);
					}
					else if (value is string)
					{
						context.Instance = null;
						objectMarkupInfo2 = XamlObjectReader.ObjectMarkupInfo.ForTypeConverted((string)value, value, context);
					}
					else
					{
						if (isRoot)
						{
							context.ReserveDefaultPrefixForRootObject(value);
						}
						context.Instance = null;
						objectMarkupInfo2 = XamlObjectReader.ObjectMarkupInfo.ForObjectInternal(value, context, instanceConverter);
					}
				}
				string text = context.ReferenceTable.FindInServiceProviderTable(value);
				if (text != null)
				{
					objectMarkupInfo2.AssignName(text, context);
				}
				XamlObjectReader.ObjectMarkupInfo.CheckTypeCanRoundtrip(objectMarkupInfo2);
				return objectMarkupInfo2;
			}

			// Token: 0x06000BE0 RID: 3040 RVA: 0x00040828 File Offset: 0x0003F628
			private static XamlObjectReader.ObjectMarkupInfo ForObjectInternal(object value, XamlObjectReader.SerializerContext context, TypeConverter converter)
			{
				XamlType data = context.LocalAssemblyAwareGetXamlType(value.GetType());
				XamlObjectReader.ObjectMarkupInfo objectMarkupInfo;
				if (value is INameScope)
				{
					XamlObjectReader.NameScopeMarkupInfo nameScopeMarkupInfo = new XamlObjectReader.NameScopeMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartObject, data),
						Object = value,
						SourceObject = value,
						ParentTable = context.ReferenceTable
					};
					context.PendingNameScopes.Enqueue(nameScopeMarkupInfo);
					XamlObjectReader.ObjectMarkupInfo.AddReference(value, nameScopeMarkupInfo, context);
					objectMarkupInfo = nameScopeMarkupInfo;
				}
				else
				{
					objectMarkupInfo = new XamlObjectReader.ObjectMarkupInfo
					{
						XamlNode = new XamlNode(XamlNodeType.StartObject, data),
						Object = value
					};
					XamlObjectReader.ObjectMarkupInfo.AddReference(value, objectMarkupInfo, context);
					objectMarkupInfo.AddRecordMembers(value, context, converter);
				}
				return objectMarkupInfo;
			}

			// Token: 0x06000BE1 RID: 3041 RVA: 0x000408BB File Offset: 0x0003F6BB
			private static void AddReference(object value, XamlObjectReader.ObjectMarkupInfo objectInfo, XamlObjectReader.SerializerContext context)
			{
				context.ReferenceTable.Add(value, objectInfo);
			}

			// Token: 0x06000BE2 RID: 3042 RVA: 0x000408CC File Offset: 0x0003F6CC
			private static XamlObjectReader.ObjectMarkupInfo ForTypeConverted(string value, object originalValue, XamlObjectReader.SerializerContext context)
			{
				XamlType data = context.LocalAssemblyAwareGetXamlType(originalValue.GetType());
				XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = new XamlObjectReader.ObjectMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.StartObject, data),
					Object = originalValue
				};
				value = (value ?? string.Empty);
				objectMarkupInfo.Properties.Add(new XamlObjectReader.MemberMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.Initialization),
					Children = 
					{
						new XamlObjectReader.ValueMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.Value, value)
						}
					}
				});
				XamlObjectReader.ObjectMarkupInfo.AddAttachedProperties(originalValue, objectMarkupInfo, context);
				return objectMarkupInfo;
			}

			// Token: 0x06000BE3 RID: 3043 RVA: 0x00040954 File Offset: 0x0003F754
			private static bool IsEmptyString(XamlObjectReader.MemberMarkupInfo propertyInfo)
			{
				if (propertyInfo.Children.Count == 1)
				{
					XamlObjectReader.ValueMarkupInfo valueMarkupInfo = propertyInfo.Children[0] as XamlObjectReader.ValueMarkupInfo;
					if (valueMarkupInfo != null)
					{
						return object.Equals(valueMarkupInfo.XamlNode.Value, string.Empty);
					}
				}
				return false;
			}

			// Token: 0x06000BE4 RID: 3044 RVA: 0x000409A0 File Offset: 0x0003F7A0
			private static bool IsNull(XamlObjectReader.MemberMarkupInfo propertyInfo)
			{
				if (propertyInfo.Children.Count == 1)
				{
					XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = propertyInfo.Children[0] as XamlObjectReader.ObjectMarkupInfo;
					if (objectMarkupInfo != null)
					{
						return objectMarkupInfo.XamlNode.XamlType == XamlLanguage.Null;
					}
				}
				return false;
			}

			// Token: 0x06000BE5 RID: 3045 RVA: 0x000409EC File Offset: 0x0003F7EC
			private static bool PropertyUsedInMethodSignature(XamlMember property, ParameterInfo[] methodParameters)
			{
				if (methodParameters != null && !string.IsNullOrEmpty(XamlObjectReader.GetConstructorArgument(property)))
				{
					foreach (ParameterInfo parameterInfo in methodParameters)
					{
						if (parameterInfo.Name == XamlObjectReader.GetConstructorArgument(property) && property.Type.UnderlyingType == parameterInfo.ParameterType)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06000BE6 RID: 3046 RVA: 0x00040A4C File Offset: 0x0003F84C
			private static string ValidateNamePropertyAndFindName(XamlObjectReader.MemberMarkupInfo propertyInfo)
			{
				if (propertyInfo.Children.Count == 1)
				{
					XamlObjectReader.ValueMarkupInfo valueMarkupInfo = propertyInfo.Children[0] as XamlObjectReader.ValueMarkupInfo;
					string text = ((valueMarkupInfo != null) ? valueMarkupInfo.XamlNode.Value : null) as string;
					if (text != null)
					{
						return text;
					}
				}
				XamlMember member = propertyInfo.XamlNode.Member;
				throw new XamlObjectReaderException(SR.Get("ObjectReaderXamlNamePropertyMustBeString", new object[]
				{
					member.Name,
					member.DeclaringType
				}));
			}

			// Token: 0x06000BE7 RID: 3047 RVA: 0x00040ACD File Offset: 0x0003F8CD
			internal static bool CanPropertyXamlRoundtrip(XamlMember property, XamlObjectReader.SerializerContext context)
			{
				return !property.IsEvent && context.IsPropertyReadVisible(property) && (context.IsPropertyWriteVisible(property) || property.Type.IsUsableAsReadOnly);
			}

			// Token: 0x06000BE8 RID: 3048 RVA: 0x00040AF8 File Offset: 0x0003F8F8
			private static List<XamlMember> GetXamlSerializableProperties(XamlType type, XamlObjectReader.SerializerContext context)
			{
				List<XamlMember> list = new List<XamlMember>();
				foreach (XamlMember xamlMember in type.GetAllMembers())
				{
					if (XamlObjectReader.ObjectMarkupInfo.CanPropertyXamlRoundtrip(xamlMember, context))
					{
						list.Add(xamlMember);
					}
				}
				return list;
			}

			// Token: 0x04000526 RID: 1318
			private List<XamlObjectReader.MarkupInfo> properties = new List<XamlObjectReader.MarkupInfo>();

			// Token: 0x04000527 RID: 1319
			private bool? isAttributableMarkupExtension;

			// Token: 0x0200016A RID: 362
			private class PropertySorterForXmlSyntax : IComparer<XamlObjectReader.MarkupInfo>
			{
				// Token: 0x06000E8B RID: 3723 RVA: 0x0004A830 File Offset: 0x00049630
				public int Compare(XamlObjectReader.MarkupInfo x, XamlObjectReader.MarkupInfo y)
				{
					XamlObjectReader.MemberMarkupInfo memberMarkupInfo = (XamlObjectReader.MemberMarkupInfo)x;
					XamlObjectReader.MemberMarkupInfo memberMarkupInfo2 = (XamlObjectReader.MemberMarkupInfo)y;
					XamlMember member = x.XamlNode.Member;
					XamlMember member2 = y.XamlNode.Member;
					bool isFactoryMethod = memberMarkupInfo.IsFactoryMethod;
					bool isFactoryMethod2 = memberMarkupInfo2.IsFactoryMethod;
					if (isFactoryMethod && !isFactoryMethod2)
					{
						return -1;
					}
					if (isFactoryMethod2 && !isFactoryMethod)
					{
						return 1;
					}
					bool flag = memberMarkupInfo.IsContent || member == XamlLanguage.Items;
					bool flag2 = memberMarkupInfo2.IsContent || member2 == XamlLanguage.Items;
					if (flag && !flag2)
					{
						return 1;
					}
					if (flag2 && !flag)
					{
						return -1;
					}
					bool isAttributableMarkupExtension = memberMarkupInfo.IsAttributableMarkupExtension;
					bool isAttributableMarkupExtension2 = memberMarkupInfo2.IsAttributableMarkupExtension;
					if (isAttributableMarkupExtension && !isAttributableMarkupExtension2)
					{
						return -1;
					}
					if (isAttributableMarkupExtension2 && !isAttributableMarkupExtension)
					{
						return 1;
					}
					bool isAtomic = memberMarkupInfo.IsAtomic;
					bool isAtomic2 = memberMarkupInfo2.IsAtomic;
					bool flag3 = member == XamlLanguage.Initialization;
					bool flag4 = member2 == XamlLanguage.Initialization;
					bool flag5 = isAtomic && !flag3;
					bool flag6 = isAtomic2 && !flag4;
					if (flag5 && !flag6)
					{
						return -1;
					}
					if (flag6 && !flag5)
					{
						return 1;
					}
					if (isAtomic && !isAtomic2)
					{
						return -1;
					}
					if (isAtomic2 && !isAtomic)
					{
						return 1;
					}
					if (flag3 && !flag4)
					{
						return -1;
					}
					if (flag4 && !flag3)
					{
						return 1;
					}
					bool flag7 = member == XamlLanguage.Arguments;
					bool flag8 = member2 == XamlLanguage.Arguments;
					if (flag7 && !flag8)
					{
						return -1;
					}
					if (flag8 && !flag7)
					{
						return 1;
					}
					bool isDirective = member.IsDirective;
					bool isDirective2 = member2.IsDirective;
					if (isDirective && !isDirective2)
					{
						return -1;
					}
					if (isDirective2 && !isDirective)
					{
						return 1;
					}
					return string.CompareOrdinal(member.Name, member2.Name);
				}

				// Token: 0x040006AF RID: 1711
				private const int XFirst = -1;

				// Token: 0x040006B0 RID: 1712
				private const int YFirst = 1;

				// Token: 0x040006B1 RID: 1713
				public static readonly XamlObjectReader.ObjectMarkupInfo.PropertySorterForXmlSyntax Instance = new XamlObjectReader.ObjectMarkupInfo.PropertySorterForXmlSyntax();
			}

			// Token: 0x0200016B RID: 363
			private class PropertySorterForCurlySyntax : IComparer<XamlObjectReader.MarkupInfo>
			{
				// Token: 0x06000E8E RID: 3726 RVA: 0x0004A9E8 File Offset: 0x000497E8
				public int Compare(XamlObjectReader.MarkupInfo x, XamlObjectReader.MarkupInfo y)
				{
					XamlObjectReader.MemberMarkupInfo memberMarkupInfo = (XamlObjectReader.MemberMarkupInfo)x;
					XamlObjectReader.MemberMarkupInfo memberMarkupInfo2 = (XamlObjectReader.MemberMarkupInfo)y;
					XamlMember member = x.XamlNode.Member;
					XamlMember member2 = y.XamlNode.Member;
					bool flag = member == XamlLanguage.PositionalParameters;
					bool flag2 = member2 == XamlLanguage.PositionalParameters;
					if (flag && !flag2)
					{
						return -1;
					}
					if (flag2 && !flag)
					{
						return 1;
					}
					bool isFactoryMethod = memberMarkupInfo.IsFactoryMethod;
					bool isFactoryMethod2 = memberMarkupInfo2.IsFactoryMethod;
					if (isFactoryMethod && !isFactoryMethod2)
					{
						return -1;
					}
					if (isFactoryMethod2 && !isFactoryMethod)
					{
						return 1;
					}
					bool isAttributableMarkupExtension = memberMarkupInfo.IsAttributableMarkupExtension;
					bool isAttributableMarkupExtension2 = memberMarkupInfo2.IsAttributableMarkupExtension;
					if (isAttributableMarkupExtension && !isAttributableMarkupExtension2)
					{
						return -1;
					}
					if (isAttributableMarkupExtension2 && !isAttributableMarkupExtension)
					{
						return 1;
					}
					bool isAtomic = memberMarkupInfo.IsAtomic;
					bool isAtomic2 = memberMarkupInfo2.IsAtomic;
					if (isAtomic && !isAtomic2)
					{
						return -1;
					}
					if (isAtomic2 && !isAtomic)
					{
						return 1;
					}
					bool isDirective = member.IsDirective;
					bool isDirective2 = member2.IsDirective;
					if (isDirective && !isDirective2)
					{
						return -1;
					}
					if (isDirective2 && !isDirective2)
					{
						return 1;
					}
					return string.CompareOrdinal(member.Name, member2.Name);
				}

				// Token: 0x040006B2 RID: 1714
				private const int Equal = 0;

				// Token: 0x040006B3 RID: 1715
				private const int XFirst = -1;

				// Token: 0x040006B4 RID: 1716
				private const int YFirst = 1;

				// Token: 0x040006B5 RID: 1717
				public static readonly XamlObjectReader.ObjectMarkupInfo.PropertySorterForCurlySyntax Instance = new XamlObjectReader.ObjectMarkupInfo.PropertySorterForCurlySyntax();
			}
		}

		// Token: 0x02000106 RID: 262
		private class ReferenceMarkupInfo : XamlObjectReader.ObjectMarkupInfo
		{
			// Token: 0x1700035B RID: 859
			// (get) Token: 0x06000BEA RID: 3050 RVA: 0x00040B6B File Offset: 0x0003F96B
			// (set) Token: 0x06000BEB RID: 3051 RVA: 0x00040B73 File Offset: 0x0003F973
			public XamlObjectReader.ObjectMarkupInfo Target { get; set; }

			// Token: 0x06000BEC RID: 3052 RVA: 0x00040B7C File Offset: 0x0003F97C
			public ReferenceMarkupInfo(XamlObjectReader.ObjectMarkupInfo target)
			{
				base.XamlNode = new XamlNode(XamlNodeType.StartObject, XamlLanguage.Reference);
				this.nameProperty = new XamlObjectReader.MemberMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.StartMember, XamlLanguage.PositionalParameters)
				};
				base.Properties.Add(this.nameProperty);
				this.Target = target;
				base.Object = target.Object;
			}

			// Token: 0x06000BED RID: 3053 RVA: 0x00040BE0 File Offset: 0x0003F9E0
			public override List<XamlObjectReader.MarkupInfo> Decompose()
			{
				this.nameProperty.Children.Add(new XamlObjectReader.ValueMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.Value, this.Target.Name)
				});
				return base.Decompose();
			}

			// Token: 0x0400052B RID: 1323
			private XamlObjectReader.MemberMarkupInfo nameProperty;
		}

		// Token: 0x02000107 RID: 263
		private class ReferenceTable
		{
			// Token: 0x06000BEE RID: 3054 RVA: 0x00040C14 File Offset: 0x0003FA14
			public ReferenceTable(XamlObjectReader.ReferenceTable parent)
			{
				this.parent = parent;
				this.objectGraphTable = new Dictionary<object, XamlObjectReader.ObjectMarkupInfo>(new XamlObjectReader.ObjectReferenceEqualityComparer());
			}

			// Token: 0x06000BEF RID: 3055 RVA: 0x00040C33 File Offset: 0x0003FA33
			public void Add(object value, XamlObjectReader.ObjectMarkupInfo info)
			{
				this.objectGraphTable.Add(value, info);
			}

			// Token: 0x06000BF0 RID: 3056 RVA: 0x00040C42 File Offset: 0x0003FA42
			public void AddToServiceProviderTable(object value, string name)
			{
				if (this.serviceProviderTable == null)
				{
					this.serviceProviderTable = new Dictionary<object, string>(new XamlObjectReader.ObjectReferenceEqualityComparer());
				}
				this.serviceProviderTable.Add(value, name);
			}

			// Token: 0x06000BF1 RID: 3057 RVA: 0x00040C6C File Offset: 0x0003FA6C
			public XamlObjectReader.ObjectMarkupInfo Find(object value)
			{
				XamlObjectReader.ObjectMarkupInfo result;
				if (!this.objectGraphTable.TryGetValue(value, out result) && this.parent != null)
				{
					return this.parent.Find(value);
				}
				return result;
			}

			// Token: 0x06000BF2 RID: 3058 RVA: 0x00040CA0 File Offset: 0x0003FAA0
			public string FindInServiceProviderTable(object value)
			{
				string result = null;
				if (this.serviceProviderTable != null)
				{
					this.serviceProviderTable.TryGetValue(value, out result);
				}
				return result;
			}

			// Token: 0x0400052C RID: 1324
			private XamlObjectReader.ReferenceTable parent;

			// Token: 0x0400052D RID: 1325
			private Dictionary<object, XamlObjectReader.ObjectMarkupInfo> objectGraphTable;

			// Token: 0x0400052E RID: 1326
			private Dictionary<object, string> serviceProviderTable;
		}

		// Token: 0x02000108 RID: 264
		private class SerializerContext
		{
			// Token: 0x06000BF3 RID: 3059 RVA: 0x00040CC8 File Offset: 0x0003FAC8
			public SerializerContext(XamlSchemaContext schemaContext, XamlObjectReaderSettings settings)
			{
				this.pendingNameScopes = new Queue<XamlObjectReader.NameScopeMarkupInfo>();
				XamlObjectReader.TypeDescriptorAndValueSerializerContext typeDescriptorAndValueSerializerContext = new XamlObjectReader.TypeDescriptorAndValueSerializerContext(this);
				this.typeDescriptorContext = typeDescriptorAndValueSerializerContext;
				this.valueSerializerContext = typeDescriptorAndValueSerializerContext;
				this.namespaceToPrefixMap = new Dictionary<string, string>();
				this.prefixToNamespaceMap = new Dictionary<string, string>();
				this.ReferenceTable = new XamlObjectReader.ReferenceTable(null);
				this.schemaContext = schemaContext;
				this.runtime = new ClrObjectRuntime(null, false);
				this.settings = settings;
			}

			// Token: 0x1700035C RID: 860
			// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x00040D38 File Offset: 0x0003FB38
			public XamlObjectReaderSettings Settings
			{
				get
				{
					return this.settings;
				}
			}

			// Token: 0x1700035D RID: 861
			// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x00040D40 File Offset: 0x0003FB40
			// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x00040D48 File Offset: 0x0003FB48
			public object Instance { get; set; }

			// Token: 0x06000BF7 RID: 3063 RVA: 0x00040D54 File Offset: 0x0003FB54
			public void ReserveDefaultPrefixForRootObject(object obj)
			{
				string preferredXamlNamespace = this.GetXamlType(obj.GetType()).PreferredXamlNamespace;
				if (preferredXamlNamespace != "http://schemas.microsoft.com/winfx/2006/xaml")
				{
					this.namespaceToPrefixMap.Add(preferredXamlNamespace, string.Empty);
					this.prefixToNamespaceMap.Add(string.Empty, preferredXamlNamespace);
				}
			}

			// Token: 0x1700035E RID: 862
			// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x00040DA2 File Offset: 0x0003FBA2
			public ClrObjectRuntime Runtime
			{
				get
				{
					return this.runtime;
				}
			}

			// Token: 0x1700035F RID: 863
			// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x00040DAA File Offset: 0x0003FBAA
			public Queue<XamlObjectReader.NameScopeMarkupInfo> PendingNameScopes
			{
				get
				{
					return this.pendingNameScopes;
				}
			}

			// Token: 0x17000360 RID: 864
			// (get) Token: 0x06000BFA RID: 3066 RVA: 0x00040DB2 File Offset: 0x0003FBB2
			// (set) Token: 0x06000BFB RID: 3067 RVA: 0x00040DBA File Offset: 0x0003FBBA
			public XamlObjectReader.ReferenceTable ReferenceTable { get; set; }

			// Token: 0x17000361 RID: 865
			// (get) Token: 0x06000BFC RID: 3068 RVA: 0x00040DC3 File Offset: 0x0003FBC3
			public IValueSerializerContext ValueSerializerContext
			{
				get
				{
					return this.valueSerializerContext;
				}
			}

			// Token: 0x17000362 RID: 866
			// (get) Token: 0x06000BFD RID: 3069 RVA: 0x00040DCB File Offset: 0x0003FBCB
			public ITypeDescriptorContext TypeDescriptorContext
			{
				get
				{
					return this.typeDescriptorContext;
				}
			}

			// Token: 0x17000363 RID: 867
			// (get) Token: 0x06000BFE RID: 3070 RVA: 0x00040DD3 File Offset: 0x0003FBD3
			public XamlSchemaContext SchemaContext
			{
				get
				{
					return this.schemaContext;
				}
			}

			// Token: 0x06000BFF RID: 3071 RVA: 0x00040DDC File Offset: 0x0003FBDC
			public List<XamlNode> GetSortedNamespaceNodes()
			{
				List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
				foreach (KeyValuePair<string, string> item in this.namespaceToPrefixMap)
				{
					list.Add(item);
				}
				list.Sort(new Comparison<KeyValuePair<string, string>>(XamlObjectReader.SerializerContext.CompareByValue));
				return list.ConvertAll<XamlNode>((KeyValuePair<string, string> pair) => new XamlNode(XamlNodeType.NamespaceDeclaration, new NamespaceDeclaration(pair.Key, pair.Value)));
			}

			// Token: 0x17000364 RID: 868
			// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00040E6C File Offset: 0x0003FC6C
			public Assembly LocalAssembly
			{
				get
				{
					return this.Settings.LocalAssembly;
				}
			}

			// Token: 0x17000365 RID: 869
			// (get) Token: 0x06000C01 RID: 3073 RVA: 0x00040E79 File Offset: 0x0003FC79
			// (set) Token: 0x06000C02 RID: 3074 RVA: 0x00040E81 File Offset: 0x0003FC81
			public bool IsRoot { get; set; }

			// Token: 0x17000366 RID: 870
			// (get) Token: 0x06000C03 RID: 3075 RVA: 0x00040E8A File Offset: 0x0003FC8A
			// (set) Token: 0x06000C04 RID: 3076 RVA: 0x00040E92 File Offset: 0x0003FC92
			public Type RootType { get; set; }

			// Token: 0x06000C05 RID: 3077 RVA: 0x00040E9B File Offset: 0x0003FC9B
			private static int CompareByValue(KeyValuePair<string, string> x, KeyValuePair<string, string> y)
			{
				return string.Compare(y.Value, x.Value, false, TypeConverterHelper.InvariantEnglishUS);
			}

			// Token: 0x06000C06 RID: 3078 RVA: 0x00040EB8 File Offset: 0x0003FCB8
			public string AllocateIdentifier()
			{
				string str = "__ReferenceID";
				int num = this.lastIdentifier;
				this.lastIdentifier = num + 1;
				return str + num.ToString();
			}

			// Token: 0x06000C07 RID: 3079 RVA: 0x00040EE8 File Offset: 0x0003FCE8
			public bool TryHoistNamespaceDeclaration(NamespaceDeclaration namespaceDeclaration)
			{
				string a;
				if (this.prefixToNamespaceMap.TryGetValue(namespaceDeclaration.Prefix, out a))
				{
					return a == namespaceDeclaration.Namespace;
				}
				this.namespaceToPrefixMap.Add(namespaceDeclaration.Namespace, namespaceDeclaration.Prefix);
				this.prefixToNamespaceMap.Add(namespaceDeclaration.Prefix, namespaceDeclaration.Namespace);
				return true;
			}

			// Token: 0x06000C08 RID: 3080 RVA: 0x00040F4C File Offset: 0x0003FD4C
			public string FindPrefix(string ns)
			{
				string text = null;
				if (this.namespaceToPrefixMap.TryGetValue(ns, out text))
				{
					return text;
				}
				string preferredPrefix = this.SchemaContext.GetPreferredPrefix(ns);
				if (preferredPrefix != "x" && !this.namespaceToPrefixMap.ContainsValue(string.Empty))
				{
					text = string.Empty;
				}
				if (text == null)
				{
					text = preferredPrefix;
					int num = 0;
					while (this.namespaceToPrefixMap.ContainsValue(text))
					{
						num++;
						text = preferredPrefix + num.ToString(TypeConverterHelper.InvariantEnglishUS);
					}
					if (text.Length == 0)
					{
						XmlConvert.VerifyNCName(text);
					}
				}
				this.namespaceToPrefixMap.Add(ns, text);
				this.prefixToNamespaceMap.Add(text, ns);
				return text;
			}

			// Token: 0x06000C09 RID: 3081 RVA: 0x00040FF8 File Offset: 0x0003FDF8
			public XamlType GetXamlType(Type clrType)
			{
				XamlType xamlType = this.schemaContext.GetXamlType(clrType);
				if (xamlType == null)
				{
					throw new XamlObjectReaderException(SR.Get("ObjectReaderTypeNotAllowed", new object[]
					{
						this.schemaContext.GetType(),
						clrType
					}));
				}
				return xamlType;
			}

			// Token: 0x06000C0A RID: 3082 RVA: 0x00041044 File Offset: 0x0003FE44
			public XamlType LocalAssemblyAwareGetXamlType(Type clrType)
			{
				XamlType xamlType = this.GetXamlType(clrType);
				if (!xamlType.IsVisibleTo(this.LocalAssembly) && !typeof(Type).IsAssignableFrom(clrType))
				{
					throw new XamlObjectReaderException(SR.Get("ObjectReader_TypeNotVisible", new object[]
					{
						clrType.FullName
					}));
				}
				return xamlType;
			}

			// Token: 0x06000C0B RID: 3083 RVA: 0x00041099 File Offset: 0x0003FE99
			public bool CanConvertTo(TypeConverter converter, Type type)
			{
				return this.Runtime.CanConvertTo(this.TypeDescriptorContext, converter, type);
			}

			// Token: 0x06000C0C RID: 3084 RVA: 0x000410AE File Offset: 0x0003FEAE
			public bool CanRoundTripString(TypeConverter converter)
			{
				return !(converter is ReferenceConverter) && this.Runtime.CanConvertFrom<string>(this.TypeDescriptorContext, converter) && this.Runtime.CanConvertTo(this.TypeDescriptorContext, converter, typeof(string));
			}

			// Token: 0x06000C0D RID: 3085 RVA: 0x000410EC File Offset: 0x0003FEEC
			public bool CanRoundtripUsingValueSerializer(ValueSerializer valueSerializer, TypeConverter typeConverter, object value)
			{
				return valueSerializer != null && typeConverter != null && this.Runtime.CanConvertToString(this.ValueSerializerContext, valueSerializer, value) && this.Runtime.CanConvertFrom<string>(this.TypeDescriptorContext, typeConverter);
			}

			// Token: 0x06000C0E RID: 3086 RVA: 0x0004111D File Offset: 0x0003FF1D
			public string ConvertToString(ValueSerializer valueSerializer, object value)
			{
				return this.Runtime.ConvertToString(this.valueSerializerContext, valueSerializer, value);
			}

			// Token: 0x06000C0F RID: 3087 RVA: 0x00041132 File Offset: 0x0003FF32
			public T ConvertTo<T>(TypeConverter converter, object value)
			{
				return this.Runtime.ConvertToValue<T>(this.TypeDescriptorContext, converter, value);
			}

			// Token: 0x06000C10 RID: 3088 RVA: 0x00041148 File Offset: 0x0003FF48
			public bool TryValueSerializeToString(ValueSerializer valueSerializer, TypeConverter propertyConverter, XamlObjectReader.SerializerContext context, ref object value)
			{
				if (value == null)
				{
					return false;
				}
				if (value is string)
				{
					return true;
				}
				TypeConverter converterInstance = XamlObjectReader.TypeConverterExtensions.GetConverterInstance<TypeConverter>(context.GetXamlType(value.GetType()).TypeConverter);
				if (!this.CanRoundtripUsingValueSerializer(valueSerializer, propertyConverter, value) && !this.CanRoundtripUsingValueSerializer(valueSerializer, converterInstance, value))
				{
					return false;
				}
				value = this.Runtime.ConvertToString(this.ValueSerializerContext, valueSerializer, value);
				return true;
			}

			// Token: 0x06000C11 RID: 3089 RVA: 0x000411B6 File Offset: 0x0003FFB6
			public bool TryTypeConvertToString(TypeConverter converter, ref object value)
			{
				if (value == null)
				{
					return false;
				}
				if (value is string)
				{
					return true;
				}
				if (!this.CanRoundTripString(converter))
				{
					return false;
				}
				value = this.ConvertTo<string>(converter, value);
				return true;
			}

			// Token: 0x06000C12 RID: 3090 RVA: 0x000411E0 File Offset: 0x0003FFE0
			public bool TryConvertToMarkupExtension(TypeConverter converter, ref object value)
			{
				if (value == null)
				{
					return false;
				}
				if (!this.Runtime.CanConvertTo(this.TypeDescriptorContext, converter, typeof(MarkupExtension)))
				{
					return false;
				}
				value = this.ConvertTo<MarkupExtension>(converter, value);
				return true;
			}

			// Token: 0x06000C13 RID: 3091 RVA: 0x00041214 File Offset: 0x00040014
			public string ConvertXamlTypeToString(XamlType type)
			{
				return new XamlTypeName(type).ConvertToStringInternal(new Func<string, string>(this.FindPrefix));
			}

			// Token: 0x06000C14 RID: 3092 RVA: 0x00041230 File Offset: 0x00040030
			public string GetName(object objectToName)
			{
				string text = null;
				XamlMember aliasedProperty = this.GetXamlType(objectToName.GetType()).GetAliasedProperty(XamlLanguage.Name);
				if (aliasedProperty != null)
				{
					text = (this.Runtime.GetValue(objectToName, aliasedProperty) as string);
				}
				if (text != null)
				{
					return text;
				}
				XamlObjectReader.ObjectMarkupInfo objectMarkupInfo = this.ReferenceTable.Find(objectToName);
				if (objectMarkupInfo != null)
				{
					objectMarkupInfo.AssignName(this);
					return objectMarkupInfo.Name;
				}
				string text2 = this.ReferenceTable.FindInServiceProviderTable(objectToName);
				if (text2 == null)
				{
					text2 = this.AllocateIdentifier();
					this.ReferenceTable.AddToServiceProviderTable(objectToName, text2);
				}
				return text2;
			}

			// Token: 0x06000C15 RID: 3093 RVA: 0x000412BC File Offset: 0x000400BC
			public bool IsPropertyReadVisible(XamlMember property)
			{
				Type accessingType = null;
				if (this.Settings.AllowProtectedMembersOnRoot && this.IsRoot)
				{
					accessingType = this.RootType;
				}
				return property.IsReadVisibleTo(this.LocalAssembly, accessingType);
			}

			// Token: 0x06000C16 RID: 3094 RVA: 0x000412F4 File Offset: 0x000400F4
			public bool IsPropertyWriteVisible(XamlMember property)
			{
				Type accessingType = null;
				if (this.Settings.AllowProtectedMembersOnRoot && this.IsRoot)
				{
					accessingType = this.RootType;
				}
				return property.IsWriteVisibleTo(this.LocalAssembly, accessingType);
			}

			// Token: 0x0400052F RID: 1327
			private int lastIdentifier;

			// Token: 0x04000530 RID: 1328
			private Queue<XamlObjectReader.NameScopeMarkupInfo> pendingNameScopes;

			// Token: 0x04000531 RID: 1329
			private ITypeDescriptorContext typeDescriptorContext;

			// Token: 0x04000532 RID: 1330
			private IValueSerializerContext valueSerializerContext;

			// Token: 0x04000533 RID: 1331
			private Dictionary<string, string> namespaceToPrefixMap;

			// Token: 0x04000534 RID: 1332
			private Dictionary<string, string> prefixToNamespaceMap;

			// Token: 0x04000535 RID: 1333
			private XamlSchemaContext schemaContext;

			// Token: 0x04000536 RID: 1334
			private ClrObjectRuntime runtime;

			// Token: 0x04000537 RID: 1335
			private XamlObjectReaderSettings settings;
		}

		// Token: 0x02000109 RID: 265
		private class TypeDescriptorAndValueSerializerContext : IValueSerializerContext, ITypeDescriptorContext, IServiceProvider, INamespacePrefixLookup, IXamlSchemaContextProvider, IXamlNameProvider
		{
			// Token: 0x06000C17 RID: 3095 RVA: 0x0004132C File Offset: 0x0004012C
			public TypeDescriptorAndValueSerializerContext(XamlObjectReader.SerializerContext context)
			{
				this.context = context;
			}

			// Token: 0x17000367 RID: 871
			// (get) Token: 0x06000C18 RID: 3096 RVA: 0x00020633 File Offset: 0x0001F433
			public IContainer Container
			{
				get
				{
					return null;
				}
			}

			// Token: 0x17000368 RID: 872
			// (get) Token: 0x06000C19 RID: 3097 RVA: 0x0004133B File Offset: 0x0004013B
			public object Instance
			{
				get
				{
					return this.context.Instance;
				}
			}

			// Token: 0x17000369 RID: 873
			// (get) Token: 0x06000C1A RID: 3098 RVA: 0x00020633 File Offset: 0x0001F433
			public PropertyDescriptor PropertyDescriptor
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06000C1B RID: 3099 RVA: 0x00041348 File Offset: 0x00040148
			public object GetService(Type serviceType)
			{
				if (serviceType == typeof(IValueSerializerContext))
				{
					return this;
				}
				if (serviceType == typeof(ITypeDescriptorContext))
				{
					return this;
				}
				if (serviceType == typeof(INamespacePrefixLookup))
				{
					return this;
				}
				if (serviceType == typeof(IXamlSchemaContextProvider))
				{
					return this;
				}
				if (serviceType == typeof(IXamlNameProvider))
				{
					return this;
				}
				return null;
			}

			// Token: 0x06000C1C RID: 3100 RVA: 0x0002A836 File Offset: 0x00029636
			public void OnComponentChanged()
			{
			}

			// Token: 0x06000C1D RID: 3101 RVA: 0x00019ACB File Offset: 0x000188CB
			public bool OnComponentChanging()
			{
				return false;
			}

			// Token: 0x06000C1E RID: 3102 RVA: 0x000413BA File Offset: 0x000401BA
			public string LookupPrefix(string ns)
			{
				return this.context.FindPrefix(ns);
			}

			// Token: 0x06000C1F RID: 3103 RVA: 0x000413C8 File Offset: 0x000401C8
			public ValueSerializer GetValueSerializerFor(PropertyDescriptor propertyDescriptor)
			{
				return ValueSerializer.GetSerializerFor(propertyDescriptor);
			}

			// Token: 0x06000C20 RID: 3104 RVA: 0x000413D0 File Offset: 0x000401D0
			public ValueSerializer GetValueSerializerFor(Type type)
			{
				return ValueSerializer.GetSerializerFor(type);
			}

			// Token: 0x1700036A RID: 874
			// (get) Token: 0x06000C21 RID: 3105 RVA: 0x000413D8 File Offset: 0x000401D8
			public XamlSchemaContext SchemaContext
			{
				get
				{
					return this.context.SchemaContext;
				}
			}

			// Token: 0x06000C22 RID: 3106 RVA: 0x000413E5 File Offset: 0x000401E5
			public string GetName(object value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				return this.context.GetName(value);
			}

			// Token: 0x0400053C RID: 1340
			private XamlObjectReader.SerializerContext context;
		}

		// Token: 0x0200010A RID: 266
		private class XamlTemplateMarkupInfo : XamlObjectReader.ObjectMarkupInfo
		{
			// Token: 0x06000C23 RID: 3107 RVA: 0x00041404 File Offset: 0x00040204
			public XamlTemplateMarkupInfo(XamlReader reader, XamlObjectReader.SerializerContext context)
			{
				while (reader.Read() && reader.NodeType != XamlNodeType.StartObject)
				{
					if (reader.NodeType != XamlNodeType.NamespaceDeclaration)
					{
						throw new XamlObjectReaderException(SR.Get("XamlFactoryInvalidXamlNode", new object[]
						{
							reader.NodeType
						}));
					}
					if (!context.TryHoistNamespaceDeclaration(reader.Namespace))
					{
						this.nodes.Add(new XamlObjectReader.ValueMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.NamespaceDeclaration, reader.Namespace)
						});
					}
				}
				if (reader.NodeType != XamlNodeType.StartObject)
				{
					throw new XamlObjectReaderException(SR.Get("XamlFactoryInvalidXamlNode", new object[]
					{
						reader.NodeType
					}));
				}
				this.nodes.Add(new XamlObjectReader.ValueMarkupInfo
				{
					XamlNode = new XamlNode(XamlNodeType.StartObject, reader.Type)
				});
				this.objectPosition = this.nodes.Count;
				while (reader.Read())
				{
					switch (reader.NodeType)
					{
					case XamlNodeType.StartObject:
						this.nodes.Add(new XamlObjectReader.ValueMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.StartObject, reader.Type)
						});
						break;
					case XamlNodeType.GetObject:
						this.nodes.Add(new XamlObjectReader.ValueMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.GetObject)
						});
						break;
					case XamlNodeType.EndObject:
						this.nodes.Add(new XamlObjectReader.ValueMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.EndObject)
						});
						break;
					case XamlNodeType.StartMember:
						this.nodes.Add(new XamlObjectReader.ValueMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.StartMember, reader.Member)
						});
						break;
					case XamlNodeType.EndMember:
						this.nodes.Add(new XamlObjectReader.ValueMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.EndMember)
						});
						break;
					case XamlNodeType.Value:
						this.nodes.Add(new XamlObjectReader.ValueMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.Value, reader.Value)
						});
						break;
					case XamlNodeType.NamespaceDeclaration:
						this.nodes.Add(new XamlObjectReader.ValueMarkupInfo
						{
							XamlNode = new XamlNode(XamlNodeType.NamespaceDeclaration, reader.Namespace)
						});
						break;
					default:
						throw new InvalidOperationException(SR.Get("XamlFactoryInvalidXamlNode", new object[]
						{
							reader.NodeType
						}));
					}
				}
				base.XamlNode = ((XamlObjectReader.ValueMarkupInfo)this.nodes[0]).XamlNode;
				this.nodes.RemoveAt(0);
			}

			// Token: 0x06000C24 RID: 3108 RVA: 0x00041674 File Offset: 0x00040474
			public override List<XamlObjectReader.MarkupInfo> Decompose()
			{
				foreach (XamlObjectReader.MarkupInfo item in base.Properties)
				{
					this.nodes.Insert(this.objectPosition, item);
				}
				return this.nodes;
			}

			// Token: 0x06000C25 RID: 3109 RVA: 0x000416D8 File Offset: 0x000404D8
			public override void FindNamespace(XamlObjectReader.SerializerContext context)
			{
				foreach (XamlObjectReader.MarkupInfo markupInfo in base.Properties)
				{
					markupInfo.FindNamespace(context);
				}
			}

			// Token: 0x0400053D RID: 1341
			private List<XamlObjectReader.MarkupInfo> nodes = new List<XamlObjectReader.MarkupInfo>();

			// Token: 0x0400053E RID: 1342
			private int objectPosition;
		}

		// Token: 0x0200010B RID: 267
		private class HashSet<T>
		{
			// Token: 0x06000C26 RID: 3110 RVA: 0x0004172C File Offset: 0x0004052C
			public HashSet()
			{
				this.dictionary = new Dictionary<T, bool>();
			}

			// Token: 0x06000C27 RID: 3111 RVA: 0x0004173F File Offset: 0x0004053F
			public HashSet(IEqualityComparer<T> comparer)
			{
				this.dictionary = new Dictionary<T, bool>(comparer);
			}

			// Token: 0x06000C28 RID: 3112 RVA: 0x00041753 File Offset: 0x00040553
			public bool Contains(T member)
			{
				return this.dictionary.ContainsKey(member);
			}

			// Token: 0x06000C29 RID: 3113 RVA: 0x00041761 File Offset: 0x00040561
			public bool Add(T member)
			{
				if (this.Contains(member))
				{
					return false;
				}
				this.dictionary.Add(member, true);
				return true;
			}

			// Token: 0x0400053F RID: 1343
			private Dictionary<T, bool> dictionary;
		}

		// Token: 0x0200010C RID: 268
		private class PartiallyOrderedList<TKey, TValue> : IEnumerable<TValue>, IEnumerable where TValue : class
		{
			// Token: 0x06000C2A RID: 3114 RVA: 0x0004177C File Offset: 0x0004057C
			public void Add(TKey key, TValue value)
			{
				XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry entry = new XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry(key, value);
				int num = this._entries.IndexOf(entry);
				if (num >= 0)
				{
					entry.Predecessors = this._entries[num].Predecessors;
					this._entries[num] = entry;
					return;
				}
				this._entries.Add(entry);
			}

			// Token: 0x06000C2B RID: 3115 RVA: 0x000417D4 File Offset: 0x000405D4
			private int GetEntryIndex(TKey key)
			{
				XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry item = new XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry(key, default(TValue));
				int num = this._entries.IndexOf(item);
				if (num < 0)
				{
					num = this._entries.Count;
					this._entries.Add(item);
				}
				return num;
			}

			// Token: 0x06000C2C RID: 3116 RVA: 0x0004181C File Offset: 0x0004061C
			public void SetOrder(TKey predecessor, TKey key)
			{
				int entryIndex = this.GetEntryIndex(predecessor);
				XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry entry = this._entries[entryIndex];
				int entryIndex2 = this.GetEntryIndex(key);
				XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry entry2 = this._entries[entryIndex2];
				if (entry2.Predecessors == null)
				{
					entry2.Predecessors = new List<int>();
				}
				entry2.Predecessors.Add(entryIndex);
				this._firstIndex = -1;
			}

			// Token: 0x06000C2D RID: 3117 RVA: 0x0004187C File Offset: 0x0004067C
			private void TopologicalSort()
			{
				this._firstIndex = -1;
				this._lastIndex = -1;
				for (int i = 0; i < this._entries.Count; i++)
				{
					this._entries[i].Link = -1;
				}
				for (int j = 0; j < this._entries.Count; j++)
				{
					this.DepthFirstSearch(j);
				}
			}

			// Token: 0x06000C2E RID: 3118 RVA: 0x000418DC File Offset: 0x000406DC
			private void DepthFirstSearch(int index)
			{
				if (this._entries[index].Link == -1)
				{
					this._entries[index].Link = -2;
					if (this._entries[index].Predecessors != null)
					{
						foreach (int index2 in this._entries[index].Predecessors)
						{
							this.DepthFirstSearch(index2);
						}
					}
					if (this._lastIndex == -1)
					{
						this._firstIndex = index;
					}
					else
					{
						this._entries[this._lastIndex].Link = index;
					}
					this._lastIndex = index;
				}
			}

			// Token: 0x06000C2F RID: 3119 RVA: 0x000419A8 File Offset: 0x000407A8
			public IEnumerator<TValue> GetEnumerator()
			{
				if (this._firstIndex < 0)
				{
					this.TopologicalSort();
				}
				int i = this._firstIndex;
				while (i >= 0)
				{
					XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry entry = this._entries[i];
					if (entry.Value != null)
					{
						yield return entry.Value;
					}
					i = entry.Link;
					entry = null;
				}
				yield break;
			}

			// Token: 0x06000C30 RID: 3120 RVA: 0x000419B7 File Offset: 0x000407B7
			IEnumerator IEnumerable.GetEnumerator()
			{
				foreach (TValue tvalue in this)
				{
					yield return tvalue;
				}
				IEnumerator<TValue> enumerator = null;
				yield break;
				yield break;
			}

			// Token: 0x04000540 RID: 1344
			private List<XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry> _entries = new List<XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry>();

			// Token: 0x04000541 RID: 1345
			private int _firstIndex = -1;

			// Token: 0x04000542 RID: 1346
			private int _lastIndex;

			// Token: 0x0200016D RID: 365
			private class Entry
			{
				// Token: 0x06000E94 RID: 3732 RVA: 0x0004AB21 File Offset: 0x00049921
				public Entry(TKey key, TValue value)
				{
					this.Key = key;
					this.Value = value;
					this.Predecessors = null;
					this.Link = 0;
				}

				// Token: 0x06000E95 RID: 3733 RVA: 0x0004AB48 File Offset: 0x00049948
				public override bool Equals(object obj)
				{
					XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry entry = obj as XamlObjectReader.PartiallyOrderedList<TKey, TValue>.Entry;
					if (entry != null)
					{
						TKey key = entry.Key;
						return key.Equals(this.Key);
					}
					return false;
				}

				// Token: 0x06000E96 RID: 3734 RVA: 0x0004AB80 File Offset: 0x00049980
				public override int GetHashCode()
				{
					TKey key = this.Key;
					return key.GetHashCode();
				}

				// Token: 0x040006B8 RID: 1720
				public readonly TKey Key;

				// Token: 0x040006B9 RID: 1721
				public readonly TValue Value;

				// Token: 0x040006BA RID: 1722
				public List<int> Predecessors;

				// Token: 0x040006BB RID: 1723
				public int Link;

				// Token: 0x040006BC RID: 1724
				public const int UNSEEN = -1;

				// Token: 0x040006BD RID: 1725
				public const int INDFS = -2;
			}
		}

		// Token: 0x0200010D RID: 269
		internal static class TypeConverterExtensions
		{
			// Token: 0x06000C32 RID: 3122 RVA: 0x000419E0 File Offset: 0x000407E0
			public static TConverter GetConverterInstance<TConverter>(XamlValueConverter<TConverter> converter) where TConverter : class
			{
				if (!(converter == null))
				{
					return converter.ConverterInstance;
				}
				return default(TConverter);
			}
		}

		// Token: 0x0200010E RID: 270
		private static class XamlMemberExtensions
		{
			// Token: 0x06000C33 RID: 3123 RVA: 0x00041A08 File Offset: 0x00040808
			internal static XamlMember GetNearestMember(XamlMember member, XamlObjectReader.XamlMemberExtensions.GetNearestBaseMemberCriterion criterion)
			{
				if (member.IsAttachable || member.IsDirective || XamlObjectReader.XamlMemberExtensions.MeetsCriterion(member, criterion))
				{
					return member;
				}
				MethodInfo methodInfo = member.Getter ?? member.Setter;
				if (methodInfo == null || !methodInfo.IsVirtual)
				{
					return member;
				}
				Type declaringType = methodInfo.GetBaseDefinition().DeclaringType;
				if (member.DeclaringType.UnderlyingType == declaringType)
				{
					return member;
				}
				XamlType baseType = member.DeclaringType.BaseType;
				while (baseType != null && baseType != XamlLanguage.Object)
				{
					XamlMember xamlMember = baseType.GetMember(member.Name);
					if (xamlMember == null)
					{
						xamlMember = XamlObjectReader.XamlMemberExtensions.GetExcludedReadOnlyMember(baseType, member.Name);
						if (xamlMember == null)
						{
							break;
						}
					}
					if (XamlObjectReader.XamlMemberExtensions.MeetsCriterion(xamlMember, criterion))
					{
						return xamlMember;
					}
					if (baseType.UnderlyingType == declaringType)
					{
						break;
					}
					baseType = xamlMember.DeclaringType.BaseType;
				}
				return member;
			}

			// Token: 0x06000C34 RID: 3124 RVA: 0x00041AEC File Offset: 0x000408EC
			private static XamlMember GetExcludedReadOnlyMember(XamlType type, string name)
			{
				foreach (XamlMember xamlMember in type.GetAllExcludedReadOnlyMembers())
				{
					if (xamlMember.Name == name)
					{
						return xamlMember;
					}
				}
				return null;
			}

			// Token: 0x06000C35 RID: 3125 RVA: 0x00041B48 File Offset: 0x00040948
			private static bool MeetsCriterion(XamlMember member, XamlObjectReader.XamlMemberExtensions.GetNearestBaseMemberCriterion criterion)
			{
				switch (criterion)
				{
				case XamlObjectReader.XamlMemberExtensions.GetNearestBaseMemberCriterion.HasSerializationVisibility:
					return member.HasSerializationVisibility;
				case XamlObjectReader.XamlMemberExtensions.GetNearestBaseMemberCriterion.HasDefaultValue:
					return member.HasDefaultValue;
				case XamlObjectReader.XamlMemberExtensions.GetNearestBaseMemberCriterion.HasConstructorArgument:
					return member.ConstructorArgument != null;
				default:
					return false;
				}
			}

			// Token: 0x02000170 RID: 368
			internal enum GetNearestBaseMemberCriterion
			{
				// Token: 0x040006C7 RID: 1735
				HasSerializationVisibility,
				// Token: 0x040006C8 RID: 1736
				HasDefaultValue,
				// Token: 0x040006C9 RID: 1737
				HasConstructorArgument
			}
		}
	}
}
