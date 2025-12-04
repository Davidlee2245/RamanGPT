using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x020005FB RID: 1531
	[Nullable(0)]
	[NullableContext(1)]
	public class SoapAttributeOverrides
	{
		// Token: 0x06003DE6 RID: 15846 RVA: 0x001A19C1 File Offset: 0x001A05C1
		public void Add(Type type, [Nullable(2)] SoapAttributes attributes)
		{
			this.Add(type, string.Empty, attributes);
		}

		// Token: 0x06003DE7 RID: 15847 RVA: 0x001A19D0 File Offset: 0x001A05D0
		public void Add(Type type, string member, [Nullable(2)] SoapAttributes attributes)
		{
			Hashtable hashtable = (Hashtable)this._types[type];
			if (hashtable == null)
			{
				hashtable = new Hashtable();
				this._types.Add(type, hashtable);
			}
			else if (hashtable[member] != null)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlMultipleAttributeOverrides, type.FullName, member));
			}
			hashtable.Add(member, attributes);
		}

		// Token: 0x17000F50 RID: 3920
		[Nullable(2)]
		public SoapAttributes this[Type type]
		{
			[return: Nullable(2)]
			get
			{
				return this[type, string.Empty];
			}
		}

		// Token: 0x17000F51 RID: 3921
		[Nullable(2)]
		public SoapAttributes this[Type type, string member]
		{
			[return: Nullable(2)]
			get
			{
				Hashtable hashtable = (Hashtable)this._types[type];
				if (hashtable == null)
				{
					return null;
				}
				return (SoapAttributes)hashtable[member];
			}
		}

		// Token: 0x040021D9 RID: 8665
		private readonly Hashtable _types = new Hashtable();
	}
}
