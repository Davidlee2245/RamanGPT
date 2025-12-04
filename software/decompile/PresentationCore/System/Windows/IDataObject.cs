using System;

namespace System.Windows
{
	// Token: 0x02000424 RID: 1060
	public interface IDataObject
	{
		// Token: 0x06002D63 RID: 11619
		object GetData(string format);

		// Token: 0x06002D64 RID: 11620
		object GetData(Type format);

		// Token: 0x06002D65 RID: 11621
		object GetData(string format, bool autoConvert);

		// Token: 0x06002D66 RID: 11622
		bool GetDataPresent(string format);

		// Token: 0x06002D67 RID: 11623
		bool GetDataPresent(Type format);

		// Token: 0x06002D68 RID: 11624
		bool GetDataPresent(string format, bool autoConvert);

		// Token: 0x06002D69 RID: 11625
		string[] GetFormats();

		// Token: 0x06002D6A RID: 11626
		string[] GetFormats(bool autoConvert);

		// Token: 0x06002D6B RID: 11627
		void SetData(object data);

		// Token: 0x06002D6C RID: 11628
		void SetData(string format, object data);

		// Token: 0x06002D6D RID: 11629
		void SetData(Type format, object data);

		// Token: 0x06002D6E RID: 11630
		void SetData(string format, object data, bool autoConvert);
	}
}
