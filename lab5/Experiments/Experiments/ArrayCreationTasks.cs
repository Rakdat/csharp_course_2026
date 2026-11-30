using System.Runtime.CompilerServices;
using StructBenchmarking;

namespace Experiments;

public class StructArrayCreationTask : ITask
{
	private readonly int size;
	private object array;

	public StructArrayCreationTask(int size)
	{
		this.size = size;
	}
	
	[MethodImpl(MethodImplOptions.NoOptimization | MethodImplOptions.NoInlining)]
	public void Run()
	{
		array = size switch
		{
			16 => new S16[Constants.ArraySize],
			32 => new S32[Constants.ArraySize],
			64 => new S64[Constants.ArraySize],
			128 => new S128[Constants.ArraySize],
			256 => new S256[Constants.ArraySize],
			512 => new S512[Constants.ArraySize],
			_ => throw new ArgumentException()
		};
	}
}

public class ClassArrayCreationTask : ITask
{
	private readonly int size;
	public C16[] c16;
	public C32[] c32;
	public C64[] c64;
	public C128[] c128;
	public C256[] c256;
	public C512[] c512;

	public ClassArrayCreationTask(int size)
	{
		this.size = size;
	}

	[MethodImpl(MethodImplOptions.NoOptimization | MethodImplOptions.NoInlining)]
	public void Run()
	{
		switch (size)
		{
			case 16:
				c16 = new C16[Constants.ArraySize];
				for (int i = 0; i < Constants.ArraySize; i++) c16[i] = new C16();
				break;
			case 32:
				c32 = new C32[Constants.ArraySize];
				for (int i = 0; i < Constants.ArraySize; i++) c32[i] = new C32();
				break;
			case 64:
				c64 = new C64[Constants.ArraySize];
				for (int i = 0; i < Constants.ArraySize; i++) c64[i] = new C64();
				break;
			case 128:
				c128 = new C128[Constants.ArraySize];
				for (int i = 0; i < Constants.ArraySize; i++) c128[i] = new C128();
				break;
			case 256:
				c256 = new C256[Constants.ArraySize];
				for (int i = 0; i < Constants.ArraySize; i++) c256[i] = new C256();
				break;
			case 512:
				c512 = new C512[Constants.ArraySize];
				for (int i = 0; i < Constants.ArraySize; i++) c512[i] = new C512();
				break;
			default:
				throw new ArgumentException();
		}
	}
}