using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000074 RID: 116
	[DebuggerDisplay("{Action} Count={SecurityAttributes.Count}")]
	public abstract class DeclSecurity : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IHasCustomDebugInformation
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0000E022 File Offset: 0x0000C222
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.DeclSecurity, this.rid);
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0000E031 File Offset: 0x0000C231
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x0000E039 File Offset: 0x0000C239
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

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0000E042 File Offset: 0x0000C242
		public int HasCustomAttributeTag
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0000E045 File Offset: 0x0000C245
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0000E04D File Offset: 0x0000C24D
		public SecurityAction Action
		{
			get
			{
				return this.action;
			}
			set
			{
				this.action = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0000E056 File Offset: 0x0000C256
		public IList<SecurityAttribute> SecurityAttributes
		{
			get
			{
				if (this.securityAttributes == null)
				{
					this.InitializeSecurityAttributes();
				}
				return this.securityAttributes;
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0000E06C File Offset: 0x0000C26C
		protected virtual void InitializeSecurityAttributes()
		{
			Interlocked.CompareExchange<IList<SecurityAttribute>>(ref this.securityAttributes, new List<SecurityAttribute>(), null);
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0000E080 File Offset: 0x0000C280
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

		// Token: 0x0600053A RID: 1338 RVA: 0x0000E096 File Offset: 0x0000C296
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0000E0AA File Offset: 0x0000C2AA
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0000E0BA File Offset: 0x0000C2BA
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0000E0BD File Offset: 0x0000C2BD
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0000E0CD File Offset: 0x0000C2CD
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

		// Token: 0x0600053F RID: 1343 RVA: 0x0000E0E3 File Offset: 0x0000C2E3
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0000E0F7 File Offset: 0x0000C2F7
		public bool HasSecurityAttributes
		{
			get
			{
				return this.SecurityAttributes.Count > 0;
			}
		}

		// Token: 0x06000541 RID: 1345
		public abstract byte[] GetBlob();

		// Token: 0x06000542 RID: 1346 RVA: 0x0000E107 File Offset: 0x0000C307
		public string GetNet1xXmlString()
		{
			return DeclSecurity.GetNet1xXmlStringInternal(this.SecurityAttributes);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0000E114 File Offset: 0x0000C314
		internal static string GetNet1xXmlStringInternal(IList<SecurityAttribute> secAttrs)
		{
			if (secAttrs == null || secAttrs.Count != 1)
			{
				return null;
			}
			SecurityAttribute securityAttribute = secAttrs[0];
			if (securityAttribute == null || securityAttribute.TypeFullName != "System.Security.Permissions.PermissionSetAttribute")
			{
				return null;
			}
			if (securityAttribute.NamedArguments.Count != 1)
			{
				return null;
			}
			CANamedArgument canamedArgument = securityAttribute.NamedArguments[0];
			if (canamedArgument == null || !canamedArgument.IsProperty || canamedArgument.Name != "XML")
			{
				return null;
			}
			if (canamedArgument.ArgumentType.GetElementType() != ElementType.String)
			{
				return null;
			}
			CAArgument argument = canamedArgument.Argument;
			if (argument.Type.GetElementType() != ElementType.String)
			{
				return null;
			}
			UTF8String utf8String = argument.Value as UTF8String;
			if (utf8String != null)
			{
				return utf8String;
			}
			string text = argument.Value as string;
			if (text != null)
			{
				return text;
			}
			return null;
		}

		// Token: 0x040001EE RID: 494
		protected uint rid;

		// Token: 0x040001EF RID: 495
		protected SecurityAction action;

		// Token: 0x040001F0 RID: 496
		protected IList<SecurityAttribute> securityAttributes;

		// Token: 0x040001F1 RID: 497
		protected CustomAttributeCollection customAttributes;

		// Token: 0x040001F2 RID: 498
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
