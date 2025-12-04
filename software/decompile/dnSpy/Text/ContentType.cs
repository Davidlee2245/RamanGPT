using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x02000032 RID: 50
	internal sealed class ContentType : IContentType
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000D15A File Offset: 0x0000B35A
		public IEnumerable<IContentType> BaseTypes
		{
			get
			{
				foreach (IContentType bt in this.baseTypes)
				{
					yield return bt;
				}
				IContentType[] array = null;
				yield break;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000D16A File Offset: 0x0000B36A
		public string TypeName { get; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000D172 File Offset: 0x0000B372
		public string DisplayName
		{
			get
			{
				return this.TypeName;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000193 RID: 403 RVA: 0x0000D17A File Offset: 0x0000B37A
		public string MimeType { get; }

		// Token: 0x06000194 RID: 404 RVA: 0x0000D182 File Offset: 0x0000B382
		public ContentType(string typeName, string mimeType, IEnumerable<IContentType> baseTypes)
		{
			this.TypeName = typeName;
			this.MimeType = mimeType;
			this.baseTypes = baseTypes.ToArray<IContentType>();
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000D1A4 File Offset: 0x0000B3A4
		public bool IsOfType(string type)
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(this.TypeName, type))
			{
				return true;
			}
			IContentType[] array = this.baseTypes;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].IsOfType(type))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000D1E9 File Offset: 0x0000B3E9
		public override string ToString()
		{
			return this.DisplayName;
		}

		// Token: 0x0400007F RID: 127
		private readonly IContentType[] baseTypes;
	}
}
