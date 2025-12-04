using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Markup;
using System.Xaml.MS.Impl;
using System.Xaml.Schema;
using System.Xml.Serialization;

namespace System.Xaml
{
	// Token: 0x02000043 RID: 67
	public static class XamlLanguage
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00020A38 File Offset: 0x0001F838
		public static IList<string> XamlNamespaces
		{
			get
			{
				return XamlLanguage.s_xamlNamespaces;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000229 RID: 553 RVA: 0x00020A3F File Offset: 0x0001F83F
		public static IList<string> XmlNamespaces
		{
			get
			{
				return XamlLanguage.s_xmlNamespaces;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00020A46 File Offset: 0x0001F846
		public static XamlType Array
		{
			get
			{
				return XamlLanguage.s_array.Value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600022B RID: 555 RVA: 0x00020A52 File Offset: 0x0001F852
		public static XamlType Member
		{
			get
			{
				return XamlLanguage.s_member.Value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00020A5E File Offset: 0x0001F85E
		public static XamlType Null
		{
			get
			{
				return XamlLanguage.s_null.Value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600022D RID: 557 RVA: 0x00020A6A File Offset: 0x0001F86A
		public static XamlType Property
		{
			get
			{
				return XamlLanguage.s_property.Value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00020A76 File Offset: 0x0001F876
		public static XamlType Reference
		{
			get
			{
				return XamlLanguage.s_reference.Value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00020A82 File Offset: 0x0001F882
		public static XamlType Static
		{
			get
			{
				return XamlLanguage.s_static.Value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00020A8E File Offset: 0x0001F88E
		public static XamlType Type
		{
			get
			{
				return XamlLanguage.s_type.Value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00020A9A File Offset: 0x0001F89A
		public static XamlType String
		{
			get
			{
				return XamlLanguage.s_string.Value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00020AA6 File Offset: 0x0001F8A6
		public static XamlType Double
		{
			get
			{
				return XamlLanguage.s_double.Value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000233 RID: 563 RVA: 0x00020AB2 File Offset: 0x0001F8B2
		public static XamlType Int32
		{
			get
			{
				return XamlLanguage.s_int32.Value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00020ABE File Offset: 0x0001F8BE
		public static XamlType Boolean
		{
			get
			{
				return XamlLanguage.s_boolean.Value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00020ACA File Offset: 0x0001F8CA
		public static XamlType XData
		{
			get
			{
				return XamlLanguage.s_xDataHolder.Value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000236 RID: 566 RVA: 0x00020AD6 File Offset: 0x0001F8D6
		public static XamlType Object
		{
			get
			{
				return XamlLanguage.s_object.Value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000237 RID: 567 RVA: 0x00020AE2 File Offset: 0x0001F8E2
		public static XamlType Char
		{
			get
			{
				return XamlLanguage.s_char.Value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00020AEE File Offset: 0x0001F8EE
		public static XamlType Single
		{
			get
			{
				return XamlLanguage.s_single.Value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00020AFA File Offset: 0x0001F8FA
		public static XamlType Byte
		{
			get
			{
				return XamlLanguage.s_byte.Value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00020B06 File Offset: 0x0001F906
		public static XamlType Int16
		{
			get
			{
				return XamlLanguage.s_int16.Value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00020B12 File Offset: 0x0001F912
		public static XamlType Int64
		{
			get
			{
				return XamlLanguage.s_int64.Value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00020B1E File Offset: 0x0001F91E
		public static XamlType Decimal
		{
			get
			{
				return XamlLanguage.s_decimal.Value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00020B2A File Offset: 0x0001F92A
		public static XamlType Uri
		{
			get
			{
				return XamlLanguage.s_uri.Value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00020B36 File Offset: 0x0001F936
		public static XamlType TimeSpan
		{
			get
			{
				return XamlLanguage.s_timespan.Value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600023F RID: 575 RVA: 0x00020B42 File Offset: 0x0001F942
		public static ReadOnlyCollection<XamlType> AllTypes
		{
			get
			{
				return XamlLanguage.s_allTypes.Value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000240 RID: 576 RVA: 0x00020B4E File Offset: 0x0001F94E
		public static XamlDirective Arguments
		{
			get
			{
				return XamlLanguage.s_arguments.Value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00020B5A File Offset: 0x0001F95A
		public static XamlDirective AsyncRecords
		{
			get
			{
				return XamlLanguage.s_asyncRecords.Value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00020B66 File Offset: 0x0001F966
		public static XamlDirective Class
		{
			get
			{
				return XamlLanguage.s_class.Value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00020B72 File Offset: 0x0001F972
		public static XamlDirective ClassModifier
		{
			get
			{
				return XamlLanguage.s_classModifier.Value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00020B7E File Offset: 0x0001F97E
		public static XamlDirective Code
		{
			get
			{
				return XamlLanguage.s_code.Value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00020B8A File Offset: 0x0001F98A
		public static XamlDirective ConnectionId
		{
			get
			{
				return XamlLanguage.s_connectionId.Value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00020B96 File Offset: 0x0001F996
		public static XamlDirective FactoryMethod
		{
			get
			{
				return XamlLanguage.s_factoryMethod.Value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00020BA2 File Offset: 0x0001F9A2
		public static XamlDirective FieldModifier
		{
			get
			{
				return XamlLanguage.s_fieldModifier.Value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00020BAE File Offset: 0x0001F9AE
		public static XamlDirective Items
		{
			get
			{
				return XamlLanguage.s_items.Value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000249 RID: 585 RVA: 0x00020BBA File Offset: 0x0001F9BA
		public static XamlDirective Initialization
		{
			get
			{
				return XamlLanguage.s_initialization.Value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00020BC6 File Offset: 0x0001F9C6
		public static XamlDirective Key
		{
			get
			{
				return XamlLanguage.s_key.Value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00020BD2 File Offset: 0x0001F9D2
		public static XamlDirective Members
		{
			get
			{
				return XamlLanguage.s_members.Value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00020BDE File Offset: 0x0001F9DE
		public static XamlDirective ClassAttributes
		{
			get
			{
				return XamlLanguage.s_classAttributes.Value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00020BEA File Offset: 0x0001F9EA
		public static XamlDirective Name
		{
			get
			{
				return XamlLanguage.s_name.Value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00020BF6 File Offset: 0x0001F9F6
		public static XamlDirective PositionalParameters
		{
			get
			{
				return XamlLanguage.s_positionalParameters.Value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00020C02 File Offset: 0x0001FA02
		public static XamlDirective Shared
		{
			get
			{
				return XamlLanguage.s_shared.Value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000250 RID: 592 RVA: 0x00020C0E File Offset: 0x0001FA0E
		public static XamlDirective Subclass
		{
			get
			{
				return XamlLanguage.s_subclass.Value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00020C1A File Offset: 0x0001FA1A
		public static XamlDirective SynchronousMode
		{
			get
			{
				return XamlLanguage.s_synchronousMode.Value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00020C26 File Offset: 0x0001FA26
		public static XamlDirective TypeArguments
		{
			get
			{
				return XamlLanguage.s_typeArguments.Value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00020C32 File Offset: 0x0001FA32
		public static XamlDirective Uid
		{
			get
			{
				return XamlLanguage.s_uid.Value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00020C3E File Offset: 0x0001FA3E
		public static XamlDirective UnknownContent
		{
			get
			{
				return XamlLanguage.s_unknownContent.Value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00020C4A File Offset: 0x0001FA4A
		public static XamlDirective Base
		{
			get
			{
				return XamlLanguage.s_base.Value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00020C56 File Offset: 0x0001FA56
		public static XamlDirective Lang
		{
			get
			{
				return XamlLanguage.s_lang.Value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00020C62 File Offset: 0x0001FA62
		public static XamlDirective Space
		{
			get
			{
				return XamlLanguage.s_space.Value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00020C6E File Offset: 0x0001FA6E
		public static ReadOnlyCollection<XamlDirective> AllDirectives
		{
			get
			{
				return XamlLanguage.s_allDirectives.Value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00020C7A File Offset: 0x0001FA7A
		internal static XamlType MarkupExtension
		{
			get
			{
				return XamlLanguage.s_markupExtension.Value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00020C86 File Offset: 0x0001FA86
		internal static XamlType INameScope
		{
			get
			{
				return XamlLanguage.s_iNameScope.Value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00020C92 File Offset: 0x0001FA92
		internal static XamlType PositionalParameterDescriptor
		{
			get
			{
				return XamlLanguage.s_positionalParameterDescriptor.Value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00020C9E File Offset: 0x0001FA9E
		internal static XamlType IXmlSerializable
		{
			get
			{
				return XamlLanguage.s_iXmlSerializable.Value;
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00020CAA File Offset: 0x0001FAAA
		internal static string TypeAlias(Type type)
		{
			if (type.Equals(typeof(MemberDefinition)))
			{
				return "Member";
			}
			if (type.Equals(typeof(PropertyDefinition)))
			{
				return "Property";
			}
			return null;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00020CE0 File Offset: 0x0001FAE0
		internal static XamlDirective LookupXamlDirective(string name)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 1574593106U)
			{
				if (num <= 787613200U)
				{
					if (num <= 266367750U)
					{
						if (num != 88065463U)
						{
							if (num == 266367750U)
							{
								if (name == "Name")
								{
									return XamlLanguage.Name;
								}
							}
						}
						else if (name == "TypeArguments")
						{
							return XamlLanguage.TypeArguments;
						}
					}
					else if (num != 608691118U)
					{
						if (num != 627270735U)
						{
							if (num == 787613200U)
							{
								if (name == "_PositionalParameters")
								{
									return XamlLanguage.PositionalParameters;
								}
							}
						}
						else if (name == "AsyncRecords")
						{
							return XamlLanguage.AsyncRecords;
						}
					}
					else if (name == "FieldModifier")
					{
						return XamlLanguage.FieldModifier;
					}
				}
				else if (num <= 951513693U)
				{
					if (num != 921204658U)
					{
						if (num == 951513693U)
						{
							if (name == "SynchronousMode")
							{
								return XamlLanguage.SynchronousMode;
							}
						}
					}
					else if (name == "ClassAttributes")
					{
						return XamlLanguage.ClassAttributes;
					}
				}
				else if (num != 992676008U)
				{
					if (num != 1358527903U)
					{
						if (num == 1574593106U)
						{
							if (name == "_Initialization")
							{
								return XamlLanguage.Initialization;
							}
						}
					}
					else if (name == "Class")
					{
						return XamlLanguage.Class;
					}
				}
				else if (name == "FactoryMethod")
				{
					return XamlLanguage.FactoryMethod;
				}
			}
			else if (num <= 3209957741U)
			{
				if (num <= 2036185364U)
				{
					if (num != 1959538682U)
					{
						if (num == 2036185364U)
						{
							if (name == "Code")
							{
								return XamlLanguage.Code;
							}
						}
					}
					else if (name == "_Items")
					{
						return XamlLanguage.Items;
					}
				}
				else if (num != 2738624831U)
				{
					if (num != 3122818529U)
					{
						if (num == 3209957741U)
						{
							if (name == "Uid")
							{
								return XamlLanguage.Uid;
							}
						}
					}
					else if (name == "_UnknownContent")
					{
						return XamlLanguage.UnknownContent;
					}
				}
				else if (name == "Arguments")
				{
					return XamlLanguage.Arguments;
				}
			}
			else if (num <= 3831430182U)
			{
				if (num != 3441084684U)
				{
					if (num != 3732221084U)
					{
						if (num == 3831430182U)
						{
							if (name == "ClassModifier")
							{
								return XamlLanguage.ClassModifier;
							}
						}
					}
					else if (name == "ConnectionId")
					{
						return XamlLanguage.ConnectionId;
					}
				}
				else if (name == "Key")
				{
					return XamlLanguage.Key;
				}
			}
			else if (num != 3943415540U)
			{
				if (num != 3980170928U)
				{
					if (num == 4219396431U)
					{
						if (name == "Subclass")
						{
							return XamlLanguage.Subclass;
						}
					}
				}
				else if (name == "Members")
				{
					return XamlLanguage.Members;
				}
			}
			else if (name == "Shared")
			{
				return XamlLanguage.Shared;
			}
			return null;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00021070 File Offset: 0x0001FE70
		internal static XamlType LookupXamlType(string typeNamespace, string typeName)
		{
			if (XamlLanguage.XamlNamespaces.Contains(typeNamespace))
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(typeName);
				if (num > 2417551388U)
				{
					if (num <= 2991543874U)
					{
						if (num <= 2711245919U)
						{
							if (num != 2463415260U)
							{
								if (num != 2585389981U)
								{
									if (num != 2711245919U)
									{
										goto IL_446;
									}
									if (!(typeName == "Int32"))
									{
										goto IL_446;
									}
									return XamlLanguage.Int32;
								}
								else
								{
									if (!(typeName == "Uri"))
									{
										goto IL_446;
									}
									return XamlLanguage.Uri;
								}
							}
							else
							{
								if (!(typeName == "StaticExtension"))
								{
									goto IL_446;
								}
								goto IL_3E6;
							}
						}
						else if (num != 2779444460U)
						{
							if (num != 2915615546U)
							{
								if (num != 2991543874U)
								{
									goto IL_446;
								}
								if (!(typeName == "TypeExtension"))
								{
									goto IL_446;
								}
							}
							else
							{
								if (!(typeName == "Reference"))
								{
									goto IL_446;
								}
								goto IL_3E0;
							}
						}
						else
						{
							if (!(typeName == "Decimal"))
							{
								goto IL_446;
							}
							return XamlLanguage.Decimal;
						}
					}
					else if (num <= 3851314394U)
					{
						if (num != 3409549631U)
						{
							if (num != 3512062061U)
							{
								if (num != 3851314394U)
								{
									goto IL_446;
								}
								if (!(typeName == "Object"))
								{
									goto IL_446;
								}
								return XamlLanguage.Object;
							}
							else if (!(typeName == "Type"))
							{
								goto IL_446;
							}
						}
						else
						{
							if (!(typeName == "Byte"))
							{
								goto IL_446;
							}
							return XamlLanguage.Byte;
						}
					}
					else if (num <= 4051133705U)
					{
						if (num != 3969205087U)
						{
							if (num != 4051133705U)
							{
								goto IL_446;
							}
							if (!(typeName == "Single"))
							{
								goto IL_446;
							}
							return XamlLanguage.Single;
						}
						else
						{
							if (!(typeName == "Boolean"))
							{
								goto IL_446;
							}
							return XamlLanguage.Boolean;
						}
					}
					else if (num != 4147353540U)
					{
						if (num != 4277533923U)
						{
							goto IL_446;
						}
						if (!(typeName == "Member"))
						{
							goto IL_446;
						}
						return XamlLanguage.Member;
					}
					else
					{
						if (!(typeName == "Null"))
						{
							goto IL_446;
						}
						goto IL_3D4;
					}
					return XamlLanguage.Type;
				}
				if (num <= 697196164U)
				{
					if (num <= 413416539U)
					{
						if (num != 382270662U)
						{
							if (num != 385876265U)
							{
								if (num != 413416539U)
								{
									goto IL_446;
								}
								if (!(typeName == "Static"))
								{
									goto IL_446;
								}
								goto IL_3E6;
							}
							else
							{
								if (!(typeName == "NullExtension"))
								{
									goto IL_446;
								}
								goto IL_3D4;
							}
						}
						else if (!(typeName == "Array"))
						{
							goto IL_446;
						}
					}
					else if (num != 603372911U)
					{
						if (num != 679076413U)
						{
							if (num != 697196164U)
							{
								goto IL_446;
							}
							if (!(typeName == "Int64"))
							{
								goto IL_446;
							}
							return XamlLanguage.Int64;
						}
						else
						{
							if (!(typeName == "Char"))
							{
								goto IL_446;
							}
							return XamlLanguage.Char;
						}
					}
					else if (!(typeName == "ArrayExtension"))
					{
						goto IL_446;
					}
					return XamlLanguage.Array;
				}
				if (num <= 1377958376U)
				{
					if (num != 765439473U)
					{
						if (num != 1343222127U)
						{
							if (num != 1377958376U)
							{
								goto IL_446;
							}
							if (!(typeName == "Property"))
							{
								goto IL_446;
							}
							return XamlLanguage.Property;
						}
						else
						{
							if (!(typeName == "XData"))
							{
								goto IL_446;
							}
							return XamlLanguage.XData;
						}
					}
					else
					{
						if (!(typeName == "Int16"))
						{
							goto IL_446;
						}
						return XamlLanguage.Int16;
					}
				}
				else if (num <= 2097426795U)
				{
					if (num != 1615808600U)
					{
						if (num != 2097426795U)
						{
							goto IL_446;
						}
						if (!(typeName == "ReferenceExtension"))
						{
							goto IL_446;
						}
						goto IL_3E0;
					}
					else
					{
						if (!(typeName == "String"))
						{
							goto IL_446;
						}
						return XamlLanguage.String;
					}
				}
				else if (num != 2386971688U)
				{
					if (num != 2417551388U)
					{
						goto IL_446;
					}
					if (!(typeName == "TimeSpan"))
					{
						goto IL_446;
					}
					return XamlLanguage.TimeSpan;
				}
				else
				{
					if (!(typeName == "Double"))
					{
						goto IL_446;
					}
					return XamlLanguage.Double;
				}
				IL_3D4:
				return XamlLanguage.Null;
				IL_3E0:
				return XamlLanguage.Reference;
				IL_3E6:
				return XamlLanguage.Static;
				IL_446:
				return null;
			}
			return null;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x000214C8 File Offset: 0x000202C8
		internal static Type LookupClrNamespaceType(AssemblyNamespacePair nsPair, string typeName)
		{
			if (!(nsPair.ClrNamespace == "System.Windows.Markup") || !(nsPair.Assembly == typeof(XamlLanguage).Assembly))
			{
				return null;
			}
			if (typeName == "Member")
			{
				return typeof(MemberDefinition);
			}
			if (!(typeName == "Property"))
			{
				return null;
			}
			return typeof(PropertyDefinition);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00021538 File Offset: 0x00020338
		internal static XamlDirective LookupXmlDirective(string name)
		{
			if (name == "base")
			{
				return XamlLanguage.Base;
			}
			if (name == "lang")
			{
				return XamlLanguage.Lang;
			}
			if (!(name == "space"))
			{
				return null;
			}
			return XamlLanguage.Space;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00021578 File Offset: 0x00020378
		private static ReadOnlyCollection<XamlType> GetAllTypes()
		{
			return new ReadOnlyCollection<XamlType>(new XamlType[]
			{
				XamlLanguage.Array,
				XamlLanguage.Member,
				XamlLanguage.Null,
				XamlLanguage.Property,
				XamlLanguage.Reference,
				XamlLanguage.Static,
				XamlLanguage.Type,
				XamlLanguage.String,
				XamlLanguage.Double,
				XamlLanguage.Int16,
				XamlLanguage.Int32,
				XamlLanguage.Int64,
				XamlLanguage.Boolean,
				XamlLanguage.XData,
				XamlLanguage.Object,
				XamlLanguage.Char,
				XamlLanguage.Single,
				XamlLanguage.Byte,
				XamlLanguage.Decimal,
				XamlLanguage.Uri,
				XamlLanguage.TimeSpan
			});
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00021648 File Offset: 0x00020448
		private static ReadOnlyCollection<XamlDirective> GetAllDirectives()
		{
			return new ReadOnlyCollection<XamlDirective>(new XamlDirective[]
			{
				XamlLanguage.Arguments,
				XamlLanguage.AsyncRecords,
				XamlLanguage.Class,
				XamlLanguage.Code,
				XamlLanguage.ClassModifier,
				XamlLanguage.ConnectionId,
				XamlLanguage.FactoryMethod,
				XamlLanguage.FieldModifier,
				XamlLanguage.Key,
				XamlLanguage.Initialization,
				XamlLanguage.Items,
				XamlLanguage.Members,
				XamlLanguage.ClassAttributes,
				XamlLanguage.Name,
				XamlLanguage.PositionalParameters,
				XamlLanguage.Shared,
				XamlLanguage.Subclass,
				XamlLanguage.SynchronousMode,
				XamlLanguage.TypeArguments,
				XamlLanguage.Uid,
				XamlLanguage.UnknownContent,
				XamlLanguage.Base,
				XamlLanguage.Lang,
				XamlLanguage.Space
			});
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00021730 File Offset: 0x00020530
		private static XamlSchemaContext GetSchemaContext()
		{
			IEnumerable<Assembly> referenceAssemblies = new Assembly[]
			{
				typeof(XamlLanguage).Assembly,
				typeof(MarkupExtension).Assembly
			};
			XamlSchemaContextSettings settings = new XamlSchemaContextSettings
			{
				SupportMarkupExtensionsWithDuplicateArity = true
			};
			return new XamlSchemaContext(referenceAssemblies, settings);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0002177A File Offset: 0x0002057A
		private static XamlDirective GetXamlDirective(string name)
		{
			return XamlLanguage.GetXamlDirective(name, XamlLanguage.String, BuiltInValueConverter.String, AllowedMemberLocations.Attribute);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0002178D File Offset: 0x0002058D
		private static XamlDirective GetXamlDirective(string name, AllowedMemberLocations allowedLocation, MemberReflector reflector)
		{
			return new XamlDirective(XamlLanguage.s_xamlNamespaces, name, allowedLocation, reflector);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0002179C File Offset: 0x0002059C
		private static XamlDirective GetXamlDirective(string name, XamlType xamlType, XamlValueConverter<TypeConverter> typeConverter, AllowedMemberLocations allowedLocation)
		{
			return new XamlDirective(XamlLanguage.s_xamlNamespaces, name, xamlType, typeConverter, allowedLocation);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x000217AC File Offset: 0x000205AC
		private static XamlDirective GetXmlDirective(string name)
		{
			return new XamlDirective(XamlLanguage.s_xmlNamespaces, name, XamlLanguage.String, BuiltInValueConverter.String, AllowedMemberLocations.Attribute);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x000217C4 File Offset: 0x000205C4
		private static XamlType GetXamlType(Type type)
		{
			return XamlLanguage.s_schemaContext.Value.GetXamlType(type);
		}

		// Token: 0x04000207 RID: 519
		public const string Xaml2006Namespace = "http://schemas.microsoft.com/winfx/2006/xaml";

		// Token: 0x04000208 RID: 520
		public const string Xml1998Namespace = "http://www.w3.org/XML/1998/namespace";

		// Token: 0x04000209 RID: 521
		internal const string SWMNamespace = "System.Windows.Markup";

		// Token: 0x0400020A RID: 522
		internal const string PreferredPrefix = "x";

		// Token: 0x0400020B RID: 523
		private const string x_AsyncRecords = "AsyncRecords";

		// Token: 0x0400020C RID: 524
		private const string x_Arguments = "Arguments";

		// Token: 0x0400020D RID: 525
		private const string x_Class = "Class";

		// Token: 0x0400020E RID: 526
		private const string x_ClassModifier = "ClassModifier";

		// Token: 0x0400020F RID: 527
		private const string x_Code = "Code";

		// Token: 0x04000210 RID: 528
		private const string x_ConnectionId = "ConnectionId";

		// Token: 0x04000211 RID: 529
		private const string x_FactoryMethod = "FactoryMethod";

		// Token: 0x04000212 RID: 530
		private const string x_FieldModifier = "FieldModifier";

		// Token: 0x04000213 RID: 531
		private const string x_Initialization = "_Initialization";

		// Token: 0x04000214 RID: 532
		private const string x_Items = "_Items";

		// Token: 0x04000215 RID: 533
		private const string x_Key = "Key";

		// Token: 0x04000216 RID: 534
		private const string x_Members = "Members";

		// Token: 0x04000217 RID: 535
		private const string x_ClassAttributes = "ClassAttributes";

		// Token: 0x04000218 RID: 536
		private const string x_Name = "Name";

		// Token: 0x04000219 RID: 537
		private const string x_PositionalParameters = "_PositionalParameters";

		// Token: 0x0400021A RID: 538
		private const string x_Shared = "Shared";

		// Token: 0x0400021B RID: 539
		private const string x_Subclass = "Subclass";

		// Token: 0x0400021C RID: 540
		private const string x_SynchronousMode = "SynchronousMode";

		// Token: 0x0400021D RID: 541
		private const string x_TypeArguments = "TypeArguments";

		// Token: 0x0400021E RID: 542
		private const string x_Uid = "Uid";

		// Token: 0x0400021F RID: 543
		private const string x_UnknownContent = "_UnknownContent";

		// Token: 0x04000220 RID: 544
		private const string xml_Space = "space";

		// Token: 0x04000221 RID: 545
		private const string xml_Lang = "lang";

		// Token: 0x04000222 RID: 546
		private const string xml_Base = "base";

		// Token: 0x04000223 RID: 547
		private static ReadOnlyCollection<string> s_xamlNamespaces = new ReadOnlyCollection<string>(new string[]
		{
			"http://schemas.microsoft.com/winfx/2006/xaml"
		});

		// Token: 0x04000224 RID: 548
		private static ReadOnlyCollection<string> s_xmlNamespaces = new ReadOnlyCollection<string>(new string[]
		{
			"http://www.w3.org/XML/1998/namespace"
		});

		// Token: 0x04000225 RID: 549
		private static Lazy<XamlSchemaContext> s_schemaContext = new Lazy<XamlSchemaContext>(new Func<XamlSchemaContext>(XamlLanguage.GetSchemaContext));

		// Token: 0x04000226 RID: 550
		private static Lazy<XamlType> s_array = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(ArrayExtension)));

		// Token: 0x04000227 RID: 551
		private static Lazy<XamlType> s_null = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(NullExtension)));

		// Token: 0x04000228 RID: 552
		private static Lazy<XamlType> s_reference = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(Reference)));

		// Token: 0x04000229 RID: 553
		private static Lazy<XamlType> s_static = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(StaticExtension)));

		// Token: 0x0400022A RID: 554
		private static Lazy<XamlType> s_type = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(TypeExtension)));

		// Token: 0x0400022B RID: 555
		private static Lazy<XamlType> s_string = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(string)));

		// Token: 0x0400022C RID: 556
		private static Lazy<XamlType> s_double = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(double)));

		// Token: 0x0400022D RID: 557
		private static Lazy<XamlType> s_int32 = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(int)));

		// Token: 0x0400022E RID: 558
		private static Lazy<XamlType> s_boolean = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(bool)));

		// Token: 0x0400022F RID: 559
		private static Lazy<XamlType> s_member = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(MemberDefinition)));

		// Token: 0x04000230 RID: 560
		private static Lazy<XamlType> s_property = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(PropertyDefinition)));

		// Token: 0x04000231 RID: 561
		private static Lazy<XamlType> s_xDataHolder = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(XData)));

		// Token: 0x04000232 RID: 562
		private static Lazy<XamlType> s_object = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(object)));

		// Token: 0x04000233 RID: 563
		private static Lazy<XamlType> s_listOfObject = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(List<object>)));

		// Token: 0x04000234 RID: 564
		private static Lazy<XamlType> s_listOfMembers = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(List<MemberDefinition>)));

		// Token: 0x04000235 RID: 565
		private static Lazy<XamlType> s_listOfAttributes = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(List<Attribute>)));

		// Token: 0x04000236 RID: 566
		private static Lazy<XamlType> s_markupExtension = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(MarkupExtension)));

		// Token: 0x04000237 RID: 567
		private static Lazy<XamlType> s_iNameScope = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(INameScope)));

		// Token: 0x04000238 RID: 568
		private static Lazy<XamlType> s_iXmlSerializable = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(IXmlSerializable)), true);

		// Token: 0x04000239 RID: 569
		private static Lazy<XamlType> s_positionalParameterDescriptor = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(PositionalParameterDescriptor)), true);

		// Token: 0x0400023A RID: 570
		private static Lazy<XamlType> s_char = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(char)), true);

		// Token: 0x0400023B RID: 571
		private static Lazy<XamlType> s_single = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(float)), true);

		// Token: 0x0400023C RID: 572
		private static Lazy<XamlType> s_byte = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(byte)), true);

		// Token: 0x0400023D RID: 573
		private static Lazy<XamlType> s_int16 = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(short)), true);

		// Token: 0x0400023E RID: 574
		private static Lazy<XamlType> s_int64 = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(long)), true);

		// Token: 0x0400023F RID: 575
		private static Lazy<XamlType> s_decimal = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(decimal)), true);

		// Token: 0x04000240 RID: 576
		private static Lazy<XamlType> s_uri = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(Uri)), true);

		// Token: 0x04000241 RID: 577
		private static Lazy<XamlType> s_timespan = new Lazy<XamlType>(() => XamlLanguage.GetXamlType(typeof(TimeSpan)), true);

		// Token: 0x04000242 RID: 578
		private static Lazy<ReadOnlyCollection<XamlType>> s_allTypes = new Lazy<ReadOnlyCollection<XamlType>>(new Func<ReadOnlyCollection<XamlType>>(XamlLanguage.GetAllTypes));

		// Token: 0x04000243 RID: 579
		private static Lazy<XamlDirective> s_asyncRecords = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("AsyncRecords", XamlLanguage.String, BuiltInValueConverter.Int32, AllowedMemberLocations.Attribute), true);

		// Token: 0x04000244 RID: 580
		private static Lazy<XamlDirective> s_arguments = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("Arguments", XamlLanguage.s_listOfObject.Value, null, AllowedMemberLocations.Any), true);

		// Token: 0x04000245 RID: 581
		private static Lazy<XamlDirective> s_class = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("Class"));

		// Token: 0x04000246 RID: 582
		private static Lazy<XamlDirective> s_classModifier = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("ClassModifier"));

		// Token: 0x04000247 RID: 583
		private static Lazy<XamlDirective> s_code = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("Code"));

		// Token: 0x04000248 RID: 584
		private static Lazy<XamlDirective> s_connectionId = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("ConnectionId", XamlLanguage.s_string.Value, BuiltInValueConverter.Int32, AllowedMemberLocations.Any), true);

		// Token: 0x04000249 RID: 585
		private static Lazy<XamlDirective> s_factoryMethod = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("FactoryMethod", XamlLanguage.s_string.Value, BuiltInValueConverter.String, AllowedMemberLocations.Any), true);

		// Token: 0x0400024A RID: 586
		private static Lazy<XamlDirective> s_fieldModifier = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("FieldModifier"));

		// Token: 0x0400024B RID: 587
		private static Lazy<XamlDirective> s_items = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("_Items", XamlLanguage.s_listOfObject.Value, null, AllowedMemberLocations.Any), true);

		// Token: 0x0400024C RID: 588
		private static Lazy<XamlDirective> s_initialization = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("_Initialization", XamlLanguage.s_object.Value, null, AllowedMemberLocations.Any), true);

		// Token: 0x0400024D RID: 589
		private static Lazy<XamlDirective> s_key = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("Key", XamlLanguage.s_object.Value, BuiltInValueConverter.String, AllowedMemberLocations.Any), true);

		// Token: 0x0400024E RID: 590
		private static Lazy<XamlDirective> s_members = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("Members", XamlLanguage.s_listOfMembers.Value, null, AllowedMemberLocations.MemberElement), true);

		// Token: 0x0400024F RID: 591
		private static Lazy<XamlDirective> s_classAttributes = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("ClassAttributes", XamlLanguage.s_listOfAttributes.Value, null, AllowedMemberLocations.MemberElement), true);

		// Token: 0x04000250 RID: 592
		private static Lazy<XamlDirective> s_name = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("Name"));

		// Token: 0x04000251 RID: 593
		private static Lazy<XamlDirective> s_positionalParameters = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("_PositionalParameters", XamlLanguage.s_listOfObject.Value, null, AllowedMemberLocations.Any), true);

		// Token: 0x04000252 RID: 594
		private static Lazy<XamlDirective> s_shared = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("Shared"), true);

		// Token: 0x04000253 RID: 595
		private static Lazy<XamlDirective> s_subclass = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("Subclass"), true);

		// Token: 0x04000254 RID: 596
		private static Lazy<XamlDirective> s_synchronousMode = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("SynchronousMode"));

		// Token: 0x04000255 RID: 597
		private static Lazy<XamlDirective> s_typeArguments = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("TypeArguments"));

		// Token: 0x04000256 RID: 598
		private static Lazy<XamlDirective> s_uid = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("Uid"));

		// Token: 0x04000257 RID: 599
		private static Lazy<XamlDirective> s_unknownContent = new Lazy<XamlDirective>(() => XamlLanguage.GetXamlDirective("_UnknownContent", AllowedMemberLocations.MemberElement, MemberReflector.UnknownReflector), true);

		// Token: 0x04000258 RID: 600
		private static Lazy<XamlDirective> s_base = new Lazy<XamlDirective>(() => XamlLanguage.GetXmlDirective("base"));

		// Token: 0x04000259 RID: 601
		private static Lazy<XamlDirective> s_lang = new Lazy<XamlDirective>(() => XamlLanguage.GetXmlDirective("lang"));

		// Token: 0x0400025A RID: 602
		private static Lazy<XamlDirective> s_space = new Lazy<XamlDirective>(() => XamlLanguage.GetXmlDirective("space"));

		// Token: 0x0400025B RID: 603
		private static Lazy<ReadOnlyCollection<XamlDirective>> s_allDirectives = new Lazy<ReadOnlyCollection<XamlDirective>>(new Func<ReadOnlyCollection<XamlDirective>>(XamlLanguage.GetAllDirectives));
	}
}
