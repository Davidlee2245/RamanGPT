using System;
using System.Collections.Generic;

namespace System.Xaml
{
	// Token: 0x0200000F RID: 15
	public interface IAttachedPropertyStore
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000051 RID: 81
		int PropertyCount { get; }

		// Token: 0x06000052 RID: 82
		void CopyPropertiesTo(KeyValuePair<AttachableMemberIdentifier, object>[] array, int index);

		// Token: 0x06000053 RID: 83
		bool RemoveProperty(AttachableMemberIdentifier attachableMemberIdentifier);

		// Token: 0x06000054 RID: 84
		void SetProperty(AttachableMemberIdentifier attachableMemberIdentifier, object value);

		// Token: 0x06000055 RID: 85
		bool TryGetProperty(AttachableMemberIdentifier attachableMemberIdentifier, out object value);
	}
}
