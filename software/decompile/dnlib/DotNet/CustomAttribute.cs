using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200006D RID: 109
	public sealed class CustomAttribute : ICustomAttribute
	{
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x0000CB70 File Offset: 0x0000AD70
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x0000CB78 File Offset: 0x0000AD78
		public ICustomAttributeType Constructor
		{
			get
			{
				return this.ctor;
			}
			set
			{
				this.ctor = value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0000CB81 File Offset: 0x0000AD81
		public ITypeDefOrRef AttributeType
		{
			get
			{
				ICustomAttributeType customAttributeType = this.ctor;
				if (customAttributeType == null)
				{
					return null;
				}
				return customAttributeType.DeclaringType;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0000CB94 File Offset: 0x0000AD94
		public string TypeFullName
		{
			get
			{
				MemberRef memberRef = this.ctor as MemberRef;
				if (memberRef != null)
				{
					return memberRef.GetDeclaringTypeFullName() ?? string.Empty;
				}
				MethodDef methodDef = this.ctor as MethodDef;
				if (methodDef != null)
				{
					TypeDef declaringType = methodDef.DeclaringType;
					if (declaringType != null)
					{
						return declaringType.FullName;
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0000CBE5 File Offset: 0x0000ADE5
		public bool IsRawBlob
		{
			get
			{
				return this.rawData != null;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0000CBF3 File Offset: 0x0000ADF3
		public byte[] RawData
		{
			get
			{
				return this.rawData;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0000CBFB File Offset: 0x0000ADFB
		public IList<CAArgument> ConstructorArguments
		{
			get
			{
				return this.arguments;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0000CC03 File Offset: 0x0000AE03
		public bool HasConstructorArguments
		{
			get
			{
				return this.arguments.Count > 0;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0000CC13 File Offset: 0x0000AE13
		public IList<CANamedArgument> NamedArguments
		{
			get
			{
				return this.namedArguments;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0000CC1B File Offset: 0x0000AE1B
		public bool HasNamedArguments
		{
			get
			{
				return this.namedArguments.Count > 0;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0000CC2B File Offset: 0x0000AE2B
		public IEnumerable<CANamedArgument> Fields
		{
			get
			{
				IList<CANamedArgument> namedArguments = this.namedArguments;
				int count = namedArguments.Count;
				int num;
				for (int i = 0; i < count; i = num + 1)
				{
					CANamedArgument canamedArgument = namedArguments[i];
					if (canamedArgument.IsField)
					{
						yield return canamedArgument;
					}
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0000CC3B File Offset: 0x0000AE3B
		public IEnumerable<CANamedArgument> Properties
		{
			get
			{
				IList<CANamedArgument> namedArguments = this.namedArguments;
				int count = namedArguments.Count;
				int num;
				for (int i = 0; i < count; i = num + 1)
				{
					CANamedArgument canamedArgument = namedArguments[i];
					if (canamedArgument.IsProperty)
					{
						yield return canamedArgument;
					}
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0000CC4B File Offset: 0x0000AE4B
		public uint BlobOffset
		{
			get
			{
				return this.caBlobOffset;
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0000CC53 File Offset: 0x0000AE53
		public CustomAttribute(ICustomAttributeType ctor, byte[] rawData) : this(ctor, null, null, 0U)
		{
			this.rawData = rawData;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0000CC66 File Offset: 0x0000AE66
		public CustomAttribute(ICustomAttributeType ctor) : this(ctor, null, null, 0U)
		{
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0000CC72 File Offset: 0x0000AE72
		public CustomAttribute(ICustomAttributeType ctor, IEnumerable<CAArgument> arguments) : this(ctor, arguments, null)
		{
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0000CC7D File Offset: 0x0000AE7D
		public CustomAttribute(ICustomAttributeType ctor, IEnumerable<CANamedArgument> namedArguments) : this(ctor, null, namedArguments)
		{
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0000CC88 File Offset: 0x0000AE88
		public CustomAttribute(ICustomAttributeType ctor, IEnumerable<CAArgument> arguments, IEnumerable<CANamedArgument> namedArguments) : this(ctor, arguments, namedArguments, 0U)
		{
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0000CC94 File Offset: 0x0000AE94
		public CustomAttribute(ICustomAttributeType ctor, IEnumerable<CAArgument> arguments, IEnumerable<CANamedArgument> namedArguments, uint caBlobOffset)
		{
			this.ctor = ctor;
			this.arguments = ((arguments == null) ? new List<CAArgument>() : new List<CAArgument>(arguments));
			this.namedArguments = ((namedArguments == null) ? new List<CANamedArgument>() : new List<CANamedArgument>(namedArguments));
			this.caBlobOffset = caBlobOffset;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0000CCE2 File Offset: 0x0000AEE2
		internal CustomAttribute(ICustomAttributeType ctor, List<CAArgument> arguments, List<CANamedArgument> namedArguments, uint caBlobOffset)
		{
			this.ctor = ctor;
			this.arguments = (arguments ?? new List<CAArgument>());
			this.namedArguments = (namedArguments ?? new List<CANamedArgument>());
			this.caBlobOffset = caBlobOffset;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0000CD19 File Offset: 0x0000AF19
		public CANamedArgument GetField(string name)
		{
			return this.GetNamedArgument(name, true);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0000CD23 File Offset: 0x0000AF23
		public CANamedArgument GetField(UTF8String name)
		{
			return this.GetNamedArgument(name, true);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0000CD2D File Offset: 0x0000AF2D
		public CANamedArgument GetProperty(string name)
		{
			return this.GetNamedArgument(name, false);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0000CD37 File Offset: 0x0000AF37
		public CANamedArgument GetProperty(UTF8String name)
		{
			return this.GetNamedArgument(name, false);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0000CD44 File Offset: 0x0000AF44
		public CANamedArgument GetNamedArgument(string name, bool isField)
		{
			IList<CANamedArgument> list = this.namedArguments;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				CANamedArgument canamedArgument = list[i];
				if (canamedArgument.IsField == isField && UTF8String.ToSystemStringOrEmpty(canamedArgument.Name) == name)
				{
					return canamedArgument;
				}
			}
			return null;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0000CD94 File Offset: 0x0000AF94
		public CANamedArgument GetNamedArgument(UTF8String name, bool isField)
		{
			IList<CANamedArgument> list = this.namedArguments;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				CANamedArgument canamedArgument = list[i];
				if (canamedArgument.IsField == isField && UTF8String.Equals(canamedArgument.Name, name))
				{
					return canamedArgument;
				}
			}
			return null;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0000CDDD File Offset: 0x0000AFDD
		public override string ToString()
		{
			return this.TypeFullName;
		}

		// Token: 0x040001DB RID: 475
		private ICustomAttributeType ctor;

		// Token: 0x040001DC RID: 476
		private byte[] rawData;

		// Token: 0x040001DD RID: 477
		private readonly IList<CAArgument> arguments;

		// Token: 0x040001DE RID: 478
		private readonly IList<CANamedArgument> namedArguments;

		// Token: 0x040001DF RID: 479
		private uint caBlobOffset;
	}
}
