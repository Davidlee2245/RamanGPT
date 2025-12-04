using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005B2 RID: 1458
	internal class ArrayMapping : TypeMapping
	{
		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06003C1D RID: 15389 RVA: 0x0019766F File Offset: 0x0019626F
		// (set) Token: 0x06003C1E RID: 15390 RVA: 0x00197677 File Offset: 0x00196277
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

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06003C1F RID: 15391 RVA: 0x00197688 File Offset: 0x00196288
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

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06003C20 RID: 15392 RVA: 0x001976EB File Offset: 0x001962EB
		// (set) Token: 0x06003C21 RID: 15393 RVA: 0x001976F3 File Offset: 0x001962F3
		internal ArrayMapping Next
		{
			get
			{
				return this._next;
			}
			set
			{
				this._next = value;
			}
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06003C22 RID: 15394 RVA: 0x001976FC File Offset: 0x001962FC
		// (set) Token: 0x06003C23 RID: 15395 RVA: 0x00197704 File Offset: 0x00196304
		internal StructMapping TopLevelMapping
		{
			get
			{
				return this._topLevelMapping;
			}
			set
			{
				this._topLevelMapping = value;
			}
		}

		// Token: 0x04002119 RID: 8473
		private ElementAccessor[] _elements;

		// Token: 0x0400211A RID: 8474
		private ElementAccessor[] _sortedElements;

		// Token: 0x0400211B RID: 8475
		private ArrayMapping _next;

		// Token: 0x0400211C RID: 8476
		private StructMapping _topLevelMapping;
	}
}
