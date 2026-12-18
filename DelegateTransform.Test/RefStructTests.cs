// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.DelegateTransform.Test;

/// <summary>
/// On .NET 9 and later both <c>With</c> overloads accept ref struct type arguments such as spans (#94).
/// These tests would not compile without the <c>allows ref struct</c> anti-constraints.
/// </summary>
[TestClass]
public class RefStructTests
{
	[TestMethod]
	public void WithFuncAcceptsSpan()
	{
		int length = "hello".AsSpan().With(x => x.Length);

		Assert.AreEqual(5, length);
	}

	[TestMethod]
	public void WithFuncCanReturnSpan()
	{
		ReadOnlySpan<char> tail = "hello".AsSpan().With(x => x[3..]);

		Assert.AreEqual("lo", tail.ToString());
	}

	[TestMethod]
	public void WithActionRefSlicesSpan()
	{
		ReadOnlySpan<char> result = "hello".AsSpan().With((ref s) => s = s[1..^2]);

		Assert.AreEqual("el", result.ToString());
	}

	[TestMethod]
	public void WithActionRefMutatesSpanContents()
	{
		int[] backing = [1, 2, 3];

		Span<int> result = backing.AsSpan().With((ref s) => s[0] = 42);

		Assert.AreEqual(42, result[0]);
		Assert.AreEqual(42, backing[0]);
	}

	[TestMethod]
	public void WithActionRefOnSpanThrowsForNullDelegate()
	{
		ArgumentNullException ex = Assert.ThrowsExactly<ArgumentNullException>(() =>
		{
			ActionRef<ReadOnlySpan<char>> nullDelegate = null!;
			_ = "hello".AsSpan().With(nullDelegate);
		});
		Assert.AreEqual("delegate", ex.ParamName);
	}

	[TestMethod]
	public void WithActionRefStillPicksRefOverloadForExpressionBodiedLambda()
	{
		int result = 5.With((ref x) => x++);

		Assert.AreEqual(6, result);
	}
}
