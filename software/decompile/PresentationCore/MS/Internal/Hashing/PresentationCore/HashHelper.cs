using System;
using System.Windows.Ink;
using System.Windows.Media;

namespace MS.Internal.Hashing.PresentationCore
{
	// Token: 0x02000387 RID: 903
	internal static class HashHelper
	{
		// Token: 0x0600251A RID: 9498 RVA: 0x001077DC File Offset: 0x00105DDC
		static HashHelper()
		{
			HashHelper.Initialize();
			Type[] types = new Type[]
			{
				typeof(CharacterMetrics),
				typeof(ExtendedProperty),
				typeof(FamilyTypeface),
				typeof(NumberSubstitution)
			};
			BaseHashHelper.RegisterTypes(typeof(HashHelper).Assembly, types);
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x0010783E File Offset: 0x00105E3E
		internal static bool HasReliableHashCode(object item)
		{
			return BaseHashHelper.HasReliableHashCode(item);
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x00087B63 File Offset: 0x00086163
		internal static void Initialize()
		{
		}
	}
}
