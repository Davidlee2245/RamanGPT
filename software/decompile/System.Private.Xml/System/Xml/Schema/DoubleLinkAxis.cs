using System;
using System.Diagnostics.CodeAnalysis;
using MS.Internal.Xml.XPath;

namespace System.Xml.Schema
{
	// Token: 0x020002B0 RID: 688
	internal class DoubleLinkAxis : Axis
	{
		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001CFB RID: 7419 RVA: 0x00101F4C File Offset: 0x00100B4C
		// (set) Token: 0x06001CFC RID: 7420 RVA: 0x00101F54 File Offset: 0x00100B54
		internal Axis Next
		{
			get
			{
				return this.next;
			}
			set
			{
				this.next = value;
			}
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x00101F60 File Offset: 0x00100B60
		internal DoubleLinkAxis(Axis axis, DoubleLinkAxis inputaxis) : base(axis.TypeOfAxis, inputaxis, axis.Prefix, axis.Name, axis.NodeType)
		{
			this.next = null;
			base.Urn = axis.Urn;
			this.abbrAxis = axis.AbbrAxis;
			if (inputaxis != null)
			{
				inputaxis.Next = this;
			}
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x00101FB5 File Offset: 0x00100BB5
		[return: NotNullIfNotNull("axis")]
		internal static DoubleLinkAxis ConvertTree(Axis axis)
		{
			if (axis == null)
			{
				return null;
			}
			return new DoubleLinkAxis(axis, DoubleLinkAxis.ConvertTree((Axis)axis.Input));
		}

		// Token: 0x04000F94 RID: 3988
		internal Axis next;
	}
}
