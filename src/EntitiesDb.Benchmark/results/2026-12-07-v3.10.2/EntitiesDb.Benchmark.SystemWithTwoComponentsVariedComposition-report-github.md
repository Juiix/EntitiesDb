```

BenchmarkDotNet v0.15.4, macOS 27.2 (26B123) [Darwin 27.2.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.404
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a


```
| Method                          | EntityCount | Mean        | Error     | StdDev    | Median      | Allocated |
|-------------------------------- |------------ |------------:|----------:|----------:|------------:|----------:|
| EntitiesDb_Enumeration_Simd     | 100000      |    10.06 μs |  0.017 μs |  0.015 μs |    10.06 μs |         - |
| EntitiesDb_ForEachChunkParallel | 100000      |    11.06 μs |  0.161 μs |  0.143 μs |    11.02 μs |         - |
| EntitiesDb_ForEachParallel      | 100000      |    24.88 μs |  0.288 μs |  0.270 μs |    24.74 μs |         - |
| Structs                         | 100000      |    26.68 μs |  0.045 μs |  0.040 μs |    26.68 μs |         - |
| EntitiesDb_ForEachChunk         | 100000      |    31.29 μs |  0.556 μs |  0.929 μs |    30.85 μs |         - |
| EntitiesDb_ForEach              | 100000      |    58.39 μs |  0.449 μs |  0.420 μs |    58.45 μs |         - |
| EntitiesDb_ForEachChunkParallel | 1000000     |    75.00 μs |  0.688 μs |  0.644 μs |    75.07 μs |         - |
| Classes                         | 100000      |    93.46 μs |  0.518 μs |  0.432 μs |    93.55 μs |         - |
| EntitiesDb_Enumeration_Simd     | 1000000     |   134.65 μs |  2.254 μs |  3.374 μs |   134.20 μs |         - |
| EntitiesDb_ForEachParallel      | 1000000     |   234.92 μs |  0.772 μs |  0.684 μs |   234.82 μs |         - |
| Structs                         | 1000000     |   267.15 μs |  0.579 μs |  0.513 μs |   267.29 μs |         - |
| EntitiesDb_ForEachChunk         | 1000000     |   337.82 μs |  4.581 μs |  4.061 μs |   336.46 μs |         - |
| EntitiesDb_ForEach              | 1000000     |   589.87 μs |  7.193 μs |  6.729 μs |   589.43 μs |         - |
| Classes                         | 1000000     | 1,330.37 μs | 25.829 μs | 47.229 μs | 1,316.23 μs |         - |
