using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000099 RID: 153
	public sealed class PackSaveAchievements_V1Formatter : IMessagePackFormatter<PackSaveAchievements.V1>, IMessagePackFormatter
	{
		// Token: 0x060001C2 RID: 450 RVA: 0x00010550 File Offset: 0x0000E750
		public void Serialize(ref MessagePackWriter writer, PackSaveAchievements.V1 value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<HashSet<string>>().Serialize(ref writer, value.UnlockedAchievements, options);
			resolver.GetFormatterWithVerify<Dictionary<int, int>>().Serialize(ref writer, value.DishHeats, options);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00010584 File Offset: 0x0000E784
		public PackSaveAchievements.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PackSaveAchievements.V1 v = default(PackSaveAchievements.V1);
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
						v.DishHeats = resolver.GetFormatterWithVerify<Dictionary<int, int>>().Deserialize(ref reader, options);
					}
				}
				else
				{
					v.UnlockedAchievements = resolver.GetFormatterWithVerify<HashSet<string>>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return v;
		}
	}
}
