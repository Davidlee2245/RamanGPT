using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Windows;

namespace MS.Internal
{
	// Token: 0x02000055 RID: 85
	internal abstract class SystemXmlExtensionMethods
	{
		// Token: 0x060003F6 RID: 1014
		internal abstract bool IsXmlNode(object item);

		// Token: 0x060003F7 RID: 1015
		internal abstract bool IsXmlNamespaceManager(object item);

		// Token: 0x060003F8 RID: 1016
		internal abstract bool TryGetValueFromXmlNode(object item, string name, out object value);

		// Token: 0x060003F9 RID: 1017
		internal abstract IComparer PrepareXmlComparer(IEnumerable collection, SortDescriptionCollection sort, CultureInfo culture);

		// Token: 0x060003FA RID: 1018
		internal abstract bool IsEmptyXmlDataCollection(object parent);

		// Token: 0x060003FB RID: 1019
		internal abstract string GetXmlTagName(object item, DependencyObject target);

		// Token: 0x060003FC RID: 1020
		internal abstract object FindXmlNodeWithInnerText(IEnumerable items, object innerText, out int index);

		// Token: 0x060003FD RID: 1021
		internal abstract object GetInnerText(object item);
	}
}
