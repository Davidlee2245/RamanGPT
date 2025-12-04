using System;
using System.Xaml;

namespace System.Windows.Markup
{
	// Token: 0x020000A7 RID: 167
	public class XamlSetMarkupExtensionEventArgs : XamlSetValueEventArgs
	{
		// Token: 0x06000733 RID: 1843 RVA: 0x00032DD9 File Offset: 0x00031BD9
		public XamlSetMarkupExtensionEventArgs(XamlMember member, MarkupExtension value, IServiceProvider serviceProvider) : base(member, value)
		{
			this.ServiceProvider = serviceProvider;
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x00032DEA File Offset: 0x00031BEA
		public MarkupExtension MarkupExtension
		{
			get
			{
				return base.Value as MarkupExtension;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x00032DF7 File Offset: 0x00031BF7
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x00032DFF File Offset: 0x00031BFF
		public IServiceProvider ServiceProvider { get; private set; }

		// Token: 0x06000737 RID: 1847 RVA: 0x00032E08 File Offset: 0x00031C08
		internal XamlSetMarkupExtensionEventArgs(XamlMember member, MarkupExtension value, IServiceProvider serviceProvider, object targetObject) : this(member, value, serviceProvider)
		{
			this.TargetObject = targetObject;
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00032E1B File Offset: 0x00031C1B
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x00032E23 File Offset: 0x00031C23
		internal XamlType CurrentType { get; set; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x00032E2C File Offset: 0x00031C2C
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x00032E34 File Offset: 0x00031C34
		internal object TargetObject { get; private set; }

		// Token: 0x0600073C RID: 1852 RVA: 0x00032E40 File Offset: 0x00031C40
		public override void CallBase()
		{
			if (this.CurrentType != null)
			{
				XamlType baseType = this.CurrentType.BaseType;
				if (baseType != null)
				{
					this.CurrentType = baseType;
					if (baseType.SetMarkupExtensionHandler != null)
					{
						baseType.SetMarkupExtensionHandler(this.TargetObject, this);
					}
				}
			}
		}
	}
}
