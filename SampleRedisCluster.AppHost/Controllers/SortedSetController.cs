using System;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace SampleRedisCluster.AppHost.Controllers;
[Route("api/[controller]")]
[ApiController]
public class SortedSetController(
	IDatabase database) : ControllerBase
{
	[HttpGet]
	public async IAsyncEnumerable<WeatherForecast> GetAsync()
	{
		var key = string.Concat(typeof(SortedSetController).Name, ":", nameof(GetAsync));

		if (!await database.KeyExistsAsync(
			key: key)
			.ConfigureAwait(false))
		{
			foreach (var (index, weatherForecast) in WeatherForecasts.CreateNextFiveDays().Index())
			{
				await database.SortedSetAddAsync(
					 key: key,
					 member: JsonSerializer.Serialize(weatherForecast),
					 score: index)
					.ConfigureAwait(false);
			}

			await database.KeyExpireAsync(
				key: key,
				expiry: TimeSpan.FromMinutes(1))
				.ConfigureAwait(false);
		}

		var redisValues = await database.SortedSetRandomMembersAsync(key, 5).ConfigureAwait(false);
		foreach (var weatherForecast in WeatherForecasts.Deserialize(redisValues).OrderBy(weatherForecast => weatherForecast.Date))
		{
			yield return weatherForecast;
		}
	}
}
