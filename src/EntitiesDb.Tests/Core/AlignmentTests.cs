using System.Runtime.CompilerServices;

namespace EntitiesDb.Core;

/// <summary>
/// Component data must be aligned for its type: 32-bit ARM raises SIGBUS on a misaligned 8-byte load, where
/// x64 and arm64 tolerate it, so the addresses are checked rather than the values.
/// </summary>
public sealed unsafe class AlignmentTests
{
	private struct Byte1 { public byte Value; }
	private struct Short2 { public short Value; }
	private struct Long8 { public long Value; }
	private struct Double8 { public double Value; }
	[Buffer(5)] private struct ByteElement { public byte Value; }
	[Buffer(3)] private struct IntElement { public int Value; }
	[Buffer(2)] private struct LongElement { public long Value; }

	// odd chunk sizes give odd capacities, which is what pushed the following columns off their alignment
	[Theory]
	[InlineData(1)]
	[InlineData(257)]
	[InlineData(1024)]
	[InlineData(16 * 1024)]
	public void ComponentsAndBuffers_AreAlignedForTheirTypes(int chunkByteSize)
	{
		using var db = new EntityDatabase(new EntityDatabaseOptions(chunkByteSize, 10_000, 1));

		var entities = new List<Entity>();
		for (int i = 0; i < 100; i++)
		{
			var entity = db.Create<Byte1>(new Byte1 { Value = 1 });
			db.Add<Short2>(entity, new Short2 { Value = 2 });
			db.Add<Long8>(entity, new Long8 { Value = i });
			db.Add<Double8>(entity, new Double8 { Value = i });
			db.Add<ByteElement>(entity, ReadOnlySpan<ByteElement>.Empty);
			db.Add<IntElement>(entity, ReadOnlySpan<IntElement>.Empty);
			db.Add<LongElement>(entity, ReadOnlySpan<LongElement>.Empty);
			entities.Add(entity);
		}

		for (int i = 0; i < entities.Count; i++)
		{
			var entity = entities[i];
			var bytes = db.WriteBuffer<ByteElement>(entity);
			bytes.Add(new ByteElement { Value = 3 });
			var ints = db.WriteBuffer<IntElement>(entity);
			ints.Add(new IntElement { Value = i });
			var longs = db.WriteBuffer<LongElement>(entity);
			longs.Add(new LongElement { Value = i });

			AssertAligned(ref db.Write<Short2>(entity), 2);
			AssertAligned(ref db.Write<Long8>(entity), 8);
			AssertAligned(ref db.Write<Double8>(entity), 8);
			AssertAligned(ref ints[0], 4);
			AssertAligned(ref longs[0], 8);

			Assert.Equal(i, db.Write<Long8>(entity).Value);
			Assert.Equal(i, db.Write<Double8>(entity).Value);
			Assert.Equal(3, bytes[0].Value);
			Assert.Equal(i, ints[0].Value);
			Assert.Equal(i, longs[0].Value);
		}
	}

	private static void AssertAligned<T>(ref T value, int alignment)
	{
		var address = (nint)Unsafe.AsPointer(ref value);
		Assert.True(address % alignment == 0, $"{typeof(T).Name} is at an address {address % alignment} bytes past a {alignment}-byte boundary");
	}
}
