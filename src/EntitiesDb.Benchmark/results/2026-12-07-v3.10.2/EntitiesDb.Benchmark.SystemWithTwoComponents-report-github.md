```

BenchmarkDotNet v0.15.4, macOS 27.2 (26B123) [Darwin 27.2.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.404
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a


```
| Method                               | EntityCount | Mean       | Error     | StdDev    | Median     | Allocated |
|------------------------------------- |------------ |-----------:|----------:|----------:|-----------:|----------:|
| EntitiesDb_ForEachChunkParallel_Simd | 100000      |   7.307 μs | 0.0483 μs | 0.0452 μs |   7.308 μs |         - |
| EntitiesDb_ForEachChunk_Simd         | 100000      |   9.105 μs | 0.0334 μs | 0.0312 μs |   9.098 μs |         - |
| EntitiesDb_Enumeration_Simd          | 100000      |   9.238 μs | 0.0409 μs | 0.0362 μs |   9.236 μs |         - |
| EntitiesDb_ForEachChunkParallel      | 100000      |   9.704 μs | 0.1908 μs | 0.4857 μs |   9.545 μs |         - |
| EntitiesDb_ForEachParallel           | 100000      |  22.510 μs | 0.4407 μs | 0.4122 μs |  22.512 μs |         - |
| Structs                              | 100000      |  26.617 μs | 0.1214 μs | 0.1077 μs |  26.588 μs |         - |
| EntitiesDb_ForEachChunk              | 100000      |  30.653 μs | 0.2861 μs | 0.2676 μs |  30.504 μs |         - |
| EntitiesDb_ForEachChunkParallel_Simd | 1000000     |  34.552 μs | 0.4749 μs | 0.4210 μs |  34.642 μs |         - |
| Classes                              | 100000      |  41.788 μs | 0.8147 μs | 0.8367 μs |  41.692 μs |         - |
| EntitiesDb_ForEachChunkParallel      | 1000000     |  55.161 μs | 0.3944 μs | 0.3689 μs |  55.236 μs |         - |
| EntitiesDb_ForEach                   | 100000      |  58.184 μs | 0.5057 μs | 0.4731 μs |  58.374 μs |         - |
| EntitiesDb_ForEachChunk_Simd         | 1000000     | 122.829 μs | 0.9491 μs | 0.8878 μs | 122.610 μs |         - |
| EntitiesDb_Enumeration_Simd          | 1000000     | 131.366 μs | 2.5954 μs | 4.7457 μs | 129.675 μs |         - |
| EntitiesDb_ForEachParallel           | 1000000     | 187.334 μs | 0.3242 μs | 0.3033 μs | 187.338 μs |         - |
| Structs                              | 1000000     | 263.696 μs | 0.5986 μs | 0.4999 μs | 263.674 μs |         - |
| EntitiesDb_ForEachChunk              | 1000000     | 342.482 μs | 6.5571 μs | 6.1336 μs | 340.201 μs |         - |
| Classes                              | 1000000     | 444.687 μs | 3.2579 μs | 3.0474 μs | 444.476 μs |         - |
| EntitiesDb_ForEach                   | 1000000     | 583.058 μs | 1.6172 μs | 1.5127 μs | 583.461 μs |         - |
