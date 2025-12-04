using System;
using System.Collections;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000471 RID: 1137
	internal class HtmlAttributeProps
	{
		// Token: 0x06002E64 RID: 11876 RVA: 0x0015FE1C File Offset: 0x0015EA1C
		public static HtmlAttributeProps Create(bool abr, bool uri, bool name)
		{
			return new HtmlAttributeProps
			{
				_abr = abr,
				_uri = uri,
				_name = name
			};
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06002E65 RID: 11877 RVA: 0x0015FE45 File Offset: 0x0015EA45
		public bool Abr
		{
			get
			{
				return this._abr;
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06002E66 RID: 11878 RVA: 0x0015FE4D File Offset: 0x0015EA4D
		public bool Uri
		{
			get
			{
				return this._uri;
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x0015FE55 File Offset: 0x0015EA55
		public bool Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x0015FE60 File Offset: 0x0015EA60
		public static HtmlAttributeProps GetProps(string name)
		{
			return (HtmlAttributeProps)HtmlAttributeProps.s_table[name];
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x0015FE80 File Offset: 0x0015EA80
		private static Hashtable CreatePropsTable()
		{
			bool flag = false;
			bool flag2 = true;
			return new Hashtable(26, StringComparer.OrdinalIgnoreCase)
			{
				{
					"action",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"checked",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"cite",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"classid",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"codebase",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"compact",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"data",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"datasrc",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"declare",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"defer",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"disabled",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"for",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"href",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"ismap",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"longdesc",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"multiple",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"name",
					HtmlAttributeProps.Create(flag, flag, flag2)
				},
				{
					"nohref",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"noresize",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"noshade",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"nowrap",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"profile",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"readonly",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"selected",
					HtmlAttributeProps.Create(flag2, flag, flag)
				},
				{
					"src",
					HtmlAttributeProps.Create(flag, flag2, flag)
				},
				{
					"usemap",
					HtmlAttributeProps.Create(flag, flag2, flag)
				}
			};
		}

		// Token: 0x040019D5 RID: 6613
		private bool _abr;

		// Token: 0x040019D6 RID: 6614
		private bool _uri;

		// Token: 0x040019D7 RID: 6615
		private bool _name;

		// Token: 0x040019D8 RID: 6616
		private static readonly Hashtable s_table = HtmlAttributeProps.CreatePropsTable();
	}
}
