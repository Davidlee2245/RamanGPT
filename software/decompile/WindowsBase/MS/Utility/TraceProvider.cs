using System;
using System.Globalization;
using MS.Internal;

namespace MS.Utility
{
	// Token: 0x02000029 RID: 41
	internal abstract class TraceProvider
	{
		// Token: 0x060002C2 RID: 706 RVA: 0x0002D4A6 File Offset: 0x0002BAA6
		internal TraceProvider()
		{
			this._registrationHandle = new SecurityCriticalDataForSet<ulong>(0UL);
		}

		// Token: 0x060002C3 RID: 707
		internal abstract void Register(Guid providerGuid);

		// Token: 0x060002C4 RID: 708
		internal unsafe abstract uint EventWrite(EventTrace.Event eventID, EventTrace.Keyword keywords, EventTrace.Level level, int argc, EventData* argv);

		// Token: 0x060002C5 RID: 709 RVA: 0x0002D4BB File Offset: 0x0002BABB
		internal uint TraceEvent(EventTrace.Event eventID, EventTrace.Keyword keywords, EventTrace.Level level)
		{
			return this.TraceEvent(eventID, keywords, level, null);
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0002D4C7 File Offset: 0x0002BAC7
		internal EventTrace.Keyword Keywords
		{
			get
			{
				return this._keywords;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0002D4CF File Offset: 0x0002BACF
		internal EventTrace.Keyword MatchAllKeywords
		{
			get
			{
				return this._matchAllKeyword;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0002D4D7 File Offset: 0x0002BAD7
		internal EventTrace.Level Level
		{
			get
			{
				return this._level;
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0002D4DF File Offset: 0x0002BADF
		internal bool IsEnabled(EventTrace.Keyword keyword, EventTrace.Level level)
		{
			return this._enabled && level <= this._level && (keyword & this._keywords) != (EventTrace.Keyword)0 && (keyword & this._matchAllKeyword) == this._matchAllKeyword;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0002D510 File Offset: 0x0002BB10
		internal unsafe uint TraceEvent(EventTrace.Event eventID, EventTrace.Keyword keywords, EventTrace.Level level, object eventData)
		{
			int argc = 0;
			EventData eventData2;
			eventData2.Size = 0U;
			string text = null;
			byte* dataBuffer = stackalloc byte[(UIntPtr)16];
			if (eventData != null)
			{
				text = TraceProvider.EncodeObject(ref eventData, &eventData2, dataBuffer);
				argc = 1;
			}
			if (eventData2.Size > 65482U)
			{
				return 2U;
			}
			uint result;
			if (text != null)
			{
				char* ptr;
				if (text == null)
				{
					ptr = null;
				}
				else
				{
					fixed (char* ptr2 = text.GetPinnableReference())
					{
						ptr = ptr2;
					}
				}
				char* ptr3 = ptr;
				eventData2.Ptr = ptr3;
				result = this.EventWrite(eventID, keywords, level, argc, &eventData2);
				char* ptr2 = null;
			}
			else
			{
				result = this.EventWrite(eventID, keywords, level, argc, &eventData2);
			}
			return result;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0002D598 File Offset: 0x0002BB98
		internal unsafe uint TraceEvent(EventTrace.Event eventID, EventTrace.Keyword keywords, EventTrace.Level level, params object[] eventPayload)
		{
			int num = eventPayload.Length;
			uint num2 = 0U;
			int num3 = 0;
			int[] array = new int[8];
			string[] array2 = new string[8];
			EventData* ptr = stackalloc EventData[checked(unchecked((UIntPtr)num) * (UIntPtr)sizeof(EventData))];
			EventData* ptr2 = ptr;
			byte* ptr3 = stackalloc byte[(UIntPtr)(16 * num)];
			for (int i = 0; i < num; i++)
			{
				if (eventPayload[i] != null)
				{
					string text = TraceProvider.EncodeObject(ref eventPayload[i], ptr2, ptr3);
					ptr3 += 16;
					num2 = ptr2->Size;
					ptr2++;
					if (text != null)
					{
						array2[num3] = text;
						array[num3] = i;
						num3++;
					}
				}
			}
			if (num2 > 65482U)
			{
				return 2U;
			}
			string text2 = array2[0];
			char* ptr4;
			if (text2 == null)
			{
				ptr4 = null;
			}
			else
			{
				fixed (char* pinnableReference = text2.GetPinnableReference())
				{
					ptr4 = pinnableReference;
				}
			}
			char* ptr5 = ptr4;
			string text3 = array2[1];
			char* ptr6;
			if (text3 == null)
			{
				ptr6 = null;
			}
			else
			{
				fixed (char* pinnableReference2 = text3.GetPinnableReference())
				{
					ptr6 = pinnableReference2;
				}
			}
			char* ptr7 = ptr6;
			string text4 = array2[2];
			char* ptr8;
			if (text4 == null)
			{
				ptr8 = null;
			}
			else
			{
				fixed (char* pinnableReference3 = text4.GetPinnableReference())
				{
					ptr8 = pinnableReference3;
				}
			}
			char* ptr9 = ptr8;
			string text5 = array2[3];
			char* ptr10;
			if (text5 == null)
			{
				ptr10 = null;
			}
			else
			{
				fixed (char* pinnableReference4 = text5.GetPinnableReference())
				{
					ptr10 = pinnableReference4;
				}
			}
			char* ptr11 = ptr10;
			string text6 = array2[4];
			char* ptr12;
			if (text6 == null)
			{
				ptr12 = null;
			}
			else
			{
				fixed (char* pinnableReference5 = text6.GetPinnableReference())
				{
					ptr12 = pinnableReference5;
				}
			}
			char* ptr13 = ptr12;
			string text7 = array2[5];
			char* ptr14;
			if (text7 == null)
			{
				ptr14 = null;
			}
			else
			{
				fixed (char* pinnableReference6 = text7.GetPinnableReference())
				{
					ptr14 = pinnableReference6;
				}
			}
			char* ptr15 = ptr14;
			string text8 = array2[6];
			char* ptr16;
			if (text8 == null)
			{
				ptr16 = null;
			}
			else
			{
				fixed (char* pinnableReference7 = text8.GetPinnableReference())
				{
					ptr16 = pinnableReference7;
				}
			}
			char* ptr17 = ptr16;
			string text9 = array2[7];
			char* ptr18;
			if (text9 == null)
			{
				ptr18 = null;
			}
			else
			{
				fixed (char* pinnableReference8 = text9.GetPinnableReference())
				{
					ptr18 = pinnableReference8;
				}
			}
			char* ptr19 = ptr18;
			ptr2 = ptr;
			if (array2[0] != null)
			{
				ptr2[array[0]].Ptr = ptr5;
			}
			if (array2[1] != null)
			{
				ptr2[array[1]].Ptr = ptr7;
			}
			if (array2[2] != null)
			{
				ptr2[array[2]].Ptr = ptr9;
			}
			if (array2[3] != null)
			{
				ptr2[array[3]].Ptr = ptr11;
			}
			if (array2[4] != null)
			{
				ptr2[array[4]].Ptr = ptr13;
			}
			if (array2[5] != null)
			{
				ptr2[array[5]].Ptr = ptr15;
			}
			if (array2[6] != null)
			{
				ptr2[array[6]].Ptr = ptr17;
			}
			if (array2[7] != null)
			{
				ptr2[array[7]].Ptr = ptr19;
			}
			return this.EventWrite(eventID, keywords, level, num, ptr);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0002D7EC File Offset: 0x0002BDEC
		private unsafe static string EncodeObject(ref object data, EventData* dataDescriptor, byte* dataBuffer)
		{
			dataDescriptor->Reserved = 0U;
			string text = data as string;
			if (text != null)
			{
				dataDescriptor->Size = (uint)((text.Length + 1) * 2);
				return text;
			}
			Type type = data.GetType();
			if (type.IsEnum)
			{
				data = Convert.ChangeType(data, Enum.GetUnderlyingType(type), CultureInfo.InvariantCulture);
			}
			if (data is IntPtr)
			{
				dataDescriptor->Size = (uint)sizeof(IntPtr);
				*(IntPtr*)dataBuffer = (IntPtr)data;
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is int)
			{
				dataDescriptor->Size = 4U;
				*(int*)dataBuffer = (int)data;
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is long)
			{
				dataDescriptor->Size = 8U;
				*(long*)dataBuffer = (long)data;
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is uint)
			{
				dataDescriptor->Size = 4U;
				*(int*)dataBuffer = (int)((uint)data);
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is ulong)
			{
				dataDescriptor->Size = 8U;
				*(long*)dataBuffer = (long)((ulong)data);
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is char)
			{
				dataDescriptor->Size = 2U;
				*(short*)dataBuffer = (short)((char)data);
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is byte)
			{
				dataDescriptor->Size = 1U;
				*dataBuffer = (byte)data;
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is short)
			{
				dataDescriptor->Size = 2U;
				*(short*)dataBuffer = (short)data;
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is sbyte)
			{
				dataDescriptor->Size = 1U;
				*dataBuffer = (byte)((sbyte)data);
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is ushort)
			{
				dataDescriptor->Size = 2U;
				*(short*)dataBuffer = (short)((ushort)data);
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is float)
			{
				dataDescriptor->Size = 4U;
				*(float*)dataBuffer = (float)data;
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is double)
			{
				dataDescriptor->Size = 8U;
				*(double*)dataBuffer = (double)data;
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is bool)
			{
				dataDescriptor->Size = 1U;
				*dataBuffer = (((bool)data) ? 1 : 0);
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is Guid)
			{
				dataDescriptor->Size = (uint)sizeof(Guid);
				*(Guid*)dataBuffer = (Guid)data;
				dataDescriptor->Ptr = dataBuffer;
			}
			else if (data is decimal)
			{
				dataDescriptor->Size = 16U;
				*(decimal*)dataBuffer = (decimal)data;
				dataDescriptor->Ptr = dataBuffer;
			}
			else
			{
				if (!(data is bool))
				{
					text = data.ToString();
					dataDescriptor->Size = (uint)((text.Length + 1) * 2);
					return text;
				}
				dataDescriptor->Size = 1U;
				*dataBuffer = (((bool)data) ? 1 : 0);
				dataDescriptor->Ptr = dataBuffer;
			}
			return null;
		}

		// Token: 0x0400080B RID: 2059
		protected bool _enabled;

		// Token: 0x0400080C RID: 2060
		protected EventTrace.Level _level;

		// Token: 0x0400080D RID: 2061
		protected EventTrace.Keyword _keywords;

		// Token: 0x0400080E RID: 2062
		protected EventTrace.Keyword _matchAllKeyword;

		// Token: 0x0400080F RID: 2063
		protected SecurityCriticalDataForSet<ulong> _registrationHandle;

		// Token: 0x04000810 RID: 2064
		private const int s_basicTypeAllocationBufferSize = 16;

		// Token: 0x04000811 RID: 2065
		private const int s_traceEventMaximumSize = 65482;

		// Token: 0x04000812 RID: 2066
		private const int s_etwMaxNumberArguments = 32;

		// Token: 0x04000813 RID: 2067
		private const int s_etwAPIMaxStringCount = 8;

		// Token: 0x04000814 RID: 2068
		private const int ErrorEventTooBig = 2;
	}
}
