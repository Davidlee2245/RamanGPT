using System;
using System.Runtime.Serialization;
using MS.Internal.Security.RightsManagement;
using MS.Internal.WindowsBase;

namespace System.Security.RightsManagement
{
	// Token: 0x0200010B RID: 267
	[Serializable]
	public class RightsManagementException : Exception
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x0004326D File Offset: 0x0004186D
		public RightsManagementException() : base(SR.Get("RmExceptionGenericMessage"))
		{
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0004327F File Offset: 0x0004187F
		public RightsManagementException(string message) : base(message)
		{
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00043288 File Offset: 0x00041888
		public RightsManagementException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00043292 File Offset: 0x00041892
		public RightsManagementException(RightsManagementFailureCode failureCode) : base(Errors.GetLocalizedFailureCodeMessageWithDefault(failureCode))
		{
			this._failureCode = failureCode;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x000432A7 File Offset: 0x000418A7
		public RightsManagementException(RightsManagementFailureCode failureCode, string message) : base(message)
		{
			this._failureCode = failureCode;
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x000432B7 File Offset: 0x000418B7
		public RightsManagementException(RightsManagementFailureCode failureCode, Exception innerException) : base(Errors.GetLocalizedFailureCodeMessageWithDefault(failureCode), innerException)
		{
			this._failureCode = failureCode;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x000432CD File Offset: 0x000418CD
		public RightsManagementException(RightsManagementFailureCode failureCode, string message, Exception innerException) : base(message, innerException)
		{
			this._failureCode = failureCode;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x000432DE File Offset: 0x000418DE
		protected RightsManagementException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this._failureCode = (RightsManagementFailureCode)info.GetInt32("FailureCode");
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x000432F9 File Offset: 0x000418F9
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("FailureCode", (int)this._failureCode);
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00043322 File Offset: 0x00041922
		public RightsManagementFailureCode FailureCode
		{
			get
			{
				return this._failureCode;
			}
		}

		// Token: 0x04001043 RID: 4163
		private RightsManagementFailureCode _failureCode;

		// Token: 0x04001044 RID: 4164
		private const string _serializationFailureCodeAttributeName = "FailureCode";
	}
}
