# Benchmark snapshot — 2026-12-07, EntitiesDb 3.10.2

Full BenchmarkDotNet reports (`*-report-github.md`) for every scenario in the suite. The project targets
`net8.0`; this machine has only the .NET 10 runtime, so the build was rolled forward:

```
DOTNET_ROLL_FORWARD=Major dotnet run -c Release --project src/EntitiesDb.Benchmark
```

Environment (from the report headers):

```
BenchmarkDotNet v0.15.4, macOS 27.2 (26B123) [Darwin 27.2.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores (6 performance + 12 efficiency)
.NET SDK 10.0.404, .NET 10.0.15, Arm64 RyuJIT armv8.0-a
```

Settings: library-default `EntityDatabaseOptions` (16 KB chunks). `MemoryDiagnoser` enabled. Parallel rows in
the `System*` reports use `parallelThreads = Environment.ProcessorCount / 2` = **9**; that rule assumes SMT
(two logical processors per core), which Apple Silicon does not have, so 9 is half the cores here, not all
physical cores. `ParallelScaling` sweeps 9 / 17 / 18 threads.

Caveats:

* Laptop on battery, not isolated. Variance was nevertheless low (StdDev under 2 % on nearly every row).
* **Not comparable with the [2026-08-17 snapshot](../2026-08-17-v3.6.1/README.md)**: different CPU architecture
  (ARM64 vs x64), OS, and runtime (.NET 10 vs .NET 8), as well as a newer library version.
* `*_Simd` rows use `Vector256<int>`; ARM64 has 128-bit NEON registers, so the JIT splits each 256-bit
  operation into two. `Structs` / `Classes` baselines are plain scalar loops. `EntitiesDb_ForEach` is the
  like-for-like comparison.
* Create and structural-change numbers use `[IterationSetup]` (fresh database per iteration) with
  `InvocationCount=1`, so they carry more measurement overhead than the `System*` rows.

| Scenario | Report |
|----------|--------|
| CreateEntityWithOneComponent | [report](EntitiesDb.Benchmark.CreateEntityWithOneComponent-report-github.md) |
| SystemWithOneComponent | [report](EntitiesDb.Benchmark.SystemWithOneComponent-report-github.md) |
| SystemWithTwoComponents | [report](EntitiesDb.Benchmark.SystemWithTwoComponents-report-github.md) |
| SystemWithTwoComponentsVariedComposition | [report](EntitiesDb.Benchmark.SystemWithTwoComponentsVariedComposition-report-github.md) |
| ParallelScaling — 9 / 17 / 18 threads | [report](EntitiesDb.Benchmark.ParallelScaling-report-github.md) |
| StructuralChanges | [report](EntitiesDb.Benchmark.StructuralChanges-report-github.md) |
| RandomEntityAccess | [report](EntitiesDb.Benchmark.RandomEntityAccess-report-github.md) |
