using System;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace SampleRedisCluster.AppHost.Controllers;
[Route("api/[controller]")]
[ApiController]
public class SetController(
	IDatabase database) : ControllerBase
{
	[HttpGet]
	public async IAsyncEnumerable<WeatherForecast> GetAsync()
	{
		var key = string.Concat(typeof(SetController).Name, ":", nameof(GetAsync));

		if (!await database.KeyExistsAsync(
			key: key)
			.ConfigureAwait(false))
		{
			foreach (var weatherForecast in WeatherForecasts.CreateNextFiveDays())
			{
				await database.SetAddAsync(
					 key: key,
					 value: JsonSerializer.Serialize(weatherForecast))
					.ConfigureAwait(false);
			}

			await database.KeyExpireAsync(
				key: key,
				expiry: TimeSpan.FromMinutes(1))
				.ConfigureAwait(false);
		}

		var redisValues = await database.SetMembersAsync(key).ConfigureAwait(false);
		foreach (var weatherForecast in WeatherForecasts.Deserialize(redisValues).OrderBy(weatherForecast => weatherForecast.Date))
		{
			yield return weatherForecast;
		}
	}
}
