using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000610 RID: 1552
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlArrayItemAttributes : CollectionBase
	{
		// Token: 0x17000FA6 RID: 4006
		public XmlArrayItemAttribute this[int index]
		{
			get
			{
				return (XmlArrayItemAttribute)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x001272E3 File Offset: 0x00125EE3
		public int Add(XmlArrayItemAttribute attribute)
		{
			return base.List.Add(attribute);
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x001272F1 File Offset: 0x00125EF1
		public void Insert(int index, XmlArrayItemAttribute attribute)
		{
			base.List.Insert(index, attribute);
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x00127300 File Offset: 0x00125F00
		public int IndexOf(XmlArrayItemAttribute attribute)
		{
			return base.List.IndexOf(attribute);
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x0012730E File Offset: 0x00125F0E
		public bool Contains(XmlArrayItemAttribute attribute)
		{
			return base.List.Contains(attribute);
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x0012731C File Offset: 0x00125F1C
		public void Remove(XmlArrayItemAttribute attribute)
		{
			base.List.Remove(attribute);
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x0012732A File Offset: 0x00125F2A
		[NullableContext(1)]
		public void CopyTo(XmlArrayItemAttribute[] array, int index)
		{
			base.List.CopyTo(array, index);
		}
	}
}
