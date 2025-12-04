using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x02000120 RID: 288
	public sealed class SignatureEqualityComparer : IEqualityComparer<CallingConventionSig>, IEqualityComparer<MethodBaseSig>, IEqualityComparer<MethodSig>, IEqualityComparer<PropertySig>, IEqualityComparer<FieldSig>, IEqualityComparer<LocalSig>, IEqualityComparer<GenericInstMethodSig>
	{
		// Token: 0x06000EA2 RID: 3746 RVA: 0x000248BB File Offset: 0x00022ABB
		public SignatureEqualityComparer(SigComparerOptions options)
		{
			this.options = options;
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x000248CC File Offset: 0x00022ACC
		public bool Equals(CallingConventionSig x, CallingConventionSig y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x000248F0 File Offset: 0x00022AF0
		public int GetHashCode(CallingConventionSig obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00024914 File Offset: 0x00022B14
		public bool Equals(MethodBaseSig x, MethodBaseSig y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x00024938 File Offset: 0x00022B38
		public int GetHashCode(MethodBaseSig obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x0002495C File Offset: 0x00022B5C
		public bool Equals(MethodSig x, MethodSig y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00024980 File Offset: 0x00022B80
		public int GetHashCode(MethodSig obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x000249A4 File Offset: 0x00022BA4
		public bool Equals(PropertySig x, PropertySig y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x000249C8 File Offset: 0x00022BC8
		public int GetHashCode(PropertySig obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x000249EC File Offset: 0x00022BEC
		public bool Equals(FieldSig x, FieldSig y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x00024A10 File Offset: 0x00022C10
		public int GetHashCode(FieldSig obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00024A34 File Offset: 0x00022C34
		public bool Equals(LocalSig x, LocalSig y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x00024A58 File Offset: 0x00022C58
		public int GetHashCode(LocalSig obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00024A7C File Offset: 0x00022C7C
		public bool Equals(GenericInstMethodSig x, GenericInstMethodSig y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00024AA0 File Offset: 0x00022CA0
		public int GetHashCode(GenericInstMethodSig obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x040004B2 RID: 1202
		private readonly SigComparerOptions options;

		// Token: 0x040004B3 RID: 1203
		public static readonly SignatureEqualityComparer Instance = new SignatureEqualityComparer((SigComparerOptions)0U);

		// Token: 0x040004B4 RID: 1204
		public static readonly SignatureEqualityComparer CaseInsensitive = new SignatureEqualityComparer(SigComparerOptions.CaseInsensitiveAll);
	}
}
