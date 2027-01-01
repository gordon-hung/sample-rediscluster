using System;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace SampleRedisCluster.AppHost.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ListController(
	IDatabase database) : ControllerBase
{
	[HttpGet]
	public async IAsyncEnumerable<WeatherForecast> GetAsync()
	{
		var key = string.Concat(typeof(ListController).Name, ":", nameof(GetAsync));

		if (!await database.KeyExistsAsync(
			key: key)
			.ConfigureAwait(false))
		{
			foreach (var weatherForecast in WeatherForecasts.CreateNextFiveDays())
			{
				await database.ListRightPushAsync(
					 key: key,
					 value: JsonSerializer.Serialize(weatherForecast))
					.ConfigureAwait(false);
			}

			await database.KeyExpireAsync(
				key: key,
				expiry: TimeSpan.FromMinutes(1))
				.ConfigureAwait(false);
		}

		foreach (var entry in await database.ListRangeAsync(key).ConfigureAwait(false))
		{
			yield return JsonSerializer.Deserialize<WeatherForecast>((string)entry!)!;
		}
	}
}
