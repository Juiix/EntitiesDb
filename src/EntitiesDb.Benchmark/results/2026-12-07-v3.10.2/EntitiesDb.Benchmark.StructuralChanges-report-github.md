```

BenchmarkDotNet v0.15.4, macOS 27.2 (26B123) [Darwin 27.2.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.404
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  Job-GFOIRY : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

InvocationCount=1  MinIterationCount=30  UnrollFactor=1  
WarmupCount=80  

```
| Method                               | EntityCount | Mean       | Error     | StdDev    | Median     | Allocated |
|------------------------------------- |------------ |-----------:|----------:|----------:|-----------:|----------:|
| Create_ThreeComponents               | 100000      |   357.0 μs |   1.70 μs |   2.44 μs |   356.0 μs |         - |
| Remove                               | 100000      | 1,123.7 μs |   5.08 μs |   7.45 μs | 1,121.2 μs |   94376 B |
| Add                                  | 100000      | 1,144.3 μs |   2.64 μs |   3.70 μs | 1,145.3 μs |    2072 B |
| CommandBuffer_Destroy                | 100000      | 1,353.4 μs |  12.55 μs |  18.79 μs | 1,353.1 μs |    9296 B |
| Destroy                              | 100000      | 1,490.6 μs |  21.31 μs |  31.23 μs | 1,477.0 μs |         - |
| CommandBuffer_Create_ThreeComponents | 100000      | 1,741.8 μs |   2.52 μs |   3.37 μs | 1,741.1 μs |    6400 B |
| CommandBuffer_Set                    | 100000      | 2,295.4 μs |  89.27 μs | 259.00 μs | 2,214.9 μs |    8352 B |
| CommandBuffer_Remove                 | 100000      | 3,053.1 μs | 129.75 μs | 380.53 μs | 3,054.8 μs |  101088 B |
| CommandBuffer_Add                    | 100000      | 3,336.7 μs |  84.85 μs | 247.50 μs | 3,361.4 μs |    8352 B |
