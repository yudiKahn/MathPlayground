using System;

namespace Base;

public class Random
{
    static System.Random globalRnd;

    [ThreadStatic]
    static System.Random localRnd;

    static System.Random Instance
    {
        get
        {
            var inst = localRnd;
            if (inst == null)
            {
                int seed;

                lock (globalRnd)
                    seed = globalRnd.Next();

                localRnd = inst = new System.Random(seed);
            }
            return inst;
        }
    }


    static Random()
    {
        globalRnd = new System.Random();
    }


    public static float GetUniform() 	    //	Uniform distribution in the range (0,1).
    {
        return (float)Instance.NextDouble();
    }


    static bool iset;
    static float gset;

    public static float GetNormal()
    {
        if (iset)
        {
            iset = false;
            return gset;
        }

        float rsq;
        float v1;
        float v2;
        do
        {
            v1 = 2 * GetUniform() - 1;
            v2 = 2 * GetUniform() - 1;
            rsq = v1 * v1 + v2 * v2;
        } while (rsq >= 1.0 || rsq == 0);

        var fac = MathFunctions.sqrt(-2 * MathFunctions.ln(rsq) / rsq);
        gset = v1 * fac;
        iset = true;
        return v2 * fac;
    }


}