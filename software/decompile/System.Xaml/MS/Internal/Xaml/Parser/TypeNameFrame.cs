using System;
using System.Collections.Generic;
using System.Xaml.Schema;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000C1 RID: 193
	internal class TypeNameFrame
	{
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x0003720A File Offset: 0x0003600A
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x00037212 File Offset: 0x00036012
		public string Namespace { get; set; }

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x0003721B File Offset: 0x0003601B
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x00037223 File Offset: 0x00036023
		public string Name { get; set; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x0003722C File Offset: 0x0003602C
		public List<XamlTypeName> TypeArgs
		{
			get
			{
				return this._typeArgs;
			}
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00037234 File Offset: 0x00036034
		public void AllocateTypeArgs()
		{
			this._typeArgs = new List<XamlTypeName>();
		}

		// Token: 0x040003F4 RID: 1012
		private List<XamlTypeName> _typeArgs;
	}
}
