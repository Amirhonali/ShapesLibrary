using Xunit;
using System;
using ShapesLibrary;

public class CircleTests
{
    [Fact]
    public void Circle_Area_Correct()
    {
        var circle = new Circle(2);
        Assert.Equal(Math.PI * 4, circle.GetArea(), 5);
    }

    [Fact]
    public void Circle_NegativeRadius_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Circle(-1));
    }
}