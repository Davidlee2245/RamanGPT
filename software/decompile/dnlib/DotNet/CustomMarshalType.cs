using System;

namespace dnlib.DotNet
{
	// Token: 0x020000DA RID: 218
	public sealed class CustomMarshalType : MarshalType
	{
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x00018883 File Offset: 0x00016A83
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x0001888B File Offset: 0x00016A8B
		public UTF8String Guid
		{
			get
			{
				return this.guid;
			}
			set
			{
				this.guid = value;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x00018894 File Offset: 0x00016A94
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x0001889C File Offset: 0x00016A9C
		public UTF8String NativeTypeName
		{
			get
			{
				return this.nativeTypeName;
			}
			set
			{
				this.nativeTypeName = value;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x000188A5 File Offset: 0x00016AA5
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x000188AD File Offset: 0x00016AAD
		public ITypeDefOrRef CustomMarshaler
		{
			get
			{
				return this.custMarshaler;
			}
			set
			{
				this.custMarshaler = value;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x000188B6 File Offset: 0x00016AB6
		// (set) Token: 0x0600094D RID: 2381 RVA: 0x000188BE File Offset: 0x00016ABE
		public UTF8String Cookie
		{
			get
			{
				return this.cookie;
			}
			set
			{
				this.cookie = value;
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x000188C7 File Offset: 0x00016AC7
		public CustomMarshalType() : this(null, null, null, null)
		{
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x000188D3 File Offset: 0x00016AD3
		public CustomMarshalType(UTF8String guid) : this(guid, null, null, null)
		{
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x000188DF File Offset: 0x00016ADF
		public CustomMarshalType(UTF8String guid, UTF8String nativeTypeName) : this(guid, nativeTypeName, null, null)
		{
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x000188EB File Offset: 0x00016AEB
		public CustomMarshalType(UTF8String guid, UTF8String nativeTypeName, ITypeDefOrRef custMarshaler) : this(guid, nativeTypeName, custMarshaler, null)
		{
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x000188F7 File Offset: 0x00016AF7
		public CustomMarshalType(UTF8String guid, UTF8String nativeTypeName, ITypeDefOrRef custMarshaler, UTF8String cookie) : base(NativeType.CustomMarshaler)
		{
			this.guid = guid;
			this.nativeTypeName = nativeTypeName;
			this.custMarshaler = custMarshaler;
			this.cookie = cookie;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00018920 File Offset: 0x00016B20
		public override string ToString()
		{
			return string.Format("{0} ({1}, {2}, {3}, {4})", new object[]
			{
				this.nativeType,
				this.guid,
				this.nativeTypeName,
				this.custMarshaler,
				this.cookie
			});
		}

		// Token: 0x040002E6 RID: 742
		private UTF8String guid;

		// Token: 0x040002E7 RID: 743
		private UTF8String nativeTypeName;

		// Token: 0x040002E8 RID: 744
		private ITypeDefOrRef custMarshaler;

		// Token: 0x040002E9 RID: 745
		private UTF8String cookie;
	}
}
