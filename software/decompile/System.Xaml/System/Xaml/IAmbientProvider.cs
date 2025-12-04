using System;
using System.Collections.Generic;

namespace System.Xaml
{
	// Token: 0x0200000D RID: 13
	public interface IAmbientProvider
	{
		// Token: 0x06000049 RID: 73
		AmbientPropertyValue GetFirstAmbientValue(IEnumerable<XamlType> ceilingTypes, params XamlMember[] properties);

		// Token: 0x0600004A RID: 74
		object GetFirstAmbientValue(params XamlType[] types);

		// Token: 0x0600004B RID: 75
		IEnumerable<AmbientPropertyValue> GetAllAmbientValues(IEnumerable<XamlType> ceilingTypes, params XamlMember[] properties);

		// Token: 0x0600004C RID: 76
		IEnumerable<object> GetAllAmbientValues(params XamlType[] types);

		// Token: 0x0600004D RID: 77
		IEnumerable<AmbientPropertyValue> GetAllAmbientValues(IEnumerable<XamlType> ceilingTypes, bool searchLiveStackOnly, IEnumerable<XamlType> types, params XamlMember[] properties);
	}
}
