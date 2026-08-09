using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000BA RID: 186
	public sealed class ProfileSaveFormatter : IMessagePackFormatter<ProfileSave>, IMessagePackFormatter
	{
		// Token: 0x06000225 RID: 549 RVA: 0x0001229C File Offset: 0x0001049C
		public void Serialize(ref MessagePackWriter writer, ProfileSave value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<Dictionary<string, PlayerProfile>>().Serialize(ref writer, value.Profiles, options);
			resolver.GetFormatterWithVerify<Dictionary<string, string>>().Serialize(ref writer, value.ControlOverrides, options);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000122DC File Offset: 0x000104DC
		public ProfileSave Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ProfileSave profileSave = new ProfileSave();
			for (int i = 0; i < num; i++)
			{
				if (i != 0)
				{
					if (i != 1)
					{
						reader.Skip();
					}
					else
					{
						profileSave.ControlOverrides = resolver.GetFormatterWithVerify<Dictionary<string, string>>().Deserialize(ref reader, options);
					}
				}
				else
				{
					profileSave.Profiles = resolver.GetFormatterWithVerify<Dictionary<string, PlayerProfile>>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return profileSave;
		}
	}
}
