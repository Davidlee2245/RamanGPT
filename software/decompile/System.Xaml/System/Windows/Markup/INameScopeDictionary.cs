using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Windows.Markup
{
	// Token: 0x02000090 RID: 144
	public interface INameScopeDictionary : INameScope, IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
	}
}
