using System;

namespace dnlib.DotNet
{
	// Token: 0x02000059 RID: 89
	public abstract class CallingConventionSig : IContainsGenericParameter
	{
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000B564 File Offset: 0x00009764
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0000B56C File Offset: 0x0000976C
		public byte[] ExtraData
		{
			get
			{
				return this.extraData;
			}
			set
			{
				this.extraData = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000B575 File Offset: 0x00009775
		public bool IsDefault
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.Default;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000B583 File Offset: 0x00009783
		public bool IsC
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.C;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000B591 File Offset: 0x00009791
		public bool IsStdCall
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.StdCall;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000B59F File Offset: 0x0000979F
		public bool IsThisCall
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.ThisCall;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000B5AD File Offset: 0x000097AD
		public bool IsFastCall
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.FastCall;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000B5BB File Offset: 0x000097BB
		public bool IsVarArg
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.VarArg;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0000B5C9 File Offset: 0x000097C9
		public bool IsField
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.Field;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0000B5D7 File Offset: 0x000097D7
		public bool IsLocalSig
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.LocalSig;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000B5E5 File Offset: 0x000097E5
		public bool IsProperty
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.Property;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000B5F3 File Offset: 0x000097F3
		public bool IsUnmanaged
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.Unmanaged;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0000B602 File Offset: 0x00009802
		public bool IsGenericInst
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.GenericInst;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000B611 File Offset: 0x00009811
		public bool IsNativeVarArg
		{
			get
			{
				return (this.callingConvention & CallingConvention.Mask) == CallingConvention.NativeVarArg;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000B620 File Offset: 0x00009820
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x0000B62E File Offset: 0x0000982E
		public bool Generic
		{
			get
			{
				return (this.callingConvention & CallingConvention.Generic) > CallingConvention.Default;
			}
			set
			{
				if (value)
				{
					this.callingConvention |= CallingConvention.Generic;
					return;
				}
				this.callingConvention &= ~CallingConvention.Generic;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000B655 File Offset: 0x00009855
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x0000B663 File Offset: 0x00009863
		public bool HasThis
		{
			get
			{
				return (this.callingConvention & CallingConvention.HasThis) > CallingConvention.Default;
			}
			set
			{
				if (value)
				{
					this.callingConvention |= CallingConvention.HasThis;
					return;
				}
				this.callingConvention &= ~CallingConvention.HasThis;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0000B68A File Offset: 0x0000988A
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x0000B698 File Offset: 0x00009898
		public bool ExplicitThis
		{
			get
			{
				return (this.callingConvention & CallingConvention.ExplicitThis) > CallingConvention.Default;
			}
			set
			{
				if (value)
				{
					this.callingConvention |= CallingConvention.ExplicitThis;
					return;
				}
				this.callingConvention &= ~CallingConvention.ExplicitThis;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000B6BF File Offset: 0x000098BF
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x0000B6D0 File Offset: 0x000098D0
		public bool ReservedByCLR
		{
			get
			{
				return (this.callingConvention & CallingConvention.ReservedByCLR) > CallingConvention.Default;
			}
			set
			{
				if (value)
				{
					this.callingConvention |= CallingConvention.ReservedByCLR;
					return;
				}
				this.callingConvention &= ~CallingConvention.ReservedByCLR;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000B6F7 File Offset: 0x000098F7
		public bool ImplicitThis
		{
			get
			{
				return this.HasThis && !this.ExplicitThis;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0000B70C File Offset: 0x0000990C
		public bool ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000B714 File Offset: 0x00009914
		protected CallingConventionSig()
		{
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000B71C File Offset: 0x0000991C
		protected CallingConventionSig(CallingConvention callingConvention)
		{
			this.callingConvention = callingConvention;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000B72B File Offset: 0x0000992B
		public CallingConvention GetCallingConvention()
		{
			return this.callingConvention;
		}

		// Token: 0x040001AE RID: 430
		protected CallingConvention callingConvention;

		// Token: 0x040001AF RID: 431
		private byte[] extraData;
	}
}
