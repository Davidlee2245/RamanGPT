using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace dnSpy.Settings
{
	// Token: 0x020001E0 RID: 480
	internal sealed class SectionAttributes
	{
		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x000499F4 File Offset: 0x00047BF4
		[TupleElementNames(new string[]
		{
			"key",
			"value"
		})]
		public ValueTuple<string, string>[] Attributes
		{
			[return: TupleElementNames(new string[]
			{
				"key",
				"value"
			})]
			get
			{
				object obj = this.lockObj;
				ValueTuple<string, string>[] result;
				lock (obj)
				{
					result = (from a in this.attributes
					select new ValueTuple<string, string>(a.Key, a.Value)).ToArray<ValueTuple<string, string>>();
				}
				return result;
			}
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x00049A60 File Offset: 0x00047C60
		public SectionAttributes()
		{
			this.lockObj = new object();
			this.attributes = new Dictionary<string, string>(StringComparer.Ordinal);
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x00049A84 File Offset: 0x00047C84
		public T Attribute<T>(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			object obj = this.lockObj;
			string stringValue;
			lock (obj)
			{
				if (!this.attributes.TryGetValue(name, out stringValue))
				{
					return default(T);
				}
			}
			TypeConverter c = TypeDescriptor.GetConverter(typeof(T));
			try
			{
				return (T)((object)c.ConvertFromInvariantString(stringValue));
			}
			catch (FormatException)
			{
			}
			catch (NotSupportedException)
			{
			}
			return default(T);
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x00049B38 File Offset: 0x00047D38
		public void Attribute<T>(string name, T value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			string stringValue = TypeDescriptor.GetConverter(typeof(T)).ConvertToInvariantString(value);
			object obj = this.lockObj;
			lock (obj)
			{
				this.attributes[name] = stringValue;
			}
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x00049BA8 File Offset: 0x00047DA8
		public void RemoveAttribute(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			object obj = this.lockObj;
			lock (obj)
			{
				this.attributes.Remove(name);
			}
		}

		// Token: 0x040006EC RID: 1772
		private readonly object lockObj;

		// Token: 0x040006ED RID: 1773
		private readonly Dictionary<string, string> attributes;
	}
}
