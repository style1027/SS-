using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using SimpleJson;

namespace Game
{
	// Token: 0x020003AA RID: 938
	public static class WebManager
	{
		// Token: 0x06001EE5 RID: 7909
		[DllImport("wininet.dll")]
		public static extern bool InternetGetConnectedState(out int Description, int ReservedValue);

		// Token: 0x06001EE6 RID: 7910 RVA: 0x001192E4 File Offset: 0x001174E4
		public static bool IsInternetConnectionAvailable()
		{
			return true;
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x001192E8 File Offset: 0x001174E8
		public static void Get(string address, Dictionary<string, string> parameters, Dictionary<string, string> headers, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
		{
			WebManager.<>c__DisplayClass3_0 CS$<>8__locals1 = new WebManager.<>c__DisplayClass3_0();
			CS$<>8__locals1.progress = progress;
			CS$<>8__locals1.parameters = parameters;
			CS$<>8__locals1.address = address;
			CS$<>8__locals1.headers = headers;
			CS$<>8__locals1.success = success;
			CS$<>8__locals1.targetStream = null;
			Task.Run(delegate()
			{
				WebManager.<>c__DisplayClass3_0.<<Get>b__0>d <<Get>b__0>d;
				<<Get>b__0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
				<<Get>b__0>d.<>4__this = CS$<>8__locals1;
				<<Get>b__0>d.<>1__state = -1;
				<<Get>b__0>d.<>t__builder.Start<WebManager.<>c__DisplayClass3_0.<<Get>b__0>d>(ref <<Get>b__0>d);
				return <<Get>b__0>d.<>t__builder.Task;
			});
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x0011933A File Offset: 0x0011753A
		public static void Put(string address, Dictionary<string, string> parameters, Dictionary<string, string> headers, Stream data, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
		{
			WebManager.PutOrPost(false, address, parameters, headers, data, progress, success, failure);
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x0011934C File Offset: 0x0011754C
		public static void Post(string address, Dictionary<string, string> parameters, Dictionary<string, string> headers, Stream data, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
		{
			WebManager.PutOrPost(true, address, parameters, headers, data, progress, success, failure);
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x00119360 File Offset: 0x00117560
		public static string UrlParametersToString(Dictionary<string, string> values)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string value = string.Empty;
			foreach (KeyValuePair<string, string> value2 in values)
			{
				stringBuilder.Append(value);
				value = "&";
				stringBuilder.Append(Uri.EscapeDataString(value2.Key));
				stringBuilder.Append('=');
				if (!string.IsNullOrEmpty(value2.Value))
				{
					stringBuilder.Append(Uri.EscapeDataString(value2.Value));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x00119404 File Offset: 0x00117604
		public static byte[] UrlParametersToBytes(Dictionary<string, string> values)
		{
			return Encoding.UTF8.GetBytes(WebManager.UrlParametersToString(values));
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x00119416 File Offset: 0x00117616
		public static MemoryStream UrlParametersToStream(Dictionary<string, string> values)
		{
			return new MemoryStream(Encoding.UTF8.GetBytes(WebManager.UrlParametersToString(values)));
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x00119430 File Offset: 0x00117630
		public static Dictionary<string, string> UrlParametersFromString(string s)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string[] array = s.Split(new char[]
			{
				'&'
			}, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = Uri.UnescapeDataString(array[i]).Split(new char[]
				{
					'='
				});
				if (array2.Length == 2)
				{
					dictionary[array2[0]] = array2[1];
				}
			}
			return dictionary;
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x00119490 File Offset: 0x00117690
		public static Dictionary<string, string> UrlParametersFromBytes(byte[] bytes)
		{
			return WebManager.UrlParametersFromString(Encoding.UTF8.GetString(bytes, 0, bytes.Length));
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x001194A6 File Offset: 0x001176A6
		public static object JsonFromString(string s)
		{
			return SimpleJson.DeserializeObject(s);
		}

		// Token: 0x06001EF0 RID: 7920 RVA: 0x001194AE File Offset: 0x001176AE
		public static object JsonFromBytes(byte[] bytes)
		{
			return WebManager.JsonFromString(Encoding.UTF8.GetString(bytes, 0, bytes.Length));
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x001194C4 File Offset: 0x001176C4
		public static void PutOrPost(bool isPost, string address, Dictionary<string, string> parameters, Dictionary<string, string> headers, Stream data, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
		{
			WebManager.<>c__DisplayClass13_0 CS$<>8__locals1 = new WebManager.<>c__DisplayClass13_0();
			CS$<>8__locals1.headers = headers;
			CS$<>8__locals1.parameters = parameters;
			CS$<>8__locals1.address = address;
			CS$<>8__locals1.data = data;
			CS$<>8__locals1.progress = progress;
			CS$<>8__locals1.isPost = isPost;
			CS$<>8__locals1.success = success;
			CS$<>8__locals1.failure = failure;
			CS$<>8__locals1.responseData = null;
			CS$<>8__locals1.e = null;
			Task.Run(delegate()
			{
				WebManager.<>c__DisplayClass13_0.<<PutOrPost>b__0>d <<PutOrPost>b__0>d;
				<<PutOrPost>b__0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
				<<PutOrPost>b__0>d.<>4__this = CS$<>8__locals1;
				<<PutOrPost>b__0>d.<>1__state = -1;
				<<PutOrPost>b__0>d.<>t__builder.Start<WebManager.<>c__DisplayClass13_0.<<PutOrPost>b__0>d>(ref <<PutOrPost>b__0>d);
				return <<PutOrPost>b__0>d.<>t__builder.Task;
			});
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x00119534 File Offset: 0x00117734
		public static Task VerifyResponse(HttpResponseMessage message)
		{
			WebManager.<VerifyResponse>d__14 <VerifyResponse>d__;
			<VerifyResponse>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<VerifyResponse>d__.message = message;
			<VerifyResponse>d__.<>1__state = -1;
			<VerifyResponse>d__.<>t__builder.Start<WebManager.<VerifyResponse>d__14>(ref <VerifyResponse>d__);
			return <VerifyResponse>d__.<>t__builder.Task;
		}

		// Token: 0x020006FA RID: 1786
		public class ProgressHttpContent : HttpContent
		{
			// Token: 0x06003110 RID: 12560 RVA: 0x00168635 File Offset: 0x00166835
			public ProgressHttpContent(Stream sourceStream, CancellableProgress progress)
			{
				this.m_sourceStream = sourceStream;
				this.m_progress = (progress ?? new CancellableProgress());
			}

			// Token: 0x06003111 RID: 12561 RVA: 0x00168654 File Offset: 0x00166854
			protected override bool TryComputeLength(out long length)
			{
				length = this.m_sourceStream.Length;
				return true;
			}

			// Token: 0x06003112 RID: 12562 RVA: 0x00168664 File Offset: 0x00166864
			protected override Task SerializeToStreamAsync(Stream targetStream, TransportContext context)
			{
				WebManager.ProgressHttpContent.<SerializeToStreamAsync>d__4 <SerializeToStreamAsync>d__;
				<SerializeToStreamAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<SerializeToStreamAsync>d__.<>4__this = this;
				<SerializeToStreamAsync>d__.targetStream = targetStream;
				<SerializeToStreamAsync>d__.<>1__state = -1;
				<SerializeToStreamAsync>d__.<>t__builder.Start<WebManager.ProgressHttpContent.<SerializeToStreamAsync>d__4>(ref <SerializeToStreamAsync>d__);
				return <SerializeToStreamAsync>d__.<>t__builder.Task;
			}

			// Token: 0x0400235D RID: 9053
			public Stream m_sourceStream;

			// Token: 0x0400235E RID: 9054
			public CancellableProgress m_progress;
		}
	}
}
