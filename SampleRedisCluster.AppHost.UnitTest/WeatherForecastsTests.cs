using System.Text.Json;

using StackExchange.Redis;

namespace SampleRedisCluster.AppHost.UnitTest;

public class WeatherForecastsTests
{
	[Fact]
	public void CreateNextFiveDays_ReturnsConsecutiveDaysInDateOrder()
	{
		var before = DateOnly.FromDateTime(DateTime.Now);

		var forecasts = WeatherForecasts.CreateNextFiveDays();

		// The first day may be one later when the test runs at midnight.
		Assert.InRange(forecasts[0].Date, before.AddDays(1), before.AddDays(2));
		Assert.Equal(Enumerable.Range(0, 5).Select(forecasts[0].Date.AddDays), forecasts.Select(forecast => forecast.Date));
		Assert.All(forecasts, forecast => Assert.InRange(forecast.TemperatureC, -20, 54));
	}

	[Fact]
	public void Deserialize_KeepsTheOrderAndSkipsEmptyValues()
	{
		RedisValue[] values =
		[
			JsonSerializer.Serialize(new WeatherForecast { TemperatureC = 20 }),
			RedisValue.Null,
			RedisValue.EmptyString,
			JsonSerializer.Serialize(new WeatherForecast { TemperatureC = 10 }),
		];

		Assert.Equal([20, 10], WeatherForecasts.Deserialize(values).Select(forecast => forecast.TemperatureC));
	}
}
