using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Platforms;
using Platforms.Steam;
using Steamworks;
using Steamworks.Data;
using Steamworks.Ugc;
using UnityEngine;

namespace KitchenMods
{
	// Token: 0x02000010 RID: 16
	public class SteamWorkshopModSource : ModSource
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00002E48 File Offset: 0x00001048
		public override List<Mod> LoadMods()
		{
			SteamPlatform steamPlatform = Platform.Current as SteamPlatform;
			if (steamPlatform == null || !steamPlatform.Initialized)
			{
				return new List<Mod>();
			}
			SteamUGC.SubscribedItem[] subscribedItems = SteamUGC.GetSubscribedItems();
			Debug.Log(string.Format("Found {0} workshop mods", subscribedItems.Length));
			List<Mod> list = new List<Mod>();
			foreach (SteamUGC.SubscribedItem subscribedItem in subscribedItems)
			{
				Debug.Log(string.Format("... id: {0}, dir: {1}", subscribedItem.Id, subscribedItem.Directory));
				if (!string.IsNullOrEmpty(subscribedItem.Directory) && Directory.Exists(subscribedItem.Directory))
				{
					PublishedFileId id = subscribedItem.Id;
					string text = id.ToString();
					if (SteamWorkshopModSource.PinnedMods.Contains(subscribedItem.Id) && !this.SignatureValid(subscribedItem.Directory))
					{
						Debug.LogError(string.Format("refusing to load pinned mod {0}", subscribedItem.Id));
						list.Add(new Mod(subscribedItem.Id, text)
						{
							State = ModState.FailedDuringLoad,
							Source = this
						});
					}
					else
					{
						Mod mod = base.LoadModFromFolder(subscribedItem.Directory, text, subscribedItem.Id, false);
						if (mod != null)
						{
							mod.Source = this;
							list.Add(mod);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002FB8 File Offset: 0x000011B8
		private static RSA LoadRSAKey(string xml)
		{
			RSA rsa = RSA.Create();
			rsa.FromXmlString(xml);
			return rsa;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002FC8 File Offset: 0x000011C8
		private bool SignatureValid(string directory)
		{
			bool flag;
			try
			{
				string text = File.ReadLines(Path.Combine(directory, "signature.txt")).First<string>();
				if (SteamWorkshopModSource.RevokedSignatures.Contains(text))
				{
					flag = false;
				}
				else
				{
					byte[] array = Convert.FromBase64String(text);
					List<string> list = (from x in base.ListModFilePaths(directory, false)
						where SteamWorkshopModSource.CheckExtensions.Contains(Path.GetExtension(x))
						select x).ToList<string>();
					list.Sort(StringComparer.Ordinal);
					string text2 = directory + Path.DirectorySeparatorChar.ToString();
					using (IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
					{
						using (SHA256 sha = SHA256.Create())
						{
							foreach (string text3 in list)
							{
								using (FileStream fileStream = File.OpenRead(text3))
								{
									string text4 = this.Hex(sha.ComputeHash(fileStream));
									incrementalHash.AppendData(Encoding.UTF8.GetBytes(text4));
									incrementalHash.AppendData(Encoding.UTF8.GetBytes("  "));
									string text5 = this.TrimPrefix(text3, text2);
									incrementalHash.AppendData(Encoding.UTF8.GetBytes(text5));
									incrementalHash.AppendData(Encoding.UTF8.GetBytes("\n"));
								}
							}
						}
						flag = SteamWorkshopModSource.PublicKey.VerifyHash(incrementalHash.GetHashAndReset(), array, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format("error verifying signature: {0}", ex));
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000031F4 File Offset: 0x000013F4
		private string TrimPrefix(string s, string prefix)
		{
			if (s.StartsWith(prefix))
			{
				return s.Substring(prefix.Length);
			}
			return s;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003210 File Offset: 0x00001410
		private string Hex(byte[] data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in data)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003250 File Offset: 0x00001450
		public override async Task<List<Mod>> PopulateModNames(List<Mod> mods)
		{
			new List<Item>();
			int page_number = 1;
			int result_count = 0;
			PublishedFileId[] ids = (from x in mods
				where x.ID != 0UL && x.Source == this
				select x.ID).ToArray<PublishedFileId>();
			Dictionary<ulong, int> id_to_index = mods.Select((Mod x, int i) => new ValueTuple<ulong, int>(x.ID, i)).ToDictionary(([TupleElementNames(new string[] { "ID", "i" })] ValueTuple<ulong, int> x) => x.Item1, ([TupleElementNames(new string[] { "ID", "i" })] ValueTuple<ulong, int> x) => x.Item2);
			for (;;)
			{
				ResultPage? resultPage = await Query.Items.WithFileId(ids).GetPageAsync(page_number);
				try
				{
					if (resultPage != null)
					{
						ResultPage value = resultPage.Value;
						foreach (Item item in value.Entries)
						{
							int num;
							if (id_to_index.TryGetValue(item.Id, out num))
							{
								mods[num].Name = item.Title;
							}
						}
						result_count += value.ResultCount;
						page_number++;
						if (value.ResultCount != 0 && result_count < value.TotalCount)
						{
							continue;
						}
					}
				}
				finally
				{
					if (resultPage != null)
					{
						((IDisposable)resultPage.GetValueOrDefault()).Dispose();
					}
				}
				break;
			}
			return mods;
		}

		// Token: 0x0400001A RID: 26
		private const string PublicKeyData = "<RSAKeyValue><Modulus>3NF84AQANXqd2EWq1zxAhc5avCMCeC2/uU1aVuoLQGYJyumqcfg5uNLorMmcZPu4Wm3cphWIh5emV1zlo4Kfc38Jwn6sVQR92IRlGKzS2yTVbaAPAMvTXIHMiQfwOEpWJ4VyYeDa7lZwH94Z4KtFGWi3OWVWc9Lw2Jp1nVFDLex/KMC43TBHXtBjrZRpUUCHlqAWYRIY5Ej+RTqvo5DNtgnal03NBvn5N0So+NzFXsXRjfIEY3LeFDYHWEFBeaXpD2mUdI+uTRGpr0ZThzoFB4IegOMTInDavhcVQ1rTeirfsiCltgYVpa5yuTu2iB5MtXYa4wLC7uDtxydCEELedeMQNAVKzjqjtpK3BNI/r88YXkj1jlxOng4NJeajIS64FNG2xvKPZfSsv4LLPoSVoiwxxYlKi/q31WiuuOPp7U5VGFP+3L2el/P+XNO+JeM/WnHCaHo2MNO8D977FpnQflRW2U/HgSQGlERaHq+d9e+7XmheDi/Q4epDkQPclMUh</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

		// Token: 0x0400001B RID: 27
		private static readonly RSA PublicKey = SteamWorkshopModSource.LoadRSAKey("<RSAKeyValue><Modulus>3NF84AQANXqd2EWq1zxAhc5avCMCeC2/uU1aVuoLQGYJyumqcfg5uNLorMmcZPu4Wm3cphWIh5emV1zlo4Kfc38Jwn6sVQR92IRlGKzS2yTVbaAPAMvTXIHMiQfwOEpWJ4VyYeDa7lZwH94Z4KtFGWi3OWVWc9Lw2Jp1nVFDLex/KMC43TBHXtBjrZRpUUCHlqAWYRIY5Ej+RTqvo5DNtgnal03NBvn5N0So+NzFXsXRjfIEY3LeFDYHWEFBeaXpD2mUdI+uTRGpr0ZThzoFB4IegOMTInDavhcVQ1rTeirfsiCltgYVpa5yuTu2iB5MtXYa4wLC7uDtxydCEELedeMQNAVKzjqjtpK3BNI/r88YXkj1jlxOng4NJeajIS64FNG2xvKPZfSsv4LLPoSVoiwxxYlKi/q31WiuuOPp7U5VGFP+3L2el/P+XNO+JeM/WnHCaHo2MNO8D977FpnQflRW2U/HgSQGlERaHq+d9e+7XmheDi/Q4epDkQPclMUh</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>");

		// Token: 0x0400001C RID: 28
		private const string SignatureFileName = "signature.txt";

		// Token: 0x0400001D RID: 29
		private static readonly HashSet<string> CheckExtensions = new HashSet<string> { ".dll", ".assets" };

		// Token: 0x0400001E RID: 30
		private static readonly HashSet<string> RevokedSignatures = new HashSet<string>();

		// Token: 0x0400001F RID: 31
		private static readonly HashSet<ulong> PinnedMods = new HashSet<ulong>
		{
			(ulong)(-1396897413),
			(ulong)(-1396934013)
		};
	}
}
