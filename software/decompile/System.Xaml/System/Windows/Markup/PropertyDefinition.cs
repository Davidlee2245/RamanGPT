using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xaml;
using System.Xaml.Schema;

namespace System.Windows.Markup
{
	// Token: 0x0200009C RID: 156
	public class PropertyDefinition : MemberDefinition
	{
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x000324EC File Offset: 0x000312EC
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x000324F4 File Offset: 0x000312F4
		public override string Name { get; set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x000324FD File Offset: 0x000312FD
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x00032505 File Offset: 0x00031305
		[TypeConverter(typeof(XamlTypeTypeConverter))]
		public XamlType Type { get; set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x0003250E File Offset: 0x0003130E
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x00032516 File Offset: 0x00031316
		[DefaultValue(null)]
		public string Modifier { get; set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0003251F File Offset: 0x0003131F
		public IList<Attribute> Attributes
		{
			get
			{
				if (this.attributes == null)
				{
					this.attributes = new List<Attribute>();
				}
				return this.attributes;
			}
		}

		// Token: 0x040003A0 RID: 928
		private IList<Attribute> attributes;
	}
}
