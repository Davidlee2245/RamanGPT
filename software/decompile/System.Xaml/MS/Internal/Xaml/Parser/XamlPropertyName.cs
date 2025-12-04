using System;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000CE RID: 206
	internal class XamlPropertyName : XamlName
	{
		// Token: 0x060008F3 RID: 2291 RVA: 0x000388B9 File Offset: 0x000376B9
		private XamlPropertyName(XamlName owner, string prefix, string name) : base(name)
		{
			if (owner != null)
			{
				this.Owner = owner;
				this._prefix = (owner.Prefix ?? string.Empty);
				return;
			}
			this._prefix = (prefix ?? string.Empty);
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x000388F4 File Offset: 0x000376F4
		public static XamlPropertyName Parse(string longName)
		{
			if (string.IsNullOrEmpty(longName))
			{
				return null;
			}
			string prefix;
			string text;
			if (!XamlQualifiedName.Parse(longName, out prefix, out text))
			{
				return null;
			}
			int num = 0;
			string text2 = string.Empty;
			int num2 = text.IndexOf('.');
			if (num2 != -1)
			{
				text2 = text.Substring(num, num2);
				if (string.IsNullOrEmpty(text2))
				{
					return null;
				}
				num = num2 + 1;
			}
			string name = (num == 0) ? text : text.Substring(num);
			XamlQualifiedName owner = null;
			if (!string.IsNullOrEmpty(text2))
			{
				owner = new XamlQualifiedName(prefix, text2);
			}
			return new XamlPropertyName(owner, prefix, name);
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x00038976 File Offset: 0x00037776
		public static XamlPropertyName Parse(string longName, string namespaceURI)
		{
			XamlPropertyName xamlPropertyName = XamlPropertyName.Parse(longName);
			xamlPropertyName._namespace = namespaceURI;
			return xamlPropertyName;
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00038985 File Offset: 0x00037785
		public override string ScopedName
		{
			get
			{
				if (!this.IsDotted)
				{
					return base.Name;
				}
				return this.Owner.ScopedName + "." + base.Name;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x000389B1 File Offset: 0x000377B1
		public string OwnerName
		{
			get
			{
				if (!this.IsDotted)
				{
					return string.Empty;
				}
				return this.Owner.Name;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x000389CC File Offset: 0x000377CC
		public bool IsDotted
		{
			get
			{
				return this.Owner != null;
			}
		}

		// Token: 0x04000461 RID: 1121
		public readonly XamlName Owner;
	}
}
