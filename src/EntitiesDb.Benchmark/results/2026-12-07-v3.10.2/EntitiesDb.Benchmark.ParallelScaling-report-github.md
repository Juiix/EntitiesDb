```

BenchmarkDotNet v0.15.4, macOS 27.2 (26B123) [Darwin 27.2.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.404
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  Job-VLLPHX : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

MaxIterationCount=60  MinIterationCount=25  

```
| Method                    | EntityCount | ThreadCount | Mean          | Error        | StdDev       | Median        | Ratio | RatioSD | Allocated | Alloc Ratio |
|-------------------------- |------------ |------------ |--------------:|-------------:|-------------:|--------------:|------:|--------:|----------:|------------:|
| Dispatch_OneEntity        | 100000      | 9           |      40.48 ns |     0.407 ns |     0.514 ns |      40.26 ns | 0.001 |    0.00 |         - |          NA |
| ForEachChunkParallel_Simd | 100000      | 9           |   7,347.36 ns |    99.269 ns |   121.911 ns |   7,323.48 ns | 0.238 |    0.00 |         - |          NA |
| ForEachChunkParallel      | 100000      | 9           |   9,185.11 ns |   173.512 ns |   225.615 ns |   9,117.47 ns | 0.297 |    0.01 |         - |          NA |
| ForEachParallel           | 100000      | 9           |  22,704.91 ns |   230.484 ns |   307.689 ns |  22,657.11 ns | 0.735 |    0.01 |         - |          NA |
| ForEachChunk              | 100000      | 9           |  30,902.03 ns |   129.804 ns |   154.522 ns |  30,884.24 ns | 1.000 |    0.01 |         - |          NA |
|                           |             |             |               |              |              |               |       |         |           |             |
| Dispatch_OneEntity        | 100000      | 17          |      41.25 ns |     0.169 ns |     0.220 ns |      41.22 ns | 0.001 |    0.00 |         - |          NA |
| ForEachChunkParallel_Simd | 100000      | 17          |   9,078.98 ns |    53.578 ns |    69.667 ns |   9,084.15 ns | 0.291 |    0.00 |         - |          NA |
| ForEachChunkParallel      | 100000      | 17          |  10,096.46 ns |    43.320 ns |    54.786 ns |  10,107.69 ns | 0.323 |    0.00 |         - |          NA |
| ForEachParallel           | 100000      | 17          |  16,553.11 ns |   267.050 ns |   327.961 ns |  16,610.75 ns | 0.530 |    0.01 |         - |          NA |
| ForEachChunk              | 100000      | 17          |  31,217.93 ns |   260.249 ns |   338.397 ns |  31,175.43 ns | 1.000 |    0.01 |         - |          NA |
|                           |             |             |               |              |              |               |       |         |           |             |
| Dispatch_OneEntity        | 100000      | 18          |      41.07 ns |     0.265 ns |     0.325 ns |      41.11 ns | 0.001 |    0.00 |         - |          NA |
| ForEachChunkParallel_Simd | 100000      | 18          |   9,498.52 ns |   147.664 ns |   197.127 ns |   9,506.41 ns | 0.303 |    0.01 |         - |          NA |
| ForEachChunkParallel      | 100000      | 18          |  10,799.65 ns |   166.417 ns |   222.162 ns |  10,811.27 ns | 0.345 |    0.01 |         - |          NA |
| ForEachParallel           | 100000      | 18          |  17,024.98 ns |   339.813 ns |   678.643 ns |  16,906.50 ns | 0.544 |    0.02 |         - |          NA |
| ForEachChunk              | 100000      | 18          |  31,314.27 ns |   549.968 ns |   734.191 ns |  31,195.70 ns | 1.001 |    0.03 |         - |          NA |
|                           |             |             |               |              |              |               |       |         |           |             |
| Dispatch_OneEntity        | 1000000     | 9           |      41.13 ns |     0.241 ns |     0.322 ns |      41.12 ns | 0.000 |    0.00 |         - |          NA |
| ForEachChunkParallel_Simd | 1000000     | 9           |  33,262.26 ns |   646.824 ns |   841.054 ns |  33,229.30 ns | 0.096 |    0.00 |         - |          NA |
| ForEachChunkParallel      | 1000000     | 9           |  65,386.46 ns |   255.502 ns |   341.088 ns |  65,413.80 ns | 0.190 |    0.00 |         - |          NA |
| ForEachParallel           | 1000000     | 9           | 186,666.29 ns |   240.314 ns |   286.077 ns | 186,743.68 ns | 0.541 |    0.01 |         - |          NA |
| ForEachChunk              | 1000000     | 9           | 345,076.66 ns | 5,110.316 ns | 6,275.928 ns | 345,003.57 ns | 1.000 |    0.03 |         - |          NA |
|                           |             |             |               |              |              |               |       |         |           |             |
| Dispatch_OneEntity        | 1000000     | 17          |      41.17 ns |     0.300 ns |     0.391 ns |      41.17 ns | 0.000 |    0.00 |         - |          NA |
| ForEachChunkParallel_Simd | 1000000     | 17          |  31,224.53 ns |   449.290 ns |   551.768 ns |  31,250.42 ns | 0.094 |    0.00 |         - |          NA |
| ForEachChunkParallel      | 1000000     | 17          |  42,016.43 ns |   780.118 ns | 1,324.699 ns |  41,828.59 ns | 0.126 |    0.00 |         - |          NA |
| ForEachParallel           | 1000000     | 17          | 107,176.08 ns | 2,072.734 ns | 2,621.345 ns | 106,033.90 ns | 0.322 |    0.01 |         - |          NA |
| ForEachChunk              | 1000000     | 17          | 332,805.55 ns | 4,566.874 ns | 5,436.540 ns | 330,465.03 ns | 1.000 |    0.02 |         - |          NA |
|                           |             |             |               |              |              |               |       |         |           |             |
| Dispatch_OneEntity        | 1000000     | 18          |      40.46 ns |     0.274 ns |     0.366 ns |      40.34 ns | 0.000 |    0.00 |         - |          NA |
| ForEachChunkParallel_Simd | 1000000     | 18          |  31,019.80 ns |   607.016 ns |   962.791 ns |  30,891.73 ns | 0.090 |    0.00 |         - |          NA |
| ForEachChunkParallel      | 1000000     | 18          |  40,585.77 ns |   439.281 ns |   539.477 ns |  40,424.88 ns | 0.118 |    0.00 |         - |          NA |
| ForEachParallel           | 1000000     | 18          | 107,618.41 ns | 2,149.867 ns | 3,471.634 ns | 107,284.53 ns | 0.314 |    0.01 |         - |          NA |
| ForEachChunk              | 1000000     | 18          | 343,099.59 ns | 3,715.097 ns | 4,698.409 ns | 343,620.21 ns | 1.000 |    0.02 |         - |          NA |
