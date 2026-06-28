namespace Base;

public class Transformation
{
    public float A { get; set; }
    public float B { get; set; }

    public Transformation()
    {
        A = 1;
        B = 0;
    }

    public Transformation(float a, float b)
    {
        A = a;
        B = b;
    }

    public float this[float x] => x * A + B;
}