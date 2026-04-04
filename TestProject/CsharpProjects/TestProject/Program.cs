// Console.WriteLine("");
// Console.WriteLine("Unsigned integral types:");

// Console.WriteLine($"sbyte  : {byte.MinValue} to {sbyte.MaxValue}");
// Console.WriteLine($"short  : {ushort.MinValue} to {ushort.MaxValue}");
// Console.WriteLine($"int    : {uint.MinValue} to {uint.MaxValue}");
// Console.WriteLine($"long   : {ulong.MinValue} to {ulong.MaxValue}");



//-------------------------------------Exercise - Discover floating-point types

// Console.WriteLine("");
// Console.WriteLine("Floating point types:");
// Console.WriteLine($"float  : {float.MinValue} to {float.MaxValue} (with ~6-9 digits of precision)");
// Console.WriteLine($"double : {double.MinValue} to {double.MaxValue} (with ~15-17 digits of precision)");
// Console.WriteLine($"decimal: {decimal.MinValue} to {decimal.MaxValue} (with 28-29 digits of precision)");


//-------------------------------------Exercise - Discover reference types

// int[] data;
// data = new int[3];
//------
// string shortenedString = "Hello World!";
// Console.WriteLine(shortenedString);
//--------

// int val_A = 2;
// int val_B = val_A;
// val_B = 5;

// Console.WriteLine("--Value Types--");

// Console.WriteLine($"val_A: {val_A}");
// Console.WriteLine($"val_B: {val_B}");

//--------
int[] ref_A = new int[1];
ref_A[0] = 2;
int[] ref_B = ref_A;
ref_B[0] = 5;

Console.WriteLine("--Reference Types--");
Console.WriteLine($"ref_A[0]: {ref_A[0]}");
Console.WriteLine($"ref_B[0]: {ref_B[0]}");