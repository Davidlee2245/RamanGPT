using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005A9 RID: 1449
	internal class ElementAccessor : Accessor
	{
		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06003BEB RID: 15339 RVA: 0x001973A6 File Offset: 0x00195FA6
		// (set) Token: 0x06003BEC RID: 15340 RVA: 0x001973AE File Offset: 0x00195FAE
		internal bool IsSoap
		{
			get
			{
				return this._isSoap;
			}
			set
			{
				this._isSoap = value;
			}
		}

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06003BED RID: 15341 RVA: 0x001973B7 File Offset: 0x00195FB7
		// (set) Token: 0x06003BEE RID: 15342 RVA: 0x001973BF File Offset: 0x00195FBF
		internal bool IsNullable
		{
			get
			{
				return this._nullable;
			}
			set
			{
				this._nullable = value;
			}
		}

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06003BEF RID: 15343 RVA: 0x001973C8 File Offset: 0x00195FC8
		// (set) Token: 0x06003BF0 RID: 15344 RVA: 0x001973D0 File Offset: 0x00195FD0
		internal bool IsUnbounded
		{
			get
			{
				return this._unbounded;
			}
			set
			{
				this._unbounded = value;
			}
		}

		// Token: 0x06003BF1 RID: 15345 RVA: 0x001973DC File Offset: 0x00195FDC
		internal ElementAccessor Clone()
		{
			return new ElementAccessor
			{
				_nullable = this._nullable,
				IsTopLevelInSchema = base.IsTopLevelInSchema,
				Form = base.Form,
				_isSoap = this._isSoap,
				Name = this.Name,
				Default = base.Default,
				Namespace = base.Namespace,
				Mapping = base.Mapping,
				Any = base.Any
			};
		}

		// Token: 0x04002107 RID: 8455
		private bool _nullable;

		// Token: 0x04002108 RID: 8456
		private bool _isSoap;

		// Token: 0x04002109 RID: 8457
		private bool _unbounded;
	}
}
