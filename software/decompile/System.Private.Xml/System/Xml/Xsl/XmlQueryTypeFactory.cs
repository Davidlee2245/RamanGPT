using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml.Xsl
{
	// Token: 0x020003F6 RID: 1014
	internal static class XmlQueryTypeFactory
	{
		// Token: 0x060029C7 RID: 10695 RVA: 0x00142F88 File Offset: 0x00141B88
		public static XmlQueryType Type(XmlTypeCode code, bool isStrict)
		{
			return XmlQueryTypeFactory.ItemType.Create(code, isStrict);
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x00142F94 File Offset: 0x00141B94
		public static XmlQueryType Type(XmlSchemaSimpleType schemaType, bool isStrict)
		{
			if (schemaType.Datatype.Variety == XmlSchemaDatatypeVariety.Atomic)
			{
				if (schemaType == DatatypeImplementation.AnySimpleType)
				{
					return XmlQueryTypeFactory.AnyAtomicTypeS;
				}
				return XmlQueryTypeFactory.ItemType.Create(schemaType, isStrict);
			}
			else
			{
				while (schemaType.DerivedBy == XmlSchemaDerivationMethod.Restriction)
				{
					schemaType = (XmlSchemaSimpleType)schemaType.BaseXmlSchemaType;
				}
				if (schemaType.DerivedBy == XmlSchemaDerivationMethod.List)
				{
					return XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Type(((XmlSchemaSimpleTypeList)schemaType.Content).BaseItemType, isStrict), XmlQueryCardinality.ZeroOrMore);
				}
				XmlSchemaSimpleType[] baseMemberTypes = ((XmlSchemaSimpleTypeUnion)schemaType.Content).BaseMemberTypes;
				XmlQueryType[] array = new XmlQueryType[baseMemberTypes.Length];
				for (int i = 0; i < baseMemberTypes.Length; i++)
				{
					array[i] = XmlQueryTypeFactory.Type(baseMemberTypes[i], isStrict);
				}
				return XmlQueryTypeFactory.Choice(array);
			}
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x0014303E File Offset: 0x00141C3E
		public static XmlQueryType Choice(XmlQueryType left, XmlQueryType right)
		{
			return XmlQueryTypeFactory.SequenceType.Create(XmlQueryTypeFactory.ChoiceType.Create(XmlQueryTypeFactory.PrimeChoice(new List<XmlQueryType>(left), right)), left.Cardinality | right.Cardinality);
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x00143068 File Offset: 0x00141C68
		public static XmlQueryType Choice(params XmlQueryType[] types)
		{
			if (types.Length == 0)
			{
				return XmlQueryTypeFactory.None;
			}
			if (types.Length == 1)
			{
				return types[0];
			}
			List<XmlQueryType> list = new List<XmlQueryType>(types[0]);
			XmlQueryCardinality xmlQueryCardinality = types[0].Cardinality;
			for (int i = 1; i < types.Length; i++)
			{
				XmlQueryTypeFactory.PrimeChoice(list, types[i]);
				xmlQueryCardinality |= types[i].Cardinality;
			}
			return XmlQueryTypeFactory.SequenceType.Create(XmlQueryTypeFactory.ChoiceType.Create(list), xmlQueryCardinality);
		}

		// Token: 0x060029CB RID: 10699 RVA: 0x001430CE File Offset: 0x00141CCE
		public static XmlQueryType NodeChoice(XmlNodeKindFlags kinds)
		{
			return XmlQueryTypeFactory.ChoiceType.Create(kinds);
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x001430D6 File Offset: 0x00141CD6
		public static XmlQueryType Sequence(XmlQueryType left, XmlQueryType right)
		{
			return XmlQueryTypeFactory.SequenceType.Create(XmlQueryTypeFactory.ChoiceType.Create(XmlQueryTypeFactory.PrimeChoice(new List<XmlQueryType>(left), right)), left.Cardinality + right.Cardinality);
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x001430FF File Offset: 0x00141CFF
		public static XmlQueryType PrimeProduct(XmlQueryType t, XmlQueryCardinality c)
		{
			if (t.Cardinality == c && !t.IsDod)
			{
				return t;
			}
			return XmlQueryTypeFactory.SequenceType.Create(t.Prime, c);
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x00143125 File Offset: 0x00141D25
		public static XmlQueryType AtMost(XmlQueryType t, XmlQueryCardinality c)
		{
			return XmlQueryTypeFactory.PrimeProduct(t, c.AtMost());
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x00143134 File Offset: 0x00141D34
		private static List<XmlQueryType> PrimeChoice(List<XmlQueryType> accumulator, IList<XmlQueryType> types)
		{
			foreach (XmlQueryType itemType in types)
			{
				XmlQueryTypeFactory.AddItemToChoice(accumulator, itemType);
			}
			return accumulator;
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x00143180 File Offset: 0x00141D80
		private static void AddItemToChoice(List<XmlQueryType> accumulator, XmlQueryType itemType)
		{
			bool flag = true;
			for (int i = 0; i < accumulator.Count; i++)
			{
				if (itemType.IsSubtypeOf(accumulator[i]))
				{
					return;
				}
				if (accumulator[i].IsSubtypeOf(itemType))
				{
					if (flag)
					{
						flag = false;
						accumulator[i] = itemType;
					}
					else
					{
						accumulator.RemoveAt(i);
						i--;
					}
				}
			}
			if (flag)
			{
				accumulator.Add(itemType);
			}
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x001431E3 File Offset: 0x00141DE3
		public static XmlQueryType Type(XPathNodeType kind, XmlQualifiedNameTest nameTest, XmlSchemaType contentType, bool isNillable)
		{
			return XmlQueryTypeFactory.ItemType.Create(XmlQueryTypeFactory.s_nodeKindToTypeCode[(int)kind], nameTest, contentType, isNillable);
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x001431F4 File Offset: 0x00141DF4
		public static void Serialize(BinaryWriter writer, XmlQueryType type)
		{
			sbyte value;
			if (type.GetType() == typeof(XmlQueryTypeFactory.ItemType))
			{
				value = 0;
			}
			else if (type.GetType() == typeof(XmlQueryTypeFactory.ChoiceType))
			{
				value = 1;
			}
			else if (type.GetType() == typeof(XmlQueryTypeFactory.SequenceType))
			{
				value = 2;
			}
			else
			{
				value = -1;
			}
			writer.Write(value);
			type.GetObjectData(writer);
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x00143264 File Offset: 0x00141E64
		public static XmlQueryType Deserialize(BinaryReader reader)
		{
			switch (reader.ReadByte())
			{
			case 0:
				return XmlQueryTypeFactory.ItemType.Create(reader);
			case 1:
				return XmlQueryTypeFactory.ChoiceType.Create(reader);
			case 2:
				return XmlQueryTypeFactory.SequenceType.Create(reader);
			default:
				return null;
			}
		}

		// Token: 0x040016CE RID: 5838
		public static readonly XmlQueryType None = XmlQueryTypeFactory.ChoiceType.None;

		// Token: 0x040016CF RID: 5839
		public static readonly XmlQueryType Empty = XmlQueryTypeFactory.SequenceType.Zero;

		// Token: 0x040016D0 RID: 5840
		public static readonly XmlQueryType Item = XmlQueryTypeFactory.Type(XmlTypeCode.Item, false);

		// Token: 0x040016D1 RID: 5841
		public static readonly XmlQueryType ItemS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Item, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016D2 RID: 5842
		public static readonly XmlQueryType Node = XmlQueryTypeFactory.Type(XmlTypeCode.Node, false);

		// Token: 0x040016D3 RID: 5843
		public static readonly XmlQueryType NodeS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Node, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016D4 RID: 5844
		public static readonly XmlQueryType Element = XmlQueryTypeFactory.Type(XmlTypeCode.Element, false);

		// Token: 0x040016D5 RID: 5845
		public static readonly XmlQueryType ElementS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Element, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016D6 RID: 5846
		public static readonly XmlQueryType Document = XmlQueryTypeFactory.Type(XmlTypeCode.Document, false);

		// Token: 0x040016D7 RID: 5847
		public static readonly XmlQueryType DocumentS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Document, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016D8 RID: 5848
		public static readonly XmlQueryType Attribute = XmlQueryTypeFactory.Type(XmlTypeCode.Attribute, false);

		// Token: 0x040016D9 RID: 5849
		public static readonly XmlQueryType AttributeQ = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Attribute, XmlQueryCardinality.ZeroOrOne);

		// Token: 0x040016DA RID: 5850
		public static readonly XmlQueryType AttributeS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Attribute, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016DB RID: 5851
		public static readonly XmlQueryType Namespace = XmlQueryTypeFactory.Type(XmlTypeCode.Namespace, false);

		// Token: 0x040016DC RID: 5852
		public static readonly XmlQueryType NamespaceS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Namespace, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016DD RID: 5853
		public static readonly XmlQueryType Text = XmlQueryTypeFactory.Type(XmlTypeCode.Text, false);

		// Token: 0x040016DE RID: 5854
		public static readonly XmlQueryType TextS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Text, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016DF RID: 5855
		public static readonly XmlQueryType Comment = XmlQueryTypeFactory.Type(XmlTypeCode.Comment, false);

		// Token: 0x040016E0 RID: 5856
		public static readonly XmlQueryType CommentS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Comment, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016E1 RID: 5857
		public static readonly XmlQueryType PI = XmlQueryTypeFactory.Type(XmlTypeCode.ProcessingInstruction, false);

		// Token: 0x040016E2 RID: 5858
		public static readonly XmlQueryType PIS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.PI, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016E3 RID: 5859
		public static readonly XmlQueryType DocumentOrElement = XmlQueryTypeFactory.Choice(XmlQueryTypeFactory.Document, XmlQueryTypeFactory.Element);

		// Token: 0x040016E4 RID: 5860
		public static readonly XmlQueryType DocumentOrElementQ = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.DocumentOrElement, XmlQueryCardinality.ZeroOrOne);

		// Token: 0x040016E5 RID: 5861
		public static readonly XmlQueryType DocumentOrElementS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.DocumentOrElement, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016E6 RID: 5862
		public static readonly XmlQueryType Content = XmlQueryTypeFactory.Choice(new XmlQueryType[]
		{
			XmlQueryTypeFactory.Element,
			XmlQueryTypeFactory.Comment,
			XmlQueryTypeFactory.PI,
			XmlQueryTypeFactory.Text
		});

		// Token: 0x040016E7 RID: 5863
		public static readonly XmlQueryType ContentS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.Content, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016E8 RID: 5864
		public static readonly XmlQueryType DocumentOrContent = XmlQueryTypeFactory.Choice(XmlQueryTypeFactory.Document, XmlQueryTypeFactory.Content);

		// Token: 0x040016E9 RID: 5865
		public static readonly XmlQueryType DocumentOrContentS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.DocumentOrContent, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016EA RID: 5866
		public static readonly XmlQueryType AttributeOrContent = XmlQueryTypeFactory.Choice(XmlQueryTypeFactory.Attribute, XmlQueryTypeFactory.Content);

		// Token: 0x040016EB RID: 5867
		public static readonly XmlQueryType AttributeOrContentS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.AttributeOrContent, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016EC RID: 5868
		public static readonly XmlQueryType AnyAtomicType = XmlQueryTypeFactory.Type(XmlTypeCode.AnyAtomicType, false);

		// Token: 0x040016ED RID: 5869
		public static readonly XmlQueryType AnyAtomicTypeS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.AnyAtomicType, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016EE RID: 5870
		public static readonly XmlQueryType String = XmlQueryTypeFactory.Type(XmlTypeCode.String, false);

		// Token: 0x040016EF RID: 5871
		public static readonly XmlQueryType StringX = XmlQueryTypeFactory.Type(XmlTypeCode.String, true);

		// Token: 0x040016F0 RID: 5872
		public static readonly XmlQueryType StringXS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.StringX, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016F1 RID: 5873
		public static readonly XmlQueryType Boolean = XmlQueryTypeFactory.Type(XmlTypeCode.Boolean, false);

		// Token: 0x040016F2 RID: 5874
		public static readonly XmlQueryType BooleanX = XmlQueryTypeFactory.Type(XmlTypeCode.Boolean, true);

		// Token: 0x040016F3 RID: 5875
		public static readonly XmlQueryType Int = XmlQueryTypeFactory.Type(XmlTypeCode.Int, false);

		// Token: 0x040016F4 RID: 5876
		public static readonly XmlQueryType IntX = XmlQueryTypeFactory.Type(XmlTypeCode.Int, true);

		// Token: 0x040016F5 RID: 5877
		public static readonly XmlQueryType IntXS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.IntX, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x040016F6 RID: 5878
		public static readonly XmlQueryType IntegerX = XmlQueryTypeFactory.Type(XmlTypeCode.Integer, true);

		// Token: 0x040016F7 RID: 5879
		public static readonly XmlQueryType LongX = XmlQueryTypeFactory.Type(XmlTypeCode.Long, true);

		// Token: 0x040016F8 RID: 5880
		public static readonly XmlQueryType DecimalX = XmlQueryTypeFactory.Type(XmlTypeCode.Decimal, true);

		// Token: 0x040016F9 RID: 5881
		public static readonly XmlQueryType FloatX = XmlQueryTypeFactory.Type(XmlTypeCode.Float, true);

		// Token: 0x040016FA RID: 5882
		public static readonly XmlQueryType Double = XmlQueryTypeFactory.Type(XmlTypeCode.Double, false);

		// Token: 0x040016FB RID: 5883
		public static readonly XmlQueryType DoubleX = XmlQueryTypeFactory.Type(XmlTypeCode.Double, true);

		// Token: 0x040016FC RID: 5884
		public static readonly XmlQueryType DateTimeX = XmlQueryTypeFactory.Type(XmlTypeCode.DateTime, true);

		// Token: 0x040016FD RID: 5885
		public static readonly XmlQueryType QNameX = XmlQueryTypeFactory.Type(XmlTypeCode.QName, true);

		// Token: 0x040016FE RID: 5886
		public static readonly XmlQueryType UntypedDocument = XmlQueryTypeFactory.ItemType.UntypedDocument;

		// Token: 0x040016FF RID: 5887
		public static readonly XmlQueryType UntypedElement = XmlQueryTypeFactory.ItemType.UntypedElement;

		// Token: 0x04001700 RID: 5888
		public static readonly XmlQueryType UntypedAttribute = XmlQueryTypeFactory.ItemType.UntypedAttribute;

		// Token: 0x04001701 RID: 5889
		public static readonly XmlQueryType UntypedNode = XmlQueryTypeFactory.Choice(new XmlQueryType[]
		{
			XmlQueryTypeFactory.UntypedDocument,
			XmlQueryTypeFactory.UntypedElement,
			XmlQueryTypeFactory.UntypedAttribute,
			XmlQueryTypeFactory.Namespace,
			XmlQueryTypeFactory.Text,
			XmlQueryTypeFactory.Comment,
			XmlQueryTypeFactory.PI
		});

		// Token: 0x04001702 RID: 5890
		public static readonly XmlQueryType UntypedNodeS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.UntypedNode, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x04001703 RID: 5891
		public static readonly XmlQueryType NodeNotRtf = XmlQueryTypeFactory.ItemType.NodeNotRtf;

		// Token: 0x04001704 RID: 5892
		public static readonly XmlQueryType NodeNotRtfQ = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.NodeNotRtf, XmlQueryCardinality.ZeroOrOne);

		// Token: 0x04001705 RID: 5893
		public static readonly XmlQueryType NodeNotRtfS = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.NodeNotRtf, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x04001706 RID: 5894
		public static readonly XmlQueryType NodeSDod = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.NodeNotRtf, XmlQueryCardinality.ZeroOrMore);

		// Token: 0x04001707 RID: 5895
		private static readonly XmlTypeCode[] s_nodeKindToTypeCode = new XmlTypeCode[]
		{
			XmlTypeCode.Document,
			XmlTypeCode.Element,
			XmlTypeCode.Attribute,
			XmlTypeCode.Namespace,
			XmlTypeCode.Text,
			XmlTypeCode.Text,
			XmlTypeCode.Text,
			XmlTypeCode.ProcessingInstruction,
			XmlTypeCode.Comment,
			XmlTypeCode.Node
		};

		// Token: 0x020003F7 RID: 1015
		private sealed class ItemType : XmlQueryType
		{
			// Token: 0x060029D5 RID: 10709 RVA: 0x001436A0 File Offset: 0x001422A0
			static ItemType()
			{
				int num = 55;
				XmlQueryTypeFactory.ItemType.s_builtInItemTypes = new XmlQueryType[num];
				XmlQueryTypeFactory.ItemType.s_builtInItemTypesStrict = new XmlQueryType[num];
				for (int i = 0; i < num; i++)
				{
					XmlTypeCode xmlTypeCode = (XmlTypeCode)i;
					switch (i)
					{
					case 0:
						XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i] = XmlQueryTypeFactory.ChoiceType.None;
						XmlQueryTypeFactory.ItemType.s_builtInItemTypesStrict[i] = XmlQueryTypeFactory.ChoiceType.None;
						break;
					case 1:
					case 2:
						XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i] = new XmlQueryTypeFactory.ItemType(xmlTypeCode, XmlQualifiedNameTest.Wildcard, XmlSchemaComplexType.AnyType, false, false, false);
						XmlQueryTypeFactory.ItemType.s_builtInItemTypesStrict[i] = XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i];
						break;
					case 3:
					case 4:
					case 6:
					case 7:
					case 8:
					case 9:
						XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i] = new XmlQueryTypeFactory.ItemType(xmlTypeCode, XmlQualifiedNameTest.Wildcard, XmlSchemaComplexType.AnyType, false, false, true);
						XmlQueryTypeFactory.ItemType.s_builtInItemTypesStrict[i] = XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i];
						break;
					case 5:
						XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i] = new XmlQueryTypeFactory.ItemType(xmlTypeCode, XmlQualifiedNameTest.Wildcard, DatatypeImplementation.AnySimpleType, false, false, true);
						XmlQueryTypeFactory.ItemType.s_builtInItemTypesStrict[i] = XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i];
						break;
					case 10:
						XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i] = new XmlQueryTypeFactory.ItemType(xmlTypeCode, XmlQualifiedNameTest.Wildcard, DatatypeImplementation.AnyAtomicType, false, false, true);
						XmlQueryTypeFactory.ItemType.s_builtInItemTypesStrict[i] = XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i];
						break;
					case 11:
						XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i] = new XmlQueryTypeFactory.ItemType(xmlTypeCode, XmlQualifiedNameTest.Wildcard, DatatypeImplementation.UntypedAtomicType, false, true, true);
						XmlQueryTypeFactory.ItemType.s_builtInItemTypesStrict[i] = XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i];
						break;
					default:
					{
						XmlSchemaType builtInSimpleType = XmlSchemaType.GetBuiltInSimpleType(xmlTypeCode);
						XmlQueryTypeFactory.ItemType.s_builtInItemTypes[i] = new XmlQueryTypeFactory.ItemType(xmlTypeCode, XmlQualifiedNameTest.Wildcard, builtInSimpleType, false, false, true);
						XmlQueryTypeFactory.ItemType.s_builtInItemTypesStrict[i] = new XmlQueryTypeFactory.ItemType(xmlTypeCode, XmlQualifiedNameTest.Wildcard, builtInSimpleType, false, true, true);
						break;
					}
					}
				}
				XmlQueryTypeFactory.ItemType.UntypedDocument = new XmlQueryTypeFactory.ItemType(XmlTypeCode.Document, XmlQualifiedNameTest.Wildcard, XmlSchemaComplexType.UntypedAnyType, false, false, true);
				XmlQueryTypeFactory.ItemType.UntypedElement = new XmlQueryTypeFactory.ItemType(XmlTypeCode.Element, XmlQualifiedNameTest.Wildcard, XmlSchemaComplexType.UntypedAnyType, false, false, true);
				XmlQueryTypeFactory.ItemType.UntypedAttribute = new XmlQueryTypeFactory.ItemType(XmlTypeCode.Attribute, XmlQualifiedNameTest.Wildcard, DatatypeImplementation.UntypedAtomicType, false, false, true);
				XmlQueryTypeFactory.ItemType.NodeNotRtf = new XmlQueryTypeFactory.ItemType(XmlTypeCode.Node, XmlQualifiedNameTest.Wildcard, XmlSchemaComplexType.AnyType, false, false, true);
				XmlQueryTypeFactory.ItemType.s_specialBuiltInItemTypes = new XmlQueryType[]
				{
					XmlQueryTypeFactory.ItemType.UntypedDocument,
					XmlQueryTypeFactory.ItemType.UntypedElement,
					XmlQueryTypeFactory.ItemType.UntypedAttribute,
					XmlQueryTypeFactory.ItemType.NodeNotRtf
				};
			}

			// Token: 0x060029D6 RID: 10710 RVA: 0x001438CF File Offset: 0x001424CF
			public static XmlQueryType Create(XmlTypeCode code, bool isStrict)
			{
				if (isStrict)
				{
					return XmlQueryTypeFactory.ItemType.s_builtInItemTypesStrict[(int)code];
				}
				return XmlQueryTypeFactory.ItemType.s_builtInItemTypes[(int)code];
			}

			// Token: 0x060029D7 RID: 10711 RVA: 0x001438E4 File Offset: 0x001424E4
			public static XmlQueryType Create(XmlSchemaSimpleType schemaType, bool isStrict)
			{
				XmlTypeCode typeCode = schemaType.Datatype.TypeCode;
				if (schemaType == XmlSchemaType.GetBuiltInSimpleType(typeCode))
				{
					return XmlQueryTypeFactory.ItemType.Create(typeCode, isStrict);
				}
				return new XmlQueryTypeFactory.ItemType(typeCode, XmlQualifiedNameTest.Wildcard, schemaType, false, isStrict, true);
			}

			// Token: 0x060029D8 RID: 10712 RVA: 0x00143920 File Offset: 0x00142520
			public static XmlQueryType Create(XmlTypeCode code, XmlQualifiedNameTest nameTest, XmlSchemaType contentType, bool isNillable)
			{
				if (code - XmlTypeCode.Document <= 1)
				{
					if (nameTest.IsWildcard)
					{
						if (contentType == XmlSchemaComplexType.AnyType)
						{
							return XmlQueryTypeFactory.ItemType.Create(code, false);
						}
						if (contentType == XmlSchemaComplexType.UntypedAnyType)
						{
							if (code == XmlTypeCode.Element)
							{
								return XmlQueryTypeFactory.ItemType.UntypedElement;
							}
							if (code == XmlTypeCode.Document)
							{
								return XmlQueryTypeFactory.ItemType.UntypedDocument;
							}
						}
					}
					return new XmlQueryTypeFactory.ItemType(code, nameTest, contentType, isNillable, false, true);
				}
				if (code != XmlTypeCode.Attribute)
				{
					return XmlQueryTypeFactory.ItemType.Create(code, false);
				}
				if (nameTest.IsWildcard)
				{
					if (contentType == DatatypeImplementation.AnySimpleType)
					{
						return XmlQueryTypeFactory.ItemType.Create(code, false);
					}
					if (contentType == DatatypeImplementation.UntypedAtomicType)
					{
						return XmlQueryTypeFactory.ItemType.UntypedAttribute;
					}
				}
				return new XmlQueryTypeFactory.ItemType(code, nameTest, contentType, isNillable, false, true);
			}

			// Token: 0x060029D9 RID: 10713 RVA: 0x001439B4 File Offset: 0x001425B4
			private ItemType(XmlTypeCode code, XmlQualifiedNameTest nameTest, XmlSchemaType schemaType, bool isNillable, bool isStrict, bool isNotRtf)
			{
				this._code = code;
				this._nameTest = nameTest;
				this._schemaType = schemaType;
				this._isNillable = isNillable;
				this._isStrict = isStrict;
				this._isNotRtf = isNotRtf;
				XmlNodeKindFlags nodeKinds;
				switch (code)
				{
				case XmlTypeCode.Item:
					nodeKinds = XmlNodeKindFlags.Any;
					break;
				case XmlTypeCode.Node:
					nodeKinds = XmlNodeKindFlags.Any;
					break;
				case XmlTypeCode.Document:
					nodeKinds = XmlNodeKindFlags.Document;
					break;
				case XmlTypeCode.Element:
					nodeKinds = XmlNodeKindFlags.Element;
					break;
				case XmlTypeCode.Attribute:
					nodeKinds = XmlNodeKindFlags.Attribute;
					break;
				case XmlTypeCode.Namespace:
					nodeKinds = XmlNodeKindFlags.Namespace;
					break;
				case XmlTypeCode.ProcessingInstruction:
					nodeKinds = XmlNodeKindFlags.PI;
					break;
				case XmlTypeCode.Comment:
					nodeKinds = XmlNodeKindFlags.Comment;
					break;
				case XmlTypeCode.Text:
					nodeKinds = XmlNodeKindFlags.Text;
					break;
				default:
					nodeKinds = XmlNodeKindFlags.None;
					break;
				}
				this._nodeKinds = nodeKinds;
			}

			// Token: 0x060029DA RID: 10714 RVA: 0x00143A54 File Offset: 0x00142654
			public override void GetObjectData(BinaryWriter writer)
			{
				sbyte b = (sbyte)this._code;
				for (int i = 0; i < XmlQueryTypeFactory.ItemType.s_specialBuiltInItemTypes.Length; i++)
				{
					if (this == XmlQueryTypeFactory.ItemType.s_specialBuiltInItemTypes[i])
					{
						b = (sbyte)(~(sbyte)i);
						break;
					}
				}
				writer.Write(b);
				if (0 <= b)
				{
					writer.Write(this._isStrict);
				}
			}

			// Token: 0x060029DB RID: 10715 RVA: 0x00143AA4 File Offset: 0x001426A4
			public static XmlQueryType Create(BinaryReader reader)
			{
				sbyte b = reader.ReadSByte();
				if (0 <= b)
				{
					return XmlQueryTypeFactory.ItemType.Create((XmlTypeCode)b, reader.ReadBoolean());
				}
				return XmlQueryTypeFactory.ItemType.s_specialBuiltInItemTypes[(int)(~(int)b)];
			}

			// Token: 0x17000C2B RID: 3115
			// (get) Token: 0x060029DC RID: 10716 RVA: 0x00143AD1 File Offset: 0x001426D1
			public override XmlTypeCode TypeCode
			{
				get
				{
					return this._code;
				}
			}

			// Token: 0x17000C2C RID: 3116
			// (get) Token: 0x060029DD RID: 10717 RVA: 0x00143AD9 File Offset: 0x001426D9
			public override XmlQualifiedNameTest NameTest
			{
				get
				{
					return this._nameTest;
				}
			}

			// Token: 0x17000C2D RID: 3117
			// (get) Token: 0x060029DE RID: 10718 RVA: 0x00143AE1 File Offset: 0x001426E1
			public override XmlSchemaType SchemaType
			{
				get
				{
					return this._schemaType;
				}
			}

			// Token: 0x17000C2E RID: 3118
			// (get) Token: 0x060029DF RID: 10719 RVA: 0x00143AE9 File Offset: 0x001426E9
			public override bool IsNillable
			{
				get
				{
					return this._isNillable;
				}
			}

			// Token: 0x17000C2F RID: 3119
			// (get) Token: 0x060029E0 RID: 10720 RVA: 0x00143AF1 File Offset: 0x001426F1
			public override XmlNodeKindFlags NodeKinds
			{
				get
				{
					return this._nodeKinds;
				}
			}

			// Token: 0x17000C30 RID: 3120
			// (get) Token: 0x060029E1 RID: 10721 RVA: 0x00143AF9 File Offset: 0x001426F9
			public override bool IsStrict
			{
				get
				{
					return this._isStrict;
				}
			}

			// Token: 0x17000C31 RID: 3121
			// (get) Token: 0x060029E2 RID: 10722 RVA: 0x00143B01 File Offset: 0x00142701
			public override bool IsNotRtf
			{
				get
				{
					return this._isNotRtf;
				}
			}

			// Token: 0x17000C32 RID: 3122
			// (get) Token: 0x060029E3 RID: 10723 RVA: 0x00070238 File Offset: 0x0006EE38
			public override bool IsDod
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000C33 RID: 3123
			// (get) Token: 0x060029E4 RID: 10724 RVA: 0x00143B09 File Offset: 0x00142709
			public override XmlQueryCardinality Cardinality
			{
				get
				{
					return XmlQueryCardinality.One;
				}
			}

			// Token: 0x17000C34 RID: 3124
			// (get) Token: 0x060029E5 RID: 10725 RVA: 0x0007140D File Offset: 0x0007000D
			public override XmlQueryType Prime
			{
				get
				{
					return this;
				}
			}

			// Token: 0x17000C35 RID: 3125
			// (get) Token: 0x060029E6 RID: 10726 RVA: 0x0007108E File Offset: 0x0006FC8E
			public override int Count
			{
				get
				{
					return 1;
				}
			}

			// Token: 0x17000C36 RID: 3126
			public override XmlQueryType this[int index]
			{
				get
				{
					if (index != 0)
					{
						throw new IndexOutOfRangeException();
					}
					return this;
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x04001708 RID: 5896
			public static readonly XmlQueryType UntypedDocument;

			// Token: 0x04001709 RID: 5897
			public static readonly XmlQueryType UntypedElement;

			// Token: 0x0400170A RID: 5898
			public static readonly XmlQueryType UntypedAttribute;

			// Token: 0x0400170B RID: 5899
			public static readonly XmlQueryType NodeNotRtf;

			// Token: 0x0400170C RID: 5900
			private static readonly XmlQueryType[] s_builtInItemTypes;

			// Token: 0x0400170D RID: 5901
			private static readonly XmlQueryType[] s_builtInItemTypesStrict;

			// Token: 0x0400170E RID: 5902
			private static readonly XmlQueryType[] s_specialBuiltInItemTypes;

			// Token: 0x0400170F RID: 5903
			private readonly XmlTypeCode _code;

			// Token: 0x04001710 RID: 5904
			private readonly XmlQualifiedNameTest _nameTest;

			// Token: 0x04001711 RID: 5905
			private readonly XmlSchemaType _schemaType;

			// Token: 0x04001712 RID: 5906
			private readonly bool _isNillable;

			// Token: 0x04001713 RID: 5907
			private readonly XmlNodeKindFlags _nodeKinds;

			// Token: 0x04001714 RID: 5908
			private readonly bool _isStrict;

			// Token: 0x04001715 RID: 5909
			private readonly bool _isNotRtf;
		}

		// Token: 0x020003F8 RID: 1016
		private sealed class ChoiceType : XmlQueryType
		{
			// Token: 0x060029E9 RID: 10729 RVA: 0x00143B1C File Offset: 0x0014271C
			public static XmlQueryType Create(XmlNodeKindFlags nodeKinds)
			{
				if (Bits.ExactlyOne((uint)nodeKinds))
				{
					return XmlQueryTypeFactory.ItemType.Create(XmlQueryTypeFactory.ChoiceType.s_nodeKindToTypeCode[Bits.LeastPosition((uint)nodeKinds)], false);
				}
				List<XmlQueryType> list = new List<XmlQueryType>();
				while (nodeKinds != XmlNodeKindFlags.None)
				{
					list.Add(XmlQueryTypeFactory.ItemType.Create(XmlQueryTypeFactory.ChoiceType.s_nodeKindToTypeCode[Bits.LeastPosition((uint)nodeKinds)], false));
					nodeKinds = (XmlNodeKindFlags)Bits.ClearLeast((uint)nodeKinds);
				}
				return XmlQueryTypeFactory.ChoiceType.Create(list);
			}

			// Token: 0x060029EA RID: 10730 RVA: 0x00143B75 File Offset: 0x00142775
			public static XmlQueryType Create(List<XmlQueryType> members)
			{
				if (members.Count == 0)
				{
					return XmlQueryTypeFactory.ChoiceType.None;
				}
				if (members.Count == 1)
				{
					return members[0];
				}
				return new XmlQueryTypeFactory.ChoiceType(members);
			}

			// Token: 0x060029EB RID: 10731 RVA: 0x00143B9C File Offset: 0x0014279C
			private ChoiceType(List<XmlQueryType> members)
			{
				this._members = members;
				for (int i = 0; i < members.Count; i++)
				{
					XmlQueryType xmlQueryType = members[i];
					if (this._code == XmlTypeCode.None)
					{
						this._code = xmlQueryType.TypeCode;
						this._schemaType = xmlQueryType.SchemaType;
					}
					else if (base.IsNode && xmlQueryType.IsNode)
					{
						if (this._code == xmlQueryType.TypeCode)
						{
							if (this._code == XmlTypeCode.Element)
							{
								this._schemaType = XmlSchemaComplexType.AnyType;
							}
							else if (this._code == XmlTypeCode.Attribute)
							{
								this._schemaType = DatatypeImplementation.AnySimpleType;
							}
						}
						else
						{
							this._code = XmlTypeCode.Node;
							this._schemaType = null;
						}
					}
					else if (base.IsAtomicValue && xmlQueryType.IsAtomicValue)
					{
						this._code = XmlTypeCode.AnyAtomicType;
						this._schemaType = DatatypeImplementation.AnyAtomicType;
					}
					else
					{
						this._code = XmlTypeCode.Item;
						this._schemaType = null;
					}
					this._nodeKinds |= xmlQueryType.NodeKinds;
				}
			}

			// Token: 0x060029EC RID: 10732 RVA: 0x00143C9C File Offset: 0x0014289C
			public override void GetObjectData(BinaryWriter writer)
			{
				writer.Write(this._members.Count);
				for (int i = 0; i < this._members.Count; i++)
				{
					XmlQueryTypeFactory.Serialize(writer, this._members[i]);
				}
			}

			// Token: 0x060029ED RID: 10733 RVA: 0x00143CE4 File Offset: 0x001428E4
			public static XmlQueryType Create(BinaryReader reader)
			{
				int num = reader.ReadInt32();
				List<XmlQueryType> list = new List<XmlQueryType>(num);
				for (int i = 0; i < num; i++)
				{
					list.Add(XmlQueryTypeFactory.Deserialize(reader));
				}
				return XmlQueryTypeFactory.ChoiceType.Create(list);
			}

			// Token: 0x17000C37 RID: 3127
			// (get) Token: 0x060029EE RID: 10734 RVA: 0x00143D1D File Offset: 0x0014291D
			public override XmlTypeCode TypeCode
			{
				get
				{
					return this._code;
				}
			}

			// Token: 0x17000C38 RID: 3128
			// (get) Token: 0x060029EF RID: 10735 RVA: 0x00143D25 File Offset: 0x00142925
			public override XmlQualifiedNameTest NameTest
			{
				get
				{
					return XmlQualifiedNameTest.Wildcard;
				}
			}

			// Token: 0x17000C39 RID: 3129
			// (get) Token: 0x060029F0 RID: 10736 RVA: 0x00143D2C File Offset: 0x0014292C
			public override XmlSchemaType SchemaType
			{
				get
				{
					return this._schemaType;
				}
			}

			// Token: 0x17000C3A RID: 3130
			// (get) Token: 0x060029F1 RID: 10737 RVA: 0x00070238 File Offset: 0x0006EE38
			public override bool IsNillable
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000C3B RID: 3131
			// (get) Token: 0x060029F2 RID: 10738 RVA: 0x00143D34 File Offset: 0x00142934
			public override XmlNodeKindFlags NodeKinds
			{
				get
				{
					return this._nodeKinds;
				}
			}

			// Token: 0x17000C3C RID: 3132
			// (get) Token: 0x060029F3 RID: 10739 RVA: 0x00143D3C File Offset: 0x0014293C
			public override bool IsStrict
			{
				get
				{
					return this._members.Count == 0;
				}
			}

			// Token: 0x17000C3D RID: 3133
			// (get) Token: 0x060029F4 RID: 10740 RVA: 0x00143D4C File Offset: 0x0014294C
			public override bool IsNotRtf
			{
				get
				{
					for (int i = 0; i < this._members.Count; i++)
					{
						if (!this._members[i].IsNotRtf)
						{
							return false;
						}
					}
					return true;
				}
			}

			// Token: 0x17000C3E RID: 3134
			// (get) Token: 0x060029F5 RID: 10741 RVA: 0x00070238 File Offset: 0x0006EE38
			public override bool IsDod
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000C3F RID: 3135
			// (get) Token: 0x060029F6 RID: 10742 RVA: 0x00143D85 File Offset: 0x00142985
			public override XmlQueryCardinality Cardinality
			{
				get
				{
					if (this.TypeCode != XmlTypeCode.None)
					{
						return XmlQueryCardinality.One;
					}
					return XmlQueryCardinality.None;
				}
			}

			// Token: 0x17000C40 RID: 3136
			// (get) Token: 0x060029F7 RID: 10743 RVA: 0x0007140D File Offset: 0x0007000D
			public override XmlQueryType Prime
			{
				get
				{
					return this;
				}
			}

			// Token: 0x17000C41 RID: 3137
			// (get) Token: 0x060029F8 RID: 10744 RVA: 0x00143D9A File Offset: 0x0014299A
			public override int Count
			{
				get
				{
					return this._members.Count;
				}
			}

			// Token: 0x17000C42 RID: 3138
			public override XmlQueryType this[int index]
			{
				get
				{
					return this._members[index];
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x04001716 RID: 5910
			public static readonly XmlQueryType None = new XmlQueryTypeFactory.ChoiceType(new List<XmlQueryType>());

			// Token: 0x04001717 RID: 5911
			private readonly XmlTypeCode _code;

			// Token: 0x04001718 RID: 5912
			private readonly XmlSchemaType _schemaType;

			// Token: 0x04001719 RID: 5913
			private readonly XmlNodeKindFlags _nodeKinds;

			// Token: 0x0400171A RID: 5914
			private readonly List<XmlQueryType> _members;

			// Token: 0x0400171B RID: 5915
			private static readonly XmlTypeCode[] s_nodeKindToTypeCode = new XmlTypeCode[]
			{
				XmlTypeCode.None,
				XmlTypeCode.Document,
				XmlTypeCode.Element,
				XmlTypeCode.Attribute,
				XmlTypeCode.Text,
				XmlTypeCode.Comment,
				XmlTypeCode.ProcessingInstruction,
				XmlTypeCode.Namespace
			};
		}

		// Token: 0x020003F9 RID: 1017
		private sealed class SequenceType : XmlQueryType
		{
			// Token: 0x060029FC RID: 10748 RVA: 0x00143DDC File Offset: 0x001429DC
			public static XmlQueryType Create(XmlQueryType prime, XmlQueryCardinality card)
			{
				if (prime.TypeCode == XmlTypeCode.None)
				{
					if (!(XmlQueryCardinality.Zero <= card))
					{
						return XmlQueryTypeFactory.None;
					}
					return XmlQueryTypeFactory.SequenceType.Zero;
				}
				else
				{
					if (card == XmlQueryCardinality.None)
					{
						return XmlQueryTypeFactory.None;
					}
					if (card == XmlQueryCardinality.Zero)
					{
						return XmlQueryTypeFactory.SequenceType.Zero;
					}
					if (card == XmlQueryCardinality.One)
					{
						return prime;
					}
					return new XmlQueryTypeFactory.SequenceType(prime, card);
				}
			}

			// Token: 0x060029FD RID: 10749 RVA: 0x00143E46 File Offset: 0x00142A46
			private SequenceType(XmlQueryType prime, XmlQueryCardinality card)
			{
				this._prime = prime;
				this._card = card;
			}

			// Token: 0x060029FE RID: 10750 RVA: 0x00143E5C File Offset: 0x00142A5C
			public override void GetObjectData(BinaryWriter writer)
			{
				writer.Write(this.IsDod);
				if (this.IsDod)
				{
					return;
				}
				XmlQueryTypeFactory.Serialize(writer, this._prime);
				this._card.GetObjectData(writer);
			}

			// Token: 0x060029FF RID: 10751 RVA: 0x00143E9C File Offset: 0x00142A9C
			public static XmlQueryType Create(BinaryReader reader)
			{
				if (reader.ReadBoolean())
				{
					return XmlQueryTypeFactory.NodeSDod;
				}
				XmlQueryType prime = XmlQueryTypeFactory.Deserialize(reader);
				XmlQueryCardinality card = new XmlQueryCardinality(reader);
				return XmlQueryTypeFactory.SequenceType.Create(prime, card);
			}

			// Token: 0x17000C43 RID: 3139
			// (get) Token: 0x06002A00 RID: 10752 RVA: 0x00143ECD File Offset: 0x00142ACD
			public override XmlTypeCode TypeCode
			{
				get
				{
					return this._prime.TypeCode;
				}
			}

			// Token: 0x17000C44 RID: 3140
			// (get) Token: 0x06002A01 RID: 10753 RVA: 0x00143EDA File Offset: 0x00142ADA
			public override XmlQualifiedNameTest NameTest
			{
				get
				{
					return this._prime.NameTest;
				}
			}

			// Token: 0x17000C45 RID: 3141
			// (get) Token: 0x06002A02 RID: 10754 RVA: 0x00143EE7 File Offset: 0x00142AE7
			public override XmlSchemaType SchemaType
			{
				get
				{
					return this._prime.SchemaType;
				}
			}

			// Token: 0x17000C46 RID: 3142
			// (get) Token: 0x06002A03 RID: 10755 RVA: 0x00143EF4 File Offset: 0x00142AF4
			public override bool IsNillable
			{
				get
				{
					return this._prime.IsNillable;
				}
			}

			// Token: 0x17000C47 RID: 3143
			// (get) Token: 0x06002A04 RID: 10756 RVA: 0x00143F01 File Offset: 0x00142B01
			public override XmlNodeKindFlags NodeKinds
			{
				get
				{
					return this._prime.NodeKinds;
				}
			}

			// Token: 0x17000C48 RID: 3144
			// (get) Token: 0x06002A05 RID: 10757 RVA: 0x00143F0E File Offset: 0x00142B0E
			public override bool IsStrict
			{
				get
				{
					return this._prime.IsStrict;
				}
			}

			// Token: 0x17000C49 RID: 3145
			// (get) Token: 0x06002A06 RID: 10758 RVA: 0x00143F1B File Offset: 0x00142B1B
			public override bool IsNotRtf
			{
				get
				{
					return this._prime.IsNotRtf;
				}
			}

			// Token: 0x17000C4A RID: 3146
			// (get) Token: 0x06002A07 RID: 10759 RVA: 0x00143F28 File Offset: 0x00142B28
			public override bool IsDod
			{
				get
				{
					return this == XmlQueryTypeFactory.NodeSDod;
				}
			}

			// Token: 0x17000C4B RID: 3147
			// (get) Token: 0x06002A08 RID: 10760 RVA: 0x00143F32 File Offset: 0x00142B32
			public override XmlQueryCardinality Cardinality
			{
				get
				{
					return this._card;
				}
			}

			// Token: 0x17000C4C RID: 3148
			// (get) Token: 0x06002A09 RID: 10761 RVA: 0x00143F3A File Offset: 0x00142B3A
			public override XmlQueryType Prime
			{
				get
				{
					return this._prime;
				}
			}

			// Token: 0x17000C4D RID: 3149
			// (get) Token: 0x06002A0A RID: 10762 RVA: 0x00143F42 File Offset: 0x00142B42
			public override int Count
			{
				get
				{
					return this._prime.Count;
				}
			}

			// Token: 0x17000C4E RID: 3150
			public override XmlQueryType this[int index]
			{
				get
				{
					return this._prime[index];
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x0400171C RID: 5916
			public static readonly XmlQueryType Zero = new XmlQueryTypeFactory.SequenceType(XmlQueryTypeFactory.ChoiceType.None, XmlQueryCardinality.Zero);

			// Token: 0x0400171D RID: 5917
			private readonly XmlQueryType _prime;

			// Token: 0x0400171E RID: 5918
			private readonly XmlQueryCardinality _card;
		}
	}
}
