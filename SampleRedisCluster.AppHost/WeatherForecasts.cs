using System.Text.Json;
using StackExchange.Redis;

namespace SampleRedisCluster.AppHost;

/// <summary>
/// The sample data that every controller stores in its own Redis data type.
/// </summary>
public static class WeatherForecasts
{
	/// <summary>
	/// Creates random forecasts for the next five days, ordered by date.
	/// </summary>
	public static WeatherForecast[] CreateNextFiveDays()
		=> Enumerable.Range(1, 5).Select(index => new WeatherForecast
		{
			Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
			TemperatureC = Random.Shared.Next(-20, 55),
		}).ToArray();

	/// <summary>
	/// Reads forecasts that were stored as one JSON value each, and skips empty values.
	/// </summary>
	public static IEnumerable<WeatherForecast> Deserialize(IEnumerable<RedisValue> values)
		=> values
			.Where(value => !string.IsNullOrWhiteSpace(value))
			.Select(value => JsonSerializer.Deserialize<WeatherForecast>((string)value!)!);
}
