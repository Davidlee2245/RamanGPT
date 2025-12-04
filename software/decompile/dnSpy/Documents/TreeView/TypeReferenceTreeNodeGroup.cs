using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using dnlib.DotNet;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200052B RID: 1323
	internal sealed class TypeReferenceTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A6D RID: 10861 RVA: 0x000AEEAB File Offset: 0x000AD0AB
		public TypeReferenceTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06002A6E RID: 10862 RVA: 0x000AEEC5 File Offset: 0x000AD0C5
		// (set) Token: 0x06002A6F RID: 10863 RVA: 0x000AEECD File Offset: 0x000AD0CD
		public double Order { get; set; }

		// Token: 0x06002A70 RID: 10864 RVA: 0x000AEED8 File Offset: 0x000AD0D8
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			TypeReferenceNode a = x as TypeReferenceNode;
			TypeReferenceNode b = y as TypeReferenceNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			ITypeDefOrRef ar = TypeReferenceTreeNodeGroup.GetTypeDefOrRef(a.TypeRef);
			ITypeDefOrRef br = TypeReferenceTreeNodeGroup.GetTypeDefOrRef(b.TypeRef);
			string an = this.GetName(ar);
			string bn = this.GetName(br);
			int c = StringComparer.OrdinalIgnoreCase.Compare(an, bn);
			if (c != 0)
			{
				return c;
			}
			c = this.GetOrder(a.TypeRef) - this.GetOrder(b.TypeRef);
			if (c != 0)
			{
				return c;
			}
			return a.TypeRef.MDToken.ToInt32() - b.TypeRef.MDToken.ToInt32();
		}

		// Token: 0x06002A71 RID: 10865 RVA: 0x000AEF90 File Offset: 0x000AD190
		private string GetName(ITypeDefOrRef tdr)
		{
			if (tdr.DeclaringType == null)
			{
				return tdr.Name;
			}
			int parents = 0;
			for (ITypeDefOrRef parent = tdr.DeclaringType; parent != null; parent = parent.DeclaringType)
			{
				parents++;
			}
			bool needSep = false;
			while (parents >= 0)
			{
				ITypeDefOrRef parent = tdr;
				for (int i = 0; i < parents; i++)
				{
					parent = tdr.DeclaringType;
				}
				if (needSep)
				{
					this.sb.Append('.');
				}
				this.sb.Append(parent.Name.String);
				needSep = true;
				parents--;
			}
			string result = this.sb.ToString();
			this.sb.Clear();
			return result;
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x000AF02C File Offset: 0x000AD22C
		private int GetOrder(ITypeDefOrRef typeRef)
		{
			if (typeRef is TypeDef)
			{
				return 0;
			}
			if (typeRef is TypeRef)
			{
				return 1;
			}
			return 2;
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x000AF044 File Offset: 0x000AD244
		private static ITypeDefOrRef GetTypeDefOrRef(ITypeDefOrRef typeRef)
		{
			TypeSpec ts = typeRef as TypeSpec;
			if (ts != null)
			{
				TypeSig sig = ts.TypeSig.RemovePinnedAndModifiers();
				TypeDefOrRefSig tdrs = sig as TypeDefOrRefSig;
				if (tdrs != null)
				{
					return tdrs.TypeDefOrRef ?? typeRef;
				}
				GenericInstSig gis = sig as GenericInstSig;
				if (gis != null)
				{
					ClassOrValueTypeSig genericType = gis.GenericType;
					return ((genericType != null) ? genericType.TypeDefOrRef : null) ?? typeRef;
				}
			}
			return typeRef;
		}

		// Token: 0x04001082 RID: 4226
		private readonly StringBuilder sb = new StringBuilder();
	}
}
