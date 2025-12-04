using System;

namespace dnlib.DotNet
{
	// Token: 0x0200005A RID: 90
	public sealed class FieldSig : CallingConventionSig
	{
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000B733 File Offset: 0x00009933
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x0000B73B File Offset: 0x0000993B
		public TypeSig Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000B744 File Offset: 0x00009944
		public FieldSig()
		{
			this.callingConvention = CallingConvention.Field;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000B753 File Offset: 0x00009953
		public FieldSig(TypeSig type)
		{
			this.callingConvention = CallingConvention.Field;
			this.type = type;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000B769 File Offset: 0x00009969
		internal FieldSig(CallingConvention callingConvention, TypeSig type)
		{
			this.callingConvention = callingConvention;
			this.type = type;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000B77F File Offset: 0x0000997F
		public FieldSig Clone()
		{
			return new FieldSig(this.callingConvention, this.type);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000B792 File Offset: 0x00009992
		public override string ToString()
		{
			return FullNameFactory.FullName(this.type, false, null, null, null, null);
		}

		// Token: 0x040001B0 RID: 432
		private TypeSig type;
	}
}
