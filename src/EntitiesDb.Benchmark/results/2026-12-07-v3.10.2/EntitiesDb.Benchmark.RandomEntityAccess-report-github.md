```

BenchmarkDotNet v0.15.4, macOS 27.2 (26B123) [Darwin 27.2.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.404
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a


```
| Method              | EntityCount | Mean     | Error    | StdDev   | Median   | Allocated |
|-------------------- |------------ |---------:|---------:|---------:|---------:|----------:|
| Read                | 100000      | 216.2 μs |  2.58 μs |  2.28 μs | 215.2 μs |         - |
| Write               | 100000      | 280.2 μs |  0.35 μs |  0.30 μs | 280.3 μs |         - |
| Set_Tracked         | 100000      | 304.9 μs |  3.53 μs |  4.72 μs | 304.6 μs |         - |
| Set                 | 100000      | 324.6 μs |  1.80 μs |  1.60 μs | 324.4 μs |         - |
| Write_Tracked       | 100000      | 327.3 μs |  1.00 μs |  0.89 μs | 327.1 μs |         - |
| TryRead_HalfMissing | 100000      | 364.5 μs | 13.48 μs | 39.55 μs | 350.2 μs |         - |
