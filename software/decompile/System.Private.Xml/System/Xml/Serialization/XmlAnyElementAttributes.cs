using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200060D RID: 1549
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlAnyElementAttributes : CollectionBase
	{
		// Token: 0x17000F98 RID: 3992
		public XmlAnyElementAttribute this[int index]
		{
			get
			{
				return (XmlAnyElementAttribute)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003EC0 RID: 16064 RVA: 0x001272E3 File Offset: 0x00125EE3
		public int Add(XmlAnyElementAttribute attribute)
		{
			return base.List.Add(attribute);
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x001272F1 File Offset: 0x00125EF1
		public void Insert(int index, XmlAnyElementAttribute attribute)
		{
			base.List.Insert(index, attribute);
		}

		// Token: 0x06003EC2 RID: 16066 RVA: 0x00127300 File Offset: 0x00125F00
		public int IndexOf(XmlAnyElementAttribute attribute)
		{
			return base.List.IndexOf(attribute);
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x0012730E File Offset: 0x00125F0E
		public bool Contains(XmlAnyElementAttribute attribute)
		{
			return base.List.Contains(attribute);
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x0012731C File Offset: 0x00125F1C
		public void Remove(XmlAnyElementAttribute attribute)
		{
			base.List.Remove(attribute);
		}

		// Token: 0x06003EC5 RID: 16069 RVA: 0x0012732A File Offset: 0x00125F2A
		[NullableContext(1)]
		public void CopyTo(XmlAnyElementAttribute[] array, int index)
		{
			base.List.CopyTo(array, index);
		}
	}
}
