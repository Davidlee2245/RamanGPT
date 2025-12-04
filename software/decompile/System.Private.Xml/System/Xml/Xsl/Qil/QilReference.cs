using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000543 RID: 1347
	internal class QilReference : QilNode
	{
		// Token: 0x06003649 RID: 13897 RVA: 0x00179A75 File Offset: 0x00178675
		public QilReference(QilNodeType nodeType) : base(nodeType)
		{
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x0600364A RID: 13898 RVA: 0x00179A7E File Offset: 0x0017867E
		// (set) Token: 0x0600364B RID: 13899 RVA: 0x00179A86 File Offset: 0x00178686
		public string DebugName
		{
			get
			{
				return this._debugName;
			}
			[param: DisallowNull]
			set
			{
				if (value.Length > 1000)
				{
					value = value.Substring(0, 1000);
				}
				this._debugName = value;
			}
		}

		// Token: 0x04001E02 RID: 7682
		private string _debugName;
	}
}
