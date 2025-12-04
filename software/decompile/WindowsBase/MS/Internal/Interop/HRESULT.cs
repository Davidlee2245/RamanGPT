using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

namespace MS.Internal.Interop
{
	// Token: 0x02000086 RID: 134
	[StructLayout(LayoutKind.Explicit)]
	internal struct HRESULT
	{
		// Token: 0x06000533 RID: 1331 RVA: 0x00035D92 File Offset: 0x00034392
		public HRESULT(uint i)
		{
			this._value = i;
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00035D9B File Offset: 0x0003439B
		public static HRESULT Make(bool severe, Facility facility, int code)
		{
			return new HRESULT((uint)((severe ? ((Facility)(-2147483648)) : Facility.Null) | (int)facility << 16 | (Facility)code));
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00035DB4 File Offset: 0x000343B4
		public Facility Facility
		{
			get
			{
				return HRESULT.GetFacility((int)this._value);
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00035DC1 File Offset: 0x000343C1
		public static Facility GetFacility(int errorCode)
		{
			return (Facility)(errorCode >> 16 & 8191);
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00035DCD File Offset: 0x000343CD
		public int Code
		{
			get
			{
				return HRESULT.GetCode((int)this._value);
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00035DDA File Offset: 0x000343DA
		public static int GetCode(int error)
		{
			return error & 65535;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00035DE4 File Offset: 0x000343E4
		public override string ToString()
		{
			foreach (FieldInfo fieldInfo in typeof(HRESULT).GetFields(BindingFlags.Static | BindingFlags.Public))
			{
				if (fieldInfo.FieldType == typeof(HRESULT) && (HRESULT)fieldInfo.GetValue(null) == this)
				{
					return fieldInfo.Name;
				}
			}
			if (this.Facility == Facility.Win32)
			{
				foreach (FieldInfo fieldInfo2 in typeof(Win32Error).GetFields(BindingFlags.Static | BindingFlags.Public))
				{
					if (fieldInfo2.FieldType == typeof(Win32Error) && (HRESULT)((Win32Error)fieldInfo2.GetValue(null)) == this)
					{
						return "HRESULT_FROM_WIN32(" + fieldInfo2.Name + ")";
					}
				}
			}
			return string.Format(CultureInfo.InvariantCulture, "0x{0:X8}", this._value);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00035EE0 File Offset: 0x000344E0
		public override bool Equals(object obj)
		{
			bool result;
			try
			{
				result = (((HRESULT)obj)._value == this._value);
			}
			catch (InvalidCastException)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00035F1C File Offset: 0x0003451C
		public override int GetHashCode()
		{
			return this._value.GetHashCode();
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00035F29 File Offset: 0x00034529
		public static bool operator ==(HRESULT hrLeft, HRESULT hrRight)
		{
			return hrLeft._value == hrRight._value;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00035F39 File Offset: 0x00034539
		public static bool operator !=(HRESULT hrLeft, HRESULT hrRight)
		{
			return !(hrLeft == hrRight);
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x00035F45 File Offset: 0x00034545
		public bool Succeeded
		{
			get
			{
				return this._value >= 0U;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00035F53 File Offset: 0x00034553
		public bool Failed
		{
			get
			{
				return this._value < 0U;
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00035F5E File Offset: 0x0003455E
		public void ThrowIfFailed()
		{
			this.ThrowIfFailed(null);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00035F68 File Offset: 0x00034568
		public void ThrowIfFailed(string message)
		{
			Exception exception = this.GetException(message);
			if (exception != null)
			{
				throw exception;
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00035F82 File Offset: 0x00034582
		public Exception GetException()
		{
			return this.GetException(null);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00035F8C File Offset: 0x0003458C
		public Exception GetException(string message)
		{
			if (!this.Failed)
			{
				return null;
			}
			Exception ex = Marshal.GetExceptionForHR((int)this._value, new IntPtr(-1));
			if (ex.GetType() == typeof(COMException))
			{
				if (this.Facility == Facility.Win32)
				{
					if (string.IsNullOrEmpty(message))
					{
						ex = new Win32Exception(this.Code);
					}
					else
					{
						ex = new Win32Exception(this.Code, message);
					}
				}
				else
				{
					ex = new COMException(message ?? ex.Message, (int)this._value);
				}
			}
			else if (!string.IsNullOrEmpty(message))
			{
				ConstructorInfo constructor = ex.GetType().GetConstructor(new Type[]
				{
					typeof(string)
				});
				if (null != constructor)
				{
					ex = (constructor.Invoke(new object[]
					{
						message
					}) as Exception);
				}
			}
			return ex;
		}

		// Token: 0x040009A5 RID: 2469
		[FieldOffset(0)]
		private readonly uint _value;

		// Token: 0x040009A6 RID: 2470
		public static readonly HRESULT S_OK = new HRESULT(0U);

		// Token: 0x040009A7 RID: 2471
		public static readonly HRESULT S_FALSE = new HRESULT(1U);

		// Token: 0x040009A8 RID: 2472
		public static readonly HRESULT E_NOTIMPL = new HRESULT(2147500033U);

		// Token: 0x040009A9 RID: 2473
		public static readonly HRESULT E_NOINTERFACE = new HRESULT(2147500034U);

		// Token: 0x040009AA RID: 2474
		public static readonly HRESULT E_POINTER = new HRESULT(2147500035U);

		// Token: 0x040009AB RID: 2475
		public static readonly HRESULT E_ABORT = new HRESULT(2147500036U);

		// Token: 0x040009AC RID: 2476
		public static readonly HRESULT E_FAIL = new HRESULT(2147500037U);

		// Token: 0x040009AD RID: 2477
		public static readonly HRESULT E_UNEXPECTED = new HRESULT(2147549183U);

		// Token: 0x040009AE RID: 2478
		public static readonly HRESULT DISP_E_MEMBERNOTFOUND = new HRESULT(2147614723U);

		// Token: 0x040009AF RID: 2479
		public static readonly HRESULT DISP_E_TYPEMISMATCH = new HRESULT(2147614725U);

		// Token: 0x040009B0 RID: 2480
		public static readonly HRESULT DISP_E_UNKNOWNNAME = new HRESULT(2147614726U);

		// Token: 0x040009B1 RID: 2481
		public static readonly HRESULT DISP_E_EXCEPTION = new HRESULT(2147614729U);

		// Token: 0x040009B2 RID: 2482
		public static readonly HRESULT DISP_E_OVERFLOW = new HRESULT(2147614730U);

		// Token: 0x040009B3 RID: 2483
		public static readonly HRESULT DISP_E_BADINDEX = new HRESULT(2147614731U);

		// Token: 0x040009B4 RID: 2484
		public static readonly HRESULT DISP_E_BADPARAMCOUNT = new HRESULT(2147614734U);

		// Token: 0x040009B5 RID: 2485
		public static readonly HRESULT DISP_E_PARAMNOTOPTIONAL = new HRESULT(2147614735U);

		// Token: 0x040009B6 RID: 2486
		public static readonly HRESULT SCRIPT_E_REPORTED = new HRESULT(2147614977U);

		// Token: 0x040009B7 RID: 2487
		public static readonly HRESULT STG_E_INVALIDFUNCTION = new HRESULT(2147680257U);

		// Token: 0x040009B8 RID: 2488
		public static readonly HRESULT DESTS_E_NO_MATCHING_ASSOC_HANDLER = new HRESULT(2147749635U);

		// Token: 0x040009B9 RID: 2489
		public static readonly HRESULT E_ACCESSDENIED = new HRESULT(2147942405U);

		// Token: 0x040009BA RID: 2490
		public static readonly HRESULT E_OUTOFMEMORY = new HRESULT(2147942414U);

		// Token: 0x040009BB RID: 2491
		public static readonly HRESULT E_INVALIDARG = new HRESULT(2147942487U);

		// Token: 0x040009BC RID: 2492
		public static readonly HRESULT COR_E_OBJECTDISPOSED = new HRESULT(2148734498U);

		// Token: 0x040009BD RID: 2493
		public static readonly HRESULT WC_E_GREATERTHAN = new HRESULT(3222072867U);

		// Token: 0x040009BE RID: 2494
		public static readonly HRESULT WC_E_SYNTAX = new HRESULT(3222072877U);
	}
}
