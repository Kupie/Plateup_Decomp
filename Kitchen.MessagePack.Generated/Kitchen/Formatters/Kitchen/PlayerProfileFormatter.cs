using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000B2 RID: 178
	public sealed class PlayerProfileFormatter : IMessagePackFormatter<PlayerProfile>, IMessagePackFormatter
	{
		// Token: 0x0600020D RID: 525 RVA: 0x00011C04 File Offset: 0x0000FE04
		public void Serialize(ref MessagePackWriter writer, PlayerProfile value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(6);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.Name, options);
			resolver.GetFormatterWithVerify<Color>().Serialize(ref writer, value.Colour, options);
			resolver.GetFormatterWithVerify<PlayerOutfit>().Serialize(ref writer, value.Outfit, options);
			writer.Write(value.RequiresTutorial);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Cosmetics, options);
			resolver.GetFormatterWithVerify<ProfileFlags>().Serialize(ref writer, value.Flags, options);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00011C88 File Offset: 0x0000FE88
		public PlayerProfile Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PlayerProfile playerProfile = default(PlayerProfile);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					playerProfile.Name = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 1:
					playerProfile.Colour = resolver.GetFormatterWithVerify<Color>().Deserialize(ref reader, options);
					break;
				case 2:
					playerProfile.Outfit = resolver.GetFormatterWithVerify<PlayerOutfit>().Deserialize(ref reader, options);
					break;
				case 3:
					playerProfile.RequiresTutorial = reader.ReadBoolean();
					break;
				case 4:
					playerProfile.Cosmetics = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
					break;
				case 5:
					playerProfile.Flags = resolver.GetFormatterWithVerify<ProfileFlags>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return playerProfile;
		}
	}
}
