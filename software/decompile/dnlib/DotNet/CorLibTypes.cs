using System;

namespace dnlib.DotNet
{
	// Token: 0x02000066 RID: 102
	public sealed class CorLibTypes : ICorLibTypes
	{
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0000C346 File Offset: 0x0000A546
		public CorLibTypeSig Void
		{
			get
			{
				return this.typeVoid;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x0000C34E File Offset: 0x0000A54E
		public CorLibTypeSig Boolean
		{
			get
			{
				return this.typeBoolean;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x0000C356 File Offset: 0x0000A556
		public CorLibTypeSig Char
		{
			get
			{
				return this.typeChar;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0000C35E File Offset: 0x0000A55E
		public CorLibTypeSig SByte
		{
			get
			{
				return this.typeSByte;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0000C366 File Offset: 0x0000A566
		public CorLibTypeSig Byte
		{
			get
			{
				return this.typeByte;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0000C36E File Offset: 0x0000A56E
		public CorLibTypeSig Int16
		{
			get
			{
				return this.typeInt16;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0000C376 File Offset: 0x0000A576
		public CorLibTypeSig UInt16
		{
			get
			{
				return this.typeUInt16;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0000C37E File Offset: 0x0000A57E
		public CorLibTypeSig Int32
		{
			get
			{
				return this.typeInt32;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0000C386 File Offset: 0x0000A586
		public CorLibTypeSig UInt32
		{
			get
			{
				return this.typeUInt32;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0000C38E File Offset: 0x0000A58E
		public CorLibTypeSig Int64
		{
			get
			{
				return this.typeInt64;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0000C396 File Offset: 0x0000A596
		public CorLibTypeSig UInt64
		{
			get
			{
				return this.typeUInt64;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0000C39E File Offset: 0x0000A59E
		public CorLibTypeSig Single
		{
			get
			{
				return this.typeSingle;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0000C3A6 File Offset: 0x0000A5A6
		public CorLibTypeSig Double
		{
			get
			{
				return this.typeDouble;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0000C3AE File Offset: 0x0000A5AE
		public CorLibTypeSig String
		{
			get
			{
				return this.typeString;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0000C3B6 File Offset: 0x0000A5B6
		public CorLibTypeSig TypedReference
		{
			get
			{
				return this.typeTypedReference;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0000C3BE File Offset: 0x0000A5BE
		public CorLibTypeSig IntPtr
		{
			get
			{
				return this.typeIntPtr;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x0000C3C6 File Offset: 0x0000A5C6
		public CorLibTypeSig UIntPtr
		{
			get
			{
				return this.typeUIntPtr;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0000C3CE File Offset: 0x0000A5CE
		public CorLibTypeSig Object
		{
			get
			{
				return this.typeObject;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x0000C3D6 File Offset: 0x0000A5D6
		public AssemblyRef AssemblyRef
		{
			get
			{
				return this.corLibAssemblyRef;
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0000C3DE File Offset: 0x0000A5DE
		public CorLibTypes(ModuleDef module) : this(module, null)
		{
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0000C3E8 File Offset: 0x0000A5E8
		public CorLibTypes(ModuleDef module, AssemblyRef corLibAssemblyRef)
		{
			this.module = module;
			this.corLibAssemblyRef = (corLibAssemblyRef ?? this.CreateCorLibAssemblyRef());
			this.Initialize();
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0000C40E File Offset: 0x0000A60E
		private AssemblyRef CreateCorLibAssemblyRef()
		{
			return this.module.UpdateRowId<AssemblyRefUser>(AssemblyRefUser.CreateMscorlibReferenceCLR20());
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0000C420 File Offset: 0x0000A620
		private void Initialize()
		{
			bool isCorLib = this.module.Assembly.IsCorLib();
			this.typeVoid = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "Void"), ElementType.Void);
			this.typeBoolean = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "Boolean"), ElementType.Boolean);
			this.typeChar = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "Char"), ElementType.Char);
			this.typeSByte = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "SByte"), ElementType.I1);
			this.typeByte = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "Byte"), ElementType.U1);
			this.typeInt16 = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "Int16"), ElementType.I2);
			this.typeUInt16 = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "UInt16"), ElementType.U2);
			this.typeInt32 = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "Int32"), ElementType.I4);
			this.typeUInt32 = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "UInt32"), ElementType.U4);
			this.typeInt64 = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "Int64"), ElementType.I8);
			this.typeUInt64 = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "UInt64"), ElementType.U8);
			this.typeSingle = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "Single"), ElementType.R4);
			this.typeDouble = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "Double"), ElementType.R8);
			this.typeString = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "String"), ElementType.String);
			this.typeTypedReference = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "TypedReference"), ElementType.TypedByRef);
			this.typeIntPtr = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "IntPtr"), ElementType.I);
			this.typeUIntPtr = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "UIntPtr"), ElementType.U);
			this.typeObject = new CorLibTypeSig(this.CreateCorLibTypeRef(isCorLib, "Object"), ElementType.Object);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0000C5F8 File Offset: 0x0000A7F8
		private ITypeDefOrRef CreateCorLibTypeRef(bool isCorLib, string name)
		{
			TypeRefUser typeRefUser = new TypeRefUser(this.module, "System", name, this.corLibAssemblyRef);
			if (isCorLib)
			{
				TypeDef typeDef = this.module.Find(typeRefUser);
				if (typeDef != null)
				{
					return typeDef;
				}
			}
			return this.module.UpdateRowId<TypeRefUser>(typeRefUser);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0000C648 File Offset: 0x0000A848
		public TypeRef GetTypeRef(string @namespace, string name)
		{
			return this.module.UpdateRowId<TypeRefUser>(new TypeRefUser(this.module, @namespace, name, this.corLibAssemblyRef));
		}

		// Token: 0x040001C0 RID: 448
		private readonly ModuleDef module;

		// Token: 0x040001C1 RID: 449
		private CorLibTypeSig typeVoid;

		// Token: 0x040001C2 RID: 450
		private CorLibTypeSig typeBoolean;

		// Token: 0x040001C3 RID: 451
		private CorLibTypeSig typeChar;

		// Token: 0x040001C4 RID: 452
		private CorLibTypeSig typeSByte;

		// Token: 0x040001C5 RID: 453
		private CorLibTypeSig typeByte;

		// Token: 0x040001C6 RID: 454
		private CorLibTypeSig typeInt16;

		// Token: 0x040001C7 RID: 455
		private CorLibTypeSig typeUInt16;

		// Token: 0x040001C8 RID: 456
		private CorLibTypeSig typeInt32;

		// Token: 0x040001C9 RID: 457
		private CorLibTypeSig typeUInt32;

		// Token: 0x040001CA RID: 458
		private CorLibTypeSig typeInt64;

		// Token: 0x040001CB RID: 459
		private CorLibTypeSig typeUInt64;

		// Token: 0x040001CC RID: 460
		private CorLibTypeSig typeSingle;

		// Token: 0x040001CD RID: 461
		private CorLibTypeSig typeDouble;

		// Token: 0x040001CE RID: 462
		private CorLibTypeSig typeString;

		// Token: 0x040001CF RID: 463
		private CorLibTypeSig typeTypedReference;

		// Token: 0x040001D0 RID: 464
		private CorLibTypeSig typeIntPtr;

		// Token: 0x040001D1 RID: 465
		private CorLibTypeSig typeUIntPtr;

		// Token: 0x040001D2 RID: 466
		private CorLibTypeSig typeObject;

		// Token: 0x040001D3 RID: 467
		private readonly AssemblyRef corLibAssemblyRef;
	}
}
