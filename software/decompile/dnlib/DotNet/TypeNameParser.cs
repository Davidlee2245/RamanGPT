using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace dnlib.DotNet
{
	// Token: 0x02000137 RID: 311
	public abstract class TypeNameParser : IDisposable
	{
		// Token: 0x06001161 RID: 4449 RVA: 0x0002F414 File Offset: 0x0002D614
		public static ITypeDefOrRef ParseReflectionThrow(ModuleDef ownerModule, string typeFullName, IAssemblyRefFinder typeNameParserHelper)
		{
			return TypeNameParser.ParseReflectionThrow(ownerModule, typeFullName, typeNameParserHelper, default(GenericParamContext));
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0002F434 File Offset: 0x0002D634
		public static ITypeDefOrRef ParseReflectionThrow(ModuleDef ownerModule, string typeFullName, IAssemblyRefFinder typeNameParserHelper, GenericParamContext gpContext)
		{
			ITypeDefOrRef result;
			using (ReflectionTypeNameParser reflectionTypeNameParser = new ReflectionTypeNameParser(ownerModule, typeFullName, typeNameParserHelper, gpContext))
			{
				result = reflectionTypeNameParser.Parse();
			}
			return result;
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0002F470 File Offset: 0x0002D670
		public static ITypeDefOrRef ParseReflection(ModuleDef ownerModule, string typeFullName, IAssemblyRefFinder typeNameParserHelper)
		{
			return TypeNameParser.ParseReflection(ownerModule, typeFullName, typeNameParserHelper, default(GenericParamContext));
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x0002F490 File Offset: 0x0002D690
		public static ITypeDefOrRef ParseReflection(ModuleDef ownerModule, string typeFullName, IAssemblyRefFinder typeNameParserHelper, GenericParamContext gpContext)
		{
			ITypeDefOrRef result;
			try
			{
				result = TypeNameParser.ParseReflectionThrow(ownerModule, typeFullName, typeNameParserHelper, gpContext);
			}
			catch (TypeNameParserException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0002F4C0 File Offset: 0x0002D6C0
		public static TypeSig ParseAsTypeSigReflectionThrow(ModuleDef ownerModule, string typeFullName, IAssemblyRefFinder typeNameParserHelper)
		{
			return TypeNameParser.ParseAsTypeSigReflectionThrow(ownerModule, typeFullName, typeNameParserHelper, default(GenericParamContext));
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0002F4E0 File Offset: 0x0002D6E0
		public static TypeSig ParseAsTypeSigReflectionThrow(ModuleDef ownerModule, string typeFullName, IAssemblyRefFinder typeNameParserHelper, GenericParamContext gpContext)
		{
			TypeSig result;
			using (ReflectionTypeNameParser reflectionTypeNameParser = new ReflectionTypeNameParser(ownerModule, typeFullName, typeNameParserHelper, gpContext))
			{
				result = reflectionTypeNameParser.ParseAsTypeSig();
			}
			return result;
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0002F51C File Offset: 0x0002D71C
		public static TypeSig ParseAsTypeSigReflection(ModuleDef ownerModule, string typeFullName, IAssemblyRefFinder typeNameParserHelper)
		{
			return TypeNameParser.ParseAsTypeSigReflection(ownerModule, typeFullName, typeNameParserHelper, default(GenericParamContext));
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x0002F53C File Offset: 0x0002D73C
		public static TypeSig ParseAsTypeSigReflection(ModuleDef ownerModule, string typeFullName, IAssemblyRefFinder typeNameParserHelper, GenericParamContext gpContext)
		{
			TypeSig result;
			try
			{
				result = TypeNameParser.ParseAsTypeSigReflectionThrow(ownerModule, typeFullName, typeNameParserHelper, gpContext);
			}
			catch (TypeNameParserException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x0002F56C File Offset: 0x0002D76C
		protected TypeNameParser(ModuleDef ownerModule, string typeFullName, IAssemblyRefFinder typeNameParserHelper) : this(ownerModule, typeFullName, typeNameParserHelper, default(GenericParamContext))
		{
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x0002F58B File Offset: 0x0002D78B
		protected TypeNameParser(ModuleDef ownerModule, string typeFullName, IAssemblyRefFinder typeNameParserHelper, GenericParamContext gpContext)
		{
			this.ownerModule = ownerModule;
			this.reader = new StringReader(typeFullName ?? string.Empty);
			this.typeNameParserHelper = typeNameParserHelper;
			this.gpContext = gpContext;
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x0002F5BE File Offset: 0x0002D7BE
		internal ITypeDefOrRef Parse()
		{
			return this.ownerModule.UpdateRowId<ITypeDefOrRef>(this.ParseAsTypeSig().ToTypeDefOrRef());
		}

		// Token: 0x0600116C RID: 4460
		internal abstract TypeSig ParseAsTypeSig();

		// Token: 0x0600116D RID: 4461 RVA: 0x0002F5D6 File Offset: 0x0002D7D6
		protected void RecursionIncrement()
		{
			if (!this.recursionCounter.Increment())
			{
				throw new TypeNameParserException("Stack overflow");
			}
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0002F5F0 File Offset: 0x0002D7F0
		protected void RecursionDecrement()
		{
			this.recursionCounter.Decrement();
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x0002F5FD File Offset: 0x0002D7FD
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x0002F60C File Offset: 0x0002D80C
		protected virtual void Dispose(bool disposing)
		{
			if (!disposing)
			{
				return;
			}
			if (this.reader != null)
			{
				this.reader.Dispose();
			}
			this.reader = null;
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x0002F62C File Offset: 0x0002D82C
		internal GenericSig ReadGenericSig()
		{
			TypeNameParser.Verify(this.ReadChar() == 33, "Expected '!'");
			if (this.PeekChar() == 33)
			{
				this.ReadChar();
				return new GenericMVar(this.ReadUInt32(), this.gpContext.Method);
			}
			return new GenericVar(this.ReadUInt32(), this.gpContext.Type);
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x0002F68C File Offset: 0x0002D88C
		internal TypeSig CreateTypeSig(IList<TypeNameParser.TSpec> tspecs, TypeSig currentSig)
		{
			int count = tspecs.Count;
			int i = 0;
			while (i < count)
			{
				TypeNameParser.TSpec tspec = tspecs[i];
				ElementType etype = tspec.etype;
				switch (etype)
				{
				case ElementType.Ptr:
					currentSig = new PtrSig(currentSig);
					break;
				case ElementType.ByRef:
					currentSig = new ByRefSig(currentSig);
					break;
				case ElementType.ValueType:
				case ElementType.Class:
				case ElementType.Var:
					goto IL_A9;
				case ElementType.Array:
				{
					TypeNameParser.ArraySpec arraySpec = (TypeNameParser.ArraySpec)tspec;
					currentSig = new ArraySig(currentSig, arraySpec.rank, arraySpec.sizes, arraySpec.lowerBounds);
					break;
				}
				case ElementType.GenericInst:
				{
					TypeNameParser.GenericInstSpec genericInstSpec = (TypeNameParser.GenericInstSpec)tspec;
					currentSig = new GenericInstSig(currentSig as ClassOrValueTypeSig, genericInstSpec.args);
					break;
				}
				default:
					if (etype != ElementType.SZArray)
					{
						goto IL_A9;
					}
					currentSig = new SZArraySig(currentSig);
					break;
				}
				IL_B4:
				i++;
				continue;
				IL_A9:
				TypeNameParser.Verify(false, "Unknown TSpec");
				goto IL_B4;
			}
			return currentSig;
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x0002F75C File Offset: 0x0002D95C
		protected TypeRef ReadTypeRefAndNestedNoAssembly(char nestedChar)
		{
			TypeRef typeRef = this.ReadTypeRefNoAssembly();
			for (;;)
			{
				this.SkipWhite();
				if (this.PeekChar() != (int)nestedChar)
				{
					break;
				}
				this.ReadChar();
				TypeRef typeRef2 = this.ReadTypeRefNoAssembly();
				typeRef2.ResolutionScope = typeRef;
				typeRef = typeRef2;
			}
			return typeRef;
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x0002F798 File Offset: 0x0002D998
		protected TypeRef ReadTypeRefNoAssembly()
		{
			string s;
			string s2;
			TypeNameParser.GetNamespaceAndName(this.ReadId(false), out s, out s2);
			return this.ownerModule.UpdateRowId<TypeRefUser>(new TypeRefUser(this.ownerModule, s, s2));
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x0002F7D8 File Offset: 0x0002D9D8
		private static void GetNamespaceAndName(string fullName, out string ns, out string name)
		{
			int num = fullName.LastIndexOf('.');
			if (num < 0)
			{
				ns = string.Empty;
				name = fullName;
				return;
			}
			ns = fullName.Substring(0, num);
			name = fullName.Substring(num + 1);
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x0002F814 File Offset: 0x0002DA14
		internal TypeSig ToTypeSig(ITypeDefOrRef type)
		{
			TypeDef typeDef = type as TypeDef;
			if (typeDef != null)
			{
				return TypeNameParser.ToTypeSig(typeDef, typeDef.IsValueType);
			}
			TypeRef typeRef = type as TypeRef;
			if (typeRef != null)
			{
				return TypeNameParser.ToTypeSig(typeRef, this.IsValueType(typeRef));
			}
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig;
			}
			TypeNameParser.Verify(false, "Unknown type");
			return null;
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x0002F86D File Offset: 0x0002DA6D
		private static TypeSig ToTypeSig(ITypeDefOrRef type, bool isValueType)
		{
			if (!isValueType)
			{
				return new ClassSig(type);
			}
			return new ValueTypeSig(type);
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x0002F880 File Offset: 0x0002DA80
		internal AssemblyRef FindAssemblyRef(TypeRef nonNestedTypeRef)
		{
			AssemblyRef assemblyRef = null;
			if (nonNestedTypeRef != null && this.typeNameParserHelper != null)
			{
				assemblyRef = this.typeNameParserHelper.FindAssemblyRef(nonNestedTypeRef);
			}
			if (assemblyRef != null)
			{
				return assemblyRef;
			}
			AssemblyDef assembly = this.ownerModule.Assembly;
			if (assembly != null)
			{
				return this.ownerModule.UpdateRowId<AssemblyRef>(assembly.ToAssemblyRef());
			}
			return AssemblyRef.CurrentAssembly;
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x0002F8D2 File Offset: 0x0002DAD2
		internal bool IsValueType(TypeRef typeRef)
		{
			return typeRef != null && typeRef.IsValueType;
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x0002F8DF File Offset: 0x0002DADF
		internal static void Verify(bool b, string msg)
		{
			if (!b)
			{
				throw new TypeNameParserException(msg);
			}
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x0002F8EC File Offset: 0x0002DAEC
		internal void SkipWhite()
		{
			for (;;)
			{
				int num = this.PeekChar();
				if (num == -1 || !char.IsWhiteSpace((char)num))
				{
					break;
				}
				this.ReadChar();
			}
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x0002F918 File Offset: 0x0002DB18
		internal uint ReadUInt32()
		{
			this.SkipWhite();
			bool b = false;
			uint num = 0U;
			for (;;)
			{
				int num2 = this.PeekChar();
				if (num2 == -1 || num2 < 48 || num2 > 57)
				{
					break;
				}
				this.ReadChar();
				uint num3 = num * 10U + (uint)(num2 - 48);
				TypeNameParser.Verify(num3 >= num, "Integer overflow");
				num = num3;
				b = true;
			}
			TypeNameParser.Verify(b, "Expected an integer");
			return num;
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x0002F978 File Offset: 0x0002DB78
		internal int ReadInt32()
		{
			this.SkipWhite();
			bool flag = false;
			if (this.PeekChar() == 45)
			{
				flag = true;
				this.ReadChar();
			}
			uint num = this.ReadUInt32();
			if (flag)
			{
				TypeNameParser.Verify(num <= 2147483648U, "Integer overflow");
				return (int)(-(int)num);
			}
			TypeNameParser.Verify(num <= 2147483647U, "Integer overflow");
			return (int)num;
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x0002F9D8 File Offset: 0x0002DBD8
		internal string ReadId()
		{
			return this.ReadId(true);
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x0002F9E4 File Offset: 0x0002DBE4
		internal string ReadId(bool ignoreWhiteSpace)
		{
			this.SkipWhite();
			StringBuilder stringBuilder = new StringBuilder();
			int idChar;
			while ((idChar = this.GetIdChar(ignoreWhiteSpace)) != -1)
			{
				stringBuilder.Append((char)idChar);
			}
			TypeNameParser.Verify(stringBuilder.Length > 0, "Expected an id");
			return stringBuilder.ToString();
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x0002FA2D File Offset: 0x0002DC2D
		protected int PeekChar()
		{
			return this.reader.Peek();
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x0002FA3A File Offset: 0x0002DC3A
		protected int ReadChar()
		{
			return this.reader.Read();
		}

		// Token: 0x06001182 RID: 4482
		internal abstract int GetIdChar(bool ignoreWhiteSpace);

		// Token: 0x04000551 RID: 1361
		protected ModuleDef ownerModule;

		// Token: 0x04000552 RID: 1362
		private readonly GenericParamContext gpContext;

		// Token: 0x04000553 RID: 1363
		private StringReader reader;

		// Token: 0x04000554 RID: 1364
		private readonly IAssemblyRefFinder typeNameParserHelper;

		// Token: 0x04000555 RID: 1365
		private RecursionCounter recursionCounter;

		// Token: 0x0200030F RID: 783
		internal abstract class TSpec
		{
			// Token: 0x0600228C RID: 8844 RVA: 0x0006BF6D File Offset: 0x0006A16D
			protected TSpec(ElementType etype)
			{
				this.etype = etype;
			}

			// Token: 0x040010F9 RID: 4345
			public readonly ElementType etype;
		}

		// Token: 0x02000310 RID: 784
		internal sealed class SZArraySpec : TypeNameParser.TSpec
		{
			// Token: 0x0600228D RID: 8845 RVA: 0x0006BF7C File Offset: 0x0006A17C
			private SZArraySpec() : base(ElementType.SZArray)
			{
			}

			// Token: 0x040010FA RID: 4346
			public static readonly TypeNameParser.SZArraySpec Instance = new TypeNameParser.SZArraySpec();
		}

		// Token: 0x02000311 RID: 785
		internal sealed class ArraySpec : TypeNameParser.TSpec
		{
			// Token: 0x0600228F RID: 8847 RVA: 0x0006BF92 File Offset: 0x0006A192
			public ArraySpec() : base(ElementType.Array)
			{
			}

			// Token: 0x040010FB RID: 4347
			public uint rank;

			// Token: 0x040010FC RID: 4348
			public readonly IList<uint> sizes = new List<uint>();

			// Token: 0x040010FD RID: 4349
			public readonly IList<int> lowerBounds = new List<int>();
		}

		// Token: 0x02000312 RID: 786
		internal sealed class GenericInstSpec : TypeNameParser.TSpec
		{
			// Token: 0x06002290 RID: 8848 RVA: 0x0006BFB2 File Offset: 0x0006A1B2
			public GenericInstSpec() : base(ElementType.GenericInst)
			{
			}

			// Token: 0x040010FE RID: 4350
			public readonly List<TypeSig> args = new List<TypeSig>();
		}

		// Token: 0x02000313 RID: 787
		internal sealed class ByRefSpec : TypeNameParser.TSpec
		{
			// Token: 0x06002291 RID: 8849 RVA: 0x0006BFC7 File Offset: 0x0006A1C7
			private ByRefSpec() : base(ElementType.ByRef)
			{
			}

			// Token: 0x040010FF RID: 4351
			public static readonly TypeNameParser.ByRefSpec Instance = new TypeNameParser.ByRefSpec();
		}

		// Token: 0x02000314 RID: 788
		internal sealed class PtrSpec : TypeNameParser.TSpec
		{
			// Token: 0x06002293 RID: 8851 RVA: 0x0006BFDD File Offset: 0x0006A1DD
			private PtrSpec() : base(ElementType.Ptr)
			{
			}

			// Token: 0x04001100 RID: 4352
			public static readonly TypeNameParser.PtrSpec Instance = new TypeNameParser.PtrSpec();
		}
	}
}
