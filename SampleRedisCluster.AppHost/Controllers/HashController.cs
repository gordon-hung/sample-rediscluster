using System;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace SampleRedisCluster.AppHost.Controllers;
[Route("api/[controller]")]
[ApiController]
public class HashController(
	IDatabase database) : ControllerBase
{
	[HttpGet]
	public async IAsyncEnumerable<WeatherForecast> GetAsync()
	{
		var key = string.Concat(typeof(HashController).Name, ":", nameof(GetAsync));

		if (!await database.KeyExistsAsync(
			key: key)
			.ConfigureAwait(false))
		{
			await database.HashSetAsync(
				key: key,
				hashFields: WeatherForecasts.CreateNextFiveDays()
				.Select((weatherForecast, index) => new HashEntry(index, JsonSerializer.Serialize(weatherForecast)))
				.ToArray())
				.ConfigureAwait(false);

			await database.KeyExpireAsync(
				key: key,
				expiry: TimeSpan.FromMinutes(1))
				.ConfigureAwait(false);
		}

		var hashValues = await database.HashGetAllAsync(key).ConfigureAwait(false);
		foreach (var weatherForecast in WeatherForecasts.Deserialize(hashValues.OrderBy(hash => hash.Name).Select(hash => hash.Value)))
		{
			yield return weatherForecast;
		}
	}
}
