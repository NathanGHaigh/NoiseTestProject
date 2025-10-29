using System.Collections.Generic;
using UnityEngine;

public abstract class Noise 
{
    public static Dictionary<string, System.Type> noiseTypes = new Dictionary<string, System.Type>()
    {
        {"Perlin", typeof(PerlinNoise)},
        {"White", typeof(WhiteNoise)},
        //{"Simplex", typeof(SimplexNoise)},
        //{"Value", typeof(ValueNoise)}
    };


    public int seed;

    public abstract float GenerateNoise(float x, float y, float scale = 1f);
}

