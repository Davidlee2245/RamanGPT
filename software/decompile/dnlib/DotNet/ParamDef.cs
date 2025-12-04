using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Threading;

namespace dnlib.DotNet
{
	// Token: 0x020000FE RID: 254
	[DebuggerDisplay("{Sequence} {Name}")]
	public abstract class ParamDef : IHasConstant, ICodedToken, IMDTokenProvider, IHasCustomAttribute, IFullName, IHasFieldMarshal, IHasCustomDebugInformation
	{
		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x00021C53 File Offset: 0x0001FE53
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.Param, this.rid);
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x00021C61 File Offset: 0x0001FE61
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x00021C69 File Offset: 0x0001FE69
		public uint Rid
		{
			get
			{
				return this.rid;
			}
			set
			{
				this.rid = value;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x00021C72 File Offset: 0x0001FE72
		public int HasConstantTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x00021C75 File Offset: 0x0001FE75
		public int HasCustomAttributeTag
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00021C78 File Offset: 0x0001FE78
		public int HasFieldMarshalTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x00021C7B File Offset: 0x0001FE7B
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x00021C83 File Offset: 0x0001FE83
		public MethodDef DeclaringMethod
		{
			get
			{
				return this.declaringMethod;
			}
			internal set
			{
				this.declaringMethod = value;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x00021C8C File Offset: 0x0001FE8C
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x00021C95 File Offset: 0x0001FE95
		public ParamAttributes Attributes
		{
			get
			{
				return (ParamAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x00021C9E File Offset: 0x0001FE9E
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x00021CA6 File Offset: 0x0001FEA6
		public ushort Sequence
		{
			get
			{
				return this.sequence;
			}
			set
			{
				this.sequence = value;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00021CAF File Offset: 0x0001FEAF
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00021CB7 File Offset: 0x0001FEB7
		public UTF8String Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00021CC0 File Offset: 0x0001FEC0
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x00021CD8 File Offset: 0x0001FED8
		public MarshalType MarshalType
		{
			get
			{
				if (!this.marshalType_isInitialized)
				{
					this.InitializeMarshalType();
				}
				return this.marshalType;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.marshalType = value;
					this.marshalType_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x00021D1C File Offset: 0x0001FF1C
		private void InitializeMarshalType()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.marshalType_isInitialized)
				{
					this.marshalType = this.GetMarshalType_NoLock();
					this.marshalType_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x00021D70 File Offset: 0x0001FF70
		protected virtual MarshalType GetMarshalType_NoLock()
		{
			return null;
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00021D73 File Offset: 0x0001FF73
		protected void ResetMarshalType()
		{
			this.marshalType_isInitialized = false;
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x00021D7C File Offset: 0x0001FF7C
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x00021D94 File Offset: 0x0001FF94
		public Constant Constant
		{
			get
			{
				if (!this.constant_isInitialized)
				{
					this.InitializeConstant();
				}
				return this.constant;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.constant = value;
					this.constant_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x00021DD8 File Offset: 0x0001FFD8
		private void InitializeConstant()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.constant_isInitialized)
				{
					this.constant = this.GetConstant_NoLock();
					this.constant_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00021E2C File Offset: 0x0002002C
		protected virtual Constant GetConstant_NoLock()
		{
			return null;
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00021E2F File Offset: 0x0002002F
		protected void ResetConstant()
		{
			this.constant_isInitialized = false;
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00021E38 File Offset: 0x00020038
		public CustomAttributeCollection CustomAttributes
		{
			get
			{
				if (this.customAttributes == null)
				{
					this.InitializeCustomAttributes();
				}
				return this.customAttributes;
			}
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00021E4E File Offset: 0x0002004E
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x00021E62 File Offset: 0x00020062
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x00021E72 File Offset: 0x00020072
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x00021E75 File Offset: 0x00020075
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x00021E85 File Offset: 0x00020085
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				if (this.customDebugInfos == null)
				{
					this.InitializeCustomDebugInfos();
				}
				return this.customDebugInfos;
			}
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00021E9B File Offset: 0x0002009B
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x00021EAF File Offset: 0x000200AF
		public bool HasConstant
		{
			get
			{
				return this.Constant != null;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x00021EC0 File Offset: 0x000200C0
		public ElementType ElementType
		{
			get
			{
				Constant constant = this.Constant;
				if (constant != null)
				{
					return constant.Type;
				}
				return ElementType.End;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000D5D RID: 3421 RVA: 0x00021EDF File Offset: 0x000200DF
		public bool HasMarshalType
		{
			get
			{
				return this.MarshalType != null;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x00021EF0 File Offset: 0x000200F0
		public string FullName
		{
			get
			{
				UTF8String utf8String = this.name;
				if (UTF8String.IsNullOrEmpty(utf8String))
				{
					return string.Format("A_{0}", this.sequence);
				}
				return utf8String.String;
			}
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00021F28 File Offset: 0x00020128
		private void ModifyAttributes(bool set, ParamAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x00021F4B File Offset: 0x0002014B
		// (set) Token: 0x06000D61 RID: 3425 RVA: 0x00021F59 File Offset: 0x00020159
		public bool IsIn
		{
			get
			{
				return ((ushort)this.attributes & 1) > 0;
			}
			set
			{
				this.ModifyAttributes(value, ParamAttributes.In);
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x00021F63 File Offset: 0x00020163
		// (set) Token: 0x06000D63 RID: 3427 RVA: 0x00021F71 File Offset: 0x00020171
		public bool IsOut
		{
			get
			{
				return ((ushort)this.attributes & 2) > 0;
			}
			set
			{
				this.ModifyAttributes(value, ParamAttributes.Out);
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x00021F7B File Offset: 0x0002017B
		// (set) Token: 0x06000D65 RID: 3429 RVA: 0x00021F89 File Offset: 0x00020189
		public bool IsLcid
		{
			get
			{
				return ((ushort)this.attributes & 4) > 0;
			}
			set
			{
				this.ModifyAttributes(value, ParamAttributes.Lcid);
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x00021F93 File Offset: 0x00020193
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x00021FA1 File Offset: 0x000201A1
		public bool IsRetval
		{
			get
			{
				return ((ushort)this.attributes & 8) > 0;
			}
			set
			{
				this.ModifyAttributes(value, ParamAttributes.Retval);
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x00021FAB File Offset: 0x000201AB
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x00021FBA File Offset: 0x000201BA
		public bool IsOptional
		{
			get
			{
				return ((ushort)this.attributes & 16) > 0;
			}
			set
			{
				this.ModifyAttributes(value, ParamAttributes.Optional);
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x00021FC5 File Offset: 0x000201C5
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x00021FD7 File Offset: 0x000201D7
		public bool HasDefault
		{
			get
			{
				return ((ushort)this.attributes & 4096) > 0;
			}
			set
			{
				this.ModifyAttributes(value, ParamAttributes.HasDefault);
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x00021FE5 File Offset: 0x000201E5
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x00021FF7 File Offset: 0x000201F7
		public bool HasFieldMarshal
		{
			get
			{
				return ((ushort)this.attributes & 8192) > 0;
			}
			set
			{
				this.ModifyAttributes(value, ParamAttributes.HasFieldMarshal);
			}
		}

		// Token: 0x04000413 RID: 1043
		protected uint rid;

		// Token: 0x04000414 RID: 1044
		private readonly Lock theLock = Lock.Create();

		// Token: 0x04000415 RID: 1045
		protected MethodDef declaringMethod;

		// Token: 0x04000416 RID: 1046
		protected int attributes;

		// Token: 0x04000417 RID: 1047
		protected ushort sequence;

		// Token: 0x04000418 RID: 1048
		protected UTF8String name;

		// Token: 0x04000419 RID: 1049
		protected MarshalType marshalType;

		// Token: 0x0400041A RID: 1050
		protected bool marshalType_isInitialized;

		// Token: 0x0400041B RID: 1051
		protected Constant constant;

		// Token: 0x0400041C RID: 1052
		protected bool constant_isInitialized;

		// Token: 0x0400041D RID: 1053
		protected CustomAttributeCollection customAttributes;

		// Token: 0x0400041E RID: 1054
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
