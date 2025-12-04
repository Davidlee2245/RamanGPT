using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Schema
{
	// Token: 0x02000393 RID: 915
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaObjectCollection : CollectionBase
	{
		// Token: 0x060024C5 RID: 9413 RVA: 0x00127298 File Offset: 0x00125E98
		public XmlSchemaObjectCollection()
		{
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x001272A0 File Offset: 0x00125EA0
		[NullableContext(2)]
		public XmlSchemaObjectCollection(XmlSchemaObject parent)
		{
			this._parent = parent;
		}

		// Token: 0x17000B55 RID: 2901
		public virtual XmlSchemaObject this[int index]
		{
			get
			{
				return (XmlSchemaObject)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x001272D1 File Offset: 0x00125ED1
		public new XmlSchemaObjectEnumerator GetEnumerator()
		{
			return new XmlSchemaObjectEnumerator(base.InnerList.GetEnumerator());
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x001272E3 File Offset: 0x00125EE3
		public int Add(XmlSchemaObject item)
		{
			return base.List.Add(item);
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x001272F1 File Offset: 0x00125EF1
		public void Insert(int index, XmlSchemaObject item)
		{
			base.List.Insert(index, item);
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x00127300 File Offset: 0x00125F00
		public int IndexOf(XmlSchemaObject item)
		{
			return base.List.IndexOf(item);
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x0012730E File Offset: 0x00125F0E
		public bool Contains(XmlSchemaObject item)
		{
			return base.List.Contains(item);
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x0012731C File Offset: 0x00125F1C
		public void Remove(XmlSchemaObject item)
		{
			base.List.Remove(item);
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x0012732A File Offset: 0x00125F2A
		public void CopyTo(XmlSchemaObject[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060024D0 RID: 9424 RVA: 0x00127339 File Offset: 0x00125F39
		[NullableContext(2)]
		protected override void OnInsert(int index, object item)
		{
			if (this._parent != null)
			{
				this._parent.OnAdd(this, item);
			}
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x00127350 File Offset: 0x00125F50
		[NullableContext(2)]
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			if (this._parent != null)
			{
				this._parent.OnRemove(this, oldValue);
				this._parent.OnAdd(this, newValue);
			}
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x00127374 File Offset: 0x00125F74
		protected override void OnClear()
		{
			if (this._parent != null)
			{
				this._parent.OnClear(this);
			}
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x0012738A File Offset: 0x00125F8A
		[NullableContext(2)]
		protected override void OnRemove(int index, object item)
		{
			if (this._parent != null)
			{
				this._parent.OnRemove(this, item);
			}
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x001273A4 File Offset: 0x00125FA4
		internal XmlSchemaObjectCollection Clone()
		{
			return new XmlSchemaObjectCollection
			{
				this
			};
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x001273BF File Offset: 0x00125FBF
		private void Add(XmlSchemaObjectCollection collToAdd)
		{
			base.InnerList.InsertRange(0, collToAdd);
		}

		// Token: 0x0400141B RID: 5147
		private readonly XmlSchemaObject _parent;
	}
}
