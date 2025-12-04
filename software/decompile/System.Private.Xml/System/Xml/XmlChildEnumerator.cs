using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x0200024E RID: 590
	internal sealed class XmlChildEnumerator : IEnumerator
	{
		// Token: 0x0600190E RID: 6414 RVA: 0x000E883A File Offset: 0x000E743A
		internal XmlChildEnumerator(XmlNode container)
		{
			this.container = container;
			this.child = container.FirstChild;
			this.isFirst = true;
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x000E885C File Offset: 0x000E745C
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x000E8864 File Offset: 0x000E7464
		internal bool MoveNext()
		{
			if (this.isFirst)
			{
				this.child = this.container.FirstChild;
				this.isFirst = false;
			}
			else if (this.child != null)
			{
				this.child = this.child.NextSibling;
			}
			return this.child != null;
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x000E88B5 File Offset: 0x000E74B5
		void IEnumerator.Reset()
		{
			this.isFirst = true;
			this.child = this.container.FirstChild;
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x000E88CF File Offset: 0x000E74CF
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x000E88D7 File Offset: 0x000E74D7
		internal XmlNode Current
		{
			get
			{
				if (this.isFirst || this.child == null)
				{
					throw new InvalidOperationException(SR.Xml_InvalidOperation);
				}
				return this.child;
			}
		}

		// Token: 0x04000D3F RID: 3391
		internal XmlNode container;

		// Token: 0x04000D40 RID: 3392
		internal XmlNode child;

		// Token: 0x04000D41 RID: 3393
		internal bool isFirst;
	}
}
