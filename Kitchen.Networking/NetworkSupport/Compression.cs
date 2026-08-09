using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000018 RID: 24
	public static class Compression
	{
		// Token: 0x06000078 RID: 120 RVA: 0x000029E8 File Offset: 0x00000BE8
		public static MemoryStream Zip(string str, bool log = false)
		{
			MemoryStream memoryStream3;
			using (MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(str)))
			{
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					using (GZipStream gzipStream = new GZipStream(memoryStream2, CompressionMode.Compress))
					{
						memoryStream.CopyTo(gzipStream);
					}
					memoryStream3 = memoryStream2;
				}
			}
			return memoryStream3;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002A68 File Offset: 0x00000C68
		public static MemoryStream Zip(MemoryStream uncompressedStream, bool log = false)
		{
			MemoryStream memoryStream3;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				long length = uncompressedStream.Length;
				using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Compress))
				{
					uncompressedStream.CopyTo(gzipStream);
				}
				MemoryStream memoryStream2 = new MemoryStream(memoryStream.ToArray());
				long length2 = memoryStream2.Length;
				uncompressedStream.Dispose();
				memoryStream3 = memoryStream2;
			}
			return memoryStream3;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002AE0 File Offset: 0x00000CE0
		public static string UnzipToString(MemoryStream compressedStream, bool log = false)
		{
			string @string;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (GZipStream gzipStream = new GZipStream(compressedStream, CompressionMode.Decompress))
				{
					gzipStream.CopyTo(memoryStream);
				}
				compressedStream.Dispose();
				@string = Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			return @string;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002B50 File Offset: 0x00000D50
		public static MemoryStream UnzipToStream(MemoryStream compressedStream, bool log = false)
		{
			MemoryStream memoryStream3;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				long length = compressedStream.Length;
				using (GZipStream gzipStream = new GZipStream(compressedStream, CompressionMode.Decompress))
				{
					gzipStream.CopyTo(memoryStream);
				}
				MemoryStream memoryStream2 = new MemoryStream(memoryStream.ToArray());
				long length2 = memoryStream2.Length;
				memoryStream3 = memoryStream2;
			}
			return memoryStream3;
		}
	}
}
