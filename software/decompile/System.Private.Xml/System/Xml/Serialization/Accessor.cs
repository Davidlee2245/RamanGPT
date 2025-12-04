using System;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x020005A8 RID: 1448
	internal abstract class Accessor
	{
		// Token: 0x06003BD3 RID: 15315 RVA: 0x000700C8 File Offset: 0x0006ECC8
		internal Accessor()
		{
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06003BD4 RID: 15316 RVA: 0x001971E5 File Offset: 0x00195DE5
		// (set) Token: 0x06003BD5 RID: 15317 RVA: 0x001971ED File Offset: 0x00195DED
		internal TypeMapping Mapping
		{
			get
			{
				return this._mapping;
			}
			set
			{
				this._mapping = value;
			}
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06003BD6 RID: 15318 RVA: 0x001971F6 File Offset: 0x00195DF6
		// (set) Token: 0x06003BD7 RID: 15319 RVA: 0x001971FE File Offset: 0x00195DFE
		internal object Default
		{
			get
			{
				return this._defaultValue;
			}
			set
			{
				this._defaultValue = value;
			}
		}

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06003BD8 RID: 15320 RVA: 0x00197207 File Offset: 0x00195E07
		internal bool HasDefault
		{
			get
			{
				return this._defaultValue != null && this._defaultValue != DBNull.Value;
			}
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06003BD9 RID: 15321 RVA: 0x00197223 File Offset: 0x00195E23
		// (set) Token: 0x06003BDA RID: 15322 RVA: 0x00197239 File Offset: 0x00195E39
		internal virtual string Name
		{
			get
			{
				if (this._name != null)
				{
					return this._name;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06003BDB RID: 15323 RVA: 0x00197242 File Offset: 0x00195E42
		// (set) Token: 0x06003BDC RID: 15324 RVA: 0x0019724A File Offset: 0x00195E4A
		internal bool Any
		{
			get
			{
				return this._any;
			}
			set
			{
				this._any = value;
			}
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06003BDD RID: 15325 RVA: 0x00197253 File Offset: 0x00195E53
		// (set) Token: 0x06003BDE RID: 15326 RVA: 0x0019725B File Offset: 0x00195E5B
		internal string AnyNamespaces
		{
			get
			{
				return this._anyNs;
			}
			set
			{
				this._anyNs = value;
			}
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06003BDF RID: 15327 RVA: 0x00197264 File Offset: 0x00195E64
		// (set) Token: 0x06003BE0 RID: 15328 RVA: 0x0019726C File Offset: 0x00195E6C
		internal string Namespace
		{
			get
			{
				return this._ns;
			}
			set
			{
				this._ns = value;
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06003BE1 RID: 15329 RVA: 0x00197275 File Offset: 0x00195E75
		// (set) Token: 0x06003BE2 RID: 15330 RVA: 0x0019727D File Offset: 0x00195E7D
		internal XmlSchemaForm Form
		{
			get
			{
				return this._form;
			}
			set
			{
				this._form = value;
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (set) Token: 0x06003BE3 RID: 15331 RVA: 0x00197286 File Offset: 0x00195E86
		internal bool IsFixed
		{
			set
			{
				this._isFixed = value;
			}
		}

		// Token: 0x17000ECF RID: 3791
		// (set) Token: 0x06003BE4 RID: 15332 RVA: 0x0019728F File Offset: 0x00195E8F
		internal bool IsOptional
		{
			set
			{
				this._isOptional = value;
			}
		}

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06003BE5 RID: 15333 RVA: 0x00197298 File Offset: 0x00195E98
		// (set) Token: 0x06003BE6 RID: 15334 RVA: 0x001972A0 File Offset: 0x00195EA0
		internal bool IsTopLevelInSchema
		{
			get
			{
				return this._topLevelInSchema;
			}
			set
			{
				this._topLevelInSchema = value;
			}
		}

		// Token: 0x06003BE7 RID: 15335 RVA: 0x001972A9 File Offset: 0x00195EA9
		[return: NotNullIfNotNull("name")]
		internal static string EscapeName(string name)
		{
			if (name == null || name.Length == 0)
			{
				return name;
			}
			return XmlConvert.EncodeLocalName(name);
		}

		// Token: 0x06003BE8 RID: 15336 RVA: 0x001972C0 File Offset: 0x00195EC0
		[return: NotNullIfNotNull("name")]
		internal static string EscapeQName(string name)
		{
			if (name == null || name.Length == 0)
			{
				return name;
			}
			int num = name.LastIndexOf(':');
			if (num < 0)
			{
				return XmlConvert.EncodeLocalName(name);
			}
			if (num == 0 || num == name.Length - 1)
			{
				throw new ArgumentException(SR.Format(SR.Xml_InvalidNameChars, name), "name");
			}
			return new XmlQualifiedName(XmlConvert.EncodeLocalName(name.Substring(num + 1)), XmlConvert.EncodeLocalName(name.Substring(0, num))).ToString();
		}

		// Token: 0x06003BE9 RID: 15337 RVA: 0x00197337 File Offset: 0x00195F37
		[return: NotNullIfNotNull("name")]
		internal static string UnescapeName(string name)
		{
			return XmlConvert.DecodeName(name);
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x00197340 File Offset: 0x00195F40
		internal string ToString(string defaultNs)
		{
			if (this.Any)
			{
				return ((this.Namespace == null) ? "##any" : this.Namespace) + ":" + this.Name;
			}
			if (!(this.Namespace == defaultNs))
			{
				return this.Namespace + ":" + this.Name;
			}
			return this.Name;
		}

		// Token: 0x040020FD RID: 8445
		private string _name;

		// Token: 0x040020FE RID: 8446
		private object _defaultValue;

		// Token: 0x040020FF RID: 8447
		private string _ns;

		// Token: 0x04002100 RID: 8448
		private TypeMapping _mapping;

		// Token: 0x04002101 RID: 8449
		private bool _any;

		// Token: 0x04002102 RID: 8450
		private string _anyNs;

		// Token: 0x04002103 RID: 8451
		private bool _topLevelInSchema;

		// Token: 0x04002104 RID: 8452
		private bool _isFixed;

		// Token: 0x04002105 RID: 8453
		private bool _isOptional;

		// Token: 0x04002106 RID: 8454
		private XmlSchemaForm _form;
	}
}
