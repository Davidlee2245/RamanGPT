using System;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002AC RID: 684
	public sealed class TablesStream : DotNetStream
	{
		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x0005FE5C File Offset: 0x0005E05C
		// (set) Token: 0x06001F45 RID: 8005 RVA: 0x0005FE64 File Offset: 0x0005E064
		public MDTable ModuleTable { get; private set; }

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06001F46 RID: 8006 RVA: 0x0005FE6D File Offset: 0x0005E06D
		// (set) Token: 0x06001F47 RID: 8007 RVA: 0x0005FE75 File Offset: 0x0005E075
		public MDTable TypeRefTable { get; private set; }

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06001F48 RID: 8008 RVA: 0x0005FE7E File Offset: 0x0005E07E
		// (set) Token: 0x06001F49 RID: 8009 RVA: 0x0005FE86 File Offset: 0x0005E086
		public MDTable TypeDefTable { get; private set; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06001F4A RID: 8010 RVA: 0x0005FE8F File Offset: 0x0005E08F
		// (set) Token: 0x06001F4B RID: 8011 RVA: 0x0005FE97 File Offset: 0x0005E097
		public MDTable FieldPtrTable { get; private set; }

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06001F4C RID: 8012 RVA: 0x0005FEA0 File Offset: 0x0005E0A0
		// (set) Token: 0x06001F4D RID: 8013 RVA: 0x0005FEA8 File Offset: 0x0005E0A8
		public MDTable FieldTable { get; private set; }

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06001F4E RID: 8014 RVA: 0x0005FEB1 File Offset: 0x0005E0B1
		// (set) Token: 0x06001F4F RID: 8015 RVA: 0x0005FEB9 File Offset: 0x0005E0B9
		public MDTable MethodPtrTable { get; private set; }

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06001F50 RID: 8016 RVA: 0x0005FEC2 File Offset: 0x0005E0C2
		// (set) Token: 0x06001F51 RID: 8017 RVA: 0x0005FECA File Offset: 0x0005E0CA
		public MDTable MethodTable { get; private set; }

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x0005FED3 File Offset: 0x0005E0D3
		// (set) Token: 0x06001F53 RID: 8019 RVA: 0x0005FEDB File Offset: 0x0005E0DB
		public MDTable ParamPtrTable { get; private set; }

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06001F54 RID: 8020 RVA: 0x0005FEE4 File Offset: 0x0005E0E4
		// (set) Token: 0x06001F55 RID: 8021 RVA: 0x0005FEEC File Offset: 0x0005E0EC
		public MDTable ParamTable { get; private set; }

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06001F56 RID: 8022 RVA: 0x0005FEF5 File Offset: 0x0005E0F5
		// (set) Token: 0x06001F57 RID: 8023 RVA: 0x0005FEFD File Offset: 0x0005E0FD
		public MDTable InterfaceImplTable { get; private set; }

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x0005FF06 File Offset: 0x0005E106
		// (set) Token: 0x06001F59 RID: 8025 RVA: 0x0005FF0E File Offset: 0x0005E10E
		public MDTable MemberRefTable { get; private set; }

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06001F5A RID: 8026 RVA: 0x0005FF17 File Offset: 0x0005E117
		// (set) Token: 0x06001F5B RID: 8027 RVA: 0x0005FF1F File Offset: 0x0005E11F
		public MDTable ConstantTable { get; private set; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x0005FF28 File Offset: 0x0005E128
		// (set) Token: 0x06001F5D RID: 8029 RVA: 0x0005FF30 File Offset: 0x0005E130
		public MDTable CustomAttributeTable { get; private set; }

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06001F5E RID: 8030 RVA: 0x0005FF39 File Offset: 0x0005E139
		// (set) Token: 0x06001F5F RID: 8031 RVA: 0x0005FF41 File Offset: 0x0005E141
		public MDTable FieldMarshalTable { get; private set; }

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06001F60 RID: 8032 RVA: 0x0005FF4A File Offset: 0x0005E14A
		// (set) Token: 0x06001F61 RID: 8033 RVA: 0x0005FF52 File Offset: 0x0005E152
		public MDTable DeclSecurityTable { get; private set; }

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06001F62 RID: 8034 RVA: 0x0005FF5B File Offset: 0x0005E15B
		// (set) Token: 0x06001F63 RID: 8035 RVA: 0x0005FF63 File Offset: 0x0005E163
		public MDTable ClassLayoutTable { get; private set; }

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x0005FF6C File Offset: 0x0005E16C
		// (set) Token: 0x06001F65 RID: 8037 RVA: 0x0005FF74 File Offset: 0x0005E174
		public MDTable FieldLayoutTable { get; private set; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06001F66 RID: 8038 RVA: 0x0005FF7D File Offset: 0x0005E17D
		// (set) Token: 0x06001F67 RID: 8039 RVA: 0x0005FF85 File Offset: 0x0005E185
		public MDTable StandAloneSigTable { get; private set; }

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x0005FF8E File Offset: 0x0005E18E
		// (set) Token: 0x06001F69 RID: 8041 RVA: 0x0005FF96 File Offset: 0x0005E196
		public MDTable EventMapTable { get; private set; }

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06001F6A RID: 8042 RVA: 0x0005FF9F File Offset: 0x0005E19F
		// (set) Token: 0x06001F6B RID: 8043 RVA: 0x0005FFA7 File Offset: 0x0005E1A7
		public MDTable EventPtrTable { get; private set; }

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x0005FFB0 File Offset: 0x0005E1B0
		// (set) Token: 0x06001F6D RID: 8045 RVA: 0x0005FFB8 File Offset: 0x0005E1B8
		public MDTable EventTable { get; private set; }

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x0005FFC1 File Offset: 0x0005E1C1
		// (set) Token: 0x06001F6F RID: 8047 RVA: 0x0005FFC9 File Offset: 0x0005E1C9
		public MDTable PropertyMapTable { get; private set; }

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x0005FFD2 File Offset: 0x0005E1D2
		// (set) Token: 0x06001F71 RID: 8049 RVA: 0x0005FFDA File Offset: 0x0005E1DA
		public MDTable PropertyPtrTable { get; private set; }

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x0005FFE3 File Offset: 0x0005E1E3
		// (set) Token: 0x06001F73 RID: 8051 RVA: 0x0005FFEB File Offset: 0x0005E1EB
		public MDTable PropertyTable { get; private set; }

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06001F74 RID: 8052 RVA: 0x0005FFF4 File Offset: 0x0005E1F4
		// (set) Token: 0x06001F75 RID: 8053 RVA: 0x0005FFFC File Offset: 0x0005E1FC
		public MDTable MethodSemanticsTable { get; private set; }

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06001F76 RID: 8054 RVA: 0x00060005 File Offset: 0x0005E205
		// (set) Token: 0x06001F77 RID: 8055 RVA: 0x0006000D File Offset: 0x0005E20D
		public MDTable MethodImplTable { get; private set; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x00060016 File Offset: 0x0005E216
		// (set) Token: 0x06001F79 RID: 8057 RVA: 0x0006001E File Offset: 0x0005E21E
		public MDTable ModuleRefTable { get; private set; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06001F7A RID: 8058 RVA: 0x00060027 File Offset: 0x0005E227
		// (set) Token: 0x06001F7B RID: 8059 RVA: 0x0006002F File Offset: 0x0005E22F
		public MDTable TypeSpecTable { get; private set; }

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06001F7C RID: 8060 RVA: 0x00060038 File Offset: 0x0005E238
		// (set) Token: 0x06001F7D RID: 8061 RVA: 0x00060040 File Offset: 0x0005E240
		public MDTable ImplMapTable { get; private set; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06001F7E RID: 8062 RVA: 0x00060049 File Offset: 0x0005E249
		// (set) Token: 0x06001F7F RID: 8063 RVA: 0x00060051 File Offset: 0x0005E251
		public MDTable FieldRVATable { get; private set; }

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06001F80 RID: 8064 RVA: 0x0006005A File Offset: 0x0005E25A
		// (set) Token: 0x06001F81 RID: 8065 RVA: 0x00060062 File Offset: 0x0005E262
		public MDTable ENCLogTable { get; private set; }

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06001F82 RID: 8066 RVA: 0x0006006B File Offset: 0x0005E26B
		// (set) Token: 0x06001F83 RID: 8067 RVA: 0x00060073 File Offset: 0x0005E273
		public MDTable ENCMapTable { get; private set; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06001F84 RID: 8068 RVA: 0x0006007C File Offset: 0x0005E27C
		// (set) Token: 0x06001F85 RID: 8069 RVA: 0x00060084 File Offset: 0x0005E284
		public MDTable AssemblyTable { get; private set; }

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06001F86 RID: 8070 RVA: 0x0006008D File Offset: 0x0005E28D
		// (set) Token: 0x06001F87 RID: 8071 RVA: 0x00060095 File Offset: 0x0005E295
		public MDTable AssemblyProcessorTable { get; private set; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06001F88 RID: 8072 RVA: 0x0006009E File Offset: 0x0005E29E
		// (set) Token: 0x06001F89 RID: 8073 RVA: 0x000600A6 File Offset: 0x0005E2A6
		public MDTable AssemblyOSTable { get; private set; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001F8A RID: 8074 RVA: 0x000600AF File Offset: 0x0005E2AF
		// (set) Token: 0x06001F8B RID: 8075 RVA: 0x000600B7 File Offset: 0x0005E2B7
		public MDTable AssemblyRefTable { get; private set; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06001F8C RID: 8076 RVA: 0x000600C0 File Offset: 0x0005E2C0
		// (set) Token: 0x06001F8D RID: 8077 RVA: 0x000600C8 File Offset: 0x0005E2C8
		public MDTable AssemblyRefProcessorTable { get; private set; }

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06001F8E RID: 8078 RVA: 0x000600D1 File Offset: 0x0005E2D1
		// (set) Token: 0x06001F8F RID: 8079 RVA: 0x000600D9 File Offset: 0x0005E2D9
		public MDTable AssemblyRefOSTable { get; private set; }

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001F90 RID: 8080 RVA: 0x000600E2 File Offset: 0x0005E2E2
		// (set) Token: 0x06001F91 RID: 8081 RVA: 0x000600EA File Offset: 0x0005E2EA
		public MDTable FileTable { get; private set; }

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06001F92 RID: 8082 RVA: 0x000600F3 File Offset: 0x0005E2F3
		// (set) Token: 0x06001F93 RID: 8083 RVA: 0x000600FB File Offset: 0x0005E2FB
		public MDTable ExportedTypeTable { get; private set; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06001F94 RID: 8084 RVA: 0x00060104 File Offset: 0x0005E304
		// (set) Token: 0x06001F95 RID: 8085 RVA: 0x0006010C File Offset: 0x0005E30C
		public MDTable ManifestResourceTable { get; private set; }

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06001F96 RID: 8086 RVA: 0x00060115 File Offset: 0x0005E315
		// (set) Token: 0x06001F97 RID: 8087 RVA: 0x0006011D File Offset: 0x0005E31D
		public MDTable NestedClassTable { get; private set; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06001F98 RID: 8088 RVA: 0x00060126 File Offset: 0x0005E326
		// (set) Token: 0x06001F99 RID: 8089 RVA: 0x0006012E File Offset: 0x0005E32E
		public MDTable GenericParamTable { get; private set; }

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06001F9A RID: 8090 RVA: 0x00060137 File Offset: 0x0005E337
		// (set) Token: 0x06001F9B RID: 8091 RVA: 0x0006013F File Offset: 0x0005E33F
		public MDTable MethodSpecTable { get; private set; }

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06001F9C RID: 8092 RVA: 0x00060148 File Offset: 0x0005E348
		// (set) Token: 0x06001F9D RID: 8093 RVA: 0x00060150 File Offset: 0x0005E350
		public MDTable GenericParamConstraintTable { get; private set; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001F9E RID: 8094 RVA: 0x00060159 File Offset: 0x0005E359
		// (set) Token: 0x06001F9F RID: 8095 RVA: 0x00060161 File Offset: 0x0005E361
		public MDTable DocumentTable { get; private set; }

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06001FA0 RID: 8096 RVA: 0x0006016A File Offset: 0x0005E36A
		// (set) Token: 0x06001FA1 RID: 8097 RVA: 0x00060172 File Offset: 0x0005E372
		public MDTable MethodDebugInformationTable { get; private set; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06001FA2 RID: 8098 RVA: 0x0006017B File Offset: 0x0005E37B
		// (set) Token: 0x06001FA3 RID: 8099 RVA: 0x00060183 File Offset: 0x0005E383
		public MDTable LocalScopeTable { get; private set; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06001FA4 RID: 8100 RVA: 0x0006018C File Offset: 0x0005E38C
		// (set) Token: 0x06001FA5 RID: 8101 RVA: 0x00060194 File Offset: 0x0005E394
		public MDTable LocalVariableTable { get; private set; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06001FA6 RID: 8102 RVA: 0x0006019D File Offset: 0x0005E39D
		// (set) Token: 0x06001FA7 RID: 8103 RVA: 0x000601A5 File Offset: 0x0005E3A5
		public MDTable LocalConstantTable { get; private set; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06001FA8 RID: 8104 RVA: 0x000601AE File Offset: 0x0005E3AE
		// (set) Token: 0x06001FA9 RID: 8105 RVA: 0x000601B6 File Offset: 0x0005E3B6
		public MDTable ImportScopeTable { get; private set; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06001FAA RID: 8106 RVA: 0x000601BF File Offset: 0x0005E3BF
		// (set) Token: 0x06001FAB RID: 8107 RVA: 0x000601C7 File Offset: 0x0005E3C7
		public MDTable StateMachineMethodTable { get; private set; }

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06001FAC RID: 8108 RVA: 0x000601D0 File Offset: 0x0005E3D0
		// (set) Token: 0x06001FAD RID: 8109 RVA: 0x000601D8 File Offset: 0x0005E3D8
		public MDTable CustomDebugInformationTable { get; private set; }

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06001FAE RID: 8110 RVA: 0x000601E1 File Offset: 0x0005E3E1
		// (set) Token: 0x06001FAF RID: 8111 RVA: 0x000601E9 File Offset: 0x0005E3E9
		public IColumnReader ColumnReader
		{
			get
			{
				return this.columnReader;
			}
			set
			{
				this.columnReader = value;
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x000601F2 File Offset: 0x0005E3F2
		// (set) Token: 0x06001FB1 RID: 8113 RVA: 0x000601FA File Offset: 0x0005E3FA
		public IRowReader<RawMethodRow> MethodRowReader
		{
			get
			{
				return this.methodRowReader;
			}
			set
			{
				this.methodRowReader = value;
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06001FB2 RID: 8114 RVA: 0x00060203 File Offset: 0x0005E403
		public uint Reserved1
		{
			get
			{
				return this.reserved1;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x0006020B File Offset: 0x0005E40B
		public ushort Version
		{
			get
			{
				return (ushort)((int)this.majorVersion << 8 | (int)this.minorVersion);
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06001FB4 RID: 8116 RVA: 0x0006021D File Offset: 0x0005E41D
		public MDStreamFlags Flags
		{
			get
			{
				return this.flags;
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06001FB5 RID: 8117 RVA: 0x00060225 File Offset: 0x0005E425
		public byte Log2Rid
		{
			get
			{
				return this.log2Rid;
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06001FB6 RID: 8118 RVA: 0x0006022D File Offset: 0x0005E42D
		public ulong ValidMask
		{
			get
			{
				return this.validMask;
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06001FB7 RID: 8119 RVA: 0x00060235 File Offset: 0x0005E435
		public ulong SortedMask
		{
			get
			{
				return this.sortedMask;
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06001FB8 RID: 8120 RVA: 0x0006023D File Offset: 0x0005E43D
		public uint ExtraData
		{
			get
			{
				return this.extraData;
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06001FB9 RID: 8121 RVA: 0x00060245 File Offset: 0x0005E445
		public MDTable[] MDTables
		{
			get
			{
				return this.mdTables;
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06001FBA RID: 8122 RVA: 0x0006024D File Offset: 0x0005E44D
		public bool HasBigStrings
		{
			get
			{
				return (this.flags & MDStreamFlags.BigStrings) > (MDStreamFlags)0;
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06001FBB RID: 8123 RVA: 0x0006025A File Offset: 0x0005E45A
		public bool HasBigGUID
		{
			get
			{
				return (this.flags & MDStreamFlags.BigGUID) > (MDStreamFlags)0;
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06001FBC RID: 8124 RVA: 0x00060267 File Offset: 0x0005E467
		public bool HasBigBlob
		{
			get
			{
				return (this.flags & MDStreamFlags.BigBlob) > (MDStreamFlags)0;
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06001FBD RID: 8125 RVA: 0x00060274 File Offset: 0x0005E474
		public bool HasPadding
		{
			get
			{
				return this.runtime == CLRRuntimeReaderKind.CLR && (this.flags & MDStreamFlags.Padding) > (MDStreamFlags)0;
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06001FBE RID: 8126 RVA: 0x0006028B File Offset: 0x0005E48B
		public bool HasDeltaOnly
		{
			get
			{
				return this.runtime == CLRRuntimeReaderKind.CLR && (this.flags & MDStreamFlags.DeltaOnly) > (MDStreamFlags)0;
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06001FBF RID: 8127 RVA: 0x000602A3 File Offset: 0x0005E4A3
		public bool HasExtraData
		{
			get
			{
				return this.runtime == CLRRuntimeReaderKind.CLR && (this.flags & MDStreamFlags.ExtraData) > (MDStreamFlags)0;
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06001FC0 RID: 8128 RVA: 0x000602BB File Offset: 0x0005E4BB
		public bool HasDelete
		{
			get
			{
				return this.runtime == CLRRuntimeReaderKind.CLR && (this.flags & MDStreamFlags.HasDelete) > (MDStreamFlags)0;
			}
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x000602D6 File Offset: 0x0005E4D6
		public TablesStream(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader) : this(mdReaderFactory, metadataBaseOffset, streamHeader, CLRRuntimeReaderKind.CLR)
		{
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x000602E2 File Offset: 0x0005E4E2
		public TablesStream(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader, CLRRuntimeReaderKind runtime) : base(mdReaderFactory, metadataBaseOffset, streamHeader)
		{
			this.runtime = runtime;
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x000602F8 File Offset: 0x0005E4F8
		public void Initialize(uint[] typeSystemTableRows)
		{
			if (this.initialized)
			{
				throw new Exception("Initialize() has already been called");
			}
			this.initialized = true;
			DataReader dataReader = this.dataReader;
			this.reserved1 = dataReader.ReadUInt32();
			this.majorVersion = dataReader.ReadByte();
			this.minorVersion = dataReader.ReadByte();
			this.flags = (MDStreamFlags)dataReader.ReadByte();
			this.log2Rid = dataReader.ReadByte();
			this.validMask = dataReader.ReadUInt64();
			this.sortedMask = dataReader.ReadUInt64();
			DotNetTableSizes dotNetTableSizes = new DotNetTableSizes();
			int num;
			TableInfo[] array = dotNetTableSizes.CreateTables(this.majorVersion, this.minorVersion, out num);
			if (typeSystemTableRows != null)
			{
				num = 56;
			}
			this.mdTables = new MDTable[array.Length];
			ulong num2 = this.validMask;
			uint[] array2 = new uint[64];
			for (int i = 0; i < 64; i++)
			{
				uint num3 = ((num2 & 1UL) == 0UL) ? 0U : dataReader.ReadUInt32();
				num3 &= 16777215U;
				if (i >= num)
				{
					num3 = 0U;
				}
				array2[i] = num3;
				if (i < this.mdTables.Length)
				{
					this.mdTables[i] = new MDTable((Table)i, num3, array[i]);
				}
				num2 >>= 1;
			}
			if (this.HasExtraData)
			{
				this.extraData = dataReader.ReadUInt32();
			}
			uint[] array3 = array2;
			if (typeSystemTableRows != null)
			{
				array3 = new uint[array2.Length];
				for (int j = 0; j < 64; j++)
				{
					if (DotNetTableSizes.IsSystemTable((Table)j))
					{
						array3[j] = typeSystemTableRows[j];
					}
					else
					{
						array3[j] = array2[j];
					}
				}
			}
			dotNetTableSizes.InitializeSizes(this.HasBigStrings, this.HasBigGUID, this.HasBigBlob, array2, array3);
			this.mdTablesPos = dataReader.Position;
			this.InitializeMdTableReaders();
			this.InitializeTables();
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x000604B3 File Offset: 0x0005E6B3
		protected override void OnReaderRecreated()
		{
			this.InitializeMdTableReaders();
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x000604BC File Offset: 0x0005E6BC
		private void InitializeMdTableReaders()
		{
			DataReader dataReader = this.dataReader;
			dataReader.Position = this.mdTablesPos;
			uint num = dataReader.Position;
			foreach (MDTable mdtable in this.mdTables)
			{
				uint num2 = (uint)(mdtable.TableInfo.RowSize * (int)mdtable.Rows);
				if (num > dataReader.Length)
				{
					num = dataReader.Length;
				}
				if ((ulong)num + (ulong)num2 > (ulong)dataReader.Length)
				{
					num2 = dataReader.Length - num;
				}
				mdtable.DataReader = dataReader.Slice(num, num2);
				uint num3 = num + num2;
				if (num3 < num)
				{
					throw new BadImageFormatException("Too big MD table");
				}
				num = num3;
			}
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x00060568 File Offset: 0x0005E768
		private void InitializeTables()
		{
			this.ModuleTable = this.mdTables[0];
			this.TypeRefTable = this.mdTables[1];
			this.TypeDefTable = this.mdTables[2];
			this.FieldPtrTable = this.mdTables[3];
			this.FieldTable = this.mdTables[4];
			this.MethodPtrTable = this.mdTables[5];
			this.MethodTable = this.mdTables[6];
			this.ParamPtrTable = this.mdTables[7];
			this.ParamTable = this.mdTables[8];
			this.InterfaceImplTable = this.mdTables[9];
			this.MemberRefTable = this.mdTables[10];
			this.ConstantTable = this.mdTables[11];
			this.CustomAttributeTable = this.mdTables[12];
			this.FieldMarshalTable = this.mdTables[13];
			this.DeclSecurityTable = this.mdTables[14];
			this.ClassLayoutTable = this.mdTables[15];
			this.FieldLayoutTable = this.mdTables[16];
			this.StandAloneSigTable = this.mdTables[17];
			this.EventMapTable = this.mdTables[18];
			this.EventPtrTable = this.mdTables[19];
			this.EventTable = this.mdTables[20];
			this.PropertyMapTable = this.mdTables[21];
			this.PropertyPtrTable = this.mdTables[22];
			this.PropertyTable = this.mdTables[23];
			this.MethodSemanticsTable = this.mdTables[24];
			this.MethodImplTable = this.mdTables[25];
			this.ModuleRefTable = this.mdTables[26];
			this.TypeSpecTable = this.mdTables[27];
			this.ImplMapTable = this.mdTables[28];
			this.FieldRVATable = this.mdTables[29];
			this.ENCLogTable = this.mdTables[30];
			this.ENCMapTable = this.mdTables[31];
			this.AssemblyTable = this.mdTables[32];
			this.AssemblyProcessorTable = this.mdTables[33];
			this.AssemblyOSTable = this.mdTables[34];
			this.AssemblyRefTable = this.mdTables[35];
			this.AssemblyRefProcessorTable = this.mdTables[36];
			this.AssemblyRefOSTable = this.mdTables[37];
			this.FileTable = this.mdTables[38];
			this.ExportedTypeTable = this.mdTables[39];
			this.ManifestResourceTable = this.mdTables[40];
			this.NestedClassTable = this.mdTables[41];
			this.GenericParamTable = this.mdTables[42];
			this.MethodSpecTable = this.mdTables[43];
			this.GenericParamConstraintTable = this.mdTables[44];
			this.DocumentTable = this.mdTables[48];
			this.MethodDebugInformationTable = this.mdTables[49];
			this.LocalScopeTable = this.mdTables[50];
			this.LocalVariableTable = this.mdTables[51];
			this.LocalConstantTable = this.mdTables[52];
			this.ImportScopeTable = this.mdTables[53];
			this.StateMachineMethodTable = this.mdTables[54];
			this.CustomDebugInformationTable = this.mdTables[55];
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x00060888 File Offset: 0x0005EA88
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				MDTable[] array = this.mdTables;
				if (array != null)
				{
					foreach (MDTable mdtable in array)
					{
						if (mdtable != null)
						{
							mdtable.Dispose();
						}
					}
					this.mdTables = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x000608D0 File Offset: 0x0005EAD0
		public MDTable Get(Table table)
		{
			if ((int)table >= this.mdTables.Length)
			{
				return null;
			}
			return this.mdTables[(int)table];
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x000608F4 File Offset: 0x0005EAF4
		public bool HasTable(Table table)
		{
			return (int)table < this.mdTables.Length;
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x00060904 File Offset: 0x0005EB04
		public bool IsSorted(MDTable table)
		{
			int table2 = (int)table.Table;
			return table2 < 64 && (this.sortedMask & 1UL << table2) > 0UL;
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x00060934 File Offset: 0x0005EB34
		public bool TryReadModuleRow(uint rid, out RawModuleRow row)
		{
			MDTable moduleTable = this.ModuleTable;
			if (moduleTable.IsInvalidRID(rid))
			{
				row = default(RawModuleRow);
				return false;
			}
			DataReader dataReader = moduleTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)moduleTable.TableInfo.RowSize;
			row = new RawModuleRow(dataReader.Unsafe_ReadUInt16(), moduleTable.Column1.Unsafe_Read24(ref dataReader), moduleTable.Column2.Unsafe_Read24(ref dataReader), moduleTable.Column3.Unsafe_Read24(ref dataReader), moduleTable.Column4.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x000609C0 File Offset: 0x0005EBC0
		public bool TryReadTypeRefRow(uint rid, out RawTypeRefRow row)
		{
			MDTable typeRefTable = this.TypeRefTable;
			if (typeRefTable.IsInvalidRID(rid))
			{
				row = default(RawTypeRefRow);
				return false;
			}
			DataReader dataReader = typeRefTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)typeRefTable.TableInfo.RowSize;
			row = new RawTypeRefRow(typeRefTable.Column0.Unsafe_Read24(ref dataReader), typeRefTable.Column1.Unsafe_Read24(ref dataReader), typeRefTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x00060A38 File Offset: 0x0005EC38
		public bool TryReadTypeDefRow(uint rid, out RawTypeDefRow row)
		{
			MDTable typeDefTable = this.TypeDefTable;
			if (typeDefTable.IsInvalidRID(rid))
			{
				row = default(RawTypeDefRow);
				return false;
			}
			DataReader dataReader = typeDefTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)typeDefTable.TableInfo.RowSize;
			row = new RawTypeDefRow(dataReader.Unsafe_ReadUInt32(), typeDefTable.Column1.Unsafe_Read24(ref dataReader), typeDefTable.Column2.Unsafe_Read24(ref dataReader), typeDefTable.Column3.Unsafe_Read24(ref dataReader), typeDefTable.Column4.Unsafe_Read24(ref dataReader), typeDefTable.Column5.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FCE RID: 8142 RVA: 0x00060AD0 File Offset: 0x0005ECD0
		public bool TryReadFieldPtrRow(uint rid, out RawFieldPtrRow row)
		{
			MDTable fieldPtrTable = this.FieldPtrTable;
			if (fieldPtrTable.IsInvalidRID(rid))
			{
				row = default(RawFieldPtrRow);
				return false;
			}
			DataReader dataReader = fieldPtrTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)fieldPtrTable.TableInfo.RowSize;
			row = new RawFieldPtrRow(fieldPtrTable.Column0.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x00060B2C File Offset: 0x0005ED2C
		public bool TryReadFieldRow(uint rid, out RawFieldRow row)
		{
			MDTable fieldTable = this.FieldTable;
			if (fieldTable.IsInvalidRID(rid))
			{
				row = default(RawFieldRow);
				return false;
			}
			DataReader dataReader = fieldTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)fieldTable.TableInfo.RowSize;
			row = new RawFieldRow(dataReader.Unsafe_ReadUInt16(), fieldTable.Column1.Unsafe_Read24(ref dataReader), fieldTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x00060B9C File Offset: 0x0005ED9C
		public bool TryReadMethodPtrRow(uint rid, out RawMethodPtrRow row)
		{
			MDTable methodPtrTable = this.MethodPtrTable;
			if (methodPtrTable.IsInvalidRID(rid))
			{
				row = default(RawMethodPtrRow);
				return false;
			}
			DataReader dataReader = methodPtrTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)methodPtrTable.TableInfo.RowSize;
			row = new RawMethodPtrRow(methodPtrTable.Column0.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x00060BF8 File Offset: 0x0005EDF8
		public bool TryReadMethodRow(uint rid, out RawMethodRow row)
		{
			MDTable methodTable = this.MethodTable;
			if (methodTable.IsInvalidRID(rid))
			{
				row = default(RawMethodRow);
				return false;
			}
			IRowReader<RawMethodRow> rowReader = this.methodRowReader;
			if (rowReader != null && rowReader.TryReadRow(rid, out row))
			{
				return true;
			}
			DataReader dataReader = methodTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)methodTable.TableInfo.RowSize;
			row = new RawMethodRow(dataReader.Unsafe_ReadUInt32(), dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), methodTable.Column3.Unsafe_Read24(ref dataReader), methodTable.Column4.Unsafe_Read24(ref dataReader), methodTable.Column5.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x00060C9C File Offset: 0x0005EE9C
		public bool TryReadParamPtrRow(uint rid, out RawParamPtrRow row)
		{
			MDTable paramPtrTable = this.ParamPtrTable;
			if (paramPtrTable.IsInvalidRID(rid))
			{
				row = default(RawParamPtrRow);
				return false;
			}
			DataReader dataReader = paramPtrTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)paramPtrTable.TableInfo.RowSize;
			row = new RawParamPtrRow(paramPtrTable.Column0.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x00060CF8 File Offset: 0x0005EEF8
		public bool TryReadParamRow(uint rid, out RawParamRow row)
		{
			MDTable paramTable = this.ParamTable;
			if (paramTable.IsInvalidRID(rid))
			{
				row = default(RawParamRow);
				return false;
			}
			DataReader dataReader = paramTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)paramTable.TableInfo.RowSize;
			row = new RawParamRow(dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), paramTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x00060D64 File Offset: 0x0005EF64
		public bool TryReadInterfaceImplRow(uint rid, out RawInterfaceImplRow row)
		{
			MDTable interfaceImplTable = this.InterfaceImplTable;
			if (interfaceImplTable.IsInvalidRID(rid))
			{
				row = default(RawInterfaceImplRow);
				return false;
			}
			DataReader dataReader = interfaceImplTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)interfaceImplTable.TableInfo.RowSize;
			row = new RawInterfaceImplRow(interfaceImplTable.Column0.Unsafe_Read24(ref dataReader), interfaceImplTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FD5 RID: 8149 RVA: 0x00060DD0 File Offset: 0x0005EFD0
		public bool TryReadMemberRefRow(uint rid, out RawMemberRefRow row)
		{
			MDTable memberRefTable = this.MemberRefTable;
			if (memberRefTable.IsInvalidRID(rid))
			{
				row = default(RawMemberRefRow);
				return false;
			}
			DataReader dataReader = memberRefTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)memberRefTable.TableInfo.RowSize;
			row = new RawMemberRefRow(memberRefTable.Column0.Unsafe_Read24(ref dataReader), memberRefTable.Column1.Unsafe_Read24(ref dataReader), memberRefTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FD6 RID: 8150 RVA: 0x00060E48 File Offset: 0x0005F048
		public bool TryReadConstantRow(uint rid, out RawConstantRow row)
		{
			MDTable constantTable = this.ConstantTable;
			if (constantTable.IsInvalidRID(rid))
			{
				row = default(RawConstantRow);
				return false;
			}
			DataReader dataReader = constantTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)constantTable.TableInfo.RowSize;
			row = new RawConstantRow(dataReader.Unsafe_ReadByte(), dataReader.Unsafe_ReadByte(), constantTable.Column2.Unsafe_Read24(ref dataReader), constantTable.Column3.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FD7 RID: 8151 RVA: 0x00060EC0 File Offset: 0x0005F0C0
		public bool TryReadCustomAttributeRow(uint rid, out RawCustomAttributeRow row)
		{
			MDTable customAttributeTable = this.CustomAttributeTable;
			if (customAttributeTable.IsInvalidRID(rid))
			{
				row = default(RawCustomAttributeRow);
				return false;
			}
			DataReader dataReader = customAttributeTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)customAttributeTable.TableInfo.RowSize;
			row = new RawCustomAttributeRow(customAttributeTable.Column0.Unsafe_Read24(ref dataReader), customAttributeTable.Column1.Unsafe_Read24(ref dataReader), customAttributeTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x00060F38 File Offset: 0x0005F138
		public bool TryReadFieldMarshalRow(uint rid, out RawFieldMarshalRow row)
		{
			MDTable fieldMarshalTable = this.FieldMarshalTable;
			if (fieldMarshalTable.IsInvalidRID(rid))
			{
				row = default(RawFieldMarshalRow);
				return false;
			}
			DataReader dataReader = fieldMarshalTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)fieldMarshalTable.TableInfo.RowSize;
			row = new RawFieldMarshalRow(fieldMarshalTable.Column0.Unsafe_Read24(ref dataReader), fieldMarshalTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x00060FA4 File Offset: 0x0005F1A4
		public bool TryReadDeclSecurityRow(uint rid, out RawDeclSecurityRow row)
		{
			MDTable declSecurityTable = this.DeclSecurityTable;
			if (declSecurityTable.IsInvalidRID(rid))
			{
				row = default(RawDeclSecurityRow);
				return false;
			}
			DataReader dataReader = declSecurityTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)declSecurityTable.TableInfo.RowSize;
			row = new RawDeclSecurityRow((short)dataReader.Unsafe_ReadUInt16(), declSecurityTable.Column1.Unsafe_Read24(ref dataReader), declSecurityTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x00061018 File Offset: 0x0005F218
		public bool TryReadClassLayoutRow(uint rid, out RawClassLayoutRow row)
		{
			MDTable classLayoutTable = this.ClassLayoutTable;
			if (classLayoutTable.IsInvalidRID(rid))
			{
				row = default(RawClassLayoutRow);
				return false;
			}
			DataReader dataReader = classLayoutTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)classLayoutTable.TableInfo.RowSize;
			row = new RawClassLayoutRow(dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt32(), classLayoutTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x00061084 File Offset: 0x0005F284
		public bool TryReadFieldLayoutRow(uint rid, out RawFieldLayoutRow row)
		{
			MDTable fieldLayoutTable = this.FieldLayoutTable;
			if (fieldLayoutTable.IsInvalidRID(rid))
			{
				row = default(RawFieldLayoutRow);
				return false;
			}
			DataReader dataReader = fieldLayoutTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)fieldLayoutTable.TableInfo.RowSize;
			row = new RawFieldLayoutRow(dataReader.Unsafe_ReadUInt32(), fieldLayoutTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000610E8 File Offset: 0x0005F2E8
		public bool TryReadStandAloneSigRow(uint rid, out RawStandAloneSigRow row)
		{
			MDTable standAloneSigTable = this.StandAloneSigTable;
			if (standAloneSigTable.IsInvalidRID(rid))
			{
				row = default(RawStandAloneSigRow);
				return false;
			}
			DataReader dataReader = standAloneSigTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)standAloneSigTable.TableInfo.RowSize;
			row = new RawStandAloneSigRow(standAloneSigTable.Column0.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x00061144 File Offset: 0x0005F344
		public bool TryReadEventMapRow(uint rid, out RawEventMapRow row)
		{
			MDTable eventMapTable = this.EventMapTable;
			if (eventMapTable.IsInvalidRID(rid))
			{
				row = default(RawEventMapRow);
				return false;
			}
			DataReader dataReader = eventMapTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)eventMapTable.TableInfo.RowSize;
			row = new RawEventMapRow(eventMapTable.Column0.Unsafe_Read24(ref dataReader), eventMapTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x000611B0 File Offset: 0x0005F3B0
		public bool TryReadEventPtrRow(uint rid, out RawEventPtrRow row)
		{
			MDTable eventPtrTable = this.EventPtrTable;
			if (eventPtrTable.IsInvalidRID(rid))
			{
				row = default(RawEventPtrRow);
				return false;
			}
			DataReader dataReader = eventPtrTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)eventPtrTable.TableInfo.RowSize;
			row = new RawEventPtrRow(eventPtrTable.Column0.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x0006120C File Offset: 0x0005F40C
		public bool TryReadEventRow(uint rid, out RawEventRow row)
		{
			MDTable eventTable = this.EventTable;
			if (eventTable.IsInvalidRID(rid))
			{
				row = default(RawEventRow);
				return false;
			}
			DataReader dataReader = eventTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)eventTable.TableInfo.RowSize;
			row = new RawEventRow(dataReader.Unsafe_ReadUInt16(), eventTable.Column1.Unsafe_Read24(ref dataReader), eventTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x0006127C File Offset: 0x0005F47C
		public bool TryReadPropertyMapRow(uint rid, out RawPropertyMapRow row)
		{
			MDTable propertyMapTable = this.PropertyMapTable;
			if (propertyMapTable.IsInvalidRID(rid))
			{
				row = default(RawPropertyMapRow);
				return false;
			}
			DataReader dataReader = propertyMapTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)propertyMapTable.TableInfo.RowSize;
			row = new RawPropertyMapRow(propertyMapTable.Column0.Unsafe_Read24(ref dataReader), propertyMapTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x000612E8 File Offset: 0x0005F4E8
		public bool TryReadPropertyPtrRow(uint rid, out RawPropertyPtrRow row)
		{
			MDTable propertyPtrTable = this.PropertyPtrTable;
			if (propertyPtrTable.IsInvalidRID(rid))
			{
				row = default(RawPropertyPtrRow);
				return false;
			}
			DataReader dataReader = propertyPtrTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)propertyPtrTable.TableInfo.RowSize;
			row = new RawPropertyPtrRow(propertyPtrTable.Column0.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x00061344 File Offset: 0x0005F544
		public bool TryReadPropertyRow(uint rid, out RawPropertyRow row)
		{
			MDTable propertyTable = this.PropertyTable;
			if (propertyTable.IsInvalidRID(rid))
			{
				row = default(RawPropertyRow);
				return false;
			}
			DataReader dataReader = propertyTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)propertyTable.TableInfo.RowSize;
			row = new RawPropertyRow(dataReader.Unsafe_ReadUInt16(), propertyTable.Column1.Unsafe_Read24(ref dataReader), propertyTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x000613B4 File Offset: 0x0005F5B4
		public bool TryReadMethodSemanticsRow(uint rid, out RawMethodSemanticsRow row)
		{
			MDTable methodSemanticsTable = this.MethodSemanticsTable;
			if (methodSemanticsTable.IsInvalidRID(rid))
			{
				row = default(RawMethodSemanticsRow);
				return false;
			}
			DataReader dataReader = methodSemanticsTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)methodSemanticsTable.TableInfo.RowSize;
			row = new RawMethodSemanticsRow(dataReader.Unsafe_ReadUInt16(), methodSemanticsTable.Column1.Unsafe_Read24(ref dataReader), methodSemanticsTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x00061424 File Offset: 0x0005F624
		public bool TryReadMethodImplRow(uint rid, out RawMethodImplRow row)
		{
			MDTable methodImplTable = this.MethodImplTable;
			if (methodImplTable.IsInvalidRID(rid))
			{
				row = default(RawMethodImplRow);
				return false;
			}
			DataReader dataReader = methodImplTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)methodImplTable.TableInfo.RowSize;
			row = new RawMethodImplRow(methodImplTable.Column0.Unsafe_Read24(ref dataReader), methodImplTable.Column1.Unsafe_Read24(ref dataReader), methodImplTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x0006149C File Offset: 0x0005F69C
		public bool TryReadModuleRefRow(uint rid, out RawModuleRefRow row)
		{
			MDTable moduleRefTable = this.ModuleRefTable;
			if (moduleRefTable.IsInvalidRID(rid))
			{
				row = default(RawModuleRefRow);
				return false;
			}
			DataReader dataReader = moduleRefTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)moduleRefTable.TableInfo.RowSize;
			row = new RawModuleRefRow(moduleRefTable.Column0.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x000614F8 File Offset: 0x0005F6F8
		public bool TryReadTypeSpecRow(uint rid, out RawTypeSpecRow row)
		{
			MDTable typeSpecTable = this.TypeSpecTable;
			if (typeSpecTable.IsInvalidRID(rid))
			{
				row = default(RawTypeSpecRow);
				return false;
			}
			DataReader dataReader = typeSpecTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)typeSpecTable.TableInfo.RowSize;
			row = new RawTypeSpecRow(typeSpecTable.Column0.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x00061554 File Offset: 0x0005F754
		public bool TryReadImplMapRow(uint rid, out RawImplMapRow row)
		{
			MDTable implMapTable = this.ImplMapTable;
			if (implMapTable.IsInvalidRID(rid))
			{
				row = default(RawImplMapRow);
				return false;
			}
			DataReader dataReader = implMapTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)implMapTable.TableInfo.RowSize;
			row = new RawImplMapRow(dataReader.Unsafe_ReadUInt16(), implMapTable.Column1.Unsafe_Read24(ref dataReader), implMapTable.Column2.Unsafe_Read24(ref dataReader), implMapTable.Column3.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x000615D4 File Offset: 0x0005F7D4
		public bool TryReadFieldRVARow(uint rid, out RawFieldRVARow row)
		{
			MDTable fieldRVATable = this.FieldRVATable;
			if (fieldRVATable.IsInvalidRID(rid))
			{
				row = default(RawFieldRVARow);
				return false;
			}
			DataReader dataReader = fieldRVATable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)fieldRVATable.TableInfo.RowSize;
			row = new RawFieldRVARow(dataReader.Unsafe_ReadUInt32(), fieldRVATable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x00061638 File Offset: 0x0005F838
		public bool TryReadENCLogRow(uint rid, out RawENCLogRow row)
		{
			MDTable enclogTable = this.ENCLogTable;
			if (enclogTable.IsInvalidRID(rid))
			{
				row = default(RawENCLogRow);
				return false;
			}
			DataReader dataReader = enclogTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)enclogTable.TableInfo.RowSize;
			row = new RawENCLogRow(dataReader.Unsafe_ReadUInt32(), dataReader.Unsafe_ReadUInt32());
			return true;
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x00061698 File Offset: 0x0005F898
		public bool TryReadENCMapRow(uint rid, out RawENCMapRow row)
		{
			MDTable encmapTable = this.ENCMapTable;
			if (encmapTable.IsInvalidRID(rid))
			{
				row = default(RawENCMapRow);
				return false;
			}
			DataReader dataReader = encmapTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)encmapTable.TableInfo.RowSize;
			row = new RawENCMapRow(dataReader.Unsafe_ReadUInt32());
			return true;
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x000616F0 File Offset: 0x0005F8F0
		public bool TryReadAssemblyRow(uint rid, out RawAssemblyRow row)
		{
			MDTable assemblyTable = this.AssemblyTable;
			if (assemblyTable.IsInvalidRID(rid))
			{
				row = default(RawAssemblyRow);
				return false;
			}
			DataReader dataReader = assemblyTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)assemblyTable.TableInfo.RowSize;
			row = new RawAssemblyRow(dataReader.Unsafe_ReadUInt32(), dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt32(), assemblyTable.Column6.Unsafe_Read24(ref dataReader), assemblyTable.Column7.Unsafe_Read24(ref dataReader), assemblyTable.Column8.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x00061790 File Offset: 0x0005F990
		public bool TryReadAssemblyProcessorRow(uint rid, out RawAssemblyProcessorRow row)
		{
			MDTable assemblyProcessorTable = this.AssemblyProcessorTable;
			if (assemblyProcessorTable.IsInvalidRID(rid))
			{
				row = default(RawAssemblyProcessorRow);
				return false;
			}
			DataReader dataReader = assemblyProcessorTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)assemblyProcessorTable.TableInfo.RowSize;
			row = new RawAssemblyProcessorRow(dataReader.Unsafe_ReadUInt32());
			return true;
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x000617E8 File Offset: 0x0005F9E8
		public bool TryReadAssemblyOSRow(uint rid, out RawAssemblyOSRow row)
		{
			MDTable assemblyOSTable = this.AssemblyOSTable;
			if (assemblyOSTable.IsInvalidRID(rid))
			{
				row = default(RawAssemblyOSRow);
				return false;
			}
			DataReader dataReader = assemblyOSTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)assemblyOSTable.TableInfo.RowSize;
			row = new RawAssemblyOSRow(dataReader.Unsafe_ReadUInt32(), dataReader.Unsafe_ReadUInt32(), dataReader.Unsafe_ReadUInt32());
			return true;
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x0006184C File Offset: 0x0005FA4C
		public bool TryReadAssemblyRefRow(uint rid, out RawAssemblyRefRow row)
		{
			MDTable assemblyRefTable = this.AssemblyRefTable;
			if (assemblyRefTable.IsInvalidRID(rid))
			{
				row = default(RawAssemblyRefRow);
				return false;
			}
			DataReader dataReader = assemblyRefTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)assemblyRefTable.TableInfo.RowSize;
			row = new RawAssemblyRefRow(dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt32(), assemblyRefTable.Column5.Unsafe_Read24(ref dataReader), assemblyRefTable.Column6.Unsafe_Read24(ref dataReader), assemblyRefTable.Column7.Unsafe_Read24(ref dataReader), assemblyRefTable.Column8.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x000618F4 File Offset: 0x0005FAF4
		public bool TryReadAssemblyRefProcessorRow(uint rid, out RawAssemblyRefProcessorRow row)
		{
			MDTable assemblyRefProcessorTable = this.AssemblyRefProcessorTable;
			if (assemblyRefProcessorTable.IsInvalidRID(rid))
			{
				row = default(RawAssemblyRefProcessorRow);
				return false;
			}
			DataReader dataReader = assemblyRefProcessorTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)assemblyRefProcessorTable.TableInfo.RowSize;
			row = new RawAssemblyRefProcessorRow(dataReader.Unsafe_ReadUInt32(), assemblyRefProcessorTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x00061958 File Offset: 0x0005FB58
		public bool TryReadAssemblyRefOSRow(uint rid, out RawAssemblyRefOSRow row)
		{
			MDTable assemblyRefOSTable = this.AssemblyRefOSTable;
			if (assemblyRefOSTable.IsInvalidRID(rid))
			{
				row = default(RawAssemblyRefOSRow);
				return false;
			}
			DataReader dataReader = assemblyRefOSTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)assemblyRefOSTable.TableInfo.RowSize;
			row = new RawAssemblyRefOSRow(dataReader.Unsafe_ReadUInt32(), dataReader.Unsafe_ReadUInt32(), dataReader.Unsafe_ReadUInt32(), assemblyRefOSTable.Column3.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x000619CC File Offset: 0x0005FBCC
		public bool TryReadFileRow(uint rid, out RawFileRow row)
		{
			MDTable fileTable = this.FileTable;
			if (fileTable.IsInvalidRID(rid))
			{
				row = default(RawFileRow);
				return false;
			}
			DataReader dataReader = fileTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)fileTable.TableInfo.RowSize;
			row = new RawFileRow(dataReader.Unsafe_ReadUInt32(), fileTable.Column1.Unsafe_Read24(ref dataReader), fileTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x00061A3C File Offset: 0x0005FC3C
		public bool TryReadExportedTypeRow(uint rid, out RawExportedTypeRow row)
		{
			MDTable exportedTypeTable = this.ExportedTypeTable;
			if (exportedTypeTable.IsInvalidRID(rid))
			{
				row = default(RawExportedTypeRow);
				return false;
			}
			DataReader dataReader = exportedTypeTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)exportedTypeTable.TableInfo.RowSize;
			row = new RawExportedTypeRow(dataReader.Unsafe_ReadUInt32(), dataReader.Unsafe_ReadUInt32(), exportedTypeTable.Column2.Unsafe_Read24(ref dataReader), exportedTypeTable.Column3.Unsafe_Read24(ref dataReader), exportedTypeTable.Column4.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x00061AC0 File Offset: 0x0005FCC0
		public bool TryReadManifestResourceRow(uint rid, out RawManifestResourceRow row)
		{
			MDTable manifestResourceTable = this.ManifestResourceTable;
			if (manifestResourceTable.IsInvalidRID(rid))
			{
				row = default(RawManifestResourceRow);
				return false;
			}
			DataReader dataReader = manifestResourceTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)manifestResourceTable.TableInfo.RowSize;
			row = new RawManifestResourceRow(dataReader.Unsafe_ReadUInt32(), dataReader.Unsafe_ReadUInt32(), manifestResourceTable.Column2.Unsafe_Read24(ref dataReader), manifestResourceTable.Column3.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x00061B38 File Offset: 0x0005FD38
		public bool TryReadNestedClassRow(uint rid, out RawNestedClassRow row)
		{
			MDTable nestedClassTable = this.NestedClassTable;
			if (nestedClassTable.IsInvalidRID(rid))
			{
				row = default(RawNestedClassRow);
				return false;
			}
			DataReader dataReader = nestedClassTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)nestedClassTable.TableInfo.RowSize;
			row = new RawNestedClassRow(nestedClassTable.Column0.Unsafe_Read24(ref dataReader), nestedClassTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x00061BA4 File Offset: 0x0005FDA4
		public bool TryReadGenericParamRow(uint rid, out RawGenericParamRow row)
		{
			MDTable genericParamTable = this.GenericParamTable;
			if (genericParamTable.IsInvalidRID(rid))
			{
				row = default(RawGenericParamRow);
				return false;
			}
			DataReader dataReader = genericParamTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)genericParamTable.TableInfo.RowSize;
			if (genericParamTable.Column4 == null)
			{
				row = new RawGenericParamRow(dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), genericParamTable.Column2.Unsafe_Read24(ref dataReader), genericParamTable.Column3.Unsafe_Read24(ref dataReader));
				return true;
			}
			row = new RawGenericParamRow(dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), genericParamTable.Column2.Unsafe_Read24(ref dataReader), genericParamTable.Column3.Unsafe_Read24(ref dataReader), genericParamTable.Column4.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x00061C68 File Offset: 0x0005FE68
		public bool TryReadMethodSpecRow(uint rid, out RawMethodSpecRow row)
		{
			MDTable methodSpecTable = this.MethodSpecTable;
			if (methodSpecTable.IsInvalidRID(rid))
			{
				row = default(RawMethodSpecRow);
				return false;
			}
			DataReader dataReader = methodSpecTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)methodSpecTable.TableInfo.RowSize;
			row = new RawMethodSpecRow(methodSpecTable.Column0.Unsafe_Read24(ref dataReader), methodSpecTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x00061CD4 File Offset: 0x0005FED4
		public bool TryReadGenericParamConstraintRow(uint rid, out RawGenericParamConstraintRow row)
		{
			MDTable genericParamConstraintTable = this.GenericParamConstraintTable;
			if (genericParamConstraintTable.IsInvalidRID(rid))
			{
				row = default(RawGenericParamConstraintRow);
				return false;
			}
			DataReader dataReader = genericParamConstraintTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)genericParamConstraintTable.TableInfo.RowSize;
			row = new RawGenericParamConstraintRow(genericParamConstraintTable.Column0.Unsafe_Read24(ref dataReader), genericParamConstraintTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x00061D40 File Offset: 0x0005FF40
		public bool TryReadDocumentRow(uint rid, out RawDocumentRow row)
		{
			MDTable documentTable = this.DocumentTable;
			if (documentTable.IsInvalidRID(rid))
			{
				row = default(RawDocumentRow);
				return false;
			}
			DataReader dataReader = documentTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)documentTable.TableInfo.RowSize;
			row = new RawDocumentRow(documentTable.Column0.Unsafe_Read24(ref dataReader), documentTable.Column1.Unsafe_Read24(ref dataReader), documentTable.Column2.Unsafe_Read24(ref dataReader), documentTable.Column3.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x00061DC4 File Offset: 0x0005FFC4
		public bool TryReadMethodDebugInformationRow(uint rid, out RawMethodDebugInformationRow row)
		{
			MDTable methodDebugInformationTable = this.MethodDebugInformationTable;
			if (methodDebugInformationTable.IsInvalidRID(rid))
			{
				row = default(RawMethodDebugInformationRow);
				return false;
			}
			DataReader dataReader = methodDebugInformationTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)methodDebugInformationTable.TableInfo.RowSize;
			row = new RawMethodDebugInformationRow(methodDebugInformationTable.Column0.Unsafe_Read24(ref dataReader), methodDebugInformationTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x00061E30 File Offset: 0x00060030
		public bool TryReadLocalScopeRow(uint rid, out RawLocalScopeRow row)
		{
			MDTable localScopeTable = this.LocalScopeTable;
			if (localScopeTable.IsInvalidRID(rid))
			{
				row = default(RawLocalScopeRow);
				return false;
			}
			DataReader dataReader = localScopeTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)localScopeTable.TableInfo.RowSize;
			row = new RawLocalScopeRow(localScopeTable.Column0.Unsafe_Read24(ref dataReader), localScopeTable.Column1.Unsafe_Read24(ref dataReader), localScopeTable.Column2.Unsafe_Read24(ref dataReader), localScopeTable.Column3.Unsafe_Read24(ref dataReader), dataReader.Unsafe_ReadUInt32(), dataReader.Unsafe_ReadUInt32());
			return true;
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x00061EC4 File Offset: 0x000600C4
		public bool TryReadLocalVariableRow(uint rid, out RawLocalVariableRow row)
		{
			MDTable localVariableTable = this.LocalVariableTable;
			if (localVariableTable.IsInvalidRID(rid))
			{
				row = default(RawLocalVariableRow);
				return false;
			}
			DataReader dataReader = localVariableTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)localVariableTable.TableInfo.RowSize;
			row = new RawLocalVariableRow(dataReader.Unsafe_ReadUInt16(), dataReader.Unsafe_ReadUInt16(), localVariableTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x00061F30 File Offset: 0x00060130
		public bool TryReadLocalConstantRow(uint rid, out RawLocalConstantRow row)
		{
			MDTable localConstantTable = this.LocalConstantTable;
			if (localConstantTable.IsInvalidRID(rid))
			{
				row = default(RawLocalConstantRow);
				return false;
			}
			DataReader dataReader = localConstantTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)localConstantTable.TableInfo.RowSize;
			row = new RawLocalConstantRow(localConstantTable.Column0.Unsafe_Read24(ref dataReader), localConstantTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x00061F9C File Offset: 0x0006019C
		public bool TryReadImportScopeRow(uint rid, out RawImportScopeRow row)
		{
			MDTable importScopeTable = this.ImportScopeTable;
			if (importScopeTable.IsInvalidRID(rid))
			{
				row = default(RawImportScopeRow);
				return false;
			}
			DataReader dataReader = importScopeTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)importScopeTable.TableInfo.RowSize;
			row = new RawImportScopeRow(importScopeTable.Column0.Unsafe_Read24(ref dataReader), importScopeTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x00062008 File Offset: 0x00060208
		public bool TryReadStateMachineMethodRow(uint rid, out RawStateMachineMethodRow row)
		{
			MDTable stateMachineMethodTable = this.StateMachineMethodTable;
			if (stateMachineMethodTable.IsInvalidRID(rid))
			{
				row = default(RawStateMachineMethodRow);
				return false;
			}
			DataReader dataReader = stateMachineMethodTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)stateMachineMethodTable.TableInfo.RowSize;
			row = new RawStateMachineMethodRow(stateMachineMethodTable.Column0.Unsafe_Read24(ref dataReader), stateMachineMethodTable.Column1.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x00062074 File Offset: 0x00060274
		public bool TryReadCustomDebugInformationRow(uint rid, out RawCustomDebugInformationRow row)
		{
			MDTable customDebugInformationTable = this.CustomDebugInformationTable;
			if (customDebugInformationTable.IsInvalidRID(rid))
			{
				row = default(RawCustomDebugInformationRow);
				return false;
			}
			DataReader dataReader = customDebugInformationTable.DataReader;
			dataReader.Position = (rid - 1U) * (uint)customDebugInformationTable.TableInfo.RowSize;
			row = new RawCustomDebugInformationRow(customDebugInformationTable.Column0.Unsafe_Read24(ref dataReader), customDebugInformationTable.Column1.Unsafe_Read24(ref dataReader), customDebugInformationTable.Column2.Unsafe_Read24(ref dataReader));
			return true;
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x000620EA File Offset: 0x000602EA
		public bool TryReadColumn(MDTable table, uint rid, int colIndex, out uint value)
		{
			return this.TryReadColumn(table, rid, table.TableInfo.Columns[colIndex], out value);
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x00062104 File Offset: 0x00060304
		public bool TryReadColumn(MDTable table, uint rid, ColumnInfo column, out uint value)
		{
			if (table.IsInvalidRID(rid))
			{
				value = 0U;
				return false;
			}
			IColumnReader columnReader = this.columnReader;
			if (columnReader != null && columnReader.ReadColumn(table, rid, column, out value))
			{
				return true;
			}
			DataReader dataReader = table.DataReader;
			dataReader.Position = (rid - 1U) * (uint)table.TableInfo.RowSize + (uint)column.Offset;
			value = column.Read(ref dataReader);
			return true;
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x00062169 File Offset: 0x00060369
		internal bool TryReadColumn24(MDTable table, uint rid, int colIndex, out uint value)
		{
			return this.TryReadColumn24(table, rid, table.TableInfo.Columns[colIndex], out value);
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x00062184 File Offset: 0x00060384
		internal bool TryReadColumn24(MDTable table, uint rid, ColumnInfo column, out uint value)
		{
			if (table.IsInvalidRID(rid))
			{
				value = 0U;
				return false;
			}
			IColumnReader columnReader = this.columnReader;
			if (columnReader != null && columnReader.ReadColumn(table, rid, column, out value))
			{
				return true;
			}
			DataReader dataReader = table.DataReader;
			dataReader.Position = (rid - 1U) * (uint)table.TableInfo.RowSize + (uint)column.Offset;
			value = ((column.Size == 2) ? ((uint)dataReader.Unsafe_ReadUInt16()) : dataReader.Unsafe_ReadUInt32());
			return true;
		}

		// Token: 0x04000CCF RID: 3279
		private bool initialized;

		// Token: 0x04000CD0 RID: 3280
		private uint reserved1;

		// Token: 0x04000CD1 RID: 3281
		private byte majorVersion;

		// Token: 0x04000CD2 RID: 3282
		private byte minorVersion;

		// Token: 0x04000CD3 RID: 3283
		private MDStreamFlags flags;

		// Token: 0x04000CD4 RID: 3284
		private byte log2Rid;

		// Token: 0x04000CD5 RID: 3285
		private ulong validMask;

		// Token: 0x04000CD6 RID: 3286
		private ulong sortedMask;

		// Token: 0x04000CD7 RID: 3287
		private uint extraData;

		// Token: 0x04000CD8 RID: 3288
		private MDTable[] mdTables;

		// Token: 0x04000CD9 RID: 3289
		private uint mdTablesPos;

		// Token: 0x04000CDA RID: 3290
		private IColumnReader columnReader;

		// Token: 0x04000CDB RID: 3291
		private IRowReader<RawMethodRow> methodRowReader;

		// Token: 0x04000CDC RID: 3292
		private readonly CLRRuntimeReaderKind runtime;
	}
}
