using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000648 RID: 1608
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class XmlSerializerImplementation
	{
		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x0600433A RID: 17210 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual XmlSerializationReader Reader
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x0600433B RID: 17211 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual XmlSerializationWriter Writer
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x0600433C RID: 17212 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual Hashtable ReadMethods
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x0600433D RID: 17213 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual Hashtable WriteMethods
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x0600433E RID: 17214 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual Hashtable TypedSerializers
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600433F RID: 17215 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual bool CanSerialize(Type type)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004340 RID: 17216 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual XmlSerializer GetSerializer(Type type)
		{
			throw new NotSupportedException();
		}
	}
}
