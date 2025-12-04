using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Documents;
using dnSpy.UI;

namespace dnSpy.Documents
{
	// Token: 0x02000510 RID: 1296
	[Export(typeof(ReferenceNavigatorService))]
	internal sealed class ReferenceNavigatorServiceImpl : ReferenceNavigatorService
	{
		// Token: 0x060029CB RID: 10699 RVA: 0x000AD73C File Offset: 0x000AB93C
		[ImportingConstructor]
		private ReferenceNavigatorServiceImpl(UIDispatcher uiDispatcher, [ImportMany] IEnumerable<Lazy<ReferenceNavigator, IReferenceNavigatorMetadata>> referenceNavigators, [ImportMany] IEnumerable<Lazy<ReferenceConverter, IReferenceConverterMetadata>> referenceConverters)
		{
			this.uiDispatcher = uiDispatcher;
			this.referenceNavigators = (from a in referenceNavigators
			orderby a.Metadata.Order
			select a).ToArray<Lazy<ReferenceNavigator, IReferenceNavigatorMetadata>>();
			this.referenceConverters = (from a in referenceConverters
			orderby a.Metadata.Order
			select a).ToArray<Lazy<ReferenceConverter, IReferenceConverterMetadata>>();
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x000AD7B8 File Offset: 0x000AB9B8
		public override void GoTo(object reference, object[] options)
		{
			this.uiDispatcher.UI(delegate
			{
				this.GoToCore(reference, options);
			});
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x000AD7F8 File Offset: 0x000AB9F8
		private void GoToCore(object reference, object[] options)
		{
			this.uiDispatcher.VerifyAccess();
			reference = this.Convert(reference);
			if (reference == null)
			{
				return;
			}
			ReadOnlyCollection<object> roOptions = (options == null || options.Length == 0) ? ReferenceNavigatorServiceImpl.emptyOptions : new ReadOnlyCollection<object>(options);
			Lazy<ReferenceNavigator, IReferenceNavigatorMetadata>[] array = this.referenceNavigators;
			int num = 0;
			while (num < array.Length && !array[num].Value.GoTo(reference, roOptions))
			{
				num++;
			}
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x000AD858 File Offset: 0x000ABA58
		private object Convert(object reference)
		{
			this.uiDispatcher.VerifyAccess();
			foreach (Lazy<ReferenceConverter, IReferenceConverterMetadata> lz in this.referenceConverters)
			{
				if (reference == null)
				{
					break;
				}
				lz.Value.Convert(ref reference);
			}
			return reference;
		}

		// Token: 0x04001026 RID: 4134
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x04001027 RID: 4135
		private readonly Lazy<ReferenceNavigator, IReferenceNavigatorMetadata>[] referenceNavigators;

		// Token: 0x04001028 RID: 4136
		private readonly Lazy<ReferenceConverter, IReferenceConverterMetadata>[] referenceConverters;

		// Token: 0x04001029 RID: 4137
		private static readonly ReadOnlyCollection<object> emptyOptions = new ReadOnlyCollection<object>(Array.Empty<object>());
	}
}
