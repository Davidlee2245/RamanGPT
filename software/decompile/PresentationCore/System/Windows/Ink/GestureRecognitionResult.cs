using System;

namespace System.Windows.Ink
{
	// Token: 0x02000385 RID: 901
	public class GestureRecognitionResult
	{
		// Token: 0x06002515 RID: 9493 RVA: 0x00107714 File Offset: 0x00105D14
		internal GestureRecognitionResult(RecognitionConfidence confidence, ApplicationGesture gesture)
		{
			this._confidence = confidence;
			this._gesture = gesture;
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06002516 RID: 9494 RVA: 0x0010772A File Offset: 0x00105D2A
		public RecognitionConfidence RecognitionConfidence
		{
			get
			{
				return this._confidence;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06002517 RID: 9495 RVA: 0x00107732 File Offset: 0x00105D32
		public ApplicationGesture ApplicationGesture
		{
			get
			{
				return this._gesture;
			}
		}

		// Token: 0x0400186D RID: 6253
		private RecognitionConfidence _confidence;

		// Token: 0x0400186E RID: 6254
		private ApplicationGesture _gesture;
	}
}
