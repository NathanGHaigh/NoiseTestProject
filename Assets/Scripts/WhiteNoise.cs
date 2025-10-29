using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class WhiteNoise: Noise
{
    private const float C = 1000f;

    public override float GenerateNoise(float x, float y, float scale = 1f)
    {
        x = Random.Range(0f, 10f + seed) * scale;
        y = Random.Range(0f, 10f + seed) * scale;
        return Random.Range(x , y);
    }
}
 
