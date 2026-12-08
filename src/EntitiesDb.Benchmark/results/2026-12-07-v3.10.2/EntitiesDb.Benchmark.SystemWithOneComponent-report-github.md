```

BenchmarkDotNet v0.15.4, macOS 27.2 (26B123) [Darwin 27.2.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.404
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a


```
| Method                          | EntityCount | Mean       | Error     | StdDev    | Allocated |
|-------------------------------- |------------ |-----------:|----------:|----------:|----------:|
| EntitiesDb_Enumeration_Simd     | 100000      |   7.125 μs | 0.0098 μs | 0.0092 μs |         - |
| EntitiesDb_ForEachChunkParallel | 100000      |   8.370 μs | 0.1581 μs | 0.1553 μs |         - |
| EntitiesDb_ForEachParallel      | 100000      |  22.807 μs | 0.4373 μs | 0.6271 μs |         - |
| Structs                         | 100000      |  25.043 μs | 0.0526 μs | 0.0439 μs |         - |
| EntitiesDb_ForEachChunk         | 100000      |  28.799 μs | 0.0351 μs | 0.0328 μs |         - |
| Classes                         | 100000      |  31.398 μs | 0.0669 μs | 0.0559 μs |         - |
| EntitiesDb_ForEachChunkParallel | 1000000     |  47.735 μs | 0.4527 μs | 0.4234 μs |         - |
| EntitiesDb_ForEach              | 100000      |  48.629 μs | 0.1249 μs | 0.1107 μs |         - |
| EntitiesDb_Enumeration_Simd     | 1000000     |  74.835 μs | 0.7237 μs | 0.6043 μs |         - |
| EntitiesDb_ForEachParallel      | 1000000     | 183.163 μs | 0.4408 μs | 0.3907 μs |         - |
| Structs                         | 1000000     | 247.642 μs | 0.3143 μs | 0.2940 μs |         - |
| EntitiesDb_ForEachChunk         | 1000000     | 290.057 μs | 0.4213 μs | 0.3735 μs |         - |
| Classes                         | 1000000     | 327.966 μs | 0.5051 μs | 0.4725 μs |         - |
| EntitiesDb_ForEach              | 1000000     | 497.231 μs | 2.7260 μs | 2.5499 μs |         - |
