# sample-rediscluster

[![Build & Test](https://github.com/gordon-hung/sample-rediscluster/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-rediscluster/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-rediscluster) [![codecov](https://codecov.io/gh/gordon-hung/sample-rediscluster/graph/badge.svg)](https://codecov.io/gh/gordon-hung/sample-rediscluster) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-rediscluster&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-rediscluster) [![OSV-Scanner](https://github.com/gordon-hung/sample-rediscluster/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-rediscluster/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

An ASP.NET Core Web API that uses a **Redis Cluster** through [StackExchange.Redis](https://stackexchange.github.io/StackExchange.Redis/). Redis scales horizontally with a deployment topology called Redis Cluster, which shards keys across several primary nodes, each with a replica. The sample stores weather forecasts with each Redis data type and caches them for one minute.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- StackExchange.Redis (`IDatabase`)
- Redis Cluster 7.4 (six nodes, Docker Compose, `bitnamilegacy/redis-cluster` image: Bitnami moved its free images out of `bitnami/*` in 2025)
- Swagger UI (Swashbuckle) and HTTP logging
- xUnit and NSubstitute

## Redis data types

Every controller generates five forecasts when its key does not exist, stores them with a one-minute expiry, and then reads them back.

| Route | Redis type | Commands |
|---|---|---|
| `GET /api/string` | String | `SET` (JSON array) / `GET` |
| `GET /api/hash` | Hash | `HSET` / `HGETALL` |
| `GET /api/list` | List | `RPUSH` / `LRANGE` |
| `GET /api/set` | Set | `SADD` / `SMEMBERS` |
| `GET /api/sortedset` | Sorted set | `ZADD` / `ZRANDMEMBER` |

## Project structure

| Project | Responsibility |
|---|---|
| `SampleRedisCluster.AppHost` | Web API. `RedisConnectionFactory` creates the `ConnectionMultiplexer` from `ConnectionStrings:Redis` and exposes `IDatabase`. |
| `SampleRedisCluster.AppHost.UnitTest` | Unit tests for every controller (`IDatabase` is faked with NSubstitute), `WeatherForecast`, `WeatherForecasts` and `RedisConnectionFactory`. No Redis server is needed. |

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and Docker.

Start the six-node Redis Cluster (ports 7000-7005, password `1qaz2wsx` for local use only):

```sh
docker compose up -d
```

![Redis Cluster containers](Images/Docker.png)

Then build, test and run the API:

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project SampleRedisCluster.AppHost
```

In Development, open `/swagger` to try the API, or use `SampleRedisCluster.AppHost/SampleRedisCluster.AppHost.http`.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
