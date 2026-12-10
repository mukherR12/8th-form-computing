Console.WriteLine($"Point: {new Point(3, 4)} | Distance to origin: {new Point(3, 4).DistanceTo(new Point(0, 0))}");
Console.WriteLine($"Line: {new Line(new Point(0, 0), new Point(3, 4))}");
Console.WriteLine($"Circle: {new Circle(new Point(0, 0), 5)} | Area: {new Circle(new Point(0, 0), 5).Area:F2}");
Console.WriteLine($"Triangle: {new Triangle(new Point(0, 0), new Point(3, 0), new Point(0, 4))} | Right-Angled: {new Triangle(new Point(0, 0), new Point(3, 0), new Point(0, 4)).IsRightAngled}");

class Triangle
{
    private Point _p1, _p2, _p3;

    public Point P1
    {
        get => _p1;
        set => _p1 = value;
    }
    public Point P2
    {
        get => _p2;
        set => _p2 = value;
    }
    public Point P3
    {
        get => _p3;
        set => _p3 = value;
    }

    public double SideA => P2.DistanceTo(P3);
    public double SideB => P1.DistanceTo(P3);
    public double SideC => P1.DistanceTo(P2);

    //three points
    public Triangle(Point p1, Point p2, Point p3)
    {
        if (!IsValidTriangle(p1, p2, p3))
        {
            throw new ArgumentException("The given points do not form a valid triangle.");
        }
        _p1 = p1;
        _p2 = p2;
        _p3 = p3;
    }

    // three side lengths
    public Triangle(double a, double b, double c)
    {
        if (a <= 0 || b <= 0 || c <= 0 || a + b <= c || a + c <= b || b + c <= a)
        {
            throw new ArgumentException("Invalid side lengths for a triangle.");
        }
        
        _p1 = new Point(0, 0);
        _p2 = new Point(c, 0);
        double cosB = (a * a + c * c - b * b) / (2 * a * c);
        double x3 = a * cosB;
        double y3 = a * Math.Sin(Math.Acos(Math.Clamp(cosB, -1.0, 1.0)));
        _p3 = new Point(x3, y3);
    }

    private static bool IsValidTriangle(Point p1, Point p2, Point p3)
    {
        double area = 0.5 * Math.Abs(p1.X * (p2.Y - p3.Y) + p2.X * (p3.Y - p1.Y) + p3.X * (p1.Y - p2.Y));
        return area > 1e-9;
    }

    public bool IsValid => IsValidTriangle(_p1, _p2, _p3);

    public List<double> ThreeSides => new List<double> { SideA, SideB, SideC };

    public List<double> ThreeAngles
    {
        get
        {
            double a = SideA, b = SideB, c = SideC;
            double alpha = Math.Acos(Math.Clamp((b * b + c * c - a * a) / (2 * b * c), -1.0, 1.0)) * (180.0 / Math.PI);
            double beta = Math.Acos(Math.Clamp((a * a + c * c - b * b) / (2 * a * c), -1.0, 1.0)) * (180.0 / Math.PI);
            double gamma = 180.0 - alpha - beta;
            return new List<double> { alpha, beta, gamma };
        }
    }

    public bool IsEquilateral
    {
        get
        {
            double a = SideA, b = SideB, c = SideC;
            return Math.Abs(a - b) < 1e-6 && Math.Abs(b - c) < 1e-6;
        }
    }

    public bool IsIsosceles
    {
        get
        {
            double a = SideA, b = SideB, c = SideC;
            return Math.Abs(a - b) < 1e-6 || Math.Abs(b - c) < 1e-6 || Math.Abs(a - c) < 1e-6;
        }
    }

    public bool IsRightAngled
    {
        get
        {
            var sides = ThreeSides;
            sides.Sort();
            return Math.Abs(Math.Pow(sides[0], 2) + Math.Pow(sides[1], 2) - Math.Pow(sides[2], 2)) < 1e-6;
        }
    }

    public double Area
    {
        get
        {
            double s = (SideA + SideB + SideC) / 2.0;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }
    }

    public bool IsCongruent(Triangle other)
    {
        var s1 = ThreeSides;
        var s2 = other.ThreeSides;
        s1.Sort();
        s2.Sort();
        return Math.Abs(s1[0] - s2[0]) < 1e-6 &&
               Math.Abs(s1[1] - s2[1]) < 1e-6 &&
               Math.Abs(s1[2] - s2[2]) < 1e-6;
    }

    public override string ToString()
    {
        return $"Triangle with vertices P1: {_p1}, P2: {_p2}, P3: {_p3}";
    }
}
class Point
{
    public double X { get; set; }
    public double Y { get; set; }

    public Point(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double DistanceTo(Point other)
    {
        return Math.Sqrt(Math.Pow(other.X - X, 2) + Math.Pow(other.Y - Y, 2));
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}

class Circle
{
    public Point Center { get; set; }
    public double Radius { get; set; }

    public Circle(Point center, double radius)
    {
        if (radius <= 0) throw new ArgumentException("radius must be positive");
        Center = center;
        Radius = radius;
    }

    public Circle(Point center, Point pointOnCircumference)
    {
        Center = center;
        Radius = center.DistanceTo(pointOnCircumference);
    }

    public double Area => Math.PI * Radius * Radius;

    public double Circumference => 2 * Math.PI * Radius;

    public bool Contains(Point p)
    {
        return Center.DistanceTo(p) <= Radius;
    }

    public override string ToString()
    {
        return $"Circle with center {Center} and radius {Radius}";
    }
}

class Line
{
    private double _m;
    private double _c;

    public double M => _m;
    public double C => _c;

    public Line(double m, double c)
    {
        _m = m;
        _c = c;
    }

    // Constructor: a point and a gradient
    public Line(Point p, double m)
    {
        _m = m;
        _c = p.Y - (_m * p.X);
    }

    // Constructor: two points
    public Line(Point p1, Point p2)
    {
        if (p1.X == p2.X)
        {
            throw new ArgumentException("cannot construct vertical line");
        }
        _m = (p2.Y - p1.Y) / (p2.X - p1.X);
        _c = p1.Y - (_m * p1.X);
    }

    public bool PassesThrough(Circle circle)
    {
        // Distance from circle centre to line <= radius
        Point center = circle.Center;
        double distance = Math.Abs(_m * center.X - center.Y + _c) / Math.Sqrt(_m * _m + 1);
        return distance <= circle.Radius;
    }

    public override string ToString()
    {
        return $"y = {_m}x + {_c}";
    }
}

