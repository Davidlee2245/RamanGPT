using System;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x0200007D RID: 125
	internal static class NativeConstants
	{
		// Token: 0x04000920 RID: 2336
		public const uint DrmCallbackVersion = 1U;

		// Token: 0x04000921 RID: 2337
		internal const string TAG_ASCII = "ASCII Tag";

		// Token: 0x04000922 RID: 2338
		internal const string TAG_XRML = "XrML Tag";

		// Token: 0x04000923 RID: 2339
		internal const string TAG_FILENAME = "filename";

		// Token: 0x04000924 RID: 2340
		internal const string TAG_MSGUID = "MS-GUID";

		// Token: 0x04000925 RID: 2341
		internal const string PLUG_STANDARDENABLINGPRINCIPAL = "UDStdPlg Enabling Principal";

		// Token: 0x04000926 RID: 2342
		internal const string PLUG_STANDARDRIGHTSINTERPRETER = "XrMLv2a";

		// Token: 0x04000927 RID: 2343
		internal const string PLUG_STANDARDEBDECRYPTOR = "UDStdPlg Enabling Bits Decryptor";

		// Token: 0x04000928 RID: 2344
		internal const string PLUG_STANDARDEBENCRYPTOR = "UDStdPlg Enabling Bits Encryptor";

		// Token: 0x04000929 RID: 2345
		internal const string PLUG_STANDARDEBCRYPTOPROVIDER = "UDStdPlg Enabling Bits Crypto Provider";

		// Token: 0x0400092A RID: 2346
		internal const string PLUG_STANDARDLIBRARY = "UDStdPlg";

		// Token: 0x0400092B RID: 2347
		internal const string ALGORITHMID_DES = "DES";

		// Token: 0x0400092C RID: 2348
		internal const string ALGORITHMID_COCKTAIL = "COCKTAIL";

		// Token: 0x0400092D RID: 2349
		internal const string ALGORITHMID_AES = "AES";

		// Token: 0x0400092E RID: 2350
		internal const string ALGORITHMID_RC4 = "RC4";

		// Token: 0x0400092F RID: 2351
		internal const string QUERY_OBJECTIDTYPE = "object-id-type";

		// Token: 0x04000930 RID: 2352
		internal const string QUERY_OBJECTID = "object-id";

		// Token: 0x04000931 RID: 2353
		internal const string QUERY_NAME = "name";

		// Token: 0x04000932 RID: 2354
		internal const string QUERY_CONTENTIDTYPE = "content-id-type";

		// Token: 0x04000933 RID: 2355
		internal const string QUERY_CONTENTIDVALUE = "content-id-value";

		// Token: 0x04000934 RID: 2356
		internal const string QUERY_CONTENTSKUTYPE = "content-sku-type";

		// Token: 0x04000935 RID: 2357
		internal const string QUERY_CONTENTSKUVALUE = "content-sku-value";

		// Token: 0x04000936 RID: 2358
		internal const string QUERY_MANIFESTSOURCE = "manifest-xrml";

		// Token: 0x04000937 RID: 2359
		internal const string QUERY_MACHINECERTSOURCE = "machine-certificate-xrml";

		// Token: 0x04000938 RID: 2360
		internal const string QUERY_APIVERSION = "api-version";

		// Token: 0x04000939 RID: 2361
		internal const string QUERY_SECREPVERSION = "secrep-version";

		// Token: 0x0400093A RID: 2362
		internal const string QUERY_BLOCKSIZE = "block-size";

		// Token: 0x0400093B RID: 2363
		internal const string QUERY_ACCESSCONDITION = "access-condition";

		// Token: 0x0400093C RID: 2364
		internal const string QUERY_ADDRESSTYPE = "address-type";

		// Token: 0x0400093D RID: 2365
		internal const string QUERY_ADDRESSVALUE = "address-value";

		// Token: 0x0400093E RID: 2366
		internal const string QUERY_APPDATANAME = "appdata-name";

		// Token: 0x0400093F RID: 2367
		internal const string QUERY_APPDATAVALUE = "appdata-value";

		// Token: 0x04000940 RID: 2368
		internal const string QUERY_CONDITIONLIST = "condition-list";

		// Token: 0x04000941 RID: 2369
		internal const string QUERY_DISTRIBUTIONPOINT = "distribution-point";

		// Token: 0x04000942 RID: 2370
		internal const string QUERY_OBJECTTYPE = "object-type";

		// Token: 0x04000943 RID: 2371
		internal const string QUERY_ENABLINGPRINCIPALIDTYPE = "enabling-principal-id-type";

		// Token: 0x04000944 RID: 2372
		internal const string QUERY_ENABLINGPRINCIPALIDVALUE = "enabling-principal-id-value";

		// Token: 0x04000945 RID: 2373
		internal const string QUERY_GROUPIDENTITYPRINCIPAL = "group-identity-principal";

		// Token: 0x04000946 RID: 2374
		internal const string QUERY_FIRSTUSETAG = "first-use-tag";

		// Token: 0x04000947 RID: 2375
		internal const string QUERY_FROMTIME = "from-time";

		// Token: 0x04000948 RID: 2376
		internal const string QUERY_IDTYPE = "id-type";

		// Token: 0x04000949 RID: 2377
		internal const string QUERY_IDVALUE = "id-value";

		// Token: 0x0400094A RID: 2378
		internal const string QUERY_ISSUEDPRINCIPAL = "issued-principal";

		// Token: 0x0400094B RID: 2379
		internal const string QUERY_ISSUEDTIME = "issued-time";

		// Token: 0x0400094C RID: 2380
		internal const string QUERY_ISSUER = "issuer";

		// Token: 0x0400094D RID: 2381
		internal const string QUERY_OWNER = "owner";

		// Token: 0x0400094E RID: 2382
		internal const string QUERY_PRINCIPAL = "principal";

		// Token: 0x0400094F RID: 2383
		internal const string QUERY_PRINCIPALIDVALUE = "principal-id-value";

		// Token: 0x04000950 RID: 2384
		internal const string QUERY_PRINCIPALIDTYPE = "principal-id-type";

		// Token: 0x04000951 RID: 2385
		internal const string QUERY_RANGETIMECONDITION = "rangetime-condition";

		// Token: 0x04000952 RID: 2386
		internal const string QUERY_OSEXCLUSIONCONDITION = "os-exclusion-condition";

		// Token: 0x04000953 RID: 2387
		internal const string QUERY_INTERVALTIMECONDITION = "intervaltime-condition";

		// Token: 0x04000954 RID: 2388
		internal const string QUERY_INTERVALTIMEINTERVAL = "intervaltime-interval";

		// Token: 0x04000955 RID: 2389
		internal const string QUERY_MAXVERSION = "max-version";

		// Token: 0x04000956 RID: 2390
		internal const string QUERY_MINVERSION = "min-version";

		// Token: 0x04000957 RID: 2391
		internal const string QUERY_REFRESHPERIOD = "refresh-period";

		// Token: 0x04000958 RID: 2392
		internal const string QUERY_REVOCATIONCONDITION = "revocation-condition";

		// Token: 0x04000959 RID: 2393
		internal const string QUERY_RIGHT = "right";

		// Token: 0x0400095A RID: 2394
		internal const string QUERY_RIGHTSGROUP = "rights-group";

		// Token: 0x0400095B RID: 2395
		internal const string QUERY_RIGHTSPARAMETERNAME = "rights-parameter-name";

		// Token: 0x0400095C RID: 2396
		internal const string QUERY_RIGHTSPARAMETERVALUE = "rights-parameter-value";

		// Token: 0x0400095D RID: 2397
		internal const string QUERY_SKUTYPE = "sku-type";

		// Token: 0x0400095E RID: 2398
		internal const string QUERY_SKUVALUE = "sku-value";

		// Token: 0x0400095F RID: 2399
		internal const string QUERY_TIMEINTERVAL = "time-interval";

		// Token: 0x04000960 RID: 2400
		internal const string QUERY_UNTILTIME = "until-time";

		// Token: 0x04000961 RID: 2401
		internal const string QUERY_VALIDITYFROMTIME = "valid-from";

		// Token: 0x04000962 RID: 2402
		internal const string QUERY_VALIDITYUNTILTIME = "valid-until";

		// Token: 0x04000963 RID: 2403
		internal const string QUERY_WORK = "work";
	}
}
