using System;
using System.Collections;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200040B RID: 1035
	internal class CompilerErrorCollection : CollectionBase
	{
		// Token: 0x06002A8E RID: 10894 RVA: 0x001272E3 File Offset: 0x00125EE3
		public int Add(CompilerError value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x00147EC4 File Offset: 0x00146AC4
		public void AddRange(CompilerError[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x0012732A File Offset: 0x00125F2A
		public void CopyTo(CompilerError[] array, int index)
		{
			base.List.CopyTo(array, index);
		}
	}
}
