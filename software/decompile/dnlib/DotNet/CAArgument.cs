using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200006E RID: 110
	public struct CAArgument : ICloneable
	{
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0000CDE5 File Offset: 0x0000AFE5
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0000CDED File Offset: 0x0000AFED
		public TypeSig Type
		{
			readonly get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0000CDF6 File Offset: 0x0000AFF6
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0000CDFE File Offset: 0x0000AFFE
		public object Value
		{
			readonly get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0000CE07 File Offset: 0x0000B007
		public CAArgument(TypeSig type)
		{
			this.type = type;
			this.value = null;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0000CE17 File Offset: 0x0000B017
		public CAArgument(TypeSig type, object value)
		{
			this.type = type;
			this.value = value;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0000CE27 File Offset: 0x0000B027
		readonly object ICloneable.Clone()
		{
			return this.Clone();
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0000CE34 File Offset: 0x0000B034
		public readonly CAArgument Clone()
		{
			object obj = this.value;
			if (obj is CAArgument)
			{
				obj = ((CAArgument)obj).Clone();
			}
			else
			{
				IList<CAArgument> list = obj as IList<CAArgument>;
				if (list != null)
				{
					List<CAArgument> list2 = new List<CAArgument>(list.Count);
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						list2.Add(list[i].Clone());
					}
					obj = list2;
				}
			}
			return new CAArgument(this.type, obj);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0000CEBA File Offset: 0x0000B0BA
		public override readonly string ToString()
		{
			return string.Format("{0} ({1})", this.value ?? "null", this.type);
		}

		// Token: 0x040001E0 RID: 480
		private TypeSig type;

		// Token: 0x040001E1 RID: 481
		private object value;
	}
}
