using System;

namespace dnlib.DotNet
{
	// Token: 0x020000D7 RID: 215
	public sealed class SafeArrayMarshalType : MarshalType
	{
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x000185B7 File Offset: 0x000167B7
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x000185BF File Offset: 0x000167BF
		public VariantType VariantType
		{
			get
			{
				return this.vt;
			}
			set
			{
				this.vt = value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x000185C8 File Offset: 0x000167C8
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x000185D0 File Offset: 0x000167D0
		public ITypeDefOrRef UserDefinedSubType
		{
			get
			{
				return this.userDefinedSubType;
			}
			set
			{
				this.userDefinedSubType = value;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x000185D9 File Offset: 0x000167D9
		public bool IsVariantTypeValid
		{
			get
			{
				return this.vt != (VariantType)4294967295U;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x000185E7 File Offset: 0x000167E7
		public bool IsUserDefinedSubTypeValid
		{
			get
			{
				return this.userDefinedSubType != null;
			}
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x000185F5 File Offset: 0x000167F5
		public SafeArrayMarshalType() : this((VariantType)4294967295U, null)
		{
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x000185FF File Offset: 0x000167FF
		public SafeArrayMarshalType(VariantType vt) : this(vt, null)
		{
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00018609 File Offset: 0x00016809
		public SafeArrayMarshalType(ITypeDefOrRef userDefinedSubType) : this((VariantType)4294967295U, userDefinedSubType)
		{
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00018613 File Offset: 0x00016813
		public SafeArrayMarshalType(VariantType vt, ITypeDefOrRef userDefinedSubType) : base(NativeType.SafeArray)
		{
			this.vt = vt;
			this.userDefinedSubType = userDefinedSubType;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0001862C File Offset: 0x0001682C
		public override string ToString()
		{
			ITypeDefOrRef typeDefOrRef = this.userDefinedSubType;
			if (typeDefOrRef != null)
			{
				return string.Format("{0} ({1}, {2})", this.nativeType, this.vt, typeDefOrRef);
			}
			return string.Format("{0} ({1})", this.nativeType, this.vt);
		}

		// Token: 0x040002DD RID: 733
		private VariantType vt;

		// Token: 0x040002DE RID: 734
		private ITypeDefOrRef userDefinedSubType;
	}
}
