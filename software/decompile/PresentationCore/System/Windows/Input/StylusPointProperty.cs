using System;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x0200037A RID: 890
	public class StylusPointProperty
	{
		// Token: 0x060024FC RID: 9468 RVA: 0x00106425 File Offset: 0x00104A25
		public StylusPointProperty(Guid identifier, bool isButton)
		{
			this.Initialize(identifier, isButton);
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x00106435 File Offset: 0x00104A35
		protected StylusPointProperty(StylusPointProperty stylusPointProperty)
		{
			if (stylusPointProperty == null)
			{
				throw new ArgumentNullException("stylusPointProperty");
			}
			this.Initialize(stylusPointProperty.Id, stylusPointProperty.IsButton);
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x00106460 File Offset: 0x00104A60
		private void Initialize(Guid identifier, bool isButton)
		{
			if (StylusPointPropertyIds.IsKnownButton(identifier))
			{
				if (!isButton)
				{
					throw new ArgumentException(SR.Get("InvalidIsButtonForId"), "isButton");
				}
			}
			else if (StylusPointPropertyIds.IsKnownId(identifier) && isButton)
			{
				throw new ArgumentException(SR.Get("InvalidIsButtonForId2"), "isButton");
			}
			this._id = identifier;
			this._isButton = isButton;
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060024FF RID: 9471 RVA: 0x001064BA File Offset: 0x00104ABA
		public Guid Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06002500 RID: 9472 RVA: 0x001064C2 File Offset: 0x00104AC2
		public bool IsButton
		{
			get
			{
				return this._isButton;
			}
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x001064CC File Offset: 0x00104ACC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{Id=",
				StylusPointPropertyIds.GetStringRepresentation(this._id),
				", IsButton=",
				this._isButton.ToString(CultureInfo.InvariantCulture),
				"}"
			});
		}

		// Token: 0x040017C3 RID: 6083
		private Guid _id;

		// Token: 0x040017C4 RID: 6084
		private bool _isButton;
	}
}
