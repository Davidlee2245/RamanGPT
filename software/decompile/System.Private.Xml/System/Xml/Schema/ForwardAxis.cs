using System;

namespace System.Xml.Schema
{
	// Token: 0x020002B1 RID: 689
	internal class ForwardAxis
	{
		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001CFF RID: 7423 RVA: 0x00101FD2 File Offset: 0x00100BD2
		internal DoubleLinkAxis RootNode
		{
			get
			{
				return this._rootNode;
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06001D00 RID: 7424 RVA: 0x00101FDA File Offset: 0x00100BDA
		internal DoubleLinkAxis TopNode
		{
			get
			{
				return this._topNode;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06001D01 RID: 7425 RVA: 0x00101FE2 File Offset: 0x00100BE2
		internal bool IsAttribute
		{
			get
			{
				return this._isAttribute;
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001D02 RID: 7426 RVA: 0x00101FEA File Offset: 0x00100BEA
		internal bool IsDss
		{
			get
			{
				return this._isDss;
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06001D03 RID: 7427 RVA: 0x00101FF2 File Offset: 0x00100BF2
		internal bool IsSelfAxis
		{
			get
			{
				return this._isSelfAxis;
			}
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x00101FFC File Offset: 0x00100BFC
		public ForwardAxis(DoubleLinkAxis axis, bool isdesorself)
		{
			this._isDss = isdesorself;
			this._isAttribute = Asttree.IsAttribute(axis);
			this._topNode = axis;
			this._rootNode = axis;
			while (this._rootNode.Input != null)
			{
				this._rootNode = (DoubleLinkAxis)this._rootNode.Input;
			}
			this._isSelfAxis = Asttree.IsSelf(this._topNode);
		}

		// Token: 0x04000F95 RID: 3989
		private readonly DoubleLinkAxis _topNode;

		// Token: 0x04000F96 RID: 3990
		private readonly DoubleLinkAxis _rootNode;

		// Token: 0x04000F97 RID: 3991
		private readonly bool _isAttribute;

		// Token: 0x04000F98 RID: 3992
		private readonly bool _isDss;

		// Token: 0x04000F99 RID: 3993
		private readonly bool _isSelfAxis;
	}
}
