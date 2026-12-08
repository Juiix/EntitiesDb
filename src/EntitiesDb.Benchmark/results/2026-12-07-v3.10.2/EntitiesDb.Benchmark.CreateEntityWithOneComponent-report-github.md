```

BenchmarkDotNet v0.15.4, macOS 27.2 (26B123) [Darwin 27.2.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.404
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  Job-GFOIRY : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

InvocationCount=1  MinIterationCount=30  UnrollFactor=1  
WarmupCount=80  

```
| Method                   | EntityCount | Mean        | Error    | StdDev   | Allocated  |
|------------------------- |------------ |------------:|---------:|---------:|-----------:|
| Structs                  | 100000      |    63.77 μs | 0.095 μs | 0.139 μs |  781.27 KB |
| EntitiesDb               | 100000      |   304.74 μs | 0.864 μs | 1.183 μs |   83.27 KB |
| Classes                  | 100000      |   350.10 μs | 4.180 μs | 5.860 μs | 3125.02 KB |
| EntitiesDb_CommandBuffer | 100000      | 1,266.02 μs | 5.505 μs | 8.069 μs |   89.31 KB |
