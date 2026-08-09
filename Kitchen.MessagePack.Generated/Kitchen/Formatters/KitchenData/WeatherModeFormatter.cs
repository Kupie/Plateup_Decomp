using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x0200010C RID: 268
	public sealed class WeatherModeFormatter : IMessagePackFormatter<WeatherMode>, IMessagePackFormatter
	{
		// Token: 0x0600031B RID: 795 RVA: 0x000156AC File Offset: 0x000138AC
		public void Serialize(ref MessagePackWriter writer, WeatherMode value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000156B5 File Offset: 0x000138B5
		public WeatherMode Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (WeatherMode)reader.ReadInt32();
		}
	}
}
