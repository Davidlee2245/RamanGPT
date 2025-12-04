using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x020000AC RID: 172
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class XmlnsCompatibleWithAttribute : Attribute
	{
		// Token: 0x06000755 RID: 1877 RVA: 0x00032FDF File Offset: 0x00031DDF
		public XmlnsCompatibleWithAttribute(string oldNamespace, string newNamespace)
		{
			if (oldNamespace == null)
			{
				throw new ArgumentNullException("oldNamespace");
			}
			this.OldNamespace = oldNamespace;
			if (newNamespace == null)
			{
				throw new ArgumentNullException("newNamespace");
			}
			this.NewNamespace = newNamespace;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x00033013 File Offset: 0x00031E13
		public string OldNamespace { get; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x0003301B File Offset: 0x00031E1B
		public string NewNamespace { get; }
	}
}
