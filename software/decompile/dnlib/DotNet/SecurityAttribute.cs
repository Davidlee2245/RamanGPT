using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x02000119 RID: 281
	public sealed class SecurityAttribute : ICustomAttribute
	{
		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x000241A8 File Offset: 0x000223A8
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x000241B0 File Offset: 0x000223B0
		public ITypeDefOrRef AttributeType
		{
			get
			{
				return this.attrType;
			}
			set
			{
				this.attrType = value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x000241BC File Offset: 0x000223BC
		public string TypeFullName
		{
			get
			{
				ITypeDefOrRef typeDefOrRef = this.attrType;
				if (typeDefOrRef != null)
				{
					return typeDefOrRef.FullName;
				}
				return string.Empty;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x000241DF File Offset: 0x000223DF
		public IList<CANamedArgument> NamedArguments
		{
			get
			{
				return this.namedArguments;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x000241E7 File Offset: 0x000223E7
		public bool HasNamedArguments
		{
			get
			{
				return this.namedArguments.Count > 0;
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x000241F7 File Offset: 0x000223F7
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

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x00024207 File Offset: 0x00022407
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

		// Token: 0x06000E71 RID: 3697 RVA: 0x00024218 File Offset: 0x00022418
		public static SecurityAttribute CreateFromXml(ModuleDef module, string xml)
		{
			ITypeDefOrRef typeRef = module.CorLibTypes.GetTypeRef("System.Security.Permissions", "PermissionSetAttribute");
			UTF8String value = new UTF8String(xml);
			CANamedArgument item = new CANamedArgument(false, module.CorLibTypes.String, "XML", new CAArgument(module.CorLibTypes.String, value));
			List<CANamedArgument> list = new List<CANamedArgument>
			{
				item
			};
			return new SecurityAttribute(typeRef, list);
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x00024281 File Offset: 0x00022481
		public SecurityAttribute() : this(null, null)
		{
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x0002428B File Offset: 0x0002248B
		public SecurityAttribute(ITypeDefOrRef attrType) : this(attrType, null)
		{
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00024295 File Offset: 0x00022495
		public SecurityAttribute(ITypeDefOrRef attrType, IList<CANamedArgument> namedArguments)
		{
			this.attrType = attrType;
			this.namedArguments = (namedArguments ?? new List<CANamedArgument>());
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x000242B4 File Offset: 0x000224B4
		public override string ToString()
		{
			return this.TypeFullName;
		}

		// Token: 0x04000484 RID: 1156
		private ITypeDefOrRef attrType;

		// Token: 0x04000485 RID: 1157
		private readonly IList<CANamedArgument> namedArguments;
	}
}
