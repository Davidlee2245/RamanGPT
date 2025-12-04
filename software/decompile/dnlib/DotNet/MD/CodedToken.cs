using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000259 RID: 601
	public sealed class CodedToken
	{
		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001D46 RID: 7494 RVA: 0x000592B2 File Offset: 0x000574B2
		public Table[] TableTypes
		{
			get
			{
				return this.tableTypes;
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06001D47 RID: 7495 RVA: 0x000592BA File Offset: 0x000574BA
		public int Bits
		{
			get
			{
				return this.bits;
			}
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x000592C2 File Offset: 0x000574C2
		internal CodedToken(int bits, Table[] tableTypes)
		{
			this.bits = bits;
			this.mask = (1 << bits) - 1;
			this.tableTypes = tableTypes;
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x000592E6 File Offset: 0x000574E6
		public uint Encode(MDToken token)
		{
			return this.Encode(token.Raw);
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x000592F8 File Offset: 0x000574F8
		public uint Encode(uint token)
		{
			uint result;
			this.Encode(token, out result);
			return result;
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x00059310 File Offset: 0x00057510
		public bool Encode(MDToken token, out uint codedToken)
		{
			return this.Encode(token.Raw, out codedToken);
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x00059320 File Offset: 0x00057520
		public bool Encode(uint token, out uint codedToken)
		{
			int num = Array.IndexOf<Table>(this.tableTypes, MDToken.ToTable(token));
			if (num < 0)
			{
				codedToken = uint.MaxValue;
				return false;
			}
			codedToken = (MDToken.ToRID(token) << this.bits | (uint)num);
			return true;
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x00059360 File Offset: 0x00057560
		public MDToken Decode2(uint codedToken)
		{
			uint token;
			this.Decode(codedToken, out token);
			return new MDToken(token);
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x00059380 File Offset: 0x00057580
		public uint Decode(uint codedToken)
		{
			uint result;
			this.Decode(codedToken, out result);
			return result;
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x00059398 File Offset: 0x00057598
		public bool Decode(uint codedToken, out MDToken token)
		{
			uint token2;
			bool result = this.Decode(codedToken, out token2);
			token = new MDToken(token2);
			return result;
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x000593BC File Offset: 0x000575BC
		public bool Decode(uint codedToken, out uint token)
		{
			uint num = codedToken >> this.bits;
			int num2 = (int)((ulong)codedToken & (ulong)((long)this.mask));
			if (num > 16777215U || num2 >= this.tableTypes.Length)
			{
				token = 0U;
				return false;
			}
			token = ((uint)((uint)this.tableTypes[num2] << 24) | num);
			return true;
		}

		// Token: 0x04000B15 RID: 2837
		public static readonly CodedToken TypeDefOrRef = new CodedToken(2, new Table[]
		{
			Table.TypeDef,
			Table.TypeRef,
			Table.TypeSpec
		});

		// Token: 0x04000B16 RID: 2838
		public static readonly CodedToken HasConstant = new CodedToken(2, new Table[]
		{
			Table.Field,
			Table.Param,
			Table.Property
		});

		// Token: 0x04000B17 RID: 2839
		public static readonly CodedToken HasCustomAttribute = new CodedToken(5, new Table[]
		{
			Table.Method,
			Table.Field,
			Table.TypeRef,
			Table.TypeDef,
			Table.Param,
			Table.InterfaceImpl,
			Table.MemberRef,
			Table.Module,
			Table.DeclSecurity,
			Table.Property,
			Table.Event,
			Table.StandAloneSig,
			Table.ModuleRef,
			Table.TypeSpec,
			Table.Assembly,
			Table.AssemblyRef,
			Table.File,
			Table.ExportedType,
			Table.ManifestResource,
			Table.GenericParam,
			Table.GenericParamConstraint,
			Table.MethodSpec,
			Table.Module,
			Table.Module
		});

		// Token: 0x04000B18 RID: 2840
		public static readonly CodedToken HasFieldMarshal = new CodedToken(1, new Table[]
		{
			Table.Field,
			Table.Param
		});

		// Token: 0x04000B19 RID: 2841
		public static readonly CodedToken HasDeclSecurity = new CodedToken(2, new Table[]
		{
			Table.TypeDef,
			Table.Method,
			Table.Assembly
		});

		// Token: 0x04000B1A RID: 2842
		public static readonly CodedToken MemberRefParent = new CodedToken(3, new Table[]
		{
			Table.TypeDef,
			Table.TypeRef,
			Table.ModuleRef,
			Table.Method,
			Table.TypeSpec
		});

		// Token: 0x04000B1B RID: 2843
		public static readonly CodedToken HasSemantic = new CodedToken(1, new Table[]
		{
			Table.Event,
			Table.Property
		});

		// Token: 0x04000B1C RID: 2844
		public static readonly CodedToken MethodDefOrRef = new CodedToken(1, new Table[]
		{
			Table.Method,
			Table.MemberRef
		});

		// Token: 0x04000B1D RID: 2845
		public static readonly CodedToken MemberForwarded = new CodedToken(1, new Table[]
		{
			Table.Field,
			Table.Method
		});

		// Token: 0x04000B1E RID: 2846
		public static readonly CodedToken Implementation = new CodedToken(2, new Table[]
		{
			Table.File,
			Table.AssemblyRef,
			Table.ExportedType
		});

		// Token: 0x04000B1F RID: 2847
		public static readonly CodedToken CustomAttributeType = new CodedToken(3, new Table[]
		{
			Table.Module,
			Table.Module,
			Table.Method,
			Table.MemberRef
		});

		// Token: 0x04000B20 RID: 2848
		public static readonly CodedToken ResolutionScope = new CodedToken(2, new Table[]
		{
			Table.Module,
			Table.ModuleRef,
			Table.AssemblyRef,
			Table.TypeRef
		});

		// Token: 0x04000B21 RID: 2849
		public static readonly CodedToken TypeOrMethodDef = new CodedToken(1, new Table[]
		{
			Table.TypeDef,
			Table.Method
		});

		// Token: 0x04000B22 RID: 2850
		public static readonly CodedToken HasCustomDebugInformation = new CodedToken(5, new Table[]
		{
			Table.Method,
			Table.Field,
			Table.TypeRef,
			Table.TypeDef,
			Table.Param,
			Table.InterfaceImpl,
			Table.MemberRef,
			Table.Module,
			Table.DeclSecurity,
			Table.Property,
			Table.Event,
			Table.StandAloneSig,
			Table.ModuleRef,
			Table.TypeSpec,
			Table.Assembly,
			Table.AssemblyRef,
			Table.File,
			Table.ExportedType,
			Table.ManifestResource,
			Table.GenericParam,
			Table.GenericParamConstraint,
			Table.MethodSpec,
			Table.Document,
			Table.LocalScope,
			Table.LocalVariable,
			Table.LocalConstant,
			Table.ImportScope
		});

		// Token: 0x04000B23 RID: 2851
		private readonly Table[] tableTypes;

		// Token: 0x04000B24 RID: 2852
		private readonly int bits;

		// Token: 0x04000B25 RID: 2853
		private readonly int mask;
	}
}
