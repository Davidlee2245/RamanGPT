using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000618 RID: 1560
	[Nullable(0)]
	[NullableContext(2)]
	public class XmlElementAttributes : CollectionBase
	{
		// Token: 0x17000FC9 RID: 4041
		public XmlElementAttribute this[int index]
		{
			get
			{
				return (XmlElementAttribute)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003F5A RID: 16218 RVA: 0x001272E3 File Offset: 0x00125EE3
		public int Add(XmlElementAttribute attribute)
		{
			return base.List.Add(attribute);
		}

		// Token: 0x06003F5B RID: 16219 RVA: 0x001272F1 File Offset: 0x00125EF1
		public void Insert(int index, XmlElementAttribute attribute)
		{
			base.List.Insert(index, attribute);
		}

		// Token: 0x06003F5C RID: 16220 RVA: 0x00127300 File Offset: 0x00125F00
		public int IndexOf(XmlElementAttribute attribute)
		{
			return base.List.IndexOf(attribute);
		}

		// Token: 0x06003F5D RID: 16221 RVA: 0x0012730E File Offset: 0x00125F0E
		public bool Contains(XmlElementAttribute attribute)
		{
			return base.List.Contains(attribute);
		}

		// Token: 0x06003F5E RID: 16222 RVA: 0x0012731C File Offset: 0x00125F1C
		public void Remove(XmlElementAttribute attribute)
		{
			base.List.Remove(attribute);
		}

		// Token: 0x06003F5F RID: 16223 RVA: 0x0012732A File Offset: 0x00125F2A
		[NullableContext(1)]
		public void CopyTo(XmlElementAttribute[] array, int index)
		{
			base.List.CopyTo(array, index);
		}
	}
}
