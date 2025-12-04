using System;
using System.Xaml;

namespace System.Windows.Markup
{
	// Token: 0x020000B1 RID: 177
	[ContentProperty("Name")]
	public class Reference : MarkupExtension
	{
		// Token: 0x0600076A RID: 1898 RVA: 0x000324E4 File Offset: 0x000312E4
		public Reference()
		{
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00033375 File Offset: 0x00032175
		public Reference(string name)
		{
			this.Name = name;
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00033384 File Offset: 0x00032184
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x0003338C File Offset: 0x0003218C
		[ConstructorArgument("name")]
		public string Name { get; set; }

		// Token: 0x0600076E RID: 1902 RVA: 0x00033398 File Offset: 0x00032198
		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			if (serviceProvider == null)
			{
				throw new ArgumentNullException("serviceProvider");
			}
			IXamlNameResolver xamlNameResolver = serviceProvider.GetService(typeof(IXamlNameResolver)) as IXamlNameResolver;
			if (xamlNameResolver == null)
			{
				throw new InvalidOperationException(SR.Get("MissingNameResolver"));
			}
			if (string.IsNullOrEmpty(this.Name))
			{
				throw new InvalidOperationException(SR.Get("MustHaveName"));
			}
			object obj = xamlNameResolver.Resolve(this.Name);
			if (obj == null)
			{
				string[] names = new string[]
				{
					this.Name
				};
				obj = xamlNameResolver.GetFixupToken(names, true);
			}
			return obj;
		}
	}
}
