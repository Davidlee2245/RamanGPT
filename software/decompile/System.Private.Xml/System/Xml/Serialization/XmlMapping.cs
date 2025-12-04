using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200061D RID: 1565
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class XmlMapping
	{
		// Token: 0x06003F69 RID: 16233 RVA: 0x001A7165 File Offset: 0x001A5D65
		internal XmlMapping(TypeScope scope, ElementAccessor accessor) : this(scope, accessor, XmlMappingAccess.Read | XmlMappingAccess.Write)
		{
		}

		// Token: 0x06003F6A RID: 16234 RVA: 0x001A7170 File Offset: 0x001A5D70
		internal XmlMapping(TypeScope scope, ElementAccessor accessor, XmlMappingAccess access)
		{
			this._scope = scope;
			this._accessor = accessor;
			this._access = access;
			this._shallow = (scope == null);
		}

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x06003F6B RID: 16235 RVA: 0x001A7197 File Offset: 0x001A5D97
		internal ElementAccessor Accessor
		{
			get
			{
				return this._accessor;
			}
		}

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06003F6C RID: 16236 RVA: 0x001A719F File Offset: 0x001A5D9F
		[Nullable(2)]
		internal TypeScope Scope
		{
			get
			{
				return this._scope;
			}
		}

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06003F6D RID: 16237 RVA: 0x001A71A7 File Offset: 0x001A5DA7
		public string ElementName
		{
			get
			{
				return System.Xml.Serialization.Accessor.UnescapeName(this.Accessor.Name);
			}
		}

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06003F6E RID: 16238 RVA: 0x001A71B9 File Offset: 0x001A5DB9
		public string XsdElementName
		{
			get
			{
				return this.Accessor.Name;
			}
		}

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06003F6F RID: 16239 RVA: 0x001A71C6 File Offset: 0x001A5DC6
		[Nullable(2)]
		public string Namespace
		{
			[NullableContext(2)]
			get
			{
				return this._accessor.Namespace;
			}
		}

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06003F70 RID: 16240 RVA: 0x001A71D3 File Offset: 0x001A5DD3
		// (set) Token: 0x06003F71 RID: 16241 RVA: 0x001A71DB File Offset: 0x001A5DDB
		internal bool GenerateSerializer
		{
			get
			{
				return this._generateSerializer;
			}
			set
			{
				this._generateSerializer = value;
			}
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06003F72 RID: 16242 RVA: 0x001A71E4 File Offset: 0x001A5DE4
		internal bool IsReadable
		{
			get
			{
				return (this._access & XmlMappingAccess.Read) > XmlMappingAccess.None;
			}
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06003F73 RID: 16243 RVA: 0x001A71F1 File Offset: 0x001A5DF1
		internal bool IsWriteable
		{
			get
			{
				return (this._access & XmlMappingAccess.Write) > XmlMappingAccess.None;
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06003F74 RID: 16244 RVA: 0x001A71FE File Offset: 0x001A5DFE
		// (set) Token: 0x06003F75 RID: 16245 RVA: 0x001A7206 File Offset: 0x001A5E06
		internal bool IsSoap
		{
			get
			{
				return this._isSoap;
			}
			set
			{
				this._isSoap = value;
			}
		}

		// Token: 0x06003F76 RID: 16246 RVA: 0x001A720F File Offset: 0x001A5E0F
		[NullableContext(2)]
		public void SetKey(string key)
		{
			this.SetKeyInternal(key);
		}

		// Token: 0x06003F77 RID: 16247 RVA: 0x001A7218 File Offset: 0x001A5E18
		internal void SetKeyInternal(string key)
		{
			this._key = key;
		}

		// Token: 0x06003F78 RID: 16248 RVA: 0x001A7224 File Offset: 0x001A5E24
		internal static string GenerateKey(Type type, XmlRootAttribute root, string ns)
		{
			if (root == null)
			{
				root = (XmlRootAttribute)XmlAttributes.GetAttr(type, typeof(XmlRootAttribute));
			}
			return string.Concat(new string[]
			{
				type.FullName,
				":",
				(root == null) ? string.Empty : root.GetKey(),
				":",
				(ns == null) ? string.Empty : ns
			});
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06003F79 RID: 16249 RVA: 0x001A7290 File Offset: 0x001A5E90
		[Nullable(2)]
		internal string Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x06003F7A RID: 16250 RVA: 0x001A7298 File Offset: 0x001A5E98
		internal void CheckShallow()
		{
			if (this._shallow)
			{
				throw new InvalidOperationException(SR.XmlMelformMapping);
			}
		}

		// Token: 0x06003F7B RID: 16251 RVA: 0x001A72B0 File Offset: 0x001A5EB0
		internal static bool IsShallow(XmlMapping[] mappings)
		{
			for (int i = 0; i < mappings.Length; i++)
			{
				if (mappings[i] == null || mappings[i]._shallow)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400227F RID: 8831
		private readonly TypeScope _scope;

		// Token: 0x04002280 RID: 8832
		private bool _generateSerializer;

		// Token: 0x04002281 RID: 8833
		private bool _isSoap;

		// Token: 0x04002282 RID: 8834
		private readonly ElementAccessor _accessor;

		// Token: 0x04002283 RID: 8835
		private string _key;

		// Token: 0x04002284 RID: 8836
		private readonly bool _shallow;

		// Token: 0x04002285 RID: 8837
		private readonly XmlMappingAccess _access;
	}
}
