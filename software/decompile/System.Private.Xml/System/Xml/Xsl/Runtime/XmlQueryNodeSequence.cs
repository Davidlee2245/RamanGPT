using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000516 RID: 1302
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XmlQueryNodeSequence : XmlQuerySequence<XPathNavigator>, IList<XPathItem>, ICollection<XPathItem>, IEnumerable<XPathItem>, IEnumerable
	{
		// Token: 0x06003387 RID: 13191 RVA: 0x001739AE File Offset: 0x001725AE
		public static XmlQueryNodeSequence CreateOrReuse(XmlQueryNodeSequence seq)
		{
			if (seq != null)
			{
				seq.Clear();
				return seq;
			}
			return new XmlQueryNodeSequence();
		}

		// Token: 0x06003388 RID: 13192 RVA: 0x001739C0 File Offset: 0x001725C0
		public static XmlQueryNodeSequence CreateOrReuse(XmlQueryNodeSequence seq, XPathNavigator navigator)
		{
			if (seq != null)
			{
				seq.Clear();
				seq.Add(navigator);
				return seq;
			}
			return new XmlQueryNodeSequence(navigator);
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x001739DA File Offset: 0x001725DA
		public XmlQueryNodeSequence()
		{
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x001739E2 File Offset: 0x001725E2
		public XmlQueryNodeSequence(int capacity) : base(capacity)
		{
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x001739EC File Offset: 0x001725EC
		public XmlQueryNodeSequence(IList<XPathNavigator> list) : base(list.Count)
		{
			for (int i = 0; i < list.Count; i++)
			{
				this.AddClone(list[i]);
			}
		}

		// Token: 0x0600338C RID: 13196 RVA: 0x00173A23 File Offset: 0x00172623
		public XmlQueryNodeSequence(XPathNavigator[] array, int size) : base(array, size)
		{
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x00173A2D File Offset: 0x0017262D
		public XmlQueryNodeSequence(XPathNavigator navigator) : base(1)
		{
			this.AddClone(navigator);
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x0600338E RID: 13198 RVA: 0x00173A3D File Offset: 0x0017263D
		// (set) Token: 0x0600338F RID: 13199 RVA: 0x00173A56 File Offset: 0x00172656
		public bool IsDocOrderDistinct
		{
			get
			{
				return this._docOrderDistinct == this || base.Count <= 1;
			}
			set
			{
				this._docOrderDistinct = (value ? this : null);
			}
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x00173A68 File Offset: 0x00172668
		public XmlQueryNodeSequence DocOrderDistinct(IComparer<XPathNavigator> comparer)
		{
			if (this._docOrderDistinct != null)
			{
				return this._docOrderDistinct;
			}
			if (base.Count <= 1)
			{
				return this;
			}
			XPathNavigator[] array = new XPathNavigator[base.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = base[i];
			}
			Array.Sort<XPathNavigator>(array, 0, base.Count, comparer);
			int num = 0;
			for (int i = 1; i < array.Length; i++)
			{
				if (!array[num].IsSamePosition(array[i]))
				{
					num++;
					if (num != i)
					{
						array[num] = array[i];
					}
				}
			}
			this._docOrderDistinct = new XmlQueryNodeSequence(array, num + 1);
			this._docOrderDistinct._docOrderDistinct = this._docOrderDistinct;
			return this._docOrderDistinct;
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x00173B12 File Offset: 0x00172712
		public void AddClone(XPathNavigator navigator)
		{
			base.Add(navigator.Clone());
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x00173B20 File Offset: 0x00172720
		protected override void OnItemsChanged()
		{
			this._docOrderDistinct = null;
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x00173B29 File Offset: 0x00172729
		IEnumerator<XPathItem> IEnumerable<XPathItem>.GetEnumerator()
		{
			return new IListEnumerator<XPathItem>(this);
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06003394 RID: 13204 RVA: 0x0007108E File Offset: 0x0006FC8E
		bool ICollection<XPathItem>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x0007F49A File Offset: 0x0007E09A
		void ICollection<XPathItem>.Add(XPathItem value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003396 RID: 13206 RVA: 0x0007F49A File Offset: 0x0007E09A
		void ICollection<XPathItem>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x00173B36 File Offset: 0x00172736
		bool ICollection<XPathItem>.Contains(XPathItem value)
		{
			return base.IndexOf((XPathNavigator)value) != -1;
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x00173B4C File Offset: 0x0017274C
		void ICollection<XPathItem>.CopyTo(XPathItem[] array, int index)
		{
			for (int i = 0; i < base.Count; i++)
			{
				array[index + i] = base[i];
			}
		}

		// Token: 0x06003399 RID: 13209 RVA: 0x0007F49A File Offset: 0x0007E09A
		bool ICollection<XPathItem>.Remove(XPathItem value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000DBE RID: 3518
		XPathItem IList<XPathItem>.this[int index]
		{
			get
			{
				if (index >= base.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return base[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x00173B93 File Offset: 0x00172793
		int IList<XPathItem>.IndexOf(XPathItem value)
		{
			return base.IndexOf((XPathNavigator)value);
		}

		// Token: 0x0600339D RID: 13213 RVA: 0x0007F49A File Offset: 0x0007E09A
		void IList<XPathItem>.Insert(int index, XPathItem value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x0007F49A File Offset: 0x0007E09A
		void IList<XPathItem>.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04001CFA RID: 7418
		public new static readonly XmlQueryNodeSequence Empty = new XmlQueryNodeSequence();

		// Token: 0x04001CFB RID: 7419
		private XmlQueryNodeSequence _docOrderDistinct;
	}
}
