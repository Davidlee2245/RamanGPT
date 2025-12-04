using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x020005B6 RID: 1462
	internal abstract class AccessorMapping : Mapping
	{
		// Token: 0x06003C4C RID: 15436 RVA: 0x00197786 File Offset: 0x00196386
		internal AccessorMapping()
		{
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x00197CB4 File Offset: 0x001968B4
		protected AccessorMapping(AccessorMapping mapping) : base(mapping)
		{
			this._typeDesc = mapping._typeDesc;
			this._attribute = mapping._attribute;
			this._elements = mapping._elements;
			this._sortedElements = mapping._sortedElements;
			this._text = mapping._text;
			this._choiceIdentifier = mapping._choiceIdentifier;
			this._xmlns = mapping._xmlns;
			this._ignore = mapping._ignore;
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06003C4E RID: 15438 RVA: 0x00197D28 File Offset: 0x00196928
		internal bool IsAttribute
		{
			get
			{
				return this._attribute != null;
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06003C4F RID: 15439 RVA: 0x00197D33 File Offset: 0x00196933
		internal bool IsText
		{
			get
			{
				return this._text != null && (this._elements == null || this._elements.Length == 0);
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06003C50 RID: 15440 RVA: 0x00197D53 File Offset: 0x00196953
		internal bool IsParticle
		{
			get
			{
				return this._elements != null && this._elements.Length != 0;
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06003C51 RID: 15441 RVA: 0x00197D69 File Offset: 0x00196969
		// (set) Token: 0x06003C52 RID: 15442 RVA: 0x00197D71 File Offset: 0x00196971
		internal TypeDesc TypeDesc
		{
			get
			{
				return this._typeDesc;
			}
			set
			{
				this._typeDesc = value;
			}
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x06003C53 RID: 15443 RVA: 0x00197D7A File Offset: 0x0019697A
		// (set) Token: 0x06003C54 RID: 15444 RVA: 0x00197D82 File Offset: 0x00196982
		internal AttributeAccessor Attribute
		{
			get
			{
				return this._attribute;
			}
			set
			{
				this._attribute = value;
			}
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06003C55 RID: 15445 RVA: 0x00197D8B File Offset: 0x0019698B
		// (set) Token: 0x06003C56 RID: 15446 RVA: 0x00197D93 File Offset: 0x00196993
		internal ElementAccessor[] Elements
		{
			get
			{
				return this._elements;
			}
			set
			{
				this._elements = value;
				this._sortedElements = null;
			}
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x00197DA3 File Offset: 0x001969A3
		internal static void SortMostToLeastDerived(ElementAccessor[] elements)
		{
			Array.Sort(elements, new AccessorMapping.AccessorComparer());
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06003C58 RID: 15448 RVA: 0x00197DB0 File Offset: 0x001969B0
		internal ElementAccessor[] ElementsSortedByDerivation
		{
			get
			{
				if (this._sortedElements != null)
				{
					return this._sortedElements;
				}
				if (this._elements == null)
				{
					return null;
				}
				this._sortedElements = new ElementAccessor[this._elements.Length];
				Array.Copy(this._elements, this._sortedElements, this._elements.Length);
				AccessorMapping.SortMostToLeastDerived(this._sortedElements);
				return this._sortedElements;
			}
		}

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06003C59 RID: 15449 RVA: 0x00197E13 File Offset: 0x00196A13
		// (set) Token: 0x06003C5A RID: 15450 RVA: 0x00197E1B File Offset: 0x00196A1B
		internal TextAccessor Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06003C5B RID: 15451 RVA: 0x00197E24 File Offset: 0x00196A24
		// (set) Token: 0x06003C5C RID: 15452 RVA: 0x00197E2C File Offset: 0x00196A2C
		internal ChoiceIdentifierAccessor ChoiceIdentifier
		{
			get
			{
				return this._choiceIdentifier;
			}
			set
			{
				this._choiceIdentifier = value;
			}
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06003C5D RID: 15453 RVA: 0x00197E35 File Offset: 0x00196A35
		// (set) Token: 0x06003C5E RID: 15454 RVA: 0x00197E3D File Offset: 0x00196A3D
		internal XmlnsAccessor Xmlns
		{
			get
			{
				return this._xmlns;
			}
			set
			{
				this._xmlns = value;
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06003C5F RID: 15455 RVA: 0x00197E46 File Offset: 0x00196A46
		// (set) Token: 0x06003C60 RID: 15456 RVA: 0x00197E4E File Offset: 0x00196A4E
		internal bool Ignore
		{
			get
			{
				return this._ignore;
			}
			set
			{
				this._ignore = value;
			}
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06003C61 RID: 15457 RVA: 0x00197E57 File Offset: 0x00196A57
		internal Accessor Accessor
		{
			get
			{
				if (this._xmlns != null)
				{
					return this._xmlns;
				}
				if (this._attribute != null)
				{
					return this._attribute;
				}
				if (this._elements != null && this._elements.Length != 0)
				{
					return this._elements[0];
				}
				return this._text;
			}
		}

		// Token: 0x06003C62 RID: 15458 RVA: 0x00197E98 File Offset: 0x00196A98
		internal static bool ElementsMatch(ElementAccessor[] a, ElementAccessor[] b)
		{
			if (a == null)
			{
				return b == null;
			}
			if (b == null)
			{
				return false;
			}
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i].Name != b[i].Name || a[i].Namespace != b[i].Namespace || a[i].Form != b[i].Form || a[i].IsNullable != b[i].IsNullable)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003C63 RID: 15459 RVA: 0x00197F24 File Offset: 0x00196B24
		internal bool Match(AccessorMapping mapping)
		{
			if (this.Elements != null && this.Elements.Length != 0)
			{
				if (!AccessorMapping.ElementsMatch(this.Elements, mapping.Elements))
				{
					return false;
				}
				if (this.Text == null)
				{
					return mapping.Text == null;
				}
			}
			if (this.Attribute != null)
			{
				return mapping.Attribute != null && (this.Attribute.Name == mapping.Attribute.Name && this.Attribute.Namespace == mapping.Attribute.Namespace) && this.Attribute.Form == mapping.Attribute.Form;
			}
			if (this.Text != null)
			{
				return mapping.Text != null;
			}
			return mapping.Accessor == null;
		}

		// Token: 0x0400212D RID: 8493
		private TypeDesc _typeDesc;

		// Token: 0x0400212E RID: 8494
		private AttributeAccessor _attribute;

		// Token: 0x0400212F RID: 8495
		private ElementAccessor[] _elements;

		// Token: 0x04002130 RID: 8496
		private ElementAccessor[] _sortedElements;

		// Token: 0x04002131 RID: 8497
		private TextAccessor _text;

		// Token: 0x04002132 RID: 8498
		private ChoiceIdentifierAccessor _choiceIdentifier;

		// Token: 0x04002133 RID: 8499
		private XmlnsAccessor _xmlns;

		// Token: 0x04002134 RID: 8500
		private bool _ignore;

		// Token: 0x020005B7 RID: 1463
		internal class AccessorComparer : IComparer
		{
			// Token: 0x06003C64 RID: 15460 RVA: 0x00197FEC File Offset: 0x00196BEC
			public int Compare(object o1, object o2)
			{
				if (o1 == o2)
				{
					return 0;
				}
				Accessor accessor = (Accessor)o1;
				Accessor accessor2 = (Accessor)o2;
				int weight = accessor.Mapping.TypeDesc.Weight;
				int weight2 = accessor2.Mapping.TypeDesc.Weight;
				if (weight == weight2)
				{
					return 0;
				}
				if (weight < weight2)
				{
					return 1;
				}
				return -1;
			}
		}
	}
}
