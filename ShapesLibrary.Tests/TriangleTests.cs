using Xunit;
using System;
using ShapesLibrary;

public class TriangleTests
{
    [Fact]
    public void Triangle_Area_Correct()
    {
        var triangle = new Triangle(3, 4, 5);
        Assert.Equal(6, triangle.GetArea(), 5);
    }

    [Fact]
    public void Triangle_IsRightTriangle_Correct()
    {
        var triangle = new Triangle(3, 4, 5);
        Assert.True(triangle.IsRightTriangle());
    }

    [Fact]
    public void Triangle_Invalid_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Triangle(1, 2, 3));
    }
}