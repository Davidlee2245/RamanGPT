using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001AE RID: 430
	internal sealed class ClassificationType : IClassificationType
	{
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000E84 RID: 3716 RVA: 0x0004155F File Offset: 0x0003F75F
		public IEnumerable<IClassificationType> BaseTypes
		{
			get
			{
				foreach (IClassificationType bt in this.baseTypes)
				{
					yield return bt;
				}
				IClassificationType[] array = null;
				yield break;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x0004156F File Offset: 0x0003F76F
		public string Classification { get; }

		// Token: 0x06000E86 RID: 3718 RVA: 0x00041577 File Offset: 0x0003F777
		public ClassificationType(string type, IEnumerable<IClassificationType> baseTypes)
		{
			this.Classification = type;
			this.baseTypes = baseTypes.ToArray<IClassificationType>();
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x00041594 File Offset: 0x0003F794
		public bool IsOfType(string type)
		{
			if (this.Classification == type)
			{
				return true;
			}
			IClassificationType[] array = this.baseTypes;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].IsOfType(type))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x000415D4 File Offset: 0x0003F7D4
		public override string ToString()
		{
			return this.Classification;
		}

		// Token: 0x04000518 RID: 1304
		private readonly IClassificationType[] baseTypes;
	}
}
