using System;
using System.Collections.Generic;
using System.Xaml;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000E1 RID: 225
	internal abstract class XamlCommonFrame : XamlFrame
	{
		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x0003C778 File Offset: 0x0003B578
		public Dictionary<string, string> Namespaces
		{
			get
			{
				if (this._namespaces == null)
				{
					this._namespaces = new Dictionary<string, string>();
				}
				return this._namespaces;
			}
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0003C793 File Offset: 0x0003B593
		public XamlCommonFrame()
		{
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x0003C79B File Offset: 0x0003B59B
		public XamlCommonFrame(XamlCommonFrame source) : base(source)
		{
			this.XamlType = source.XamlType;
			this.Member = source.Member;
			if (source._namespaces != null)
			{
				this.SetNamespaces(source._namespaces);
			}
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0003C7D0 File Offset: 0x0003B5D0
		public override void Reset()
		{
			this.XamlType = null;
			this.Member = null;
			if (this._namespaces != null)
			{
				this._namespaces.Clear();
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x0003C7F3 File Offset: 0x0003B5F3
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x0003C7FB File Offset: 0x0003B5FB
		public XamlType XamlType { get; set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x0003C804 File Offset: 0x0003B604
		// (set) Token: 0x06000A84 RID: 2692 RVA: 0x0003C80C File Offset: 0x0003B60C
		public XamlMember Member { get; set; }

		// Token: 0x06000A85 RID: 2693 RVA: 0x0003C815 File Offset: 0x0003B615
		public void AddNamespace(string prefix, string xamlNs)
		{
			this.Namespaces.Add(prefix, xamlNs);
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0003C824 File Offset: 0x0003B624
		public void SetNamespaces(Dictionary<string, string> namespaces)
		{
			if (this._namespaces != null)
			{
				this._namespaces.Clear();
			}
			if (namespaces != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in namespaces)
				{
					this.Namespaces.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0003C89C File Offset: 0x0003B69C
		public bool TryGetNamespaceByPrefix(string prefix, out string xamlNs)
		{
			if (this._namespaces != null && this._namespaces.TryGetValue(prefix, out xamlNs))
			{
				return true;
			}
			xamlNs = null;
			return false;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0003C8BC File Offset: 0x0003B6BC
		public IEnumerable<NamespaceDeclaration> GetNamespacePrefixes()
		{
			List<NamespaceDeclaration> list = new List<NamespaceDeclaration>();
			foreach (KeyValuePair<string, string> keyValuePair in this._namespaces)
			{
				list.Add(new NamespaceDeclaration(keyValuePair.Value, keyValuePair.Key));
			}
			return list;
		}

		// Token: 0x040004DA RID: 1242
		internal Dictionary<string, string> _namespaces;
	}
}
