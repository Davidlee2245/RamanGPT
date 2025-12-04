using System;
using System.ComponentModel;
using System.Globalization;
using System.Xaml;

namespace System.Windows.Markup
{
	// Token: 0x020000A9 RID: 169
	public class XamlSetTypeConverterEventArgs : XamlSetValueEventArgs
	{
		// Token: 0x06000740 RID: 1856 RVA: 0x00032EB1 File Offset: 0x00031CB1
		public XamlSetTypeConverterEventArgs(XamlMember member, TypeConverter typeConverter, object value, ITypeDescriptorContext serviceProvider, CultureInfo cultureInfo) : base(member, value)
		{
			this.TypeConverter = typeConverter;
			this.ServiceProvider = serviceProvider;
			this.CultureInfo = cultureInfo;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00032ED2 File Offset: 0x00031CD2
		internal XamlSetTypeConverterEventArgs(XamlMember member, TypeConverter typeConverter, object value, ITypeDescriptorContext serviceProvider, CultureInfo cultureInfo, object targetObject) : this(member, typeConverter, value, serviceProvider, cultureInfo)
		{
			this.TargetObject = targetObject;
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00032EE9 File Offset: 0x00031CE9
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x00032EF1 File Offset: 0x00031CF1
		public TypeConverter TypeConverter { get; private set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x00032EFA File Offset: 0x00031CFA
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x00032F02 File Offset: 0x00031D02
		public ITypeDescriptorContext ServiceProvider { get; private set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x00032F0B File Offset: 0x00031D0B
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x00032F13 File Offset: 0x00031D13
		public CultureInfo CultureInfo { get; private set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00032F1C File Offset: 0x00031D1C
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x00032F24 File Offset: 0x00031D24
		internal object TargetObject { get; private set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00032F2D File Offset: 0x00031D2D
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x00032F35 File Offset: 0x00031D35
		internal XamlType CurrentType { get; set; }

		// Token: 0x0600074C RID: 1868 RVA: 0x00032F40 File Offset: 0x00031D40
		public override void CallBase()
		{
			if (this.CurrentType != null)
			{
				XamlType baseType = this.CurrentType.BaseType;
				if (baseType != null)
				{
					this.CurrentType = baseType;
					if (baseType.SetTypeConverterHandler != null)
					{
						baseType.SetTypeConverterHandler(this.TargetObject, this);
					}
				}
			}
		}
	}
}
